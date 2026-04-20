' ========================================
' TestResult.vb - ไม่ใช้ Linq (ใช้ For Loop)
' ========================================

Public Class TestResult
    Public Property TestName As String
    Public Property Status As String
    Public Property StartTime As DateTime
    Public Property EndTime As DateTime
    Public Property Steps As New List(Of StepResult)

    Public Sub New(testName As String)
        Me.TestName = testName
        Me.StartTime = DateTime.Now
        Me.Status = "P"
    End Sub

    Public ReadOnly Property Duration As TimeSpan
        Get
            Return EndTime - StartTime
        End Get
    End Property

    Public Sub AddStepResult(stepResult As StepResult)
        Steps.Add(stepResult)
        'If stepResult.Status = "F" OrElse stepResult.Status = "ERROR" Then
        '    Status = "F"
        'End If
        If stepResult.Status = "F" Then
            Status = "F"
        ElseIf stepResult.Status = "ERROR" Then
            Status = "ERROR"

        End If
    End Sub

    ''' <summary>
    ''' Get test summary
    ''' </summary>
    Public Function GetSummary() As String
        Dim passed As Integer = 0
        Dim failed As Integer = 0
        Dim errors As Integer = 0

        ' นับจำนวน Pass/Fail/Error
        For Each s As StepResult In Steps
            If s.Status = "P" Then
                passed += 1
            ElseIf s.Status = "F" Then
                failed += 1
            ElseIf s.Status = "ERROR" Then
                errors += 1
            End If
        Next

        Return String.Format("Total: {0}, Pass: {1}, Fail: {2}, Error: {3}",
                           Steps.Count, passed, failed, errors)
    End Function
End Class

Public Class StepResult
    Public Property StepNumber As Integer
    Public Property StepName As String
    Public Property Status As String
    Public Property MeasuredValue As String  ' ✓ ถ้า ERROR จะเป็น ERROR CODE
    Public Property Message As String
    Public Property ErrorCode As String      ' ✓ เพิ่ม property นี้


    Public Property Duration As String


    ''' <summary>
    ''' Create PASS result
    ''' </summary>
    Public Shared Function CreatePass(stepNum As Integer, stepName As String, value As String, errorMsg As String) As StepResult
        Return New StepResult With {
            .StepNumber = stepNum,
            .StepName = stepName,
            .Status = "P",
            .MeasuredValue = value,
            .Message = errorMsg,
            .ErrorCode = ""
        }
    End Function

    ''' <summary>
    ''' Create FAIL result
    ''' </summary>
    Public Shared Function CreateFail(stepNum As Integer, stepName As String, value As String, errorMsg As String) As StepResult
        Return New StepResult With {
            .StepNumber = stepNum,
            .StepName = stepName,
            .Status = "F",
            .MeasuredValue = value,
            .Message = errorMsg,
            .ErrorCode = ""
        }
    End Function

    ''' <summary>
    ''' Create ERROR result with ERROR CODE
    ''' </summary>
    Public Shared Function CreateError(stepNum As Integer, stepName As String, errorCode As String, errorMsg As String) As StepResult
        Return New StepResult With {
            .StepNumber = stepNum,
            .StepName = stepName,
            .Status = "ERROR",
            .MeasuredValue = errorCode,        ' ✓ ERROR CODE เป็น Value
            .Message = errorMsg,
            .ErrorCode = errorCode              ' ✓ เก็บไว้ใน property ด้วย
        }
    End Function

    ''' <summary>
    ''' Create ERROR result (backward compatibility - auto assign E999)
    ''' </summary>
    Public Shared Function CreateError(stepNum As Integer, stepName As String, errorMsg As String) As StepResult
        Return CreateError(stepNum, stepName, ErrorCodes.UNKNOWN_ERROR, errorMsg)
    End Function

End Class
