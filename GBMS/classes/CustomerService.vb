Imports System.Data.SqlClient
Public Class CustomerService


    Public Shared Function GetAllCustomers() As DataTable

        Dim query As String =
        "SELECT 
        CustomerID,
        Name,
        Phone,
        Address,
        Notes,
        CreatedAt
     FROM Customers
     ORDER BY CustomerID DESC"

        Return DatabaseHelper.ExecuteSelect(query)

    End Function


    Public Shared Function AddCustomer(
    name As String,
    phone As String,
    address As String,
    notes As String) As Boolean

        Dim query As String =
        "INSERT INTO Customers
    (Name,Phone,Address,Notes)
    VALUES
    (@Name,@Phone,@Address,@Notes)"

        Dim params As New List(Of SqlParameter) From {
            New SqlParameter("@Name", name),
            New SqlParameter("@Phone", phone),
            New SqlParameter("@Address", address),
            New SqlParameter("@Notes", notes)
        }

        Return DatabaseHelper.ExecuteInsert(query, params) > 0

    End Function



    Public Shared Function UpdateCustomer(
    customerID As Integer,
    name As String,
    phone As String,
    address As String,
    notes As String) As Boolean

        Dim query As String =
        "UPDATE Customers SET
        Name=@Name,
        Phone=@Phone,
        Address=@Address,
        Notes=@Notes
     WHERE CustomerID=@ID"

        Dim params As New List(Of SqlParameter) From {
            New SqlParameter("@Name", name),
            New SqlParameter("@Phone", phone),
            New SqlParameter("@Address", address),
            New SqlParameter("@Notes", notes),
            New SqlParameter("@ID", customerID)
        }

        Return DatabaseHelper.ExecuteUpdate(query, params) > 0

    End Function

    Public Shared Function DeleteCustomer(customerID As Integer) As Boolean

        Dim query As String =
        "DELETE FROM Customers
     WHERE CustomerID=@ID"

        Dim params As New List(Of SqlParameter) From {
            New SqlParameter("@ID", customerID)
        }

        Return DatabaseHelper.ExecuteDelete(query, params) > 0

    End Function



    Public Shared Function SearchCustomers(
    keyword As String) As DataTable

        Dim query As String =
        "SELECT 
        CustomerID,
        Name,
        Phone,
        Address,
        Notes,
        CreatedAt
     FROM Customers
     WHERE Name LIKE @Search
        OR Phone LIKE @Search"

        Dim params As New List(Of SqlParameter) From {
            New SqlParameter("@Search", "%" & keyword & "%")
        }

        Return DatabaseHelper.ExecuteSelect(query, params)

    End Function


End Class
