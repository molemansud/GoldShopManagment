

Imports System.Data.SqlClient
Imports System.IO
Imports System.Runtime.Remoting.Contexts
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports iTextSharp.text
Imports iTextSharp.text.pdf


Public Class Form2
    Private Sub LoadProductsCombo()

        Dim query As String =
    "SELECT ProductID, Name FROM Products WHERE Status='Available'"

        Dim dt As DataTable =
    DatabaseHelper.ExecuteSelect(query)

        cmbProducts.DataSource = dt

        cmbProducts.DisplayMember = "Name"

        cmbProducts.ValueMember = "ProductID"

    End Sub

    Private Sub CalculateFinalTotal()

        Dim total As Decimal = 0

        For Each row As DataGridViewRow In dgvInvoiceItems.Rows

            total += Convert.ToDecimal(row.Cells("FinalPrice").Value)

        Next

        lblFinalTotal.Text =
    total.ToString("0.00") & " LYD"

    End Sub

    Private selectedImagePath As String = ""
    Private selectedProductID As Integer = -1
    Private selectedCustomerID As Integer = -1

    Private Async Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadCustomers()
        LoadProductsCombo()
        dashboard.Visible = False
        inventoryPanel.Visible = False
        customerPanel.Visible = False
        SalesPanel.Visible = False
        ReportPanel.Visible = False


        'Avoide TLC problems 
        System.Net.ServicePointManager.SecurityProtocol =
System.Net.SecurityProtocolType.Tls12


        dashboard.Visible = False

        LoadDashboardData()
        LoadSalesChart()

        'chart style
        chartSales30Days.Series("Sales").Color = Color.Gold
        chartSales30Days.Series("Sales").BorderWidth = 2
        chartSales30Days.ChartAreas(0).AxisX.Interval = 1
        chartSales30Days.ChartAreas(0).AxisX.MajorGrid.Enabled = False
        chartSales30Days.ChartAreas(0).AxisY.MajorGrid.LineColor = Color.LightGray

        'FIRST load USD
        Await LoadDollarPrice()

        'THEN load gold (depends on USD)
        Await LoadGoldPrice()

        'timers
        usdTimer.Interval = 1800000 '30 min
        usdTimer.Start()

        goldTimer.Interval = 60000 '1 min
        goldTimer.Start()



        txtxcode.Text = InventoryService.GenerateProductCode()
        LoadProducts()
        LoadCustomers()
    End Sub


    Private Sub Chart1_Click(sender As Object, e As EventArgs) Handles chartSales30Days.Click

    End Sub

    Private Sub Label8_Click(sender As Object, e As EventArgs) Handles salesNum.Click

    End Sub




    Private Sub Panel4_Paint(sender As Object, e As PaintEventArgs) Handles dashboard.Paint

        ' Set the default row color (the light cream/beige)
        dgvTopselling.RowsDefaultCellStyle.BackColor = Color.FromArgb(253, 248, 235)
        ' Set the alternating row color (the very light muted green)
        dgvTopselling.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(238, 244, 237)


    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        dashboard.Visible = True
        Panel3.Visible = False
        customerPanel.Visible = False
        inventoryPanel.Visible = False
        SalesPanel.Visible = False
        ReportPanel.Visible = False
    End Sub


    Private Sub LoadProducts()

        Dim table As DataTable =
    InventoryService.GetAllProducts()

        inventorydgv.DataSource = table

        inventorydgv.AutoSizeColumnsMode =
    DataGridViewAutoSizeColumnsMode.Fill

        totalUniqueitems.Text =
    table.Rows.Count.ToString()

        Dim totalValue As Decimal = 0

        For Each row As DataRow In table.Rows

            Dim weight As Decimal =
        Convert.ToDecimal(row("Weight"))

            Dim labor As Decimal =
        Convert.ToDecimal(row("LaborCostPerGram"))

            totalValue += (weight * labor)

        Next

        totalInvoValue.Text =
    totalValue.ToString("0.00") & " LYD"

    End Sub


    Private Sub LoadDashboardData()

        salesNum.Text = DashboardService.GetTodaySalesAmount().ToString("0.00")
        tdProfit.Text = DashboardService.GetTodayProfit().ToString("0.00")
        totalInvo.Text = DashboardService.GetTotalInvoices().ToString()
        totalPending.Text = DashboardService.GetPendingInvoicesAmount().ToString("0.00")
        totalGoldSold.Text = DashboardService.GetWeeklySoldWeight().ToString("0.000")

        dgvTopselling.DataSource = DashboardService.GetTopSellingProducts()
        dgvLowstock.DataSource = DashboardService.GetLowStockProducts()
        dgvPendinginvo.DataSource = DashboardService.GetPendingInvoices()
        dgvRecentsales.DataSource = DashboardService.GetRecentSalesCustomers()

    End Sub

    Private Async Sub usdTimer_Tick(sender As Object, e As EventArgs) Handles usdTimer.Tick
        Await LoadDollarPrice()
    End Sub

    Private Sub LoadSalesChart()

        'Get data from database
        Dim table As DataTable = DashboardService.GetSalesLast30Days()

        'Clear old data
        chartSales30Days.Series("Sales").Points.Clear()

        'Chart style (make it look modern)
        chartSales30Days.Series("Sales").ChartType =
            DataVisualization.Charting.SeriesChartType.Column

        chartSales30Days.Series("Sales").IsValueShownAsLabel = True

        chartSales30Days.ChartAreas(0).AxisX.Title = "Date"
        chartSales30Days.ChartAreas(0).AxisY.Title = "Sales Amount"

        'Loop through data and fill chart
        For Each row As DataRow In table.Rows

            Dim day As Date = Convert.ToDateTime(row("Day"))
            Dim sales As Decimal = Convert.ToDecimal(row("TotalSales"))

            chartSales30Days.Series("Sales").Points.AddXY(day.ToString("MM-dd"), sales)

        Next

    End Sub

    Private Async Function LoadDollarPrice() As Task

        Dim rate As Decimal = Await CurrencyService.GetUsdToLydRate()

        If rate = 0 Then
            MessageBox.Show("Failed to get LYD rate")
            dollarNum.Text = "Faild"
        Else
            dollarNum.Text = rate.ToString("0.00") & " LYD"
            Label32.Text = rate.ToString("0.00") & " LYD"
        End If

    End Function


    Private Async Function LoadGoldPrice() As Task

        Dim usdRate As Decimal = Await CurrencyService.GetUsdToLydRate()
        Dim goldUSD As Decimal = Await GoldService.GetGoldPriceUSD()

        If usdRate <= 0 Or goldUSD <= 0 Then
            Label14.Text = "No Internet"
            Label33.Text = "-"
            Label31.Text = "-"
            Return
        End If

        Dim goldPerGramUSD As Decimal = goldUSD / 31.1035
        Dim goldPerGramLYD As Decimal = goldPerGramUSD * usdRate

        Dim k24 As Decimal = goldPerGramLYD
        Dim k21 As Decimal = goldPerGramLYD * 0.875
        Dim k18 As Decimal = goldPerGramLYD * 0.75

        'TOP LABELS
        Label14.Text = k18.ToString("0.00")
        Label33.Text = k21.ToString("0.00")
        Label31.Text = k24.ToString("0.00")

        'SECOND SET
        Label36.Text = k18.ToString("0.00")
        Label34.Text = k21.ToString("0.00")
        Label35.Text = k24.ToString("0.00")

    End Function
    Private Async Sub goldTimer_Tick(sender As Object, e As EventArgs) Handles goldTimer.Tick
        Await LoadGoldPrice()
    End Sub

    Private Sub Panel11_Paint(sender As Object, e As PaintEventArgs)

    End Sub

    Private Sub RoundedPanel11_Paint(sender As Object, e As PaintEventArgs)

    End Sub

    Private Sub Label52_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        dashboard.Visible = False
        inventoryPanel.Visible = True
        customerPanel.Visible = False
        Panel3.Visible = False
        SalesPanel.Visible = False
        ReportPanel.Visible = False





    End Sub





    Private Function GetSelectedKarat() As Integer

        If k18r.Checked Then Return 18
        If k21r.Checked Then Return 21
        If k24r.Checked Then Return 24

        Return 0

    End Function



    Private Sub ComboBox1_SelectedValueChanged(sender As Object, e As EventArgs)
        Dim table As DataTable =
          InventoryService.GetAllProducts()

        If statuscombo.Text <> "All" Then

            Dim view As New DataView(table)

            view.RowFilter =
                "Status='" & statuscombo.Text & "'"

            inventorydgv.DataSource = view

        Else

            inventorydgv.DataSource = table

        End If

    End Sub

    Private Sub inventoryPanel_Paint(sender As Object, e As PaintEventArgs)

    End Sub








    Public Sub ClearFields()


        txtname.Clear()
        txtdescription.Clear()

        baseweighttxt.Clear()
        laborcosttxt.Clear()

        Comboitem.SelectedIndex = -1
        statuscombo.SelectedIndex = -1

        k18r.Checked = False
        k21r.Checked = False
        k24r.Checked = False

        productImage.Image = Nothing

        selectedImagePath = ""
        selectedProductID = -1

    End Sub


    'CUSTOMER FUNCTIONS PART !!!!!! 
    '!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
    '!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!

    Private Sub LoadCustomers()

        Dim table As DataTable =
            CustomerService.GetAllCustomers()

        DataGridView1.DataSource = table

        DataGridView1.AutoSizeColumnsMode =
            DataGridViewAutoSizeColumnsMode.Fill

        totalCustomerLbl.Text =
            table.Rows.Count.ToString()

    End Sub

    Private Sub Button18_Click(sender As Object, e As EventArgs) Handles Button18.Click
        Dim success =
        CustomerService.AddCustomer(
            txtCustomerName.Text,
            txtPhone.Text,
            txtAddress.Text,
            txtNotes.Text)

        If success Then

            MessageBox.Show("Customer Added")

            LoadCustomers()

            ClearCustomerFields()

        Else

            MessageBox.Show("Failed")

        End If

    End Sub

    Private Sub Button17_Click(sender As Object, e As EventArgs) Handles Button17.Click
        If selectedCustomerID = -1 Then

            MessageBox.Show("Select Customer First")
            Return

        End If

        Dim success =
        CustomerService.UpdateCustomer(
            selectedCustomerID,
            txtCustomerName.Text,
            txtPhone.Text,
            txtAddress.Text,
            txtNotes.Text)

        If success Then

            MessageBox.Show("Updated")

            LoadCustomers()

            ClearCustomerFields()

        End If

    End Sub

    Private Sub Button15_Click(sender As Object, e As EventArgs) Handles Button15.Click

        If selectedCustomerID = -1 Then

            MessageBox.Show("Select Customer First")
            Return

        End If

        Dim success =
            CustomerService.DeleteCustomer(selectedCustomerID)

        If success Then

            MessageBox.Show("Deleted")

            LoadCustomers()

            ClearCustomerFields()

        End If

    End Sub

    Private Sub Button10_Click_1(sender As Object, e As EventArgs) Handles Button10.Click
        ClearCustomerFields()


    End Sub

    Private Sub ClearCustomerFields()

        txtCustomerID.Clear()
        txtCustomerName.Clear()

        txtPhone.Clear()

        txtAddress.Clear()

        txtNotes.Clear()

        selectedCustomerID = -1

    End Sub


    Private Sub customersDGV_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick

        If e.RowIndex < 0 Then Return

        Dim row = DataGridView1.Rows(e.RowIndex)

        selectedCustomerID =
            Convert.ToInt32(row.Cells("CustomerID").Value)

        txtCustomerID.Text =
            row.Cells("CustomerID").Value.ToString()

        txtCustomerName.Text =
            row.Cells("Name").Value.ToString()

        txtPhone.Text =
            row.Cells("Phone").Value.ToString()

        txtAddress.Text =
            row.Cells("Address").Value.ToString()

        txtNotes.Text =
            row.Cells("Notes").Value.ToString()

    End Sub

    Private Sub Button19_Click(sender As Object, e As EventArgs) Handles Button19.Click
        Dim table As DataTable =
      CustomerService.SearchCustomers(
          TextBox2.Text)

        DataGridView1.DataSource = table
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        dashboard.Visible = False
        inventoryPanel.Visible = False
        customerPanel.Visible = True
        Panel3.Visible = False
        SalesPanel.Visible = False
        ReportPanel.Visible = False



    End Sub

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint

    End Sub

    Private Sub TextBox3_TextChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles txtSalesCustomerID.TextChanged

    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        SalesPanel.Visible = True
        dashboard.Visible = False
        inventoryPanel.Visible = False
        customerPanel.Visible = False
        Panel3.Visible = False
        ReportPanel.Visible = False

    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        ' 1. التحقق من إدخال رقم الهاتف أو معرف الزبون أولاً
        If String.IsNullOrWhiteSpace(txtSalesCustomerPhone.Text) AndAlso String.IsNullOrWhiteSpace(txtSalesCustomerID.Text) Then
            MessageBox.Show("الرجاء إدخال رقم هاتف الزبون أو الـ ID الخاص به أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtSalesCustomerPhone.Focus()
            Return
        End If

        Try
            ' 2. توليد رقم الفاتورة تلقائياً بناءً على كود سلوى وعرضه في خانة Invoice
            txtSalesInvoiceNo.Text = SalesService.GenerateNextInvoiceNumber()

            ' 3. البحث التلقائي عن الزبون لو كتبتي رقم الهاتف أو الـ ID
            Dim searchKey As String = If(Not String.IsNullOrEmpty(txtSalesCustomerID.Text), txtSalesCustomerID.Text, txtSalesCustomerPhone.Text)

            If Not String.IsNullOrEmpty(searchKey) Then
                Dim dtCust As DataTable = SalesService.GetCustomerByDetails(searchKey)
                If dtCust IsNot Nothing AndAlso dtCust.Rows.Count > 0 Then
                    ' تعبئة البيانات بناءً على الأسماء الحقيقية في قاعدة البيانات
                    txtSalesCustomerID.Text = dtCust.Rows(0)("CustomerID").ToString()
                    txtSalesCustomerPhone.Text = dtCust.Rows(0)("Phone").ToString()

                    ' بما أن الجدول ما فيشي نقاط، حنكتبوا اسم الزبون في خانة الملاحظات أو رمز عابر
                    txtSalesLoyaltyCode.Text = "زبون نشط: " & dtCust.Rows(0)("Name").ToString()

                    MessageBox.Show("تم التعرف على الزبون بنجاح: " & dtCust.Rows(0)("Name").ToString(), "زبون مسجل", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            End If

            ' 4. قفل الحقول لمنع التعديل العشوائي عليها أثناء تنزيل قطع الذهب
            txtSalesCustomerID.ReadOnly = True
            txtSalesCustomerPhone.ReadOnly = True
            txtSalesLoyaltyCode.ReadOnly = True
            txtSalesInvoiceNo.ReadOnly = True
            dtpInvoiceDate.Enabled = False
            cmbPaymentMethod.Enabled = False

            ' 5. تفعيل جدول المواد (DataGridView) لبدء العمل وضبط الحسابات
            dgvInvoiceItems.Enabled = True
            dgvInvoiceItems.Focus()

            MessageBox.Show("تم تثبيت بيانات رأس الفاتورة بنجاح. يمكنك الآن إضافة قطع الذهب داخل الجدول.", "تم التثبيت", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            MessageBox.Show("حدث خطأ أثناء تهيئة الفاتورة: " & ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub SalesPanel_Paint(sender As Object, e As PaintEventArgs) Handles SalesPanel.Paint

    End Sub

    Private Sub Label76_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub TextBox6_TextChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub Label77_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub Button20_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub Label75_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub Button16_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub Label78_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub btnCompleteSale_Click(sender As Object, e As EventArgs) Handles btnCompleteSale.Click

        Try

            If dgvInvoiceItems.Rows.Count = 0 Then
                MessageBox.Show("No Items Added")
                Return
            End If

            Dim totalAmount As Decimal = 0

            For Each row As DataGridViewRow In dgvInvoiceItems.Rows

                totalAmount +=
                Convert.ToDecimal(row.Cells("FinalPrice").Value)

            Next

            '========================
            ' INSERT INVOICE
            '========================

            Dim invoiceQuery As String =
            "INSERT INTO SalesInvoices(Date, CustomerID, TotalAmount, PaidAmount, Notes)
         OUTPUT INSERTED.InvoiceID
         VALUES(@Date,@CustomerID,@Total,@Paid,@Notes)"

            Dim invoiceID As Integer

            Using conn As New SqlConnection("Data Source=DESKTOP-0N7DU0Q\SQLEXPRESS;Initial Catalog=GoldShopManagement;Integrated Security=True;TrustServerCertificate=True")

                conn.Open()

                Using cmd As New SqlCommand(invoiceQuery, conn)

                    cmd.Parameters.AddWithValue("@Date", DateTime.Now)

                    cmd.Parameters.AddWithValue("@CustomerID",
                    Convert.ToInt32(txtSalesCustomerID.Text))

                    cmd.Parameters.AddWithValue("@Total", totalAmount)

                    cmd.Parameters.AddWithValue("@Paid", totalAmount)

                    cmd.Parameters.AddWithValue("@Notes", "Completed Sale")

                    invoiceID =
                    Convert.ToInt32(cmd.ExecuteScalar())

                End Using

                '========================
                ' INSERT ITEMS
                '========================

                For Each row As DataGridViewRow In dgvInvoiceItems.Rows

                    Dim itemQuery As String =
                    "INSERT INTO InvoiceItems
                (InvoiceID, ProductID, Weight, GoldPrice, LaborCost, FinalPrice)
                VALUES
                (@InvoiceID,@ProductID,@Weight,@GoldPrice,@LaborCost,@FinalPrice)"

                    Using itemCmd As New SqlCommand(itemQuery, conn)

                        itemCmd.Parameters.AddWithValue("@InvoiceID", invoiceID)

                        itemCmd.Parameters.AddWithValue("@ProductID",
                        row.Cells("ProductID").Value)

                        itemCmd.Parameters.AddWithValue("@Weight",
                        row.Cells("Weight").Value)

                        itemCmd.Parameters.AddWithValue("@GoldPrice",
                        row.Cells("GoldPrice").Value)

                        itemCmd.Parameters.AddWithValue("@LaborCost",
                        row.Cells("LaborCost").Value)

                        itemCmd.Parameters.AddWithValue("@FinalPrice",
                        row.Cells("FinalPrice").Value)

                        itemCmd.ExecuteNonQuery()

                    End Using

                    '========================
                    ' UPDATE PRODUCT STATUS
                    '========================

                    Dim updateQuery As String =
                    "UPDATE Products SET Status='Sold'
                 WHERE ProductID=@ID"

                    Using updateCmd As New SqlCommand(updateQuery, conn)

                        updateCmd.Parameters.AddWithValue("@ID",
                        row.Cells("ProductID").Value)

                        updateCmd.ExecuteNonQuery()

                    End Using

                Next

            End Using

            MessageBox.Show("Sale Completed Successfully")

            dgvInvoiceItems.Rows.Clear()

            lblFinalTotal.Text = "0.00 LYD"

        Catch ex As Exception

            MessageBox.Show(ex.Message)

        End Try
    End Sub

    Private Sub btnAddItem_Click(sender As Object, e As EventArgs) Handles btnAddItem.Click
        If cmbProducts.SelectedIndex = -1 Then
            MessageBox.Show("Select Product")
            Return
        End If

        Dim productID As Integer =
        Convert.ToInt32(cmbProducts.SelectedValue)

        Dim query As String =
        "SELECT * FROM Products WHERE ProductID=@ID"

        Dim params As New List(Of SqlParameter)

        params.Add(New SqlParameter("@ID", productID))

        Dim dt As DataTable =
        DatabaseHelper.ExecuteSelect(query, params)

        If dt.Rows.Count = 0 Then
            MessageBox.Show("Product Not Found")
            Return
        End If

        Dim row As DataRow = dt.Rows(0)

        Dim productName As String =
        row("Name").ToString()

        Dim karat As Integer =
        Convert.ToInt32(row("Karat"))

        Dim weight As Decimal =
        Convert.ToDecimal(row("Weight"))

        Dim labor As Decimal =
        Convert.ToDecimal(row("LaborCostPerGram"))

        Dim goldPrice As Decimal = 0

        If karat = 18 Then
            goldPrice = Convert.ToDecimal(Label36.Text)

        ElseIf karat = 21 Then
            goldPrice = Convert.ToDecimal(Label34.Text)

        ElseIf karat = 24 Then
            goldPrice = Convert.ToDecimal(Label35.Text)
        End If

        Dim finalPrice As Decimal =
        (weight * goldPrice) + labor

        dgvInvoiceItems.Rows.Add(
            productID,
            productName,
            karat,
            weight,
            goldPrice,
            labor,
            finalPrice
        )
        CalculateFinalTotal()
    End Sub

    Private Sub Label75_Click_1(sender As Object, e As EventArgs) Handles lblFinalTotal.Click

    End Sub

    Private Sub btnCancelInvoice_Click(sender As Object, e As EventArgs) Handles btnCancelInvoice.Click

        Try

            ' 1. مسح جدول الفاتورة
            dgvInvoiceItems.Rows.Clear()

            ' 2. مسح بيانات الزبون
            txtSalesCustomerID.Clear()
            txtSalesCustomerPhone.Clear()
            txtSalesLoyaltyCode.Clear()
            txtSalesInvoiceNo.Clear()

            ' 3. إعادة التوتال
            lblFinalTotal.Text = "0.00 LYD"

            ' 4. فتح الحقول مرة ثانية
            txtSalesCustomerID.ReadOnly = False
            txtSalesCustomerPhone.ReadOnly = False
            txtSalesLoyaltyCode.ReadOnly = False
            txtSalesInvoiceNo.ReadOnly = False

            cmbPaymentMethod.Enabled = True
            dtpInvoiceDate.Enabled = True

            ' 5. رسالة تأكيد
            MessageBox.Show("Sale Cancelled", "Cancel", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try
    End Sub

    Private Sub btnGenerateQuote_Click(sender As Object, e As EventArgs)

        Try
            If dgvInvoiceItems.Rows.Count = 0 Then
                MessageBox.Show("No items to calculate")
                Return
            End If

            Dim total As Decimal = 0

            For Each row As DataGridViewRow In dgvInvoiceItems.Rows

                If row.IsNewRow Then Continue For

                If row.Cells("FinalPrice").Value IsNot Nothing AndAlso Not IsDBNull(row.Cells("FinalPrice").Value) Then
                    total += Convert.ToDecimal(row.Cells("FinalPrice").Value)
                End If

            Next

            lblFinalTotal.Text = total.ToString("0.00") & " LYD"

            MessageBox.Show("Quote Generated Successfully", "Quote", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try
    End Sub

    Private Sub Button16_Click_1(sender As Object, e As EventArgs) Handles Button16.Click

        Try
            If dgvInvoiceItems.Rows.Count = 0 Then
                MessageBox.Show("No items to print")
                Return
            End If

            Dim doc As New Document(PageSize.A4)
            Dim filePath As String = Environment.GetFolderPath(Environment.SpecialFolder.Desktop) &
                                 "\Invoice_" & DateTime.Now.ToString("yyyyMMdd_HHmmss") & ".pdf"

            PdfWriter.GetInstance(doc, New FileStream(filePath, FileMode.Create))
            doc.Open()

            ' ================= HEADER =================
            Dim titleFont As Font = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18)

            doc.Add(New Paragraph("GOLD SHOP INVOICE", titleFont))
            doc.Add(New Paragraph("Date: " & DateTime.Now.ToString()))
            doc.Add(New Paragraph("Customer ID: " & txtSalesCustomerID.Text))
            doc.Add(New Paragraph(" "))

            ' ================= TABLE =================
            Dim table As New PdfPTable(5)
            table.WidthPercentage = 100

            table.AddCell("Product")
            table.AddCell("Karat")
            table.AddCell("Weight")
            table.AddCell("Price")
            table.AddCell("Final")

            Dim total As Decimal = 0

            For Each row As DataGridViewRow In dgvInvoiceItems.Rows

                If row.IsNewRow Then Continue For

                table.AddCell(row.Cells("ProductName").Value.ToString())
                table.AddCell(row.Cells("Karat").Value.ToString())
                table.AddCell(row.Cells("Weight").Value.ToString())
                table.AddCell(row.Cells("GoldPrice").Value.ToString())
                table.AddCell(row.Cells("FinalPrice").Value.ToString())

                total += Convert.ToDecimal(row.Cells("FinalPrice").Value)

            Next

            doc.Add(table)

            ' ================= TOTAL =================
            doc.Add(New Paragraph(" "))
            doc.Add(New Paragraph("TOTAL: " & total.ToString("0.00") & " LYD"))

            doc.Close()

            MessageBox.Show("Invoice Saved as PDF on Desktop")

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try

    End Sub

    Private Sub Label78_Click_1(sender As Object, e As EventArgs) Handles Label78.Click

    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        SalesPanel.Visible = False
        dashboard.Visible = False
        inventoryPanel.Visible = False
        customerPanel.Visible = False
        Panel3.Visible = False
        ReportPanel.Visible = True
    End Sub

    Private Sub Button22_Click(sender As Object, e As EventArgs) Handles Button22.Click

        Try

            Dim rpt As New SalesReport()

            Dim query As String =
        "
        SELECT

            SalesInvoices.InvoiceID,
            SalesInvoices.Date,
            SalesInvoices.TotalAmount,

            Customers.Name,
            Customers.Phone,

            Products.Name,

            InvoiceItems.FinalPrice

        FROM SalesInvoices

        INNER JOIN Customers
            ON SalesInvoices.CustomerID = Customers.CustomerID

        INNER JOIN InvoiceItems
            ON SalesInvoices.InvoiceID = InvoiceItems.InvoiceID

        INNER JOIN Products
            ON InvoiceItems.ProductID = Products.ProductID

        WHERE
        CAST(SalesInvoices.Date AS DATE)
        >= CAST(@FromDate AS DATE)

        AND

        CAST(SalesInvoices.Date AS DATE)
        <= CAST(@ToDate AS DATE)
        "

            Dim params As New List(Of SqlParameter)

            params.Add(New SqlParameter("@FromDate",
        dtFrom.Value.Date))

            params.Add(New SqlParameter("@ToDate",
        dtTo.Value.Date))

            Dim dt As DataTable =
        DatabaseHelper.ExecuteSelect(query, params)

            If dt.Rows.Count = 0 Then

                MessageBox.Show(
            "لا توجد بيانات لعرضها",
            "Reports",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information)

                Return

            End If

            rpt.SetDataSource(dt)

            CrystalReportViewer1.ReportSource = rpt

            CrystalReportViewer1.Refresh()

        Catch ex As Exception

            MessageBox.Show(
        ex.Message,
        "Error",
        MessageBoxButtons.OK,
        MessageBoxIcon.Error)

        End Try
    End Sub

    Private Sub Label82_Click(sender As Object, e As EventArgs) Handles Label82.Click

    End Sub

    Private Sub Button20_Click_1(sender As Object, e As EventArgs) Handles Button20.Click
        CrystalReportViewer1.PrintReport()
    End Sub

    Private Sub Button21_Click(sender As Object, e As EventArgs) Handles Button21.Click

        Try

            Dim rpt As ReportDocument =
            CrystalReportViewer1.ReportSource

            Dim saveDialog As New SaveFileDialog()

            saveDialog.Filter =
            "Excel Files|*.xlsx"

            saveDialog.FileName =
            "GoldReport.xlsx"

            If saveDialog.ShowDialog() = DialogResult.OK Then

                rpt.ExportToDisk(
                    ExportFormatType.ExcelWorkbook,
                    saveDialog.FileName)

                MessageBox.Show("Exported Successfully")

            End If

        Catch ex As Exception

            MessageBox.Show(ex.Message)

        End Try
    End Sub

    Private Sub cmbProducts_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbProducts.SelectedIndexChanged

    End Sub

    Private Sub CrystalReportViewer1_Load(sender As Object, e As EventArgs) Handles CrystalReportViewer1.Load

    End Sub

    Private Sub ReportPanel_Paint(sender As Object, e As PaintEventArgs) Handles ReportPanel.Paint

    End Sub

    Private Sub customerPanel_Paint(sender As Object, e As PaintEventArgs) Handles customerPanel.Paint

    End Sub

    Private Sub Button14_Click(sender As Object, e As EventArgs) Handles Button14.Click
        Dim ofd As New OpenFileDialog()

        ofd.Filter = "Images|*.jpg;*.jpeg;*.png"

        If ofd.ShowDialog() = DialogResult.OK Then

            selectedImagePath = ofd.FileName

            productImage.SizeMode =
            PictureBoxSizeMode.Zoom
            'loda the image

            selectedImagePath = ofd.FileName
            productImage.Image = System.Drawing.Image.FromFile(selectedImagePath)

            productImage.SizeMode =
                PictureBoxSizeMode.StretchImage

        End If
    End Sub

    Private Sub Button13_Click(sender As Object, e As EventArgs) Handles Button13.Click
        Try

            Dim success =
            InventoryService.AddProduct(
                txtxcode.Text,
                txtname.Text,
                Comboitem.Text,
                txtdescription.Text,
                GetSelectedKarat(),
                Convert.ToDecimal(baseweighttxt.Text),
                Convert.ToDecimal(laborcosttxt.Text),
                selectedImagePath,
                statuscombo.Text)

            If success Then

                MessageBox.Show("Product Added")

                LoadProducts()

                ClearFields()

                txtxcode.Text =
                InventoryService.GenerateProductCode()

            Else

                MessageBox.Show("Failed")

            End If

        Catch ex As Exception

            MessageBox.Show(ex.Message)

        End Try
    End Sub

    Private Sub Button12_Click(sender As Object, e As EventArgs) Handles Button12.Click
        If selectedProductID = -1 Then

            MessageBox.Show("Select Product First")
            Return

        End If

        Dim success =
        InventoryService.UpdateProduct(
            selectedProductID,
            txtname.Text,
            Comboitem.Text,
            txtdescription.Text,
            GetSelectedKarat(),
            Convert.ToDecimal(baseweighttxt.Text),
            Convert.ToDecimal(laborcosttxt.Text),
            selectedImagePath,
            statuscombo.Text)

        If success Then

            MessageBox.Show("Updated")

            LoadProducts()

            ClearFields()

        End If

    End Sub

    Private Sub inventorydgv_CellClick_1(sender As Object, e As DataGridViewCellEventArgs) Handles inventorydgv.CellClick
        If e.RowIndex < 0 Then Return

        Dim row = inventorydgv.Rows(e.RowIndex)

        selectedProductID =
        Convert.ToInt32(row.Cells("ProductID").Value)

        txtxcode.Text =
        row.Cells("Code").Value.ToString()

        txtname.Text =
        row.Cells("Name").Value.ToString()

        Comboitem.Text =
        row.Cells("Category").Value.ToString()

        baseweighttxt.Text =
        row.Cells("Weight").Value.ToString()

        laborcosttxt.Text =
        row.Cells("LaborCostPerGram").Value.ToString()

        statuscombo.Text =
        row.Cells("Status").Value.ToString()

        txtdescription.Text =
        row.Cells("Description").Value.ToString()

        'LOAD IMAGE
        selectedImagePath =
    row.Cells("ImagePath").Value.ToString()

        If System.IO.File.Exists(selectedImagePath) Then

            productImage.Image =
        System.Drawing.Image.FromFile(selectedImagePath)

        End If


        Dim karat As Integer =
        Convert.ToInt32(row.Cells("Karat").Value)

        k18r.Checked = (karat = 18)
        k21r.Checked = (karat = 21)
        k24r.Checked = (karat = 24)

    End Sub

    Private Sub Button11_Click(sender As Object, e As EventArgs) Handles Button11.Click
        If selectedProductID = -1 Then

            MessageBox.Show("Select Product First")
            Return

        End If

        Dim success =
        InventoryService.SoftDeleteProduct(selectedProductID)

        If success Then

            MessageBox.Show("Deleted")

            LoadProducts()

            ClearFields()

        End If


    End Sub

    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles Button9.Click
        ClearFields()
    End Sub

    Private Sub Button24_Click(sender As Object, e As EventArgs) Handles Button24.Click
        Form3.Show()
    End Sub
End Class