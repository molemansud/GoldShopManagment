Imports System.Data.SqlClient

Public Class SalesService


    ' 1. دالة لتوليد رقم الفاتورة القادم تلقائياً بالاعتماد على دالة سلوى
    Public Shared Function GenerateNextInvoiceNumber() As String
        Dim nextId As Integer = 1
        Dim query As String = "SELECT ISNULL(MAX(InvoiceID), 0) + 1 FROM SalesInvoices"

        Try
            ' استدعاء دالة سلوى مباشرة لجلب الجدول
            Dim dt As DataTable = DatabaseHelper.ExecuteSelect(query)

            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                nextId = Convert.ToInt32(dt.Rows(0)(0))
            End If
        Catch ex As Exception
            nextId = 1
        End Try

        ' إرجاع الرقم متسلسل بشكل فخم
        Return "INV-" & (1000 + nextId).ToString()
    End Function

    ' 2. دالة للتحقق من وجود الزبون وجلب بياناته بالاعتماد على دالة سلوى
    Public Shared Function GetCustomerByDetails(ByVal searchKey As String) As DataTable
        ' الاستعلام الصحيح بناءً على أعمدة جدول سلوى بالظبط
        Dim query As String = "SELECT CustomerID, Name, Phone FROM Customers WHERE Phone = @Key OR CustomerID = @Key"

        Dim params As New List(Of SqlParameter)()
        params.Add(New SqlParameter("@Key", searchKey))

        Return DatabaseHelper.ExecuteSelect(query, params)
    End Function
End Class
