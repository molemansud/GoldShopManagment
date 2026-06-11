Imports System.Data.SqlClient

Public Class Form3
    Private Sub Button14_Click(sender As Object, e As EventArgs) Handles Button14.Click
        Dim conn As New SqlConnection("Data Source=localhost\SQLEXPRESS01;Initial Catalog=GoldShopManagement;Integrated Security=True;TrustServerCertificate=True")
        conn.Open()
        Dim sql As String = "Select * from Products where Karat = 18 and LaborCostPerGram>100 "
        Dim da As New SqlDataAdapter(sql, conn)
        Dim ds As New DataSet

        da.Fill(ds)
        dgv.DataSource = ds.Tables(0)

        conn.Close()


    End Sub
End Class