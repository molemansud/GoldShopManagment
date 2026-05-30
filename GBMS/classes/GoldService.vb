Imports System.Net.Http
Imports Newtonsoft.Json.Linq

Public Class GoldService

    Private Shared client As New HttpClient()

    Public Shared Async Function GetGoldPriceUSD() As Task(Of Decimal)

        Try
            System.Net.ServicePointManager.SecurityProtocol =
                System.Net.SecurityProtocolType.Tls12

            Dim url As String = "https://api.gold-api.com/price/XAU"

            Dim response = Await client.GetAsync(url)
            response.EnsureSuccessStatusCode()

            Dim text = Await response.Content.ReadAsStringAsync()
            Dim json = JObject.Parse(text)

            ' API returns: {"price": 2045.55}
            Dim price = json("price")

            If price Is Nothing Then
                Throw New Exception("Invalid gold API response")
            End If

            Return Convert.ToDecimal(price)

        Catch ex As Exception
            MessageBox.Show("Gold API failed: " & ex.Message)
            Return 0D
        End Try

    End Function

End Class