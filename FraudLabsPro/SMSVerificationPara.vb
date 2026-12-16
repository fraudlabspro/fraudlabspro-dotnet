Namespace FraudLabsPro
    Public Class SMSVerificationPara
        Private ReadOnly Fmt As String = "json"
        Private ReadOnly Src As String = "sdk-net"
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
        Public Property TransactionID As String
        Public Property OTP As String
        Public Property Tel As String
        Public Property CountryCode As String
        Public Property Message As String
        Public Property OtpTimeout As Integer?
        Public Property IDType As String
    End Class
End Namespace