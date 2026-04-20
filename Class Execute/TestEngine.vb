' ========================================
' File: TestEngine.vb - Complete with Stop on ERROR & ABORT
' ========================================

Public Class TestEngine
    Private _logger As Logger
    Public Property IsRunning As Boolean = False
    Private _currentSequence As TestSequence
    Private _hasError As Boolean = False
    Public Property StopOnFail As Boolean = False
    ' Events
    Public Event StepCompleted(stepNum As Integer, result As StepResult)
    Public Event TestCompleted(result As TestResult, hasError As Boolean)  ' ← เพิ่ม hasError parameter
    Public Event TestError(errorMsg As String)
    Public Event ProgressChanged(currentStep As Integer, totalSteps As Integer, percentComplete As Integer)

    Public Sub New(logger As Logger)
        _logger = logger
    End Sub

    ''' <summary>
    ''' Execute test sequence - Main execution engine with Stop on ERROR
    ''' </summary>
    Public Function ExecuteSequence(sequence As TestSequence) As TestResult
        Dim result As TestResult = Nothing

        Try
            IsRunning = True
            _hasError = False  ' ← Reset error flag
            _currentSequence = sequence

            ' Validate sequence
            If sequence Is Nothing Then
                Throw New ArgumentNullException("sequence", "Test sequence cannot be null")
            End If

            If sequence.Steps Is Nothing OrElse sequence.Steps.Count = 0 Then
                Throw New ArgumentException("Test sequence has no steps", "sequence")
            End If

            ' Create result object
            result = New TestResult(sequence.SequenceName)

            ' Log test start
            _logger.Info("========================================")
            _logger.Info("TEST EXECUTION STARTED")
            _logger.Info("Sequence: " & sequence.SequenceName)
            _logger.Info($"Stop on Fail: {If(StopOnFail, "Enabled", "Disabled")}")  ' ← Log setting
            _logger.Info("Total steps: " & sequence.Steps.Count)
            _logger.Info("Start time: " & result.StartTime.ToString("yyyy-MM-dd HH:mm:ss"))
            _logger.Info("========================================")

            Dim currentStepIndex As Integer = 0
            Dim totalSteps As Integer = sequence.Steps.Count

            ' Execute each step
            For Each testStep In sequence.Steps
                Try
                    currentStepIndex += 1

                    _logger.Info("")
                    _logger.Info(String.Format("--- Step {0}/{1} ---", currentStepIndex, totalSteps))
                    _logger.Info(String.Format("[Step {0}] Executing: {1}", testStep.StepNumber, testStep.StepName))
                    Dim stepStart As DateTime = DateTime.Now
                    ' Raise progress event
                    Dim percentComplete As Integer = CInt((currentStepIndex / totalSteps) * 100)
                    RaiseEvent ProgressChanged(currentStepIndex, totalSteps, percentComplete)

                    ' Execute step function
                    Dim stepResult As StepResult = testStep.ExecuteFunc.Invoke()

                    ' Validate step result
                    If stepResult Is Nothing Then
                        stepResult = StepResult.CreateError(testStep.StepNumber, testStep.StepName,
                            ErrorCodes.UNKNOWN_ERROR, "Step function returned null result")
                    End If

                    Dim stepEnd As DateTime = DateTime.Now
                    stepResult.Duration = (stepEnd - stepStart).TotalSeconds
                    ' Add result to test result
                    result.AddStepResult(stepResult)

                    ' Raise step completed event
                    RaiseEvent StepCompleted(testStep.StepNumber, stepResult)

                    ' Log step result
                    Select Case stepResult.Status.ToUpper()
                        Case "P", "PASS"
                            _logger.Info(String.Format("[Step {0}] ✅ PASS - Value: {1}",
                                testStep.StepNumber, stepResult.MeasuredValue))

                        Case "F", "FAIL"
                            _logger.Warning(String.Format("[Step {0}] ❌ FAIL - Value: {1}, Message: {2}",
                                testStep.StepNumber, stepResult.MeasuredValue, stepResult.Message))
                            If StopOnFail Then
                                _logger.Warning("========================================")
                                _logger.Warning("STOPPING TEST DUE TO FAIL (Stop on Fail enabled)")
                                _logger.Warning($"Completed {currentStepIndex}/{totalSteps} steps before FAIL")
                                _logger.Warning("========================================")

                                MarkRemainingStepsAsNotTested(currentStepIndex, totalSteps, result)
                                Exit For
                            End If

                        Case "ERROR"
                            _logger.Error(String.Format("[Step {0}] ⚠️ ERROR - Code: {1}, Message: {2}",
                                testStep.StepNumber, stepResult.ErrorCode, stepResult.Message))

                            ' ✓ Set error flag
                            _hasError = True
                    End Select

                    ' ✓ Stop on ERROR (hardware failure)
                    If stepResult.Status.ToUpper() = "ERROR" Then
                        _logger.Warning("========================================")
                        _logger.Warning("STOPPING TEST DUE TO ERROR")
                        _logger.Warning($"Error Code: {stepResult.ErrorCode}")
                        _logger.Warning($"Error Message: {stepResult.Message}")
                        _logger.Warning($"Completed {currentStepIndex}/{totalSteps} steps before ERROR")
                        _logger.Warning("========================================")

                        ' ✓ Mark remaining steps as NOT TESTED
                        MarkRemainingStepsAsNotTested(currentStepIndex, totalSteps, result)

                        ' Exit loop immediately
                        Exit For
                    End If

                    ' Check for user abort
                    If stepResult.ErrorCode = ErrorCodes.TEST_ABORTED Then
                        _logger.Warning("========================================")
                        _logger.Warning("TEST ABORTED BY USER")
                        _logger.Warning($"Completed {currentStepIndex}/{totalSteps} steps before abort")
                        _logger.Warning("========================================")

                        result.Status = "ABORT"
                        Exit For
                    End If

                Catch stepEx As Exception
                    ' Handle step execution error
                    _logger.Error("========================================")
                    _logger.Error(String.Format("EXCEPTION executing step {0}", testStep.StepNumber))
                    _logger.Error("Message: " & stepEx.Message)
                    _logger.Error("Stack Trace:")
                    _logger.Error(stepEx.StackTrace)
                    _logger.Error("========================================")

                    ErrorHandler.LogError(_logger, "Step " & testStep.StepNumber, stepEx)

                    ' Create error result
                    Dim errorResult = StepResult.CreateError(testStep.StepNumber, testStep.StepName,
                        ErrorCodes.UNKNOWN_ERROR, String.Format("Exception: {0}", stepEx.Message))

                    result.AddStepResult(errorResult)
                    RaiseEvent StepCompleted(testStep.StepNumber, errorResult)

                    ' Set error flag and stop
                    _hasError = True

                    ' Mark remaining steps
                    MarkRemainingStepsAsNotTested(currentStepIndex, totalSteps, result)
                    Exit For
                End Try
            Next

            ' Finalize result
            result.EndTime = DateTime.Now

            ' ✓ Set final status based on hasError
            If _hasError Then
                result.Status = "ABORT"  ' ← ERROR = ABORT
            End If

            ' Log test completion
            _logger.Info("")
            _logger.Info("========================================")
            _logger.Info("TEST EXECUTION COMPLETED")
            _logger.Info("Final Status: " & result.Status)
            _logger.Info("End time: " & result.EndTime.ToString("yyyy-MM-dd HH:mm:ss"))
            _logger.Info("Duration: " & result.Duration.TotalSeconds.ToString("F1") & " seconds")
            _logger.Info("")
            _logger.Info("Test Summary:")
            _logger.Info(result.GetSummary())
            _logger.Info("========================================")



            ' ✓ Raise test completed event with hasError flag
            RaiseEvent TestCompleted(result, _hasError)

            IsRunning = False
            Return result

        Catch ex As Exception
            ' Critical error handler
            _logger.Error("========================================")
            _logger.Error("CRITICAL ERROR IN TEST ENGINE")
            _logger.Error("Message: " & ex.Message)
            _logger.Error("Stack Trace:")
            _logger.Error(ex.StackTrace)
            _logger.Error("========================================")

            ErrorHandler.LogError(_logger, "TestEngine.ExecuteSequence", ex)

            IsRunning = False
            _hasError = True

            ' Create error result if not exists
            If result Is Nothing Then
                Dim sequenceName As String = If(sequence IsNot Nothing, sequence.SequenceName, "Unknown")
                result = New TestResult(sequenceName)
                result.EndTime = DateTime.Now
                result.Status = "ABORT"
            Else
                result.EndTime = DateTime.Now
                result.Status = "ABORT"
            End If

            ' Raise error event
            RaiseEvent TestError(ex.Message)
            RaiseEvent TestCompleted(result, True)

            Return result
        End Try
    End Function

    ''' <summary>
    ''' Mark remaining steps as NOT TESTED
    ''' </summary>
    Private Sub MarkRemainingStepsAsNotTested(currentIndex As Integer, totalSteps As Integer, result As TestResult)
        _logger.Info($"Marking remaining steps ({currentIndex + 1} to {totalSteps}) as NOT TESTED")

        For i As Integer = currentIndex To totalSteps - 1
            Dim sstep = _currentSequence.Steps(i)

            ' ✓ ใช้ NOT_TESTED (E999) แทน TEST_ABORTED
            Dim notTestedResult As New StepResult With {
            .StepNumber = sstep.StepNumber,
            .StepName = sstep.StepName,
            .Status = "ERROR",
            .MeasuredValue = ErrorCodes.UNKNOWN_ERROR,         ' ← E999
            .Message = "Not tested (previous ERROR)",
            .ErrorCode = ErrorCodes.UNKNOWN_ERROR              ' ← E999
        }

            result.AddStepResult(notTestedResult)
            RaiseEvent StepCompleted(sstep.StepNumber, notTestedResult)

            _logger.Info($"[Step {sstep.StepNumber}] Marked as NOT TESTED (ErrorCode: E999)")
        Next
    End Sub

End Class