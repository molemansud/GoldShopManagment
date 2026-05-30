Imports System.Data.SqlClient

Public Class DashboardService

    Public Shared Function GetTodaySalesAmount() As Decimal

        Dim query As String =
        "SELECT ISNULL(SUM(TotalAmount),0)
         FROM SalesInvoices
         WHERE CAST(Date AS DATE) = CAST(GETDATE() AS DATE)"

        Dim table = DatabaseHelper.ExecuteSelect(query)

        Return Convert.ToDecimal(table.Rows(0)(0))

    End Function



    Public Shared Function GetTodayProfit() As Decimal

        Dim query As String =
        "SELECT ISNULL(SUM(TotalProfit),0)
         FROM SalesLog
         WHERE CAST(Date AS DATE) = CAST(GETDATE() AS DATE)"

        Dim table = DatabaseHelper.ExecuteSelect(query)

        Return Convert.ToDecimal(table.Rows(0)(0))

    End Function




    Public Shared Function GetTotalInvoices() As Integer

        Dim query As String = "SELECT COUNT(*) FROM SalesInvoices"
        Dim table = DatabaseHelper.ExecuteSelect(query)

        Return Convert.ToInt32(table.Rows(0)(0))

    End Function






    Public Shared Function GetWeeklySoldWeight() As Decimal

        Dim query As String =
        "SELECT ISNULL(SUM(SoldWeight),0)
         FROM SalesLog
         WHERE Date >= DATEADD(DAY,-7,GETDATE())"

        Dim table = DatabaseHelper.ExecuteSelect(query)

        Return Convert.ToDecimal(table.Rows(0)(0))

    End Function




    Public Shared Function GetCurrentStockWeight() As Decimal

        Dim query As String =
        "SELECT ISNULL(SUM(Weight),0)
         FROM Products
         WHERE Status = 'Available'"

        Dim table = DatabaseHelper.ExecuteSelect(query)

        Return Convert.ToDecimal(table.Rows(0)(0))

    End Function



    Public Shared Function GetTodayGoldPrice() As DataRow

        Dim query As String =
        "SELECT TOP 1 *
         FROM GoldPrice
         ORDER BY Date DESC"

        Dim table = DatabaseHelper.ExecuteSelect(query)

        Return table.Rows(0)

    End Function




    Public Shared Function GetSalesLast30Days() As DataTable

        Dim query As String =
        "SELECT 
            CAST(Date AS DATE) AS Day,
            SUM(TotalAmount) AS TotalSales
         FROM SalesInvoices
         WHERE Date >= DATEADD(DAY,-30,GETDATE())
         GROUP BY CAST(Date AS DATE)
         ORDER BY Day"

        Return DatabaseHelper.ExecuteSelect(query)

    End Function



    Public Shared Function GetTopSellingProducts() As DataTable

        Dim query As String =
        "SELECT TOP 10 P.Name,
                SUM(I.Weight) AS SoldWeight,
                SUM(I.FinalPrice) AS TotalSales
         FROM InvoiceItems I
         JOIN Products P ON I.ProductID = P.ProductID
         GROUP BY P.Name
         ORDER BY SoldWeight DESC"

        Return DatabaseHelper.ExecuteSelect(query)

    End Function



    Public Shared Function GetLowStockProducts() As DataTable

        Dim query As String =
        "SELECT Name, Weight, Karat
         FROM Products
         WHERE Status='Available' AND Weight <= 5
         ORDER BY Weight ASC"

        Return DatabaseHelper.ExecuteSelect(query)

    End Function




    Public Shared Function GetPendingInvoicesAmount() As Decimal

        Dim query As String =
        "SELECT ISNULL(SUM(TotalAmount - PaidAmount),0)
         FROM SalesInvoices
         WHERE PaidAmount < TotalAmount"

        Dim table = DatabaseHelper.ExecuteSelect(query)

        Return Convert.ToDecimal(table.Rows(0)(0))

    End Function




    Public Shared Function GetPendingInvoices() As DataTable

        Dim query As String =
        "SELECT I.InvoiceID, C.Name,
                I.TotalAmount, I.PaidAmount,
                (I.TotalAmount - I.PaidAmount) AS Remaining
         FROM SalesInvoices I
         JOIN Customers C ON I.CustomerID = C.CustomerID
         WHERE I.PaidAmount < I.TotalAmount"

        Return DatabaseHelper.ExecuteSelect(query)

    End Function



    Public Shared Function GetRecentSalesCustomers() As DataTable

        Dim query As String =
        "SELECT TOP 10 C.Name,
                I.TotalAmount,
                I.Date
         FROM SalesInvoices I
         JOIN Customers C ON I.CustomerID = C.CustomerID
         ORDER BY I.Date DESC"

        Return DatabaseHelper.ExecuteSelect(query)

    End Function






End Class

