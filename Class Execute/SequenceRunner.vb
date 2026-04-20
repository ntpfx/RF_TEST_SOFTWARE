' ========================================
' SequenceRunner.vb
' ========================================

Public Class SequenceRunner
    Private _logger As Logger
    Private _dgv As DataGridView
    Private _mainForm As RF_TEST_Software
    Private _sessionInfo As TestSessionInfo

    Public Sub New(dgv As DataGridView, logger As Logger, mainForm As RF_TEST_Software, sessionInfo As TestSessionInfo)
        _dgv = dgv
        _logger = logger
        _mainForm = mainForm
        _sessionInfo = sessionInfo
    End Sub

    Public Function BuildSequence(sequenceName As String) As TestSequence
        Try
            Dim sequence As New TestSequence(sequenceName)
            Dim rowDataList As New List(Of TestRowData)

            ' Copy row data
            For Each row As DataGridViewRow In _dgv.Rows
                Try
                    If row.IsNewRow Then Continue For

                    ' ✓ ใช้ Column NAME (ไม่ใช่ HeaderText!)
                    Dim rowData As New TestRowData With {
                    .RowIndex = row.Index,
                    .StepNumber = row.Index,
                    .Description = row.Cells("Description").Value?.ToString(),
                    .LowLimit = row.Cells("LowLimit").Value?.ToString(),      ' ← LowLimit (NAME)
                    .HighLimit = row.Cells("HighLimit").Value?.ToString(),    ' ← HighLimit (NAME)
                    .Unit = row.Cells("Unit").Value?.ToString(),
                    .Compare = row.Cells("Compare").Value?.ToString()
                }

                    If Not String.IsNullOrWhiteSpace(rowData.Description) Then
                        rowDataList.Add(rowData)
                    End If

                Catch rowEx As Exception
                    _logger.Error($"Error reading row {row.Index}: {rowEx.Message}")
                End Try
            Next

            ' Create steps
            For Each rowData In rowDataList
                Dim capturedRowData = rowData

                Dim testStep As New TestStep(rowData.StepNumber, rowData.Description,
                Function() As StepResult
                    Try
                        Dim result = ExecuteTestByDescription(capturedRowData)
                        UpdateDGVRow(capturedRowData.RowIndex, result)
                        Return result
                    Catch ex As Exception
                        _logger.Error($"Step function error: {ex.Message}")
                        Dim errorResult = StepResult.CreateError(capturedRowData.RowIndex,
                            capturedRowData.Description, ErrorCodes.UNKNOWN_ERROR, ex.Message)
                        UpdateDGVRow(capturedRowData.RowIndex, errorResult)
                        Return errorResult
                    End Try
                End Function)

                sequence.AddStep(testStep)
            Next

            _logger.Info($"Sequence created: {sequence.Steps.Count} steps")
            Return sequence

        Catch ex As Exception
            ErrorHandler.LogError(_logger, "SequenceRunner.BuildSequence", ex)
            Return Nothing
        End Try
    End Function

    Private Function ExecuteTestByDescription(rowData As TestRowData) As StepResult
        Try
            Dim descUpper As String = rowData.Description.ToUpper()

            Select Case True
                Case descUpper.Contains("PRETEST") OrElse descUpper.Contains("PRE-TEST")
                    Return _mainForm.ExecutePreTest(rowData)

                ' ✓ VNA Tests
                Case descUpper.Contains("S21") OrElse descUpper.Contains("S11") OrElse
                     descUpper.Contains("S22") OrElse descUpper.Contains("S12")
                    Return _mainForm.ExecuteVNATest(rowData)

                Case descUpper.Contains("SETUP PA")
                    Return _mainForm.ExecuteBiasPA(rowData)

                Case descUpper.Contains("VNA CALIBRATION")
                    Return _mainForm.ExecuteVNACalibration(rowData)

                Case descUpper.Contains("ATS CALIBRATION")
                    Return _mainForm.ExecuteATSCal(rowData)

                Case descUpper.Contains("LS_GAIN")
                    Return _mainForm.ExecuteLSGain(rowData)

                Case descUpper.Contains("PFS_PASS")
                    Return _mainForm.ExecuteTestPFSPass(rowData)

                Case descUpper.Contains("PFS_FAIL")
                    Return _mainForm.ExecuteTestPFSFail(rowData)

                Case descUpper.Contains("PSAT")
                    Return _mainForm.ExecutePSat(rowData)


                Case Else
                    Return StepResult.CreateError(rowData.RowIndex, rowData.Description,
                        ErrorCodes.UNKNOWN_ERROR, "Unknown test type")
            End Select

        Catch ex As Exception
            Return StepResult.CreateError(rowData.RowIndex, rowData.Description,
                ErrorCodes.UNKNOWN_ERROR, ex.Message)
        End Try
    End Function

    Public Sub UpdateDGVRow(rowIndex As Integer, stepResult As StepResult)
        Try
            If _dgv.InvokeRequired Then
                _dgv.Invoke(New Action(Of Integer, StepResult)(AddressOf UpdateDGVRow), rowIndex, stepResult)
                Return
            End If

            _logger.Info($"UpdateDGVRow: row {rowIndex}, status={stepResult.Status}, value={stepResult.MeasuredValue}")

            If rowIndex < 0 OrElse rowIndex >= _dgv.Rows.Count Then
                _logger.Warning($"Invalid row index: {rowIndex}")
                Return
            End If

            Dim row = _dgv.Rows(rowIndex)
            If row.IsNewRow Then Return

            ' ✓ Update columns using Column NAME (not HeaderText)
            Try
                ' Column NAME: "Value" → HeaderText: "Measured"
                If _dgv.Columns.Contains("Value") Then
                    row.Cells("Value").Value = stepResult.MeasuredValue
                    _logger.Info($"  Updated 'Value': {stepResult.MeasuredValue}")
                End If

                ' Column NAME: "Result" → HeaderText: "Result"
                If _dgv.Columns.Contains("Result") Then
                    row.Cells("Result").Value = stepResult.Status
                    _logger.Info($"  Updated 'Result': {stepResult.Status}")
                End If

                ' Column NAME: "ErrorMessage" → HeaderText: "Error Message"
                If _dgv.Columns.Contains("Message") Then
                    row.Cells("Message").Value = stepResult.Message
                    _logger.Info($"  Updated 'Message': {stepResult.Message}")
                End If

                If _dgv.Columns.Contains("Duration") Then
                    Dim seconds As Double = stepResult.Duration
                    row.Cells("Duration").Value = seconds.ToString("F2")
                End If

            Catch colEx As Exception
                _logger.Error($"Column update error: {colEx.Message}")
            End Try

            ' ✓ Set row colors


            ' Force refresh
            _dgv.InvalidateRow(rowIndex)
            _dgv.Refresh()

            _logger.Info($"Row {rowIndex} updated successfully")

        Catch ex As Exception
            _logger.Error($"UpdateDGVRow error: {ex.Message}")
        End Try
    End Sub
End Class
