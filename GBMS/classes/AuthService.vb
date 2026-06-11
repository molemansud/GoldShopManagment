Imports System.Data.SqlClient

Public Class AuthService

    Public Shared Function LoginByQR(qr As String) As Boolean

        Dim query As String = "SELECT * FROM Users WHERE QRToken=@q"

        Dim params As New List(Of SqlParameter)
        params.Add(New SqlParameter("@q", qr))

        Dim dt = DatabaseHelper.ExecuteSelect(query, params)

        Return dt.Rows.Count > 0

    End Function

End Class
