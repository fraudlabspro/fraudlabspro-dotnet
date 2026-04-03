Imports System.Text

Namespace FraudLabsPro
    Friend Class HttpHelper
        Private Shared ReadOnly client As New HttpClient()
        Friend Shared Async Function GetMethod(url As String) As Task(Of String)
            Using response = Await client.GetAsync(url).ConfigureAwait(False)
                If response.IsSuccessStatusCode Then
                    Return Await response.Content.ReadAsStringAsync().ConfigureAwait(False)
                Else
                    Return "Failed : HTTP error code :" & response.StatusCode.ToString()
                End If
            End Using
        End Function

        Friend Shared Async Function PostMethod(url As String, post As String) As Task(Of String)
            Using content = New StringContent(post, Encoding.UTF8, "application/x-www-form-urlencoded")
                Using response = Await client.PostAsync(url, content).ConfigureAwait(False)
                    If response.IsSuccessStatusCode Then
                        Return Await response.Content.ReadAsStringAsync().ConfigureAwait(False)
                    Else
                        Return "Failed : HTTP error code :" & response.StatusCode.ToString()
                    End If
                End Using
            End Using
        End Function
    End Class
End Namespace