Imports System.Text.RegularExpressions

Namespace FraudLabsPro
    Public Class OrderPara
        Private ReadOnly Fmt As String = "json"
        Private Email As String
        Private Email_Domain As String
        Private Card_Number As String
        Private Bin_No As String
        Private ReadOnly Src As String = "sdk-net"

        'Screen Order GetSet
        Public Property FLPCheckSum As String
        Public Property IPAddress As String
        Public Property FirstName As String
        Public Property LastName As String
        Public Property Username As String
        Public Property EmailAddress() As String
            Get
                Return Email
            End Get
            Set(value As String)
                If String.IsNullOrWhiteSpace(value) Then
                    If value Is Nothing Then
                        Email = Nothing
                        Email_Domain = Nothing
                    Else
                        Email = ""
                        Email_Domain = ""
                    End If
                Else
                    Email = value
                    Dim startindex As Integer = Email.IndexOf("@")
                    Email_Domain = Email.Substring(startindex + 1)
                End If
            End Set
        End Property
        Public Property EmailDomain() As String
            Get
                Return Email_Domain
            End Get
            Set(value As String)
                If String.IsNullOrWhiteSpace(value) Then
                    If value Is Nothing Then
                        Email_Domain = Nothing
                    Else
                        Email_Domain = ""
                    End If
                Else
                    Dim startindex As Integer = value.IndexOf("@")
                    Email_Domain = value.Substring(startindex + 1)
                End If
            End Set
        End Property
        Public Property UserPhone As String
        Public Property BillTo As String
        Public Property BillAddress As String
        Public Property BillCity As String
        Public Property BillState As String
        Public Property BillZIPCode As String
        Public Property BillCountry As String
        Public Property UserOrderID As String
        Public Property Amount As Decimal?
        Public Property Quantity As Integer?
        Public Property Currency As String
        Public Property Department As String
        Public Property PaymentGateway As String
        Public Property PaymentMode As String
        Public Property CardNumber() As String
            Get
                Return Card_Number
            End Get
            Set(value As String)
                If String.IsNullOrWhiteSpace(value) Then
                    ' unlike other strings, there is no point passing in empty string
                    Card_Number = Nothing
                    Bin_No = Nothing
                Else
                    ' Remove all non-digit characters
                    Dim digitsOnly As String = Regex.Replace(value, "\D", "")

                    Card_Number = digitsOnly

                    If Not String.IsNullOrWhiteSpace(Card_Number) Then
                        BinNo = Card_Number.Substring(0, 6) ' using the public property BinNo to trigger the BIN checking
                    End If
                End If
            End Set
        End Property
        Public Property BinNo() As String
            Get
                Return Bin_No
            End Get
            Set(value As String)
                If String.IsNullOrWhiteSpace(value) Then
                    Bin_No = Nothing
                Else
                    ' Remove all non-digit characters
                    Dim digitsOnly As String = Regex.Replace(value, "\D", "")

                    ' Validate that the remaining string is either 6 or 8 digits
                    If digitsOnly.Length <> 6 AndAlso digitsOnly.Length <> 8 Then
                        Throw New ArgumentException("BIN number must be either 6 or 8 digits.", NameOf(value))
                    End If

                    Bin_No = digitsOnly
                End If
            End Set
        End Property
        Public Property AvsResult As String
        Public Property CvvResult As String
        Public Property ShippingFirstName As String
        Public Property ShippingLastName As String
        Public Property ShippingAddress As String
        Public Property ShippingCity As String
        Public Property ShippingState As String
        Public Property ShippingZIPCode As String
        Public Property ShippingCountry As String
        Public Property ShippingMethod As String
        Public ReadOnly Property Format() As String
            Get
                Return Fmt
            End Get
        End Property
        Public ReadOnly Property Source() As String
            Get
                Return Src
            End Get
        End Property
        'For NopCommerce
        Public Property Items As String
        Public Property CouponCode As String
        Public Property CouponAmount As String
        Public Property CouponType As String
        'Common Parameter GetSet
        Public Property ID As String
        'FeedBack Order GetSet
        Public Property Action As String
        Public Property Note As String
        'Get Order Result GetSet
        Public Property IDType As String
    End Class
End Namespace