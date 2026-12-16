Imports System.Text
Imports Newtonsoft.Json
Imports Newtonsoft.Json.Linq

Namespace FraudLabsPro
    Friend Class HttpHelper

        Private Shared ReadOnly client As New HttpClient()

        Friend Shared Async Function GetMethod(url As String) As Task(Of String)
            Using response = Await client.GetAsync(url).ConfigureAwait(False)
                Return Await HandleResponse(response).ConfigureAwait(False)
            End Using
        End Function

        Friend Shared Async Function PostMethod(url As String, post As String) As Task(Of String)
            Using content As New StringContent(post, Encoding.UTF8, "application/x-www-form-urlencoded")
                Using response = Await client.PostAsync(url, content).ConfigureAwait(False)
                    Return Await HandleResponse(response).ConfigureAwait(False)
                End Using
            End Using
        End Function

        Private Shared Async Function HandleResponse(response As HttpResponseMessage) As Task(Of String)

            Dim body As String = Await response.Content.ReadAsStringAsync().ConfigureAwait(False)
            Dim result As JObject

            Try
                result = JObject.Parse(body)
            Catch ex As JsonException
                Throw New HttpRequestException(
                    $"Invalid JSON response from FraudLabs Pro. HTTP status: {CInt(response.StatusCode)}.")
            End Try

            ' Return successful responses.
            If response.IsSuccessStatusCode Then
                Return body
            End If

            ' Preserve structured FraudLabs Pro API errors.
            Dim apiError As JObject = TryCast(result("error"), JObject)

            If apiError IsNot Nothing AndAlso
               apiError("error_code") IsNot Nothing AndAlso
               apiError("error_message") IsNot Nothing Then

                Return body

            End If

            ' Unexpected HTTP failure.
            Throw New HttpRequestException(
                $"HTTP error: {CInt(response.StatusCode)} ({response.StatusCode}).")

        End Function

    End Class
End Namespace