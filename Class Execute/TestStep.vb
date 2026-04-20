' ========================================
' TestStep.vb - Simple version
' ========================================

Public Class TestStep
    Public Property StepNumber As Integer
    Public Property StepName As String
    Public Property ExecuteFunc As Func(Of StepResult)

    Public Sub New(stepNum As Integer, stepName As String, execFunc As Func(Of StepResult))
        Me.StepNumber = stepNum
        Me.StepName = stepName
        Me.ExecuteFunc = execFunc
    End Sub
End Class
