Imports System.Uri
Imports Newtonsoft.Json
Imports Newtonsoft.Json.Linq

Namespace FraudLabsPro
    Public Class Payment
        'Payment Feedback API
        'Report the final payment status back to the system, helping improve fraud detection and risk assessment.
        Public Function Feedback(para As PaymentPara) As JObject
            Dim apiKey As String = FraudLabsProConfig.APIKey
            Dim data As New Dictionary(Of String, String) From {
                    {"key", FraudLabsProConfig.APIKey},
                    {"format", para.Format},
                    {"source", para.Source},
                    {"source_version", FraudLabsProConfig.Version},
                    {"email", para.EmailAddress},
                    {"status", para.Status},
                    {"message", para.Message},
                    {"fraudlabspro_id", para.FraudLabsProID}
            }

            ' no longer initializing the params, so we'll skip null params, if user pass in blank strings, we'll accept as params
            Dim datastr As String = String.Join("&", data.Where(Function(x) x.Value IsNot Nothing).Select(Function(x) x.Key & "=" & EscapeDataString(x.Value)))

            Dim post As String = datastr
            Dim url As String
            url = "https://api.fraudlabspro.com/v2/payment/feedback"
            Dim rawJson As String
            rawJson = HttpHelper.PostMethod(url, post).GetAwaiter().GetResult()

            Dim PaymentResult As JObject = JsonConvert.DeserializeObject(Of JObject)(rawJson)
            Return PaymentResult
        End Function
    End Class
End Namespace

