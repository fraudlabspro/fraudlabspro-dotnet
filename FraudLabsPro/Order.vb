Imports System.Security.Cryptography
Imports System.Text
Imports System.Uri
Imports Newtonsoft.Json
Imports Newtonsoft.Json.Linq

Namespace FraudLabsPro
    'FraudLabsPro Order Class
    'Validates order for possible fraud and feedback user decision.
    Public Class Order
        'Order Status
        Structure Action
            Const APPROVE = "APPROVE"
            Const REJECT = "REJECT"
            Const REJECT_BLACKLIST = "REJECT_BLACKLIST"
        End Structure
        'Payment Methods
        Structure PaymentMethods
            Const CREDIT_CARD = "CREDITCARD"
            Const PAYPAL = "PAYPAL"
            Const CASH_ON_DELIVERY = "COD"
            Const BANK_DEPOSIT = "BANKDEPOSIT"
            Const GIFT_CARD = "GIFTCARD"
            Const CRYPTO = "CRYPTO"
            Const WIRE_TRANSFER = "WIRED"
            Const OTHERS = "OTHERS"
        End Structure
        'ID Types       
        Structure IDTypes
            Const FLP_ID = "fraudlabspro_id"
            Const ORDER_ID = "user_order_id"
        End Structure

        'Screen Order API
        'Screen an order transaction for payment fraud.
        'This REST API will detects all possibles fraud traits based on the input parameters supplied.
        'The more input parameter supplied, the higher accuracy of fraud detection.
        Public Function ScreenOrder(para As OrderPara) As JObject
            'Configuration Information
            'Billing Information
            'Order Information
            'CreditCard Information
            'Shipping Information
            Dim data As New Dictionary(Of String, String) From {
                    {"key", FraudLabsProConfig.APIKey},
                    {"format", para.Format},
                    {"source", para.Source},
                    {"source_version", FraudLabsProConfig.Version},
                    {"ip", para.IPAddress},
                    {"first_name", para.FirstName},
                    {"last_name", para.LastName},
                    {"username_hash", Fraudlabspro_Hash(para.Username)},
                    {"password_hash", Fraudlabspro_Hash(para.Password)},
                    {"email", para.EmailAddress},
                    {"email_domain", para.EmailDomain},
                    {"email_hash", Fraudlabspro_Hash(para.EmailAddress)},
                    {"user_phone", para.UserPhone},
                    {"bill_to", para.BillTo},
                    {"bill_addr", para.BillAddress},
                    {"bill_city", para.BillCity},
                    {"bill_state", para.BillState},
                    {"bill_zip_code", para.BillZIPCode},
                    {"bill_country", para.BillCountry},
                    {"user_order_id", para.UserOrderID},
                    {"user_order_memo", para.UserOrderMemo},
                    {"amount", para.Amount},
                    {"quantity", para.Quantity},
                    {"currency", para.Currency},
                    {"department", para.Department},
                    {"payment_gateway", para.PaymentGateway},
                    {"payment_mode", para.PaymentMode},
                    {"bin_no", para.BinNo},
                    {"card_hash", Fraudlabspro_Hash(para.CardNumber)},
                    {"avs_result", para.AvsResult},
                    {"cvv_result", para.CvvResult},
                    {"ship_first_name", para.ShippingFirstName},
                    {"ship_last_name", para.ShippingLastName},
                    {"ship_addr", para.ShippingAddress},
                    {"ship_city", para.ShippingCity},
                    {"ship_state", para.ShippingState},
                    {"ship_zip_code", para.ShippingZIPCode},
                    {"ship_country", para.ShippingCountry},
                    {"items", para.Items},
                    {"coupon_code", para.CouponCode},
                    {"coupon_amount", para.CouponAmount},
                    {"coupon_type", para.CouponType},
                    {"flp_checksum", para.FLPCheckSum}
                }

            Dim datastr As String = String.Join("&", data.[Select](Function(x) x.Key & "=" & EscapeDataString(x.Value)).ToArray())
            Dim post As String = datastr
            Dim url As String
            url = "https://api.fraudlabspro.com/v2/order/screen"
            Dim rawJson As String
            rawJson = HttpHelper.PostMethod(url, post).GetAwaiter().GetResult()

            Dim OrderResult As JObject = JsonConvert.DeserializeObject(Of JObject)(rawJson)
            Return OrderResult
        End Function

        'Feedback Order API
        'Sends decision back to FraudLabs Pro
        Public Function FeedbackOrder(para As OrderPara) As JObject
            Dim data As New Dictionary(Of String, String) From {
                {"key", FraudLabsProConfig.APIKey},
                {"format", para.Format},
                {"source", para.Source},
                {"source_version", FraudLabsProConfig.Version},
                {"id", para.ID},
                {"action", para.Action}
            }

            Dim datastr As String = String.Join("&", data.[Select](Function(x) x.Key & "=" & EscapeDataString(x.Value)).ToArray())
            Dim post As String = datastr

            Dim url As String
            url = "https://api.fraudlabspro.com/v2/order/feedback"
            Dim rawJson As String
            rawJson = HttpHelper.PostMethod(url, post).GetAwaiter().GetResult()

            Dim OrderResult As JObject = JsonConvert.DeserializeObject(Of JObject)(rawJson)
            Return OrderResult
        End Function

        'GetOrderResult API
        'Function to get transaction result.
        Public Function GetOrderResult(para As OrderPara) As JObject
            Dim data As New Dictionary(Of String, String) From {
                {"key", FraudLabsProConfig.APIKey},
                {"format", para.Format},
                {"id", para.ID},
                {"id_type", para.IDType}
            }

            Dim datastr As String = String.Join("&", data.[Select](Function(x) x.Key & "=" & EscapeDataString(x.Value)).ToArray())

            Dim url As String
            url = "https://api.fraudlabspro.com/v2/order/result?" & datastr
            Dim rawJson As String
            rawJson = HttpHelper.GetMethod(url).GetAwaiter().GetResult()

            Dim OrderResult As JObject = JsonConvert.DeserializeObject(Of JObject)(rawJson)
            Return OrderResult
        End Function

        Private Shared Function Fraudlabspro_Hash(ByVal s As String) As String
            Dim i As Integer = 0
            Dim hash As String = "fraudlabspro_" + s
            For i = 1 To 65536
                hash = ComputeSHA1Hash("fraudlabspro_" + hash)
            Next
            Using mysha = SHA256.Create()
                Dim inputBytes As Byte() = Encoding.UTF8.GetBytes(hash)
                Dim hashBytes As Byte() = mysha.ComputeHash(inputBytes)

                Dim hash2 As New StringBuilder()
                For Each b As Byte In hashBytes
                    hash2.AppendFormat("{0:x2}", b)
                Next
                Return hash2.ToString()
            End Using
        End Function

        Private Shared Function ComputeSHA1Hash(ByVal s As String) As String
            Dim x As String = ""
            Using mysha = SHA1.Create()
                Dim inputBytes As Byte() = Encoding.ASCII.GetBytes(s)
                Dim hashBytes As Byte() = mysha.ComputeHash(inputBytes)

                Dim hash1 As New StringBuilder()
                For Each b As Byte In hashBytes
                    hash1.AppendFormat("{0:x2}", b)
                Next
                Return hash1.ToString()
            End Using
        End Function
    End Class
End Namespace
