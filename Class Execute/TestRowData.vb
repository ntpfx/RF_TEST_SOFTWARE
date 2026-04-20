' ========================================
' File: TestRowData.vb - Shared data structure
' ========================================

Public Class TestRowData
    Public Property RowIndex As Integer
    Public Property StepNumber As Integer
    Public Property Description As String
    Public Property LowLimit As String
    Public Property HighLimit As String
    Public Property Unit As String
    Public Property Compare As String  ' GE, LE, EQ, etc.
End Class
