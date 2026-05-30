Imports System.Data.SqlClient
Public Class InventoryService

    Public Shared Function GenerateProductCode() As String

        Dim query As String = "SELECT ISNULL(MAX(ProductID),0)+1 FROM Products"
        Dim table = DatabaseHelper.ExecuteSelect(query)

        Dim nextID As Integer = Convert.ToInt32(table.Rows(0)(0))
        Return "PRD-" & nextID.ToString("0000")

    End Function


    Public Shared Function AddProduct(
    code As String,
    name As String,
    category As String,
    description As String,
    karat As Integer,
    weight As Decimal,
    laborCost As Decimal,
    imagePath As String,
    status As String) As Boolean

        Dim query As String =
        "INSERT INTO Products
     (Code,Name,Category,Description,Karat,Weight,LaborCostPerGram,ImagePath,Status)
     VALUES
     (@Code,@Name,@Category,@Description,@Karat,@Weight,@Labor,@Image,@Status)"

        Dim params As New List(Of SqlParameter) From {
            New SqlParameter("@Code", code),
            New SqlParameter("@Name", name),
            New SqlParameter("@Category", category),
            New SqlParameter("@Description", description),
            New SqlParameter("@Karat", karat),
            New SqlParameter("@Weight", weight),
            New SqlParameter("@Labor", laborCost),
            New SqlParameter("@Image", imagePath),
            New SqlParameter("@Status", status)
        }

        Return DatabaseHelper.ExecuteInsert(query, params) > 0

    End Function




    Public Shared Function GetAllProducts() As DataTable

        Dim query As String =
"SELECT 
    ProductID,
    Code,
    Name,
    Category,
    Description,
    Karat,
    Weight,
    LaborCostPerGram,
    ImagePath,
    Status,
    CreatedAt
 FROM Products
 ORDER BY ProductID DESC"

        Return DatabaseHelper.ExecuteSelect(query)

    End Function



    Public Shared Function SoftDeleteProduct(productID As Integer) As Boolean

        Dim query As String =
        "UPDATE Products
     SET Status='Deleted'
     WHERE ProductID=@ID"

        Dim params As New List(Of SqlParameter) From {
            New SqlParameter("@ID", productID)
        }

        Return DatabaseHelper.ExecuteUpdate(query, params) > 0

    End Function



    Public Shared Function UpdateProduct(
    productID As Integer,
    name As String,
    category As String,
    description As String,
    karat As Integer,
    weight As Decimal,
    laborCost As Decimal,
    imagePath As String,
    status As String) As Boolean

        Dim query As String =
        "UPDATE Products SET
        Name=@Name,
        Category=@Category,
        Description=@Description,
        Karat=@Karat,
        Weight=@Weight,
        LaborCostPerGram=@Labor,
        ImagePath=@Image,
        Status=@Status
     WHERE ProductID=@ID"

        Dim params As New List(Of SqlParameter) From {
            New SqlParameter("@Name", name),
            New SqlParameter("@Category", category),
            New SqlParameter("@Description", description),
            New SqlParameter("@Karat", karat),
            New SqlParameter("@Weight", weight),
            New SqlParameter("@Labor", laborCost),
            New SqlParameter("@Image", imagePath),
            New SqlParameter("@Status", status),
            New SqlParameter("@ID", productID)
        }

        Return DatabaseHelper.ExecuteUpdate(query, params) > 0

    End Function


End Class
