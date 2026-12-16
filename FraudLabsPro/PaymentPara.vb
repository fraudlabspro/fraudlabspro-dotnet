Namespace FraudLabsPro
    Public Class PaymentPara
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
        Public Property EmailAddress As String
        Public Property Status As String
        Public Property Message As String
        Public Property FraudLabsProID As String
    End Class
End Namespace