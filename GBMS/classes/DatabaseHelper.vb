Imports System.Data.SqlClient

Public Class DatabaseHelper


    '🔹 Connection String — عدليه حسب اسم السيرفر عندك

    Private Shared connectionString As String = "Data Source=localhost\SQLEXPRESS01;Initial Catalog=GoldShopManagement;Integrated Security=True;TrustServerCertificate=True"
    '====================================================
    ' 🔍 SELECT
    '====================================================

    Public Shared Function Exam(query As String,
                                             params As List(Of SqlParameter)) As Integer





    End Function
    Public Shared Function ExecuteSelect(query As String,
                                             Optional params As List(Of SqlParameter) = Nothing) As DataTable

            Dim table As New DataTable()

            Using conn As New SqlConnection(connectionString)
                Using cmd As New SqlCommand(query, conn)

                    If params IsNot Nothing Then
                        cmd.Parameters.AddRange(params.ToArray())
                    End If

                    conn.Open()
                    Dim reader As SqlDataReader = cmd.ExecuteReader()
                    table.Load(reader)
                End Using
            End Using

            Return table
        End Function

        '====================================================
        ' ➕ INSERT
        '====================================================
        Public Shared Function ExecuteInsert(query As String,
                                             params As List(Of SqlParameter)) As Integer

            Using conn As New SqlConnection(connectionString)
                Using cmd As New SqlCommand(query, conn)

                    cmd.Parameters.AddRange(params.ToArray())
                    conn.Open()
                    Return cmd.ExecuteNonQuery()

                End Using
            End Using
        End Function

        '====================================================
        ' ✏️ UPDATE
        '====================================================
        Public Shared Function ExecuteUpdate(query As String,
                                             params As List(Of SqlParameter)) As Integer

            Using conn As New SqlConnection(connectionString)
                Using cmd As New SqlCommand(query, conn)

                    cmd.Parameters.AddRange(params.ToArray())
                    conn.Open()
                    Return cmd.ExecuteNonQuery()

                End Using
            End Using
        End Function

        '====================================================
        ' ❌ DELETE
        '====================================================
        Public Shared Function ExecuteDelete(query As String,
                                             params As List(Of SqlParameter)) As Integer

            Using conn As New SqlConnection(connectionString)
                Using cmd As New SqlCommand(query, conn)

                    cmd.Parameters.AddRange(params.ToArray())
                    conn.Open()
                    Return cmd.ExecuteNonQuery()

                End Using
            End Using
        End Function

    End Class

