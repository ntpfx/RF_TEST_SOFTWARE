Public Class TestSessionInfo
    Public Property SerialNumber As String
    Public Property StartTime As DateTime
    Public Property Profile As String
    Public Property Mode As String
    Public Property OperatorName As String
    Public Property Station As String
    Public Property Model As String
    Public Property EndTime As String

    Public Property RepName As String

    Public Property LogName As String

    Public Property CalName As String



    Public Sub New()
        StartTime = DateTime.Now
    End Sub
End Class