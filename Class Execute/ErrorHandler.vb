' ========================================
' File: ErrorHandler.vb
' Description: Centralized error handling
' ========================================

Public Class ErrorHandler

    ''' <summary>
    ''' Handle test execution error
    ''' </summary>
    Public Shared Function HandleTestExecutionError(ex As Exception,
                                                    stepNumber As Integer,
                                                    stepName As String) As StepResult
        Dim errorMsg As String = GetErrorMessage(ex)
        Return StepResult.CreateError(stepNumber, stepName, errorMsg)
    End Function

    ''' <summary>
    ''' Get formatted error message
    ''' </summary>
    Private Shared Function GetErrorMessage(ex As Exception) As String
        Dim sb As New System.Text.StringBuilder()

        sb.AppendLine("Error: " & ex.Message)

        If ex.InnerException IsNot Nothing Then
            sb.AppendLine("Inner: " & ex.InnerException.Message)
        End If

        ' Short stack trace (first 3 lines)
        If Not String.IsNullOrWhiteSpace(ex.StackTrace) Then
            Dim lines = ex.StackTrace.Split(New String() {vbCrLf, vbLf}, StringSplitOptions.RemoveEmptyEntries)
            For i As Integer = 0 To Math.Min(2, lines.Length - 1)
                sb.AppendLine(lines(i).Trim())
            Next
        End If

        Return sb.ToString()
    End Function

    ''' <summary>
    ''' Log error to logger
    ''' </summary>
    Public Shared Sub LogError(logger As Logger, context As String, ex As Exception)
        If logger Is Nothing Then Return

        logger.Error("========================================")
        logger.Error("ERROR in " & context)
        logger.Error("Message: " & ex.Message)

        If ex.InnerException IsNot Nothing Then
            logger.Error("Inner Exception: " & ex.InnerException.Message)
        End If

        logger.Error("Stack Trace:")
        logger.Error(ex.StackTrace)
        logger.Error("========================================")
    End Sub

    ''' <summary>
    ''' Show error dialog
    ''' </summary>
    Public Shared Sub ShowErrorDialog(title As String, ex As Exception)
        Dim msg As String = String.Format(
            "An error occurred:{0}{0}{1}{0}{0}See log for details.",
            vbCrLf, ex.Message)

        MessageBox.Show(msg, title, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Sub

End Class
