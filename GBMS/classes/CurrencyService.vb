Imports System.Net.Http
Imports Newtonsoft.Json.Linq

Public Class CurrencyService

    Private Shared client As New HttpClient()

    Public Shared Async Function GetUsdToLydRate() As Task(Of Decimal)

        Try
            ' API URL (free exchangerate API)
            Dim url As String = "https://api.exchangerate-api.com/v4/latest/USD"

            ' Call API
            Dim response As HttpResponseMessage = Await client.GetAsync(url)
            response.EnsureSuccessStatusCode()

            ' Read JSON text
            Dim jsonText As String = Await response.Content.ReadAsStringAsync()

            ' Optional: print response for debugging
            Console.WriteLine("API Response:")
            Console.WriteLine(jsonText)

            ' Parse JSON
            Dim json As JObject = JObject.Parse(jsonText)

            ' Safely get LYD token
            Dim token = json.SelectToken("rates.LYD")

            If token Is Nothing Then
                Throw New Exception("LYD currency is not available in this API response.")
            End If

            ' Convert to Decimal
            Dim lydRate As Decimal = token.ToObject(Of Decimal)()

            Return lydRate

        Catch ex As Exception
            Console.WriteLine("ERROR: " & ex.Message)
            Return 0D
        End Try

    End Function

End Class