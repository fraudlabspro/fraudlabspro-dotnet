Namespace FraudLabsPro
    Public Class PaymentPara
        Private ReadOnly Fmt As String = "json"
        Private Email As String = ""
        Private StatusStr As String = ""
        Private MessageStr As String = ""
        Private FLP_ID As String = ""
        Public Source As String = "sdk-net"
        Public ReadOnly Property Format() As String
            Get
                Return Fmt
            End Get
        End Property
        Public Property EmailAddress() As String
            Get
                Return Email
            End Get
            Set(value As String)
                Email = value
            End Set
        End Property
        Public Property Status() As String
            Get
                Return StatusStr
            End Get
            Set(value As String)
                StatusStr = value
            End Set
        End Property
        Public Property Message() As String
            Get
                Return MessageStr
            End Get
            Set(value As String)
                MessageStr = value
            End Set
        End Property
        Public Property FraudLabsProID() As String
            Get
                Return FLP_ID
            End Get
            Set(value As String)
                FLP_ID = value
            End Set
        End Property
    End Class
End Namespace