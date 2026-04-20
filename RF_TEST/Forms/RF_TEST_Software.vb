Imports System.IO
Imports System.Runtime.Remoting.Metadata.W3cXsd2001
Imports System.Runtime.InteropServices
Imports System.Text
Imports System.Threading
Imports MaterialSkin
Imports MaterialSkin.Controls
Imports MControls
Imports Class_Main_Display.Class_Main_Display
Imports System.Windows.Forms.VisualStyles
Imports System.Windows.Forms.VisualStyles.VisualStyleElement
Imports Class_Equipments
Imports System.Net.Http.Headers
Imports RF_TEST.Module_Variable
Imports Microsoft.VisualBasic.Logging
Imports System.Runtime.CompilerServices
Imports System.Security.AccessControl
Imports System.Runtime.InteropServices.ComTypes
Imports System.Windows.Forms.VisualStyles.VisualStyleElement.ListView

Public Class RF_TEST_Software
    Inherits MaterialSkin.Controls.MaterialForm
    Private materialSkinManager As MaterialSkinManager
    Private Const SW_RESTORE As Integer = 9

    <DllImport("user32.dll")>
    Private Shared Function ShowWindow(hWnd As IntPtr, nCmdShow As Integer) As Boolean
    End Function
    <DllImport("user32.dll", SetLastError:=True)>
    Private Shared Function SetWindowPos(hWnd As IntPtr, hWndInsertAfter As IntPtr,
                                         X As Integer, Y As Integer, cx As Integer, cy As Integer,
                                         uFlags As UInteger) As Boolean
    End Function
    <DllImport("user32.dll")>
    Private Shared Function SetForegroundWindow(hWnd As IntPtr) As Boolean
    End Function

    Private Const SWP_NOMOVE As UInteger = &H2UI
    Private Const SWP_NOSIZE As UInteger = &H1UI
    Private Const SWP_NOACTIVATE As UInteger = &H10UI
    Private Const SWP_SHOWWINDOW As UInteger = &H40UI

    Private Const LAUNCH_TIMEOUT_MS As Integer = 20000
    Private Const IDLE_TIMEOUT_MS As Integer = 15000

    Private _vnaHwnd As IntPtr = IntPtr.Zero

    ' Dark Theme Colors
    Private Shared ReadOnly DarkBackground As Color = Color.FromArgb(45, 45, 48)
    Private Shared ReadOnly DarkPanel As Color = Color.FromArgb(37, 37, 38)
    Private Shared ReadOnly DarkGrid As Color = Color.FromArgb(62, 62, 66)
    Private Shared ReadOnly DarkText As Color = Color.FromArgb(241, 241, 241)
    Private Shared ReadOnly DarkBorder As Color = Color.FromArgb(63, 63, 70)
    Private Shared ReadOnly DarkButton As Color = Color.FromArgb(51, 51, 55)
    Private Shared ReadOnly DarkButtonHover As Color = Color.FromArgb(62, 62, 66)

    Private originalColumnWidth As New Dictionary(Of Integer, Integer)
    Private originalRowHeight As Integer = 28
    Private currentHoverRowIndex As Integer = -1
    Private isResizing As Boolean = False

#Region "Variable"
    Private ProfilePath As String = ""
    Private profileSubMenus As New List(Of ToolStripMenuItem)
    Private modeSubMenus As New List(Of ToolStripMenuItem)
    Private vnaDataCache As New Dictionary(Of String, Double)

    ' ✅ Class-level variable แทน Static
    Private vnaExecuted As Boolean = False

    ' ✅ Function สำหรับ reset flag

    ' ✅ ใช้ aliases จาก Module_Variable เพื่อไม่ให้ซ้ำ
    Private ReadOnly Property stepNameToRowMap As Dictionary(Of String, Integer)
        Get
            Return rowNameToIndexMap
        End Get
    End Property

    Private sTopOnFail As Boolean = True

    Private isTestRunning As Boolean = False
    Private abortRequested As Boolean = False
    Private WithEvents testWorker As New System.ComponentModel.BackgroundWorker()

#End Region

#Region "Form Load"
    Private Sub Form_TestTemplate_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Me.CenterToScreen()
        Me.Text = "RF Test Software"
        test_result_lbl.Text = "Test Result : WAIT"

        materialSkinManager = MaterialSkin.MaterialSkinManager.Instance
        materialSkinManager.AddFormToManage(Me)
        materialSkinManager.Theme = MaterialSkinManager.Themes.LIGHT
        materialSkinManager.ColorScheme = New ColorScheme(Primary.Green600, Primary.Green700, Primary.Green200, Accent.Red100, TextShade.WHITE)
        ' ✅ ตั้งค่า BackgroundWorker
        testWorker.WorkerReportsProgress = True
        testWorker.WorkerSupportsCancellation = True


        Load_Variable()
        InitialLogger()
        InitDataGridView()
        InitialMenuStrip()

        Set_Default_System()
    End Sub
#End Region

#Region "UI Initializations"
    Public Sub InitialLogger()
        _loggingO = Logger.GetLogger("Communicator")
        _loggingO.UseRichTextBox(RichTextBox_Log)
    End Sub



    Private Sub InitDataGridView()
        dgvTestSteps.Columns.Clear()

        dgvTestSteps.Columns.Add("Step", "Step")
        dgvTestSteps.Columns.Add("Description", "Description")
        dgvTestSteps.Columns.Add("LowLimit", "Low")
        dgvTestSteps.Columns.Add("HighLimit", "High")
        dgvTestSteps.Columns.Add("Unit", "Unit")
        dgvTestSteps.Columns.Add("CompareMode", "Compare")  ' ✅ ย่อชื่อ
        dgvTestSteps.Columns.Add("Value", "Measured")
        dgvTestSteps.Columns.Add("Result", "Result")
        dgvTestSteps.Columns.Add("ErrorMessage", "Error Message")
        dgvTestSteps.Columns.Add("Freq", "Freq")

        ' ✅ ตั้งค่าความกว้างให้เหมาะสม
        dgvTestSteps.Columns("Step").Width = 50
        dgvTestSteps.Columns("Description").Width = 180
        dgvTestSteps.Columns("LowLimit").Width = 70
        dgvTestSteps.Columns("HighLimit").Width = 70
        dgvTestSteps.Columns("Unit").Width = 60
        dgvTestSteps.Columns("CompareMode").Width = 80
        dgvTestSteps.Columns("Value").Width = 100
        dgvTestSteps.Columns("Result").Width = 80
        dgvTestSteps.Columns("ErrorMessage").AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill

        dgvTestSteps.Columns("Freq").Visible = False

        ' ✅ ตั้งค่าความสูง
        dgvTestSteps.RowTemplate.Height = 28
        dgvTestSteps.ColumnHeadersHeight = 32
        dgvTestSteps.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        dgvTestSteps.ColumnHeadersDefaultCellStyle.Font = New Font(dgvTestSteps.Font, FontStyle.Bold)

        ' ✅ การจัดแนว
        dgvTestSteps.Columns("Step").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        dgvTestSteps.Columns("LowLimit").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        dgvTestSteps.Columns("HighLimit").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        dgvTestSteps.Columns("Unit").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        dgvTestSteps.Columns("CompareMode").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        dgvTestSteps.Columns("Value").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        dgvTestSteps.Columns("Result").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

        ' ✅ ตั้งค่าทั่วไป
        dgvTestSteps.Dock = DockStyle.Fill
        dgvTestSteps.AllowUserToAddRows = False
        dgvTestSteps.AllowUserToDeleteRows = False
        dgvTestSteps.ReadOnly = True
        dgvTestSteps.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvTestSteps.MultiSelect = False
        dgvTestSteps.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None
        dgvTestSteps.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None

        ' ✅ สไตล์ Header
        dgvTestSteps.EnableHeadersVisualStyles = False
        dgvTestSteps.ColumnHeadersDefaultCellStyle.BackColor = Primary.Green600.ToColor()
        dgvTestSteps.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        dgvTestSteps.ColumnHeadersDefaultCellStyle.SelectionBackColor = Primary.Green600.ToColor()

        dgvTestSteps.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

        ' ✅ สีสลับแถว
        dgvTestSteps.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245)
        dgvTestSteps.DefaultCellStyle.BackColor = Color.White

        ' ✅ Row Headers
        dgvTestSteps.RowHeadersWidth = 35
        dgvTestSteps.RowHeadersVisible = True

        ' ✅ Grid lines
        dgvTestSteps.CellBorderStyle = DataGridViewCellBorderStyle.Single
        dgvTestSteps.GridColor = Color.FromArgb(220, 220, 220)



        ' ✅ Tooltip
        dgvTestSteps.ShowCellToolTips = True
    End Sub


    Private Sub dgvTestSteps_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvTestSteps.CellFormatting
        If e.ColumnIndex >= 0 AndAlso e.RowIndex >= 0 Then
            Dim columnName As String = dgvTestSteps.Columns(e.ColumnIndex).Name

            ' เฉพาะคอลัมน์ที่อาจมีข้อความยาว
            If columnName = "Description" OrElse columnName = "ErrorMessage" Then
                Dim cell = dgvTestSteps.Rows(e.RowIndex).Cells(e.ColumnIndex)
                Dim cellValue As String = e.Value?.ToString()

                If Not String.IsNullOrEmpty(cellValue) Then
                    ' แสดง tooltip เสมอสำหรับคอลัมน์เหล่านี้
                    cell.ToolTipText = cellValue
                End If
            End If
        End If
    End Sub

    Private Sub ClearTestResults()
        Try
            For Each row As DataGridViewRow In dgvTestSteps.Rows
                If Not row.IsNewRow Then
                    ' ✅ เคลียร์เฉพาะคอลัมน์ที่เกี่ยวกับผลลัพธ์
                    If dgvTestSteps.Columns.Contains("Value") Then
                        row.Cells("Value").Value = ""
                    End If

                    If dgvTestSteps.Columns.Contains("Result") Then
                        row.Cells("Result").Value = ""
                        ' ✅ เคลียร์สีพื้นหลัง
                        row.Cells("Result").Style.BackColor = Color.Empty
                    End If

                    If dgvTestSteps.Columns.Contains("ErrorMessage") Then
                        row.Cells("ErrorMessage").Value = ""
                    End If


                End If
            Next

            _loggingO?.AddLine("Test results cleared - ready for new test")

        Catch ex As Exception
            _loggingO?.AddLine($"Error clearing test results: {ex.Message}")
        End Try
    End Sub

    Private Sub dgvTestSteps_RowPostPaint(sender As Object, e As DataGridViewRowPostPaintEventArgs) Handles dgvTestSteps.RowPostPaint
        Dim dgv As DataGridView = CType(sender, DataGridView)
        Dim rowNumber As String = (e.RowIndex + 1).ToString()
        Dim centerFormat As New StringFormat() With {
            .Alignment = StringAlignment.Center,
            .LineAlignment = StringAlignment.Center
        }
        Dim headerBounds As New Rectangle(e.RowBounds.Left, e.RowBounds.Top,
                                          dgv.RowHeadersWidth, e.RowBounds.Height)
        e.Graphics.DrawString(rowNumber, dgv.Font, SystemBrushes.ControlText, headerBounds, centerFormat)
    End Sub

    Private Function GetRowIndexByName(stepName As String) As Integer
        If rowNameToIndexMap.ContainsKey(stepName) Then
            Return rowNameToIndexMap(stepName)
        End If
        For i As Integer = 0 To dgvTestSteps.Rows.Count - 1
            If Not dgvTestSteps.Rows(i).IsNewRow Then
                Dim cellValue = dgvTestSteps.Rows(i).Cells("Step").Value
                If cellValue IsNot Nothing AndAlso cellValue.ToString() = stepName Then
                    rowNameToIndexMap(stepName) = i
                    indexToRowNameMap(i) = stepName
                    Return i
                End If
            End If
        Next
        Return -1
    End Function

    Private Sub InitialMenuStrip()
        Dim fileMenu As New ToolStripMenuItem("File")
        Dim ProfileMenu As New ToolStripMenuItem("Profile")
        Dim Setting As New ToolStripMenuItem("Setting")
        Dim DIAGMenu As New ToolStripMenuItem("Diagnostics")
        Dim Mode As New ToolStripMenuItem("Mode")

        For Each model In Model_List
            Dim profileSubItem As New ToolStripMenuItem(model)
            profileSubItem.CheckOnClick = True
            AddHandler profileSubItem.Click, AddressOf ProfileSub_Click
            profileSubMenus.Add(profileSubItem)
            ProfileMenu.DropDownItems.Add(profileSubItem)
        Next

        For Each sMode In Mode_List
            Dim modeSubItem As New ToolStripMenuItem(sMode)
            modeSubItem.CheckOnClick = True
            AddHandler modeSubItem.Click, AddressOf ModeSub_Click
            modeSubMenus.Add(modeSubItem)
            Mode.DropDownItems.Add(modeSubItem)
        Next

        Dim stopOnFail As New ToolStripMenuItem("Stop on Fail")

        Setting.DropDownItems.Add(stopOnFail)

        Main_Menu_Strip.Items.Add(fileMenu)
        Main_Menu_Strip.Items.Add(ProfileMenu)

        Main_Menu_Strip.Items.Add(Mode)
        Main_Menu_Strip.Items.Add(DIAGMenu)
        Main_Menu_Strip.Items.Add(Setting)
        AddHandler stopOnFail.Click, AddressOf stopOnFail_Click


        stopOnFail.Checked = True
        stopOnFail.PerformClick()

        AddHandler DIAGMenu.Click, AddressOf DiagMenu_Click
        If profileSubMenus.Count > 0 Then
            profileSubMenus(0).Checked = True
            profileSubMenus(0).PerformClick()
        End If

        If modeSubMenus.Count > 0 Then
            modeSubMenus(0).Checked = True
            modeSubMenus(0).PerformClick()
        End If
    End Sub

    Private Sub DiagMenu_Click(sender As Object, e As EventArgs)
        Dim diagForm As New DiagnosticsForm()
        diagForm.Show()
        '_loggingO.AddLine("Diagnostics menu clicked")
    End Sub

    Private Sub stopOnFail_Click(sender As Object, e As EventArgs)
        Dim clickedItem As ToolStripMenuItem = CType(sender, ToolStripMenuItem)

        ' ✅ Toggle checkbox แล้วเซ็ตค่า variable ตามสถานะใหม่
        clickedItem.Checked = Not clickedItem.Checked
        sTopOnFail = clickedItem.Checked  ' ✅ แก้ชื่อ variable

        '

    End Sub

    Private Sub ProfileSub_Click(sender As Object, e As EventArgs)
        Dim clickedItem As ToolStripMenuItem = CType(sender, ToolStripMenuItem)
        For Each item As ToolStripMenuItem In profileSubMenus
            item.Checked = False
        Next
        clickedItem.Checked = True
        Dim selectedText As String = clickedItem.Text

        sProduct_Select = selectedText
        Profile_Select_Label.Text = selectedText
        LoadProfile(sProduct_Select)
    End Sub

    Private Sub ModeSub_Click(sender As Object, e As EventArgs)
        Dim clickedItem As ToolStripMenuItem = CType(sender, ToolStripMenuItem)

        For Each item As ToolStripMenuItem In modeSubMenus
            item.Checked = False
        Next
        clickedItem.Checked = True
        Dim selectedText As String = clickedItem.Text

        test_type_lbl.Text = selectedText

    End Sub

    'Public Sub AddDataToDataGridView(stepName As String, measured As Double,
    '                            Optional status As String = "",
    '                            Optional errorMessage As String = "")
    '    Try
    '        Dim rowIndex As Integer = GetRowIndexByName(stepName)
    '        If rowIndex = -1 Then
    '            _loggingO.AddLine($"Step '{stepName}' not found in DataGridView")
    '            Exit Sub
    '        End If

    '        Dim row = dgvTestSteps.Rows(rowIndex)
    '        If row.IsNewRow Then
    '            _loggingO.AddLine($"Row for step '{stepName}' is NewRow, skipping")
    '            Exit Sub
    '        End If

    '        Dim requiredColumns = {"LowLimit", "HighLimit", "CompareMode", "Result", "Value", "ErrorMessage", "Step", "Freq"}
    '        For Each col In requiredColumns
    '            If Not dgvTestSteps.Columns.Contains(col) Then
    '                _loggingO.AddLine("Missing column: " & col)
    '                Exit Sub
    '            End If
    '        Next

    '        ' ✅ ปรับปรุงการ Parse limits ให้รองรับ Boolean และ Text
    '        Dim lowLimitText As String = row.Cells("LowLimit").Value?.ToString().Trim().ToUpper()
    '        Dim highLimitText As String = row.Cells("HighLimit").Value?.ToString().Trim().ToUpper()
    '        Dim compare As String = row.Cells("CompareMode").Value?.ToString().Trim().ToUpper()

    '        Dim low As Double = 0
    '        Dim high As Double = 0
    '        Dim isNumericLimits As Boolean = True


    '        '' ✅ จัดการ Special cases สำหรับ Boolean/Text limits
    '        'If IsSpecialLimit(lowLimitText) OrElse IsSpecialLimit(highLimitText) Then
    '        '    isNumericLimits = False

    '        '    _loggingO.AddLine($"Using special limit mode For {stepName}: Low='{lowLimitText}', High='{highLimitText}'")
    '        'Else
    '        '    ' Parse numeric limits normally
    '        '    Double.TryParse(lowLimitText, low)
    '        '    Double.TryParse(highLimitText, high)
    '        'End If
    '        Double.TryParse(lowLimitText, low)
    '        Double.TryParse(highLimitText, high)
    '        ' Update measured value
    '        If Not Double.IsNaN(measured) And isNumericLimits Then
    '            row.Cells("Value").Value = measured.ToString("0.00")
    '        Else
    '            row.Cells("Value").Value = "N/A"
    '        End If

    '        ' ✅ Auto compare with enhanced logic
    '        Dim finalStatus As String = status.ToUpper().Trim()
    '        If String.IsNullOrEmpty(finalStatus) Then
    '            If Double.IsNaN(measured) Then
    '                finalStatus = "ERROR"
    '            Else
    '                If isNumericLimits Then
    '                    ' ✅ Numeric comparison
    '                    finalStatus = EvaluateNumericComparison(measured, low, high, compare)
    '                Else
    '                    ' ✅ Special comparison for Boolean/Text limits
    '                    finalStatus = EvaluateSpecialComparison(measured, lowLimitText, highLimitText, compare)
    '                End If
    '            End If
    '        End If

    '        ' Apply Result
    '        row.Cells("Result").Value = finalStatus
    '        Select Case finalStatus
    '            Case "P"
    '                row.Cells("Result").Style.BackColor = Color.LightGreen
    '            Case "F"
    '                row.Cells("Result").Style.BackColor = Color.IndianRed
    '            Case "ERROR"
    '                row.Cells("Result").Style.BackColor = Color.OrangeRed
    '            Case Else
    '                row.Cells("Result").Style.BackColor = Color.LightGray
    '        End Select

    '        If Not String.IsNullOrEmpty(errorMessage) Then
    '            row.Cells("ErrorMessage").Value = errorMessage
    '        End If

    '        _loggingO.AddLine($"Data added to step '{stepName}': {measured} -> {finalStatus}")

    '    Catch ex As Exception
    '        _loggingO.AddLine("Exception in AddDataToDataGridView: " & ex.Message)
    '        _loggingO.AddLine($"Step name: {stepName}")
    '    End Try
    'End Sub

    'Public Sub AddDataToDataGridView(stepName As String, measuredText As String,
    '                            Optional status As String = "",
    '                            Optional errorMessage As String = "")
    '    Try
    '        Dim rowIndex As Integer = GetRowIndexByName(stepName)
    '        If rowIndex = -1 Then
    '            _loggingO.AddLine($"Step '{stepName}' not found in DataGridView")
    '            Exit Sub
    '        End If

    '        Dim row = dgvTestSteps.Rows(rowIndex)
    '        If row.IsNewRow Then
    '            _loggingO.AddLine($"Row for step '{stepName}' is NewRow, skipping")
    '            Exit Sub
    '        End If

    '        ' ✅ แสดงค่า Text ใน Value column
    '        row.Cells("Value").Value = measuredText

    '        ' ✅ ประเมินผลจาก Text โดยตรง
    '        Dim finalStatus As String = status.ToUpper().Trim()
    '        If String.IsNullOrEmpty(finalStatus) Then
    '            finalStatus = EvaluateTextMeasurement(measuredText, row)
    '        End If

    '        ' Apply Result
    '        row.Cells("Result").Value = finalStatus
    '        Select Case finalStatus
    '            Case "P"
    '                row.Cells("Result").Style.BackColor = Color.LightGreen
    '            Case "F"
    '                row.Cells("Result").Style.BackColor = Color.IndianRed
    '            Case "ERROR"
    '                row.Cells("Result").Style.BackColor = Color.OrangeRed
    '            Case Else
    '                row.Cells("Result").Style.BackColor = Color.LightGray
    '        End Select

    '        If Not String.IsNullOrEmpty(errorMessage) Then
    '            row.Cells("ErrorMessage").Value = errorMessage
    '        End If

    '        _loggingO.AddLine($"Text data added to step '{stepName}': '{measuredText}' -> {finalStatus}")

    '    Catch ex As Exception
    '        _loggingO.AddLine("Exception in AddDataToDataGridView (Text): " & ex.Message)
    '        _loggingO.AddLine($"Step name: {stepName}, Measured: '{measuredText}'")
    '    End Try
    'End Sub

    Public Sub AddDataToDataGridView(stepName As String, measured As Double,
                            Optional status As String = "",
                            Optional errorMessage As String = "")
        Try
            ' ✅ Check abort ก่อนทำงาน
            If abortRequested Then
                ApplyAbortToStep(stepName)
                Return
            End If

            Dim rowIndex As Integer = GetRowIndexByName(stepName)
            If rowIndex = -1 Then
                _loggingO.AddLine($"Step '{stepName}' not found in DataGridView")
                Exit Sub
            End If

            Dim row = dgvTestSteps.Rows(rowIndex)
            If row.IsNewRow Then
                _loggingO.AddLine($"Row for step '{stepName}' is NewRow, skipping")
                Exit Sub
            End If

            Dim requiredColumns = {"LowLimit", "HighLimit", "CompareMode", "Result", "Value", "ErrorMessage", "Step", "Freq"}
            For Each col In requiredColumns
                If Not dgvTestSteps.Columns.Contains(col) Then
                    _loggingO.AddLine("Missing column: " & col)
                    Exit Sub
                End If
            Next

            Dim lowLimitText As String = row.Cells("LowLimit").Value?.ToString().Trim().ToUpper()
            Dim highLimitText As String = row.Cells("HighLimit").Value?.ToString().Trim().ToUpper()
            Dim compare As String = row.Cells("CompareMode").Value?.ToString().Trim().ToUpper()

            Dim low As Double = 0
            Dim high As Double = 0
            Dim isNumericLimits As Boolean = True

            Double.TryParse(lowLimitText, low)
            Double.TryParse(highLimitText, high)

            ' Update measured value
            If Not Double.IsNaN(measured) And isNumericLimits Then
                row.Cells("Value").Value = measured.ToString("0.00")
            Else
                row.Cells("Value").Value = "N/A"
            End If

            ' ✅ Check abort หลัง update value
            If abortRequested Then
                ApplyAbortToStep(stepName)
                Return
            End If

            ' Auto compare
            Dim finalStatus As String = status.ToUpper().Trim()
            If String.IsNullOrEmpty(finalStatus) Then
                If Double.IsNaN(measured) Then
                    finalStatus = "ERROR"
                Else
                    If isNumericLimits Then
                        finalStatus = EvaluateNumericComparison(measured, low, high, compare)
                    Else
                        finalStatus = EvaluateSpecialComparison(measured, lowLimitText, highLimitText, compare)
                    End If
                End If
            End If

            ' ✅ Apply Result พร้อมตรวจสอบ abort อีกครั้ง
            ApplyResultToRow(row, finalStatus, errorMessage)

            _loggingO.AddLine($"Data added to step '{stepName}': {measured} -> {finalStatus}")

        Catch ex As Exception
            _loggingO.AddLine("Exception in AddDataToDataGridView: " & ex.Message)
        End Try
    End Sub

    Public Sub AddDataToDataGridView(stepName As String, measuredText As String,
                            Optional status As String = "",
                            Optional errorMessage As String = "")
        Try
            ' ✅ Check abort ก่อนทำงาน
            If abortRequested Then
                ApplyAbortToStep(stepName)
                Return
            End If

            Dim rowIndex As Integer = GetRowIndexByName(stepName)
            If rowIndex = -1 Then
                _loggingO.AddLine($"Step '{stepName}' not found in DataGridView")
                Exit Sub
            End If

            Dim row = dgvTestSteps.Rows(rowIndex)
            If row.IsNewRow Then
                _loggingO.AddLine($"Row for step '{stepName}' is NewRow, skipping")
                Exit Sub
            End If

            ' แสดงค่า Text ใน Value column
            row.Cells("Value").Value = measuredText

            ' ✅ Check abort หลัง update value
            If abortRequested Then
                ApplyAbortToStep(stepName)
                Return
            End If

            ' ประเมินผลจาก Text โดยตรง
            Dim finalStatus As String = status.ToUpper().Trim()
            If String.IsNullOrEmpty(finalStatus) Then
                finalStatus = EvaluateTextMeasurement(measuredText, row)
            End If

            ' ✅ Apply Result พร้อมตรวจสอบ abort
            ApplyResultToRow(row, finalStatus, errorMessage)

            _loggingO.AddLine($"Text data added to step '{stepName}': '{measuredText}' -> {finalStatus}")

        Catch ex As Exception
            _loggingO.AddLine("Exception in AddDataToDataGridView (Text): " & ex.Message)
        End Try
    End Sub

    ' ✅ Helper: Apply Abort status ไปที่ step
    Private Sub ApplyAbortToStep(stepName As String)
        Try
            Dim rowIndex As Integer = GetRowIndexByName(stepName)
            If rowIndex >= 0 Then
                Dim row = dgvTestSteps.Rows(rowIndex)

                row.Cells("Result").Value = "ABORTED"
                row.Cells("ErrorMessage").Value = "Test aborted by user"
                row.Cells("Result").Style.Font = New Font(dgvTestSteps.Font, FontStyle.Regular)

                _loggingO?.AddLine($"Step '{stepName}': ABORTED")
            End If
        Catch ex As Exception
            _loggingO?.AddLine($"Error applying abort to step {stepName}: {ex.Message}")
        End Try
    End Sub

    ' ✅ Helper: Apply result รองรับ ABORT
    Private Sub ApplyResultToRow(row As DataGridViewRow, status As String, errorMessage As String)
        ' ตรวจสอบ abort อีกครั้งก่อน apply
        If abortRequested Then
            status = "ABORTED"
            errorMessage = If(String.IsNullOrEmpty(errorMessage), "Test aborted by user", errorMessage)
        End If

        ' Set result
        row.Cells("Result").Value = status

        ' Set color
        Select Case status.ToUpper()
            Case "P", "PASS"

                row.Cells("Result").Style.Font = New Font(dgvTestSteps.Font, FontStyle.Regular)

            Case "F", "FAIL"

                row.Cells("Result").Style.Font = New Font(dgvTestSteps.Font, FontStyle.Regular)

            Case "ERROR"

                row.Cells("Result").Style.Font = New Font(dgvTestSteps.Font, FontStyle.Regular)

            Case "ABORT", "ABORTED"  ' ✅ รองรับ ABORT

                row.Cells("Result").Style.Font = New Font(dgvTestSteps.Font, FontStyle.Regular)

            Case Else
                row.Cells("Result").Style.BackColor = Color.LightGray
                row.Cells("Result").Style.ForeColor = Color.Black
        End Select

        ' Set error message
        If Not String.IsNullOrEmpty(errorMessage) Then
            row.Cells("ErrorMessage").Value = errorMessage
        End If
    End Sub

    Private Function EvaluateTextMeasurement(measuredText As String, row As DataGridViewRow) As String
        Try
            Dim lowLimitText As String = row.Cells("LowLimit").Value?.ToString().Trim().ToUpper()
            Dim highLimitText As String = row.Cells("HighLimit").Value?.ToString().Trim().ToUpper()
            Dim compare As String = row.Cells("CompareMode").Value?.ToString().Trim().ToUpper()
            Dim measuredUpper As String = measuredText.Trim().ToUpper()

            ' ✅ Direct Text Comparison
            Select Case measuredUpper
                Case "PASS", "P", "TRUE", "1", "OK", "SUCCESS", "YES", "ON"
                    ' Measured value indicates PASS
                    Select Case compare
                        Case "I", "INRANGE"
                            ' Check if PASS is expected
                            If IsPassValue(lowLimitText) AndAlso IsPassValue(highLimitText) Then
                                Return "P"
                            ElseIf IsPassValue(lowLimitText) OrElse IsPassValue(highLimitText) Then
                                Return "P"
                            Else
                                Return "F"
                            End If
                        Case "=", "EQ", "EQUAL"
                            Return If(IsPassValue(lowLimitText), "P", "F")
                        Case Else
                            Return "P" ' Default: if measured is PASS, result is PASS
                    End Select

                Case "FAIL", "F", "FALSE", "0", "NG", "ERROR", "NO", "OFF"
                    ' Measured value indicates FAIL
                    Select Case compare
                        Case "I", "INRANGE"
                            ' Check if FAIL is expected
                            If IsFailValue(lowLimitText) AndAlso IsFailValue(highLimitText) Then
                                Return "P" ' Expected FAIL, got FAIL = PASS
                            Else
                                Return "F" ' Expected PASS, got FAIL = FAIL
                            End If
                        Case "=", "EQ", "EQUAL"
                            Return If(IsFailValue(lowLimitText), "P", "F")
                        Case Else
                            Return "F" ' Default: if measured is FAIL, result is FAIL
                    End Select

                Case Else
                    ' ✅ Custom Text Values (เช่น "CONNECTED", "DISCONNECTED", etc.)
                    Return EvaluateCustomTextComparison(measuredUpper, lowLimitText, highLimitText, compare)
            End Select

        Catch ex As Exception
            _loggingO.AddLine($"Error evaluating text measurement: {ex.Message}")
            Return "ERROR"
        End Try
    End Function

    Private Function EvaluateCustomTextComparison(measuredText As String, lowLimitText As String,
                                             highLimitText As String, compare As String) As String
        Select Case compare.ToUpper()
            Case "=", "EQ", "EQUAL"
                ' Exact match
                Return If(measuredText = lowLimitText.ToUpper(), "P", "F")

            Case "<>", "NE", "NOTEQUAL"
                ' Not equal
                Return If(measuredText <> lowLimitText.ToUpper(), "P", "F")

            Case "I", "INRANGE"
                ' List comparison (comma-separated values)
                Dim acceptableValues = lowLimitText.Split(","c).Select(Function(s) s.Trim().ToUpper()).ToList()
                Return If(acceptableValues.Contains(measuredText), "P", "F")

            Case "CONTAINS"
                ' String contains
                Return If(measuredText.Contains(lowLimitText.ToUpper()), "P", "F")

            Case "STARTSWITH"
                ' String starts with
                Return If(measuredText.StartsWith(lowLimitText.ToUpper()), "P", "F")

            Case Else
                ' Default: exact match
                Return If(measuredText = lowLimitText.ToUpper(), "P", "F")
        End Select
    End Function

    Public Sub AddDataToDataGridView(stepName As String, measuredValue As Object,
                                Optional status As String = "",
                                Optional errorMessage As String = "")
        If TypeOf measuredValue Is String Then
            ' Text input
            AddDataToDataGridView(stepName, CStr(measuredValue), status, errorMessage)
        ElseIf IsNumeric(measuredValue) Then
            ' Numeric input
            AddDataToDataGridView(stepName, CDbl(measuredValue), status, errorMessage)
        Else
            ' Unknown type
            AddDataToDataGridView(stepName, measuredValue.ToString(), status, errorMessage)
        End If
    End Sub

    Private Sub MarkVNAStepsAsError(stepMappings As Dictionary(Of String, String), errorMessage As String)
        Try
            For Each kvp In stepMappings
                Dim stepID = kvp.Value
                If rowNameToIndexMap.ContainsKey(stepID) Then
                    Dim rowIndex = rowNameToIndexMap(stepID)
                    Dim row = dgvTestSteps.Rows(rowIndex)
                    Dim currentResult As String = GetCellString(row, "Result").ToUpper()

                    ' ✅ เขียนทับเฉพาะ step ที่ยังไม่มีผลลัพธ์
                    If String.IsNullOrEmpty(currentResult) OrElse currentResult = "TESTING" Then
                        AddDataToDataGridView(stepID, Double.NaN, "ERROR", errorMessage)
                        _loggingO.AddLine($"Marked VNA step {stepID} as ERROR (was {If(String.IsNullOrEmpty(currentResult), "empty", currentResult)})")
                    Else
                        _loggingO.AddLine($"Skipped {stepID} - already has result: {currentResult}")
                    End If
                End If
            Next
        Catch ex As Exception
            _loggingO.AddLine($"Error in MarkVNAStepsAsError: {ex.Message}")
        End Try
    End Sub

    Private Function EvaluateNumericComparison(measured As Double, low As Double, high As Double, compare As String) As String
        Select Case compare.ToUpper()
            Case ">", "GT"
                ' ✅ แก้ไข: ใช้ high แทน low สำหรับ S-parameters

                ' Normal case: measured > low
                Return If(measured > low, "P", "F")


            Case ">=", "GE"

                Return If(measured >= low, "P", "F")


            Case "<", "LT"
                ' ✅ แก้ไข: Logic สำหรับ S11, S22 (Return Loss)



                Return If(measured < high, "P", "F")


            Case "<=", "LE"

                Return If(measured <= high, "P", "F")


            Case "INRANGE", "I"
                ' ✅ สำหรับ INRANGE ให้ใช้ Min/Max
                Dim minVal = Math.Min(low, high)
                Dim maxVal = Math.Max(low, high)
                Return If(measured >= minVal AndAlso measured <= maxVal, "P", "F")

            Case "=", "EQ", "EQUAL"
                Return If(Math.Abs(measured - low) < 0.001, "P", "F")
            Case "<>", "NE", "NOTEQUAL"
                Return If(Math.Abs(measured - low) >= 0.001, "P", "F")
            Case Else
                Return "ERROR"
        End Select
    End Function

    Private Function EvaluateSpecialComparison(measured As Double, lowLimitText As String, highLimitText As String, compare As String) As String
        Try
            Select Case compare.ToUpper()
                Case "I", "INRANGE"
                    ' สำหรับ P,P,None,I (Pass if measured value exists and is valid)
                    If lowLimitText.ToUpper() = "P" AndAlso highLimitText.ToUpper() = "P" Then
                        Return If(Not Double.IsNaN(measured) AndAlso measured > 0, "P", "F")
                    End If

                    ' สำหรับ True,True,None,I (Pass if measured = 1)
                    If IsPassValue(lowLimitText) AndAlso IsPassValue(highLimitText) Then
                        Return If(measured >= 1, "P", "F")
                    End If

                    ' สำหรับ False,False,None,I (Pass if measured = 0)
                    If IsFailValue(lowLimitText) AndAlso IsFailValue(highLimitText) Then
                        Return If(measured <= 0, "P", "F")
                    End If

                Case ">", "GT", ">=", "GE"
                    ' Pass if measured meets "Pass" criteria
                    If IsPassValue(lowLimitText) Then
                        Return If(measured >= 1, "P", "F")
                    ElseIf IsFailValue(lowLimitText) Then
                        Return If(measured <= 0, "P", "F")
                    End If

                Case "<", "LT", "<=", "LE"
                    ' Pass if measured meets criteria
                    If IsPassValue(highLimitText) Then
                        Return If(measured >= 1, "P", "F")
                    ElseIf IsFailValue(highLimitText) Then
                        Return If(measured <= 0, "P", "F")
                    End If

                Case "=", "EQ", "EQUAL"
                    ' Exact match for boolean values
                    If IsPassValue(lowLimitText) Then
                        Return If(measured >= 1, "P", "F")
                    ElseIf IsFailValue(lowLimitText) Then
                        Return If(measured <= 0, "P", "F")
                    End If
            End Select

            ' Default: if we reach here, return based on measured value
            Return If(measured > 0, "P", "F")

        Catch ex As Exception
            _loggingO.AddLine($"Error in special comparison: {ex.Message}")
            Return "ERROR"
        End Try
    End Function

    Private Function IsPassValue(value As String) As Boolean
        If String.IsNullOrEmpty(value) Then Return False
        Select Case value.ToUpper()
            Case "P", "PASS", "TRUE", "1", "ON", "YES", "SUCCESS", "OK"
                Return True
            Case Else
                Return False
        End Select
    End Function

    Private Function IsFailValue(value As String) As Boolean
        If String.IsNullOrEmpty(value) Then Return False
        Select Case value.ToUpper()
            Case "F", "FAIL", "FALSE", "0", "OFF", "NO", "ERROR", "NG"
                Return True
            Case Else
                Return False
        End Select
    End Function

    Public Sub AddDataToDataGridView(rowIndex As Integer, measured As Double,
                                    Optional status As String = "",
                                    Optional errorMessage As String = "")
        If indexToRowNameMap.ContainsKey(rowIndex) Then
            Dim stepName As String = indexToRowNameMap(rowIndex)
            AddDataToDataGridView(stepName, measured, status, errorMessage)
        Else
            _loggingO.AddLine($"Row index {rowIndex} not found in mapping")
        End If
    End Sub

    Private Sub ToolStripStatusLabel1_Click(sender As Object, e As EventArgs) Handles StatusStrip1.Click
        materialSkinManager.Theme = If(materialSkinManager.Theme = MaterialSkinManager.Themes.DARK,
                                     MaterialSkinManager.Themes.LIGHT,
                                     MaterialSkinManager.Themes.DARK)
    End Sub
#End Region

#Region "Load Profile"
    Private Sub btnLoadProfile_Click(sender As Object, e As EventArgs) Handles btnLoad.Click
        Dim ofd As New OpenFileDialog With {
            .Filter = "INI Files|*.ini",
            .Title = "Select Test Profile"
        }

        If ofd.ShowDialog() = DialogResult.OK Then
            ProfilePath = ofd.FileName
            LoadProfile_Advanced(ProfilePath)
            Log("Loaded profile: " & Path.GetFileName(ProfilePath))
        End If
    End Sub

    Private Sub LoadProfile(sProduct As String)
        dgvTestSteps.Rows.Clear()
        RichTextBox_Log.Text = ""
        rowNameToIndexMap.Clear()
        indexToRowNameMap.Clear()

        Dim Main_Section_sProduct = Main_Section & " " & sProduct
        WTM_Com = Class_InI.ReadCfgFile(Main_Section_sProduct, "WTM_COM")

        ' ✅ หา step แรกที่มีข้อมูล
        Dim foundAnyData As Boolean = False

        ' ✅ วนลูป T000-T999 (หรือกำหนดขอบเขตที่เหมาะสม)
        For i As Integer = 0 To 999
            Dim sData = Class_InI.ReadCfgFile(Main_Section_sProduct, "T" & i.ToString("000"))

            ' ✅ ถ้าไม่มีข้อมูล ข้ามไป
            If String.IsNullOrWhiteSpace(sData) Then
                Continue For
            End If

            foundAnyData = True

            Dim sDatas() As String = sData.Split(","c)
            Dim stepName = "T" & i.ToString("000")

            ' ✅ แยก Description จาก config
            Dim description As String = ""
            If sDatas.Length > 0 Then
                description = sDatas(0).Trim()
            End If

            Dim lowLimit = If(sDatas.Length > 1, sDatas(1).Trim(), "")
            Dim highLimit = If(sDatas.Length > 2, sDatas(2).Trim(), "")
            Dim unit = If(sDatas.Length > 3, sDatas(3).Trim(), "")
            Dim compareMode = If(sDatas.Length > 4, sDatas(4).Trim(), "")
            Dim freq = If(sDatas.Length > 5, sDatas(5).Trim(), "")

            ' ✅ เพิ่ม row
            Dim rowIndex As Integer = dgvTestSteps.Rows.Add(stepName, description, lowLimit, highLimit, unit, compareMode, "", "", "", freq)
            rowNameToIndexMap(stepName) = rowIndex
            indexToRowNameMap(rowIndex) = stepName
        Next

        If Not foundAnyData Then
            _loggingO.AddLine("No data in profile " & sProduct)
        Else
            Main_pb.Step = 1
            Main_pb.Maximum = rowNameToIndexMap.Count
            _loggingO.AddLine($"Loaded profile: {sProduct} ({rowNameToIndexMap.Count} steps)")
        End If
    End Sub

    Private Sub LoadProfile_Advanced(path As String)
        dgvTestSteps.Rows.Clear()
        rowNameToIndexMap.Clear()
        indexToRowNameMap.Clear()

        Dim lines = File.ReadAllLines(path)
        For Each line In lines
            If String.IsNullOrWhiteSpace(line) OrElse line.StartsWith(";") Then Continue For

            Dim idx = line.IndexOf("="c)
            If idx = -1 Then Continue For

            Dim stepName = line.Substring(0, idx).Trim()
            Dim valuesPart = line.Substring(idx + 1).Trim()
            Dim tokens = valuesPart.Split(","c)

            If tokens.Length >= 5 Then
                Dim enableTest = tokens(0).Trim().ToLower()
                If Not (enableTest = "true") Then Continue For

                Dim lowLimit = tokens(1).Trim()
                Dim highLimit = tokens(2).Trim()
                Dim unit = tokens(3).Trim()
                Dim compareMode = tokens(4).Trim()

                Dim rowIndex As Integer = dgvTestSteps.Rows.Add(stepName, lowLimit, highLimit, unit, compareMode, "", "", "")
                rowNameToIndexMap(stepName) = rowIndex
                indexToRowNameMap(rowIndex) = stepName
            End If
        Next
    End Sub
#End Region

#Region "Test Execution"
    Private Sub Set_Default_System()
        Try

            If Class_Arduino Is Nothing Then
                Class_Arduino = New Class_Arduino_Comport(Sub(m) _loggingO.AddLine(m))
                _loggingO.AddLine($"{Class_Arduino.Prefix_String} : Created new Arduino instance")
                Class_Arduino.AutoOpenIfClosed = False
            End If

            If Not Class_Arduino.Open(sComport_Arduino, 115200) Then
                Throw New Exception($"{Class_Arduino.Prefix_String} : Failed to open Arduino COM port: {sComport_Arduino}")
            Else
                _loggingO.AddLine($"{Class_Arduino.Prefix_String} : COM port opened successfully (115200 baud)")
                If Not Class_Arduino.RelayAllClear() Then
                    Throw New Exception($"{Class_Arduino.Prefix_String} : Failed to clear all relays")

                End If


                Class_Arduino.Close()
                _loggingO.AddLine($"{Class_Arduino.Prefix_String} : All relays cleared successfully")
                _loggingO.AddLine($"{Class_Arduino.Prefix_String} : ✅ Arduino/Relay Control: PASS")
            End If



            ' Clear all relays


        Catch ex As Exception
            _loggingO.AddLine($"{Class_Arduino.Prefix_String} : ❌ Arduino/Relay Control: FAILED - {ex.Message}")
        End Try

    End Sub





    'Private Sub Test_Full()
    '    ' ✅ ตรวจสอบว่ามีการทดสอบอยู่หรือไม่
    '    If isTestRunning Then
    '        MsgBox("Test is already running!", vbExclamation)
    '        Return
    '    End If

    '    test_result_lbl.Text = "Test Result : PENDING"
    '    If txtSerial.Text = "" Then
    '        MsgBox("Please enter Serial Number", vbExclamation)
    '        Return
    '    End If

    '    ' ✅ ตั้งค่า flags
    '    isTestRunning = True
    '    abortRequested = False

    '    ' ✅ เปิด/ปิดปุ่ม
    '    btnStart.Enabled = False
    '    btnAbort.Enabled = True
    '    txtSerial.Enabled = False

    '    ClearTestResults()
    '    vnaDataCache?.Clear()
    '    vnaExecuted = False

    '    RichTextBox_Log.Text = ""
    '    _loggingO = Logger.GetLogger("Communicator")
    '    Dim time = Date_Time_Now("yyyy_MM_dd_hh_mm_ss")
    '    _loggingO.InitLogger(sLog_Local_Path, $"LOG_{txtSerial.Text}_{time}.log")
    '    _loggingO.UseRichTextBox(RichTextBox_Log)
    '    _loggingO.AddLine("Starting Test for S/N: " & txtSerial.Text)

    '    Dim ok = True

    '    Try
    '        ' ✅ Execute ทุก steps อัตโนมัติ
    '        For Each kvp In rowNameToIndexMap.OrderBy(Function(x) x.Key)
    '            ' ✅ ตรวจสอบ Abort ก่อนทุก step
    '            If abortRequested Then
    '                _loggingO.AddLine("==== TEST ABORTED BY USER ====")
    '                test_result_lbl.Text = "Test Result : ABORTED"
    '                Exit For
    '            End If

    '            Dim stepName = kvp.Key
    '            _loggingO.AddLine($"Executing Step: {stepName}")

    '            ' ✅ อัพเดท UI ให้รู้ว่ากำลังทำ step ไหน
    '            Dim rowIndex = kvp.Value


    '            ExecuteTestStep(stepName)

    '            ' ✅ ให้ UI มีเวลา update
    '            Application.DoEvents()

    '            ' เช็คผลลัพธ์
    '            Dim result = GetCellString(dgvTestSteps.Rows(rowIndex), "Result")
    '            If result.ToUpper() = "F" OrElse result.ToUpper() = "ERROR" Then
    '                ok = False
    '                If sTopOnFail Then
    '                    _loggingO.AddLine("Stop on Fail enabled - stopping test.")
    '                    Exit For
    '                End If
    '            End If
    '        Next

    '        ' ✅ Final result (เฉพาะเมื่อไม่ถูก abort)
    '        If Not abortRequested Then
    '            If ok And Check_Result_DatagridView() = True Then
    '                _loggingO.AddLine("Test Passed.")
    '                test_result_lbl.Text = "Test Result : PASSED"
    '            Else
    '                _loggingO.AddLine("Test Failed.")
    '                test_result_lbl.Text = "Test Result : FAILED"
    '            End If
    '        End If

    '    Catch ex As Exception
    '        _loggingO.AddLine($"EXCEPTION during test: {ex.Message}")
    '        test_result_lbl.Text = "Test Result : ERROR"
    '        MsgBox("Test error: " & ex.Message, vbCritical)

    '    Finally
    '        ' ✅ คืนสถานะ
    '        isTestRunning = False
    '        abortRequested = False

    '        btnStart.Enabled = True
    '        btnAbort.Enabled = False
    '        txtSerial.Enabled = True

    '        _loggingO.AddLine("Test sequence completed.")
    '    End Try
    'End Sub

    ' ✅ เปลี่ยนจาก Sub เป็น Function และรับ worker parameter
    Private Function Test_Full(Optional worker As System.ComponentModel.BackgroundWorker = Nothing) As Object()
        Dim totalSteps = rowNameToIndexMap.Count
        Dim stepCount = 0
        Dim wasCancelled = False

        ' ✅ ตั้งค่า UI เริ่มต้น (Thread-safe)
        Me.Invoke(Sub()
                      ClearTestResults()
                      vnaDataCache?.Clear()
                      vnaExecuted = False
                      sStartTime = ""
                      sEndTime = ""
                      _loggingO = Nothing

                      ' ตั้งค่า Progress Bar
                      If Main_pb IsNot Nothing Then
                          Main_pb.Maximum = totalSteps
                          Main_pb.Value = 0
                      End If


                      UpdateLabel(test_result_lbl, "Test Result : PENDING", Color.Blue)
                  End Sub)

        ' ตั้งค่า Logger
        Me.Invoke(Sub()
                      RichTextBox_Log.Text = ""
                      _loggingO = Logger.GetLogger("Communicator")

                      Dim time = DateTime.Now
                      _loggingO.InitLogger(sLog_Local_Path, $"LOG_{txtSerial.Text}_{time.ToString("yyyy_MM_dd_hh_mm_ss")}.log")
                      _loggingO.UseRichTextBox(RichTextBox_Log)
                      sStartTime = time.ToString("yyyy-MM-dd HH:mm:ss")
                  End Sub)

        _loggingO.AddLine("=" & New String("=", 70))
        _loggingO.AddLine($"Starting Test for S/N: {txtSerial.Text}")
        _loggingO.AddLine($"Total Steps: {totalSteps}")
        _loggingO.AddLine($"Test Started: {DateTime.Now:yyyy-MM-dd HH:mm:ss}")
        _loggingO.AddLine("=" & New String("=", 70))

        Dim ok = True
        Dim startTime = DateTime.Now

        Try
            ' ✅ Execute ทุก steps อัตโนมัติ
            For Each kvp In rowNameToIndexMap.OrderBy(Function(x) x.Key)
                ' ✅ ตรวจสอบ Abort (รองรับทั้ง worker และ manual)
                If (worker IsNot Nothing AndAlso worker.CancellationPending) OrElse abortRequested Then
                    wasCancelled = True
                    _loggingO.AddLine("")
                    _loggingO.AddLine("=" & New String("=", 70))
                    _loggingO.AddLine("==== TEST ABORTED BY USER ====")
                    _loggingO.AddLine("=" & New String("=", 70))
                    Exit For
                End If

                Dim stepName = kvp.Key
                Dim rowIndex = kvp.Value
                stepCount += 1

                ' ดึงข้อมูล description
                Dim description As String = ""
                Me.Invoke(Sub()
                              description = GetCellString(dgvTestSteps.Rows(rowIndex), "Description")
                          End Sub)

                _loggingO.AddLine("")
                _loggingO.AddLine($"Step {stepName} ({stepCount}/{totalSteps}): {description}")

                ' คำนวณ progress
                Dim progressPercent = CInt((stepCount / totalSteps) * 100)

                ' ✅ Report progress (ถ้ามี worker)
                If worker IsNot Nothing Then
                    worker.ReportProgress(stepCount, New With {
                    .RowIndex = rowIndex,
                    .StepName = stepName,
                    .StepNumber = stepCount,
                    .TotalSteps = totalSteps,
                    .Description = description,
                    .ProgressPercent = progressPercent,
                    .ElapsedTime = (DateTime.Now - startTime).TotalSeconds
                })
                Else
                    ' ถ้าไม่มี worker ให้อัพเดท UI โดยตรง (สำหรับ manual run)
                    Me.Invoke(Sub()
                                  If Main_pb IsNot Nothing Then Main_pb.Value = stepCount

                              End Sub)
                End If

                ' Execute step
                ExecuteTestStep(stepName)

                ' ✅ ให้ UI มีเวลา update (สำหรับ manual run)
                If worker Is Nothing Then
                    Application.DoEvents()
                End If

                ' ✅ ตรวจสอบ Abort หลัง step
                If (worker IsNot Nothing AndAlso worker.CancellationPending) OrElse abortRequested Then
                    wasCancelled = True
                    _loggingO.AddLine($"Test aborted after step: {stepName}")
                    Exit For
                End If

                ' เช็คผลลัพธ์
                Dim result As String = ""
                Me.Invoke(Sub()
                              result = GetCellString(dgvTestSteps.Rows(rowIndex), "Result")
                          End Sub)

                If result.ToUpper() = "F" OrElse result.ToUpper() = "ERROR" Then
                    ok = False
                    If sTopOnFail Then
                        _loggingO.AddLine("")
                        _loggingO.AddLine("Stop on Fail enabled - stopping test.")
                        Exit For
                    End If
                End If
            Next

            ' คำนวณเวลาที่ใช้
            Dim elapsed = DateTime.Now - startTime
            _loggingO.AddLine("")
            _loggingO.AddLine("=" & New String("=", 70))
            _loggingO.AddLine($"Test Duration: {elapsed.TotalSeconds:F2} seconds")
            _loggingO.AddLine($"Steps Completed: {stepCount}/{totalSteps}")

            ' ✅ Final result (เฉพาะเมื่อไม่ถูก abort)
            If Not wasCancelled Then
                If ok And Check_Result_DatagridView() = True Then
                    _loggingO.AddLine("Final Result: PASSED ✓")
                    Me.Invoke(Sub()
                                  UpdateLabel(test_result_lbl, "Test Result : PASSED", Color.DarkGreen)
                              End Sub)
                Else
                    _loggingO.AddLine("Final Result: FAILED ✗")
                    Me.Invoke(Sub()
                                  UpdateLabel(test_result_lbl, "Test Result : FAILED", Color.DarkRed)
                              End Sub)
                End If
            Else
                _loggingO.AddLine("Final Result: ABORTED")
                Me.Invoke(Sub()
                              UpdateLabel(test_result_lbl, "Test Result : ABORTED", Color.DarkOrange)
                          End Sub)
            End If

            _loggingO.AddLine($"Test Ended: {DateTime.Now:yyyy-MM-dd HH:mm:ss}")
            _loggingO.AddLine("=" & New String("=", 70))

            ' ✅ Return ผลลัพธ์
            Return New Object() {ok, wasCancelled}

        Catch ex As Exception
            _loggingO.AddLine("")
            _loggingO.AddLine("=" & New String("=", 70))
            _loggingO.AddLine($"EXCEPTION during test: {ex.Message}")
            _loggingO.AddLine($"Stack Trace: {ex.StackTrace}")
            _loggingO.AddLine("=" & New String("=", 70))

            Me.Invoke(Sub()
                          UpdateLabel(test_result_lbl, "Test Result : ERROR", Color.DarkRed)
                      End Sub)

            ' ✅ Return error
            Return New Object() {False, wasCancelled, ex}

        Finally
            _loggingO.AddLine("")
            _loggingO.AddLine("Test sequence completed.")
        End Try
    End Function

    Public Structure TestResult
        Public Value As Object      ' String, Double, หรือ anything
        Public Status As String     ' PASS, FAIL, ERROR
        Public Message As String    ' Error/Success message
    End Structure



    '    Private Function ExecutePreTest() As TestResult
    '        Dim retryCount As Integer = 0
    '        Const MAX_RETRIES As Integer = 3

    '        _loggingO.AddLine("==============================================")
    '        _loggingO.AddLine("PRE-TEST START")
    '        _loggingO.AddLine("==============================================")

    'RetryTest:
    '        Try
    '            Dim allSystemsOk As Boolean = True
    '            Dim failedSystems As New List(Of String)

    '            ' =====================================
    '            ' 1. Initialize Arduino/Relay Control
    '            ' =====================================
    '            _loggingO.AddLine("1. Initializing Arduino/Relay Control...")
    '            Try
    '                If Class_Arduino Is Nothing Then
    '                    Class_Arduino = New Class_Arduino_Comport(Sub(m) _loggingO.AddLine(m))
    '                    _loggingO.AddLine($"{Class_Arduino.Prefix_String} : Created new Arduino instance")
    '                Else
    '                    Class_Arduino.Close() ' Close existing connection if any
    '                    _loggingO.AddLine($"{Class_Arduino.Prefix_String} : Existing Arduino instance found, closing previous connection")

    '                    Class_Arduino = New Class_Arduino_Comport(Sub(m) _loggingO.AddLine(m))
    '                    _loggingO.AddLine($"{Class_Arduino.Prefix_String} : Created new Arduino instance")
    '                End If

    '                If Not Class_Arduino.Open(sComport_Arduino, 115200) Then
    '                    Throw New Exception($"{Class_Arduino.Prefix_String} : Failed to open Arduino COM port: {sComport_Arduino}")
    '                End If

    '                _loggingO.AddLine($"{Class_Arduino.Prefix_String} : COM port opened successfully (115200 baud)")

    '                ' Clear all relays
    '                If Not Class_Arduino.RelayAllClear() Then
    '                    Throw New Exception($"{Class_Arduino.Prefix_String} : Failed to clear all relays")

    '                End If

    '                _loggingO.AddLine($"{Class_Arduino.Prefix_String} : All relays cleared successfully")
    '                _loggingO.AddLine($"{Class_Arduino.Prefix_String} : ✅ Arduino/Relay Control: PASS")

    '            Catch ex As Exception
    '                allSystemsOk = False
    '                failedSystems.Add("Arduino/Relay")
    '                _loggingO.AddLine($"{Class_Arduino.Prefix_String} : ❌ Arduino/Relay Control: FAILED - {ex.Message}")
    '            End Try

    '            ' =====================================
    '            ' 2. Initialize VNA (Vector Network Analyzer)
    '            ' =====================================
    '            _loggingO.AddLine("2. Initializing VNA...")
    '            Try
    '                Dim vnaResult = Initial_VNA(_loggingO)
    '                If Not vnaResult.Result Then
    '                    Throw New Exception($"{sVNA_Info} : VNA initialization failed")
    '                End If

    '                _loggingO.AddLine($"{sVNA_Info} : VNA connection established")

    '                ' Get VNA Information with retry
    '                Dim vnaInfoRetry As Integer = 1
    '                Dim vnaInfoOk As Boolean = False

    '                While vnaInfoRetry <= 10 AndAlso Not vnaInfoOk
    '                    If Class_VNA_OPEN(_loggingO) Then
    '                        vnaInfoOk = True
    '                        _loggingO.AddLine($"{sVNA_Info} : VNA information retrieved successfully")
    '                    Else
    '                        _loggingO.AddLine($"{sVNA_Info} : Warning: Failed to get VNA info (Attempt {vnaInfoRetry}/10)")
    '                        If vnaInfoRetry < 10 Then
    '                            Delay_Sec(5)  ' Wait before retry
    '                        End If
    '                        vnaInfoRetry += 1
    '                    End If
    '                End While

    '                If Not vnaInfoOk Then
    '                    _loggingO.AddLine($"{sVNA_Info} : Warning: Could not retrieve VNA information after 10 attempts")
    '                End If

    '                ' Verify VNA communication
    '                If Class_VNA IsNot Nothing AndAlso Class_VNA.Connected Then
    '                    _loggingO.AddLine($"{sVNA_Info} : ✅ VNA: PASS")
    '                Else
    '                    Throw New Exception($"{sVNA_Info} : VNA communication verification failed")
    '                End If

    '            Catch ex As Exception
    '                allSystemsOk = False
    '                failedSystems.Add("VNA")
    '                _loggingO.AddLine($"{sVNA_Info} : ❌ VNA: FAILED - {ex.Message}")
    '            End Try

    '            ' =====================================
    '            ' 3. Initialize Power Supply 2612B
    '            ' =====================================
    '            _loggingO.AddLine("3. Initializing Power Supply 2612B...")
    '            Try
    '                If Not Class_System_Source_2612B_System_Source_Open(_loggingO) Then
    '                    Throw New Exception($"{s2612B_Info} : PS 2612B initialization failed")
    '                End If

    '                _loggingO.AddLine($"{s2612B_Info} : PS 2612B connection established")

    '                ' Get PS 2612B Information
    '                If Class_System_Source_2612B__Get_Information(_loggingO) Then
    '                    _loggingO.AddLine($"{s2612B_Info} : PS 2612B information retrieved successfully")
    '                Else
    '                    _loggingO.AddLine($"{s2612B_Info} : Warning: Could not retrieve PS 2612B information")
    '                End If

    '                _loggingO.AddLine($"{s2612B_Info} : ✅ PS 2612B: PASS")

    '            Catch ex As Exception
    '                allSystemsOk = False
    '                failedSystems.Add("PS 2612B")
    '                _loggingO.AddLine($"{s2612B_Info} : ❌ PS 2612B: FAILED - {ex.Message}")
    '            End Try

    '            ' =====================================
    '            ' 4. Initialize Power Supply UNIT
    '            ' =====================================
    '            _loggingO.AddLine("4. Initializing Power Supply UNIT...")
    '            Try
    '                If Not Class_Power_Supply_UNIT_Open(_loggingO) Then
    '                    Throw New Exception($"{sUnit_Info} : PS UNIT initialization failed")
    '                End If

    '                _loggingO.AddLine($"{sUnit_Info} : PS UNIT connection established")

    '                ' Get PS UNIT Information
    '                If Class_Power_Supply_UNIT_Get_Information(_loggingO) Then
    '                    _loggingO.AddLine($"{sUnit_Info} : PS UNIT information retrieved successfully")
    '                Else
    '                    _loggingO.AddLine($"{sUnit_Info} : Warning: Could not retrieve PS UNIT information")
    '                End If

    '                _loggingO.AddLine($"{sUnit_Info} :  ✅ PS UNIT: PASS")

    '            Catch ex As Exception
    '                allSystemsOk = False
    '                failedSystems.Add("PS UNIT")
    '                _loggingO.AddLine($"{sUnit_Info} : ❌ PS UNIT: FAILED - {ex.Message}")
    '            End Try

    '            ' =====================================
    '            ' 5. Initialize BOONTON (Optional)
    '            ' =====================================
    '            _loggingO.AddLine("5. Initializing BOONTON Power meter...")

    '            Try
    '                BoontonRTP5000.Logger = Sub(msg) _loggingO.AddLine(msg)  ' หรือ Sub(m) debug_rtb.AppendText(m & vbCrLf)
    '                BoontonRTP5000.EnableLogging = True
    '                BoontonRTP5000.LogTag = "Boonton"

    '                ' ตั้ง DLL path (ถือว่า path ถูกต้อง)
    '                BoontonRTP5000.UseDllFolder(sBoonton_Path)

    '                Dim sb As New StringBuilder(4096)
    '                Dim rc = BoontonRTP5000.PwrSnsr_FindResources("|", sb.Capacity, sb)
    '                BoontonRTP5000.CheckResultCode(rc, "PwrSnsr_FindResources")
    '                Dim resources = sb.ToString().Split({"|"c}, StringSplitOptions.RemoveEmptyEntries)
    '                If resources.Length = 0 Then Throw New Exception("No resources found")
    '                _loggingO.AddLine($"Found {resources(0)} Boonton resources")
    '                If resources(0).Trim = sBoonton_VISA Then
    '                    _loggingO.AddLine($"Resource matched: {sBoonton_VISA}")
    '                End If

    '                If BoontonRTP5000.devicehandle <> 0 Then
    '                    Dim rcClose = BoontonRTP5000.PwrSnsr_close(BoontonRTP5000.devicehandle)
    '                End If

    '                rc = BoontonRTP5000.PwrSnsr_init(sBoonton_VISA, BoontonRTP5000.devicehandle)
    '                BoontonRTP5000.CheckResultCode(rc, $"PwrSnsr_init device id = {BoontonRTP5000.devicehandle}")

    '                rc = BoontonRTP5000.PwrSnsr_SetEnabled(BoontonRTP5000.devicehandle, "CH1", 1)
    '                BoontonRTP5000.CheckResultCode(rc, $"Setting channel 1 to enabled")

    '                rc = BoontonRTP5000.PwrSnsr_SetBandwidth(BoontonRTP5000.devicehandle, "CH1", Boonton5000.PwrSnsrBandwidthEnum.PwrSnsrBandwidthHigh)
    '                BoontonRTP5000.CheckResultCode(rc, $"Setting bandwidth channel 1 to HIGH")
    '                Dim bandwidth As Boonton5000.PwrSnsrBandwidthEnum
    '                rc = BoontonRTP5000.PwrSnsr_GetBandwidth(BoontonRTP5000.devicehandle, "CH1", bandwidth)

    '                BoontonRTP5000.CheckResultCode(rc, $"Read bandwidth channel 1")
    '                _loggingO.AddLine($"Bandwidth for channel 1 is {bandwidth.ToString()}")
    '                Dim unit As Boonton5000.PwrSnsrUnitsEnum
    '                rc = BoontonRTP5000.PwrSnsr_SetUnits(BoontonRTP5000.devicehandle, "CH1", Boonton5000.PwrSnsrUnitsEnum.PwrSnsrUnitsdBm)
    '                BoontonRTP5000.CheckResultCode(rc, $"Setting channel 1 unit to DBM")

    '                rc = BoontonRTP5000.PwrSnsr_GetUnits(BoontonRTP5000.devicehandle, "CH1", unit)
    '                BoontonRTP5000.CheckResultCode(rc, $"Getting channel 1 unit {unit.ToString}")


    '                rc = BoontonRTP5000.PwrSnsr_SetAverage(BoontonRTP5000.devicehandle, "CH1", 128)
    '                BoontonRTP5000.CheckResultCode(rc, $"Setting averaging samples for channel 1 to 128")
    '                Dim sbuf As Integer
    '                rc = BoontonRTP5000.PwrSnsr_GetAverage(BoontonRTP5000.devicehandle, "CH1", sbuf)
    '                BoontonRTP5000.CheckResultCode(rc, $"Setting averaging samples for channel 1 to {sbuf}")

    '                Dim state As Boonton5000.PwrSnsrFilterStateEnum
    '                rc = BoontonRTP5000.PwrSnsr_GetFilterState(BoontonRTP5000.devicehandle, "CH1", state)
    '                BoontonRTP5000.CheckResultCode(rc, $"Read filter state AUTO for channel 1")
    '                _loggingO.AddLine($"Filter state for channel 1 is {state.ToString()}")
    '                Dim filter_time As Single
    '                rc = BoontonRTP5000.PwrSnsr_GetFilterTime(BoontonRTP5000.devicehandle, "CH1", filter_time)
    '                BoontonRTP5000.CheckResultCode(rc, $"Read filter time for channel 1")
    '                _loggingO.AddLine($"Filter time for channel 1 is {filter_time} seconds")

    '                rc = BoontonRTP5000.PwrSnsr_SetTermAction(BoontonRTP5000.devicehandle, "CH1", Boonton5000.PwrSnsrTermActionEnum.PwrSnsrTermActionStop)
    '                BoontonRTP5000.CheckResultCode(rc, $"Setting termination action on channel 1 to STOP")

    '                Dim term_action As Boonton5000.PwrSnsrTermActionEnum
    '                rc = BoontonRTP5000.PwrSnsr_GetTermAction(BoontonRTP5000.devicehandle, "CH1", term_action)
    '                BoontonRTP5000.CheckResultCode(rc, $"Setting termination action on channel 1 to {term_action.ToString}")

    '                rc = BoontonRTP5000.PwrSnsr_SetTermTime(BoontonRTP5000.devicehandle, "CH1", 3)
    '                BoontonRTP5000.CheckResultCode(rc, $"Setting termination time on channel 1 to 3 seconds")
    '                Dim term_time As Single
    '                rc = BoontonRTP5000.PwrSnsr_GetTermTime(BoontonRTP5000.devicehandle, "CH1", term_time)
    '                BoontonRTP5000.CheckResultCode(rc, $"Read termination time on channel 1 to {term_time} seconds")

    '                rc = BoontonRTP5000.PwrSnsr_SetTermCount(BoontonRTP5000.devicehandle, "CH1", 4096.0)
    '                BoontonRTP5000.CheckResultCode(rc, $"Setting termination count on channel 1 to 4096 seconds")
    '                Dim term_count As Double
    '                rc = BoontonRTP5000.PwrSnsr_GetTermCount(BoontonRTP5000.devicehandle, "CH1", term_count)
    '                BoontonRTP5000.CheckResultCode(rc, $"Read termination count on channel 1 to {term_count} seconds")

    '                rc = BoontonRTP5000.PwrSnsr_SetGating(BoontonRTP5000.devicehandle, "CH1", Boonton5000.PwrSnsrStatGatingEnum.PwrSnsrStatGatingFreeRun)
    '                BoontonRTP5000.CheckResultCode(rc, $"Setting gating on channel 1 to FREE RUN")

    '                rc = BoontonRTP5000.PwrSnsr_SetInitiateContinuous(BoontonRTP5000.devicehandle, 1)
    '                BoontonRTP5000.CheckResultCode(rc, $"Setting initiate to CONTINUOUS")


    '                ' ... ใช้งาน ...
    '            Catch ex As Exception
    '                _loggingO.AddLine("Error initializing Boonton Power meter: " & ex.Message)
    '                allSystemsOk = False
    '                failedSystems.Add("BOONTON")

    '            Finally
    '                If BoontonRTP5000.devicehandle = 0 Then
    '                    Dim rcClose = BoontonRTP5000.PwrSnsr_close(BoontonRTP5000.devicehandle)
    '                    ' ปกติไม่ throw ตอนปิดเพื่อไม่บัง error แรก
    '                End If
    '            End Try

    '            ' =====================================
    '            ' 6. Initialize WTM4K (Optional)
    '            ' =====================================
    '            If Not sProduct_Select.IndexOf("Calibration") > -1 Then
    '                _loggingO.AddLine("6. Initializing WTM4K...")
    '                Try
    '                    If String.IsNullOrWhiteSpace(WTM_Com) Then
    '                        _loggingO.AddLine($"{_Comport_WTM4k.Prefix_String} : WTM4K COM not configured - SKIPPED")
    '                    Else
    '                        If _Comport_WTM4k Is Nothing Then
    '                            _Comport_WTM4k = New Class_WTMK_Comport(WTM_Com, 115200, _loggingO)
    '                            _loggingO.AddLine($"{_Comport_WTM4k.Prefix_String} : Created new WTM4K instance on {WTM_Com}")
    '                        Else
    '                            _Comport_WTM4k.Close() ' Disconnect existing connection if any
    '                            _loggingO.AddLine($"{_Comport_WTM4k.Prefix_String} : Existing WTM4K instance found, disconnecting previous connection")
    '                        End If


    '                        If _Comport_WTM4k.Connect() Then
    '                            _Comport_WTM4k.NoReadEcho = True
    '                            If Not _Comport_WTM4k.LoginWTM4k_("#") Then
    '                                Throw New Exception($"{_Comport_WTM4k.Prefix_String} : Failed to login to WTM4K on {WTM_Com}")
    '                            End If
    '                            _loggingO.AddLine($"{_Comport_WTM4k.Prefix_String} : WTM4K connected successfully on {WTM_Com}")

    '                            _loggingO.AddLine($"{_Comport_WTM4k.Prefix_String} : Getting FRU Rfm 1")

    '                            Dim fruRfm1 = _Comport_WTM4k.GetFRURfm("#")

    '                            _loggingO.AddLine($"{_Comport_WTM4k.Prefix_String} : Getting FREQUENCY BAND")
    '                            Dim ret = Convert.ToDouble(_Comport_WTM4k.GetBordBand(fruRfm1))

    '                            _loggingO.AddLine($"{_Comport_WTM4k.Prefix_String} : WTM4K FREQUENCY BAND: {ret}")

    '                            _loggingO.AddLine($"{_Comport_WTM4k.Prefix_String} : Checking FREQUENCY BAND with Select Product {sProduct_Select}")
    '                            Dim boardband = ret.ToString("000")
    '                            If Not sProduct_Select.EndsWith(boardband) Then
    '                                Throw New Exception($"{_Comport_WTM4k.Prefix_String} : WTM4K FREQUENCY BAND '{boardband}' does not match selected product '{sProduct_Select}'")
    '                            Else
    '                                _loggingO.AddLine($"{_Comport_WTM4k.Prefix_String} : WTM4K FREQUENCY BAND '{boardband}' matches selected product '{sProduct_Select}'")
    '                            End If

    '                            _loggingO.AddLine($"{_Comport_WTM4k.Prefix_String} : Go to MODEM")

    '                            If Not _Comport_WTM4k.GoToModem(">") Then
    '                                Throw New Exception($"{_Comport_WTM4k.Prefix_String} : Failed to switch WTM4K to MODEM on {WTM_Com}")
    '                            End If

    '                            _loggingO.AddLine($"{_Comport_WTM4k.Prefix_String} : RESET HARD")

    '                            If Not _Comport_WTM4k.ModemResetHard(">") Then
    '                                Throw New Exception($"{_Comport_WTM4k.Prefix_String} : Failed to reset WTM4K MODEM on {WTM_Com}")
    '                            End If

    '                            _loggingO.AddLine($"{_Comport_WTM4k.Prefix_String} : SET PROFILE ID : {profile_set_wtm.PROFILE}")

    '                            If Not _Comport_WTM4k.ProfileSet(">", profile_set_wtm.BANDWITH, 1, profile_set_wtm.PRBS, profile_set_wtm.PROFILE_SKU) Then
    '                                Throw New Exception($"{_Comport_WTM4k.Prefix_String} : Failed to set WTM4K PROFILE ID to {profile_set_wtm.PROFILE} on {WTM_Com}")
    '                            End If

    '                            If Not _Comport_WTM4k.TxMute(">", True) Then
    '                                Throw New Exception($"{_Comport_WTM4k.Prefix_String} : Failed to set WTM4K TX MUTE ON")
    '                            End If

    '                            _loggingO.AddLine($"{_Comport_WTM4k.Prefix_String} : ✅ WTM4K: PASS")
    '                        Else
    '                            Throw New Exception($"{_Comport_WTM4k.Prefix_String} : Failed to connect to WTM4K on {WTM_Com}")
    '                        End If
    '                    End If



    '                Catch ex As Exception
    '                    ' WTM4K is optional, so don't fail the entire test
    '                    allSystemsOk = False
    '                    failedSystems.Add("WTM4K")
    '                    _loggingO.AddLine($"{_Comport_WTM4k.Prefix_String} : ❌ WTM4K: FAILED - {ex.Message}")
    '                End Try

    '                Try
    '                    _loggingO.AddLine("7. Validation the ATS Calibration...")
    '                    Dim section = Main_Section & " " & sProduct_Select
    '                    Dim sATS_CAL_PATH = Class_InI.ReadCfgFile(section, "ATS_Cal_Path")
    '                    Dim sATS_CAL_LAST_FILE = GetLatestWorkingLogPaths(sATS_CAL_PATH, ".csv")
    '                    Dim sATS_CAL_PATH_FILE = Path.Combine(sATS_CAL_PATH, sATS_CAL_LAST_FILE(0))
    '                    Dim periodConfig = Class_InI.ReadCfgFile(Main_Section, "ATS Calibration Period Time")


    '                    If IsCalibrationExpired(sATS_CAL_PATH_FILE, periodConfig) Then
    '                        Throw New Exception($"Calibration expired! Please recalibrate.")

    '                    End If
    '                Catch ex As Exception
    '                    allSystemsOk = False
    '                    failedSystems.Add("ATS Calibration")
    '                    _loggingO.AddLine($"{ex.Message}")
    '                End Try
    '            End If


    '            ' =====================================
    '            ' 6. System Status Summary
    '            ' =====================================
    '            _loggingO.AddLine("6. System Status Summary...")

    '            If allSystemsOk Then
    '                _loggingO.AddLine("   ✅ All critical systems initialized successfully")
    '            Else
    '                _loggingO.AddLine($"   ❌ Failed systems: {String.Join(", ", failedSystems)}")
    '            End If

    '            _loggingO.AddLine("==============================================")
    '            _loggingO.AddLine($"PRE-TEST END - {If(allSystemsOk, "PASS", "FAIL")}")
    '            _loggingO.AddLine("==============================================")

    '            ' Return result
    '            If allSystemsOk Then
    '                Return New TestResult With {
    '                .Value = "P",
    '                .Status = "P",
    '                .Message = "All systems operational"
    '            }
    '            Else
    '                Return New TestResult With {
    '                .Value = "F",
    '                .Status = "F",
    '                .Message = $"Failed: {String.Join(", ", failedSystems)}"
    '            }
    '            End If

    '        Catch ex As Exception
    '            ' Global error handler
    '            _loggingO.AddLine($"❌ CRITICAL ERROR: {ex.Message}")
    '            _loggingO.AddLine($"   Stack Trace: {ex.StackTrace}")

    '            ' Retry logic
    '            If retryCount < MAX_RETRIES Then
    '                retryCount += 1
    '                _loggingO.AddLine("==============================================")
    '                _loggingO.AddLine($"RETRYING PRE-TEST... Attempt {retryCount}/{MAX_RETRIES}")
    '                _loggingO.AddLine("==============================================")
    '                Thread.Sleep(1000)  ' Wait 1 second before retry
    '                GoTo RetryTest
    '            Else
    '                _loggingO.AddLine("==============================================")
    '                _loggingO.AddLine($"PRE-TEST FAILED after {MAX_RETRIES} retries")
    '                _loggingO.AddLine("==============================================")

    '                Return New TestResult With {
    '                .Value = "ERROR",
    '                .Status = "ERROR",
    '                .Message = $"Critical error after {MAX_RETRIES} retries: {ex.Message}"
    '            }
    '            End If
    '        End Try
    '    End Function

    Private Function ExecutePreTest() As TestResult
        Dim retryCount As Integer = 0
        Const MAX_RETRIES As Integer = 3

        _loggingO.AddLine("==============================================")
        _loggingO.AddLine("PRE-TEST START")
        _loggingO.AddLine("==============================================")

RetryTest:
        Try
            ' ✅ ตรวจสอบ abort ก่อนเริ่ม
            If abortRequested Then
                _loggingO.AddLine("PRE-TEST ABORTED by user")
                Return New TestResult With {
                .Value = "ABORTED",
                .Status = "ABORTED",
                .Message = "Pre-test aborted by user"
            }
            End If

            Dim allSystemsOk As Boolean = True
            Dim failedSystems As New List(Of String)

            ' =====================================
            ' 1. Initialize Arduino/Relay Control
            ' =====================================
            _loggingO.AddLine("1. Initializing Arduino/Relay Control...")

            ' ✅ ตรวจสอบ abort
            If abortRequested Then GoTo AbortPreTest

            Try
                If Class_Arduino Is Nothing Then
                    Class_Arduino = New Class_Arduino_Comport(Sub(m) _loggingO.AddLine(m))
                    _loggingO.AddLine($"{Class_Arduino.Prefix_String} : Created new Arduino instance")
                Else
                    Class_Arduino.Close()
                    _loggingO.AddLine($"{Class_Arduino.Prefix_String} : Existing Arduino instance found, closing previous connection")
                    Class_Arduino = New Class_Arduino_Comport(Sub(m) _loggingO.AddLine(m))
                    _loggingO.AddLine($"{Class_Arduino.Prefix_String} : Created new Arduino instance")
                End If

                If Not Class_Arduino.Open(sComport_Arduino, 115200) Then
                    Throw New Exception($"{Class_Arduino.Prefix_String} : Failed to open Arduino COM port: {sComport_Arduino}")
                End If

                _loggingO.AddLine($"{Class_Arduino.Prefix_String} : COM port opened successfully (115200 baud)")

                If Not Class_Arduino.RelayAllClear() Then
                    Throw New Exception($"{Class_Arduino.Prefix_String} : Failed to clear all relays")
                End If

                _loggingO.AddLine($"{Class_Arduino.Prefix_String} : All relays cleared successfully")
                _loggingO.AddLine($"{Class_Arduino.Prefix_String} : ✅ Arduino/Relay Control: PASS")

            Catch ex As Exception
                allSystemsOk = False
                failedSystems.Add("Arduino/Relay")
                _loggingO.AddLine($"{Class_Arduino?.Prefix_String} : ❌ Arduino/Relay Control: FAILED - {ex.Message}")
            End Try

            ' =====================================
            ' 2. Initialize VNA
            ' =====================================
            _loggingO.AddLine("2. Initializing VNA...")

            ' ✅ ตรวจสอบ abort
            If abortRequested Then GoTo AbortPreTest

            Try
                Dim vnaResult = Initial_VNA(_loggingO)
                If Not vnaResult.Result Then
                    Throw New Exception($"{sVNA_Info} : VNA initialization failed")
                End If

                _loggingO.AddLine($"{sVNA_Info} : VNA connection established")

                Dim vnaInfoRetry As Integer = 1
                Dim vnaInfoOk As Boolean = False

                While vnaInfoRetry <= 10 AndAlso Not vnaInfoOk
                    ' ✅ ตรวจสอบ abort ใน loop
                    If abortRequested Then GoTo AbortPreTest

                    If Class_VNA_OPEN(_loggingO) Then
                        vnaInfoOk = True
                        _loggingO.AddLine($"{sVNA_Info} : VNA information retrieved successfully")
                    Else
                        _loggingO.AddLine($"{sVNA_Info} : Warning: Failed to get VNA info (Attempt {vnaInfoRetry}/10)")
                        If vnaInfoRetry < 10 Then
                            Delay_Sec(5)
                        End If
                        vnaInfoRetry += 1
                    End If
                End While

                If Not vnaInfoOk Then
                    _loggingO.AddLine($"{sVNA_Info} : Warning: Could not retrieve VNA information after 10 attempts")
                End If

                If Class_VNA IsNot Nothing AndAlso Class_VNA.Connected Then
                    _loggingO.AddLine($"{sVNA_Info} : ✅ VNA: PASS")
                Else
                    Throw New Exception($"{sVNA_Info} : VNA communication verification failed")
                End If

            Catch ex As Exception
                allSystemsOk = False
                failedSystems.Add("VNA")
                _loggingO.AddLine($"{sVNA_Info} : ❌ VNA: FAILED - {ex.Message}")
            End Try

            ' =====================================
            ' 3. Initialize Power Supply 2612B
            ' =====================================
            _loggingO.AddLine("3. Initializing Power Supply 2612B...")

            ' ✅ ตรวจสอบ abort
            If abortRequested Then GoTo AbortPreTest

            Try
                If Not Class_System_Source_2612B_System_Source_Open(_loggingO) Then
                    Throw New Exception($"{s2612B_Info} : PS 2612B initialization failed")
                End If

                _loggingO.AddLine($"{s2612B_Info} : PS 2612B connection established")

                If Class_System_Source_2612B__Get_Information(_loggingO) Then
                    _loggingO.AddLine($"{s2612B_Info} : PS 2612B information retrieved successfully")
                Else
                    _loggingO.AddLine($"{s2612B_Info} : Warning: Could not retrieve PS 2612B information")
                End If

                _loggingO.AddLine($"{s2612B_Info} : ✅ PS 2612B: PASS")

            Catch ex As Exception
                allSystemsOk = False
                failedSystems.Add("PS 2612B")
                _loggingO.AddLine($"{s2612B_Info} : ❌ PS 2612B: FAILED - {ex.Message}")
            End Try

            ' =====================================
            ' 4. Initialize Power Supply UNIT
            ' =====================================
            _loggingO.AddLine("4. Initializing Power Supply UNIT...")

            ' ✅ ตรวจสอบ abort
            If abortRequested Then GoTo AbortPreTest

            Try
                If Not Class_Power_Supply_UNIT_Open(_loggingO) Then
                    Throw New Exception($"{sUnit_Info} : PS UNIT initialization failed")
                End If

                _loggingO.AddLine($"{sUnit_Info} : PS UNIT connection established")

                If Class_Power_Supply_UNIT_Get_Information(_loggingO) Then
                    _loggingO.AddLine($"{sUnit_Info} : PS UNIT information retrieved successfully")
                Else
                    _loggingO.AddLine($"{sUnit_Info} : Warning: Could not retrieve PS UNIT information")
                End If

                _loggingO.AddLine($"{sUnit_Info} : ✅ PS UNIT: PASS")

            Catch ex As Exception
                allSystemsOk = False
                failedSystems.Add("PS UNIT")
                _loggingO.AddLine($"{sUnit_Info} : ❌ PS UNIT: FAILED - {ex.Message}")
            End Try

            ' =====================================
            ' 5. Initialize BOONTON
            ' =====================================
            If abortRequested Then GoTo AbortPreTest
            _loggingO.AddLine("5. Initializing BOONTON Power meter...")

            Try
                BoontonRTP5000.Logger = Sub(msg) _loggingO.AddLine(msg)  ' หรือ Sub(m) debug_rtb.AppendText(m & vbCrLf)
                BoontonRTP5000.EnableLogging = True
                BoontonRTP5000.LogTag = "Boonton"

                ' ตั้ง DLL path (ถือว่า path ถูกต้อง)
                BoontonRTP5000.UseDllFolder(sBoonton_Path)

                Dim sb As New StringBuilder(4096)
                Dim rc = BoontonRTP5000.PwrSnsr_FindResources("|", sb.Capacity, sb)
                BoontonRTP5000.CheckResultCode(rc, "PwrSnsr_FindResources")
                Dim resources = sb.ToString().Split({"|"c}, StringSplitOptions.RemoveEmptyEntries)
                If resources.Length = 0 Then Throw New Exception("No resources found")
                _loggingO.AddLine($"Found {resources(0)} Boonton resources")
                If resources(0).Trim = sBoonton_VISA Then
                    _loggingO.AddLine($"Resource matched: {sBoonton_VISA}")
                End If

                If BoontonRTP5000.devicehandle <> 0 Then
                    Dim rcClose = BoontonRTP5000.PwrSnsr_close(BoontonRTP5000.devicehandle)
                End If

                rc = BoontonRTP5000.PwrSnsr_init(sBoonton_VISA, BoontonRTP5000.devicehandle)
                BoontonRTP5000.CheckResultCode(rc, $"PwrSnsr_init device id = {BoontonRTP5000.devicehandle}")

                rc = BoontonRTP5000.PwrSnsr_SetEnabled(BoontonRTP5000.devicehandle, "CH1", 1)
                BoontonRTP5000.CheckResultCode(rc, $"Setting channel 1 to enabled")

                rc = BoontonRTP5000.PwrSnsr_SetBandwidth(BoontonRTP5000.devicehandle, "CH1", Boonton5000.PwrSnsrBandwidthEnum.PwrSnsrBandwidthHigh)
                BoontonRTP5000.CheckResultCode(rc, $"Setting bandwidth channel 1 to HIGH")
                Dim bandwidth As Boonton5000.PwrSnsrBandwidthEnum
                rc = BoontonRTP5000.PwrSnsr_GetBandwidth(BoontonRTP5000.devicehandle, "CH1", bandwidth)

                BoontonRTP5000.CheckResultCode(rc, $"Read bandwidth channel 1")
                _loggingO.AddLine($"Bandwidth for channel 1 is {bandwidth.ToString()}")
                Dim unit As Boonton5000.PwrSnsrUnitsEnum
                rc = BoontonRTP5000.PwrSnsr_SetUnits(BoontonRTP5000.devicehandle, "CH1", Boonton5000.PwrSnsrUnitsEnum.PwrSnsrUnitsdBm)
                BoontonRTP5000.CheckResultCode(rc, $"Setting channel 1 unit to DBM")

                rc = BoontonRTP5000.PwrSnsr_GetUnits(BoontonRTP5000.devicehandle, "CH1", unit)
                BoontonRTP5000.CheckResultCode(rc, $"Getting channel 1 unit {unit.ToString}")


                rc = BoontonRTP5000.PwrSnsr_SetAverage(BoontonRTP5000.devicehandle, "CH1", 128)
                BoontonRTP5000.CheckResultCode(rc, $"Setting averaging samples for channel 1 to 128")
                Dim sbuf As Integer
                rc = BoontonRTP5000.PwrSnsr_GetAverage(BoontonRTP5000.devicehandle, "CH1", sbuf)
                BoontonRTP5000.CheckResultCode(rc, $"Setting averaging samples for channel 1 to {sbuf}")

                Dim state As Boonton5000.PwrSnsrFilterStateEnum
                rc = BoontonRTP5000.PwrSnsr_GetFilterState(BoontonRTP5000.devicehandle, "CH1", state)
                BoontonRTP5000.CheckResultCode(rc, $"Read filter state AUTO for channel 1")
                _loggingO.AddLine($"Filter state for channel 1 is {state.ToString()}")
                Dim filter_time As Single
                rc = BoontonRTP5000.PwrSnsr_GetFilterTime(BoontonRTP5000.devicehandle, "CH1", filter_time)
                BoontonRTP5000.CheckResultCode(rc, $"Read filter time for channel 1")
                _loggingO.AddLine($"Filter time for channel 1 is {filter_time} seconds")

                rc = BoontonRTP5000.PwrSnsr_SetTermAction(BoontonRTP5000.devicehandle, "CH1", Boonton5000.PwrSnsrTermActionEnum.PwrSnsrTermActionStop)
                BoontonRTP5000.CheckResultCode(rc, $"Setting termination action on channel 1 to STOP")

                Dim term_action As Boonton5000.PwrSnsrTermActionEnum
                rc = BoontonRTP5000.PwrSnsr_GetTermAction(BoontonRTP5000.devicehandle, "CH1", term_action)
                BoontonRTP5000.CheckResultCode(rc, $"Setting termination action on channel 1 to {term_action.ToString}")

                rc = BoontonRTP5000.PwrSnsr_SetTermTime(BoontonRTP5000.devicehandle, "CH1", 3)
                BoontonRTP5000.CheckResultCode(rc, $"Setting termination time on channel 1 to 3 seconds")
                Dim term_time As Single
                rc = BoontonRTP5000.PwrSnsr_GetTermTime(BoontonRTP5000.devicehandle, "CH1", term_time)
                BoontonRTP5000.CheckResultCode(rc, $"Read termination time on channel 1 to {term_time} seconds")

                rc = BoontonRTP5000.PwrSnsr_SetTermCount(BoontonRTP5000.devicehandle, "CH1", 4096.0)
                BoontonRTP5000.CheckResultCode(rc, $"Setting termination count on channel 1 to 4096 seconds")
                Dim term_count As Double
                rc = BoontonRTP5000.PwrSnsr_GetTermCount(BoontonRTP5000.devicehandle, "CH1", term_count)
                BoontonRTP5000.CheckResultCode(rc, $"Read termination count on channel 1 to {term_count} seconds")

                rc = BoontonRTP5000.PwrSnsr_SetGating(BoontonRTP5000.devicehandle, "CH1", Boonton5000.PwrSnsrStatGatingEnum.PwrSnsrStatGatingFreeRun)
                BoontonRTP5000.CheckResultCode(rc, $"Setting gating on channel 1 to FREE RUN")

                rc = BoontonRTP5000.PwrSnsr_SetInitiateContinuous(BoontonRTP5000.devicehandle, 1)
                BoontonRTP5000.CheckResultCode(rc, $"Setting initiate to CONTINUOUS")


                ' ... ใช้งาน ...
            Catch ex As Exception
                _loggingO.AddLine("Error initializing Boonton Power meter: " & ex.Message)
                allSystemsOk = False
                failedSystems.Add("BOONTON")

            Finally
                If BoontonRTP5000.devicehandle = 0 Then
                    Dim rcClose = BoontonRTP5000.PwrSnsr_close(BoontonRTP5000.devicehandle)
                    ' ปกติไม่ throw ตอนปิดเพื่อไม่บัง error แรก
                End If
            End Try
            ' ✅ ตรวจสอบ abort
            If abortRequested Then GoTo AbortPreTest


            If Not sProduct_Select.IndexOf("Calibration") > -1 Then
                _loggingO.AddLine("6. Initializing WTM4K...")
                Try
                    If String.IsNullOrWhiteSpace(WTM_Com) Then
                        _loggingO.AddLine($"{_Comport_WTM4k.Prefix_String} : WTM4K COM not configured - SKIPPED")
                    Else
                        If _Comport_WTM4k Is Nothing Then
                            _Comport_WTM4k = New Class_WTMK_Comport(WTM_Com, 115200, _loggingO)
                            _loggingO.AddLine($"{_Comport_WTM4k.Prefix_String} : Created new WTM4K instance on {WTM_Com}")
                        Else
                            _Comport_WTM4k.Close() ' Disconnect existing connection if any
                            _loggingO.AddLine($"{_Comport_WTM4k.Prefix_String} : Existing WTM4K instance found, disconnecting previous connection")
                        End If


                        If _Comport_WTM4k.Connect() Then
                            _Comport_WTM4k.NoReadEcho = True
                            If Not _Comport_WTM4k.LoginWTM4k_("#") Then
                                Throw New Exception($"{_Comport_WTM4k.Prefix_String} : Failed to login to WTM4K on {WTM_Com}")
                            End If
                            _loggingO.AddLine($"{_Comport_WTM4k.Prefix_String} : WTM4K connected successfully on {WTM_Com}")

                            _loggingO.AddLine($"{_Comport_WTM4k.Prefix_String} : Getting FRU Rfm 1")

                            Dim fruRfm1 = _Comport_WTM4k.GetFRURfm("#")

                            _loggingO.AddLine($"{_Comport_WTM4k.Prefix_String} : Getting FREQUENCY BAND")
                            Dim ret = Convert.ToDouble(_Comport_WTM4k.GetBordBand(fruRfm1))

                            _loggingO.AddLine($"{_Comport_WTM4k.Prefix_String} : WTM4K FREQUENCY BAND: {ret}")

                            _loggingO.AddLine($"{_Comport_WTM4k.Prefix_String} : Checking FREQUENCY BAND with Select Product {sProduct_Select}")
                            Dim boardband = ret.ToString("000")
                            If Not sProduct_Select.EndsWith(boardband) Then
                                Throw New Exception($"{_Comport_WTM4k.Prefix_String} : WTM4K FREQUENCY BAND '{boardband}' does not match selected product '{sProduct_Select}'")
                            Else
                                _loggingO.AddLine($"{_Comport_WTM4k.Prefix_String} : WTM4K FREQUENCY BAND '{boardband}' matches selected product '{sProduct_Select}'")
                            End If

                            _loggingO.AddLine($"{_Comport_WTM4k.Prefix_String} : Go to MODEM")

                            If Not _Comport_WTM4k.GoToModem(">") Then
                                Throw New Exception($"{_Comport_WTM4k.Prefix_String} : Failed to switch WTM4K to MODEM on {WTM_Com}")
                            End If

                            _loggingO.AddLine($"{_Comport_WTM4k.Prefix_String} : RESET HARD")

                            If Not _Comport_WTM4k.ModemResetHard(">") Then
                                Throw New Exception($"{_Comport_WTM4k.Prefix_String} : Failed to reset WTM4K MODEM on {WTM_Com}")
                            End If

                            _loggingO.AddLine($"{_Comport_WTM4k.Prefix_String} : SET PROFILE ID : {profile_set_wtm.PROFILE}")

                            If Not _Comport_WTM4k.ProfileSet(">", profile_set_wtm.BANDWITH, 1, profile_set_wtm.PRBS, profile_set_wtm.PROFILE_SKU) Then
                                Throw New Exception($"{_Comport_WTM4k.Prefix_String} : Failed to set WTM4K PROFILE ID to {profile_set_wtm.PROFILE} on {WTM_Com}")
                            End If

                            If Not _Comport_WTM4k.TxMute(">", True) Then
                                Throw New Exception($"{_Comport_WTM4k.Prefix_String} : Failed to set WTM4K TX MUTE ON")
                            End If

                            _loggingO.AddLine($"{_Comport_WTM4k.Prefix_String} : ✅ WTM4K: PASS")
                        Else
                            Throw New Exception($"{_Comport_WTM4k.Prefix_String} : Failed to connect to WTM4K on {WTM_Com}")
                        End If
                    End If



                Catch ex As Exception
                    ' WTM4K is optional, so don't fail the entire test
                    allSystemsOk = False
                    failedSystems.Add("WTM4K")
                    _loggingO.AddLine($"{_Comport_WTM4k.Prefix_String} : ❌ WTM4K: FAILED - {ex.Message}")
                End Try
            End If

            If abortRequested Then GoTo AbortPreTest

            Try
                _loggingO.AddLine("7. Validation the ATS Calibration...")
                Dim section = Main_Section & " " & sProduct_Select
                Dim sATS_CAL_PATH = Class_InI.ReadCfgFile(section, "ATS_Cal_Path")
                Dim sATS_CAL_LAST_FILE = GetLatestWorkingLogPaths(sATS_CAL_PATH, ".csv")
                Dim sATS_CAL_PATH_FILE = Path.Combine(sATS_CAL_PATH, sATS_CAL_LAST_FILE(0))
                Dim periodConfig = Class_InI.ReadCfgFile(Main_Section, "ATS Calibration Period Time")


                If IsCalibrationExpired(sATS_CAL_PATH_FILE, periodConfig) Then
                    Throw New Exception($"Calibration expired! Please recalibrate.")

                End If
            Catch ex As Exception
                allSystemsOk = False
                failedSystems.Add("ATS Calibration")
                _loggingO.AddLine($"{ex.Message}")
            End Try


            ' =====================================
            ' System Status Summary
            ' =====================================
            _loggingO.AddLine("System Status Summary...")

            If allSystemsOk Then
                _loggingO.AddLine("   ✅ All critical systems initialized successfully")
            Else
                _loggingO.AddLine($"   ❌ Failed systems: {String.Join(", ", failedSystems)}")
            End If

            _loggingO.AddLine("==============================================")
            _loggingO.AddLine($"PRE-TEST END - {If(allSystemsOk, "PASS", "FAIL")}")
            _loggingO.AddLine("==============================================")

            ' Return result
            If allSystemsOk Then
                Return New TestResult With {
                .Value = "P",
                .Status = "",
                .Message = ""
            }
            Else
                Return New TestResult With {
                .Value = "F",
                .Status = "F",
                .Message = $"Failed: {String.Join(", ", failedSystems)}"
            }
            End If

        Catch ex As Exception
            ' Global error handler
            _loggingO.AddLine($"❌ CRITICAL ERROR: {ex.Message}")
            _loggingO.AddLine($"   Stack Trace: {ex.StackTrace}")

            ' Retry logic
            If retryCount < MAX_RETRIES AndAlso Not abortRequested Then
                retryCount += 1
                _loggingO.AddLine("==============================================")
                _loggingO.AddLine($"RETRYING PRE-TEST... Attempt {retryCount}/{MAX_RETRIES}")
                _loggingO.AddLine("==============================================")
                Thread.Sleep(1000)
                GoTo RetryTest
            Else
                _loggingO.AddLine("==============================================")
                _loggingO.AddLine($"PRE-TEST FAILED after {MAX_RETRIES} retries")
                _loggingO.AddLine("==============================================")

                Return New TestResult With {
                .Value = "ERROR",
                .Status = "ERROR",
                .Message = $"Critical error after {MAX_RETRIES} retries: {ex.Message}"
            }
            End If
        End Try

        ' ✅ Abort handling
AbortPreTest:
        _loggingO.AddLine("==============================================")
        _loggingO.AddLine("PRE-TEST ABORTED BY USER")
        _loggingO.AddLine("==============================================")
        Return New TestResult With {
        .Value = "ABORTED",
        .Status = "ABORTED",
        .Message = "Pre-test aborted by user"
    }
    End Function


    Private Function Initial_Boonton_PowerSensor() As Boolean
        Try
            ' Initialize Boonton using existing classes
            ' This would connect to Boonton Power Sensor
            ' Return success status
            Return True ' Simulate success for now
        Catch
            Return False
        End Try
    End Function

    Private Function ExecuteVNAMeasurement(stepName As String, description As String) As TestResult
        Try
            ' ✅ Check if VNA data is cached
            _loggingO.AddLine("")
            _loggingO.AddLine("")
            _loggingO.AddLine("==============================================")
            _loggingO.AddLine($"{stepName} {description} START")
            _loggingO.AddLine("==============================================")
            _loggingO.AddLine("")
            _loggingO.AddLine("")
            If vnaDataCache.ContainsKey(stepName) Then
                Dim cachedValue = vnaDataCache(stepName)

                _loggingO.AddLine($"Retrieved cached VNA data for {stepName}: {cachedValue}")
                _loggingO.AddLine("")
                _loggingO.AddLine("")
                _loggingO.AddLine("==============================================")
                _loggingO.AddLine($"{stepName} {description} END")
                _loggingO.AddLine("==============================================")
                _loggingO.AddLine("")
                _loggingO.AddLine("")
                Return New TestResult With {.Value = cachedValue, .Status = "", .Message = ""}
            Else
                ' ✅ VNA data not available - อาจจะต้อง run VNA_STEP() ก่อน
                _loggingO.AddLine($"No cached VNA data for {stepName} - running VNA measurement")
                _loggingO.AddLine("")
                _loggingO.AddLine("")
                _loggingO.AddLine("==============================================")
                _loggingO.AddLine($"{stepName} {description} END")
                _loggingO.AddLine("==============================================")
                _loggingO.AddLine("")
                _loggingO.AddLine("")
                ' อาจจะเรียก VNA_STEP() หรือ return error
                Return New TestResult With {.Value = "N/A", .Status = "ERROR", .Message = "VNA data not available - run VNA measurement first"}
            End If
        Catch ex As Exception
            _loggingO.AddLine("")
            _loggingO.AddLine("")
            _loggingO.AddLine("==============================================")
            _loggingO.AddLine($"{stepName} {description} END")
            _loggingO.AddLine("==============================================")
            _loggingO.AddLine("")
            _loggingO.AddLine("")
            Return New TestResult With {.Value = "ERROR", .Status = "ERROR", .Message = ex.Message}
        End Try
    End Function

    Public Function ExecuteBiasPA(stepName As String, description As String, Optional logger As Logger = Nothing) As TestResult

        Dim ok = True
        Dim result As TestResult
        Dim iRetry = 0

        Dim ThrowIfFalse As Action(Of Boolean, String, String) =
    Sub(cond As Boolean, msg_fail As String, msg_true As String)
        If Not cond Then
            Throw New ApplicationException(msg_fail)
        Else
            logger.AddLine(msg_true)
        End If
    End Sub

        If logger Is Nothing Then
            logger = _loggingO
        End If

        Try
            logger.AddLine("")
            logger.AddLine("")
            logger.AddLine("==============================================")
            logger.AddLine($"{stepName} {description} START")
            logger.AddLine("==============================================")
            logger.AddLine("")
            logger.AddLine("")

            ' === Configuration Reading ===
            Dim section = Main_Section & " " & sProduct_Select
            Dim VGG_Initial = Class_InI.ReadCfgFile(Main_Section, "Set_Initial_VGG")

            ' Channel A Configuration
            Dim A_Set_VDD_Str = Class_InI.ReadCfgFile(section, "A_Set_VDD")
            Dim A_Limit_VDD_Str = Class_InI.ReadCfgFile(section, "A_Limit_VDD")
            Dim A_Limit_IDQ_Str = Class_InI.ReadCfgFile(section, "A_Limit_IDQ")
            Dim A_Set_VGG_Str = Class_InI.ReadCfgFile(section, "A_Set_VGG")

            ' Channel B Configuration
            Dim B_Set_VDD_Str = Class_InI.ReadCfgFile(section, "B_Set_VDD")
            Dim B_Limit_VDD_Str = Class_InI.ReadCfgFile(section, "B_Limit_VDD")
            Dim B_Limit_IDQ_Str = Class_InI.ReadCfgFile(section, "B_Limit_IDQ")
            Dim B_Set_VGG_Str = Class_InI.ReadCfgFile(section, "B_Set_VGG")

            Dim Step_Setting_Adjust_Str = Class_InI.ReadCfgFile(Main_Section, "Step Adjust VGG")

            ' **NEW: Read settling time configuration**
            Dim Settling_Time_Ms As Integer = 500 ' Default 500ms
            Dim settlingCfg = Class_InI.ReadCfgFile(Main_Section, "IDQ_Settling_Time_Ms")
            If Not String.IsNullOrEmpty(settlingCfg) Then
                Integer.TryParse(settlingCfg, Settling_Time_Ms)
            End If

            ' === Parse step configuration ===
            Dim stepmin As Double
            Dim stepmax As Double

            If ExtractVGGStepConfig(Step_Setting_Adjust_Str, stepmin, stepmax) Then
                logger.AddLine($"Step VGG Setup: {stepmin}V to {stepmax}V")
            Else
                logger.AddLine("Failed to parse VGG config")
                ' Default values
                stepmin = 0.001
                stepmax = 0.1
            End If

            ' === Channel A Parameter Extraction ===
            Dim VDD1_V As Double, VDD1_I As Double, VDD1_Delay As Integer
            If ExtractSetVDD(A_Set_VDD_Str, VDD1_V, VDD1_I, VDD1_Delay) Then
                logger.AddLine($"VDD1 Setup: {VDD1_V}V @ {VDD1_I}mA for {VDD1_Delay}ms")
            Else
                logger.AddLine("Failed to parse VDD1 config")
            End If

            Dim VDD_limitName1 As String, VDD_limitUnit1 As String
            Dim VDD_limitTarget1 As String, VDD_limitTolerance1 As Double
            If ExtractLimit(A_Limit_VDD_Str, VDD_limitName1, VDD_limitTarget1, VDD_limitTolerance1, VDD_limitUnit1) Then
                logger.AddLine($"VDD1 Limit: {VDD_limitName1} = {VDD_limitTarget1}±{VDD_limitTolerance1} {VDD_limitUnit1}")
            End If

            Dim IDQ1_limitName1 As String, IDQ1_limitUnit1 As String
            Dim IDQ1_limitTarget1 As String, IDQ1_limitTolerance1 As Double
            If ExtractLimit(A_Limit_IDQ_Str, IDQ1_limitName1, IDQ1_limitTarget1, IDQ1_limitTolerance1, IDQ1_limitUnit1) Then
                logger.AddLine($"IDQ1 Limit: {IDQ1_limitName1} = {IDQ1_limitTarget1}±{IDQ1_limitTolerance1} {IDQ1_limitUnit1}")
            End If

            Dim VGG1_Start As Double, VGG1_Stop As Double, VGG1_Current As Double, VGG1_Delay As Integer
            If ExtractSetVGG(A_Set_VGG_Str, VGG1_Start, VGG1_Stop, VGG1_Current, VGG1_Delay) Then
                logger.AddLine($"VGG1 Setup: {VGG1_Start}V / {VGG1_Stop}V @ {VGG1_Current}mA for {VGG1_Delay}ms")
            End If

            ' === Channel B Parameter Extraction ===
            Dim VDD2_V As Double, VDD2_I As Double, VDD2_Delay As Integer
            If ExtractSetVDD(B_Set_VDD_Str, VDD2_V, VDD2_I, VDD2_Delay) Then
                logger.AddLine($"VDD2 Setup: {VDD2_V}V @ {VDD2_I}mA for {VDD2_Delay}ms")
            Else
                logger.AddLine("Failed to parse VDD2 config")
            End If

            Dim VDD_limitName2 As String, VDD_limitUnit2 As String
            Dim VDD_limitTarget2 As String, VDD_limitTolerance2 As Double
            If ExtractLimit(B_Limit_VDD_Str, VDD_limitName2, VDD_limitTarget2, VDD_limitTolerance2, VDD_limitUnit2) Then
                logger.AddLine($"VDD2 Limit: {VDD_limitName2} = {VDD_limitTarget2}±{VDD_limitTolerance2} {VDD_limitUnit2}")
            End If

            Dim IDQ2_limitName2 As String, IDQ2_limitUnit2 As String
            Dim IDQ2_limitTarget2 As String, IDQ2_limitTolerance2 As Double
            If ExtractLimit(B_Limit_IDQ_Str, IDQ2_limitName2, IDQ2_limitTarget2, IDQ2_limitTolerance2, IDQ2_limitUnit2) Then
                logger.AddLine($"IDQ2 Limit: {IDQ2_limitName2} = {IDQ2_limitTarget2}±{IDQ2_limitTolerance2} {IDQ2_limitUnit2}")
            End If

            Dim VGG2_Start As Double, VGG2_Stop As Double, VGG2_Current As Double, VGG2_Delay As Integer
            If ExtractSetVGG(B_Set_VGG_Str, VGG2_Start, VGG2_Stop, VGG2_Current, VGG2_Delay) Then
                logger.AddLine($"VGG2 Setup: {VGG2_Start}V / {VGG2_Stop}V @ {VGG2_Current}mA for {VGG2_Delay}ms")
            End If

            ' === Initial VGG Setup ===
            logger.AddLine($"{s2612B_Info} : Set VGG1 Initial ({VGG_Initial}Vdc {VGG1_Current}mA)")
            ThrowIfFalse(Set_Source_Supply("A", VGG_Initial, Set_Limit_Voltage(VGG_Initial), VGG1_Current, Set_Limit_Current(VGG1_Current), "I", logger),
                "Set VGG1 Initial Failed", "Set VGG1 Initial Success")

            logger.AddLine($"{s2612B_Info} : Set VGG2 Initial ({VGG_Initial}Vdc {VGG2_Current}mA)")
            ThrowIfFalse(Set_Source_Supply("B", VGG_Initial, Set_Limit_Voltage(VGG_Initial), VGG2_Current, Set_Limit_Current(VGG2_Current), "I", logger),
                "Set VGG2 Initial Failed", "Set VGG2 Initial Success")

            ' === VDD Setup Channel 1 ===
            logger.AddLine($"{sUnit_Info} : Set VDD1 ({VDD1_V}Vdc {VDD1_I}mA)")
            ThrowIfFalse(Class_Power_Supply_UNIT.Command_Set_Volt(VDD1_V, "CH1"), "Set VDD1 Volt Failed", "Set VDD1 Volt Success")
            ThrowIfFalse(Class_Power_Supply_UNIT.Command_Set_Current((VDD1_I / 1000), "CH1"), "Set VDD1 Current Failed", "Set VDD1 Current Success")
            ThrowIfFalse(Class_Power_Supply_UNIT.Command_Set_Volt_Limit(Set_Limit_Voltage(VDD1_V), "CH1"), "Set VDD1 limit Volt Failed", "Set VDD1 limit Volt Success")
            ThrowIfFalse(Class_Power_Supply_UNIT.Command_Set_Current_Limit(Set_Limit_Current((VDD1_I / 1000)), "CH1"), "Set VDD1 limit Current Failed", "Set VDD1 limit Current Success")

            ' === VDD Setup Channel 2 ===
            logger.AddLine($"{sUnit_Info} : Set VDD2 ({VDD2_V}Vdc {VDD2_I}mA)")
            ThrowIfFalse(Class_Power_Supply_UNIT.Command_Set_Volt(VDD2_V, "CH2"), "Set VDD2 Volt Failed", "Set VDD2 Volt Success")
            ThrowIfFalse(Class_Power_Supply_UNIT.Command_Set_Current((VDD2_I / 1000), "CH2"), "Set VDD2 Current Failed", "Set VDD2 Current Success")
            ThrowIfFalse(Class_Power_Supply_UNIT.Command_Set_Volt_Limit(Set_Limit_Voltage(VDD2_V), "CH2"), "Set VDD2 limit Volt Failed", "Set VDD2 limit Volt Success")
            ThrowIfFalse(Class_Power_Supply_UNIT.Command_Set_Current_Limit(Set_Limit_Current((VDD2_I / 1000)), "CH2"), "Set VDD2 limit Current Failed", "Set VDD2 limit Current Success")

            ' === Enable Outputs and Initial Delay ===
            logger.AddLine($"{s2612B_Info} : Turn on CH1 and CH2 and delay 5 second.")
            ThrowIfFalse(Class_System_Source_2612B.Command_Output_Enable_Disable("A", True),
                $"{s2612B_Info} : Turn on CH1 Failed {Class_System_Source_2612B.Error_MSG}",
                $"{s2612B_Info} : Turn on CH1 Success")
            ThrowIfFalse(Class_System_Source_2612B.Command_Output_Enable_Disable("B", True),
                $"{s2612B_Info} : Turn on CH2 Failed {Class_System_Source_2612B.Error_MSG}",
                $"{s2612B_Info} : Turn on CH2 Success")
            Delay_mSec(5000)

            logger.AddLine($"{sUnit_Info} : Turn on CH1 and CH2 and delay 5 second.")
            ThrowIfFalse(Class_Power_Supply_UNIT.Command_Output_Enable_Disable(True),
                $"{sUnit_Info} : Turn on CH1 and CH2 Failed {Class_Power_Supply_UNIT.Error_MSG}",
                $"{sUnit_Info} : Turn on CH1 and CH2 Success")
            Delay_mSec(5000)

            ' === IDQ1 Bias with PID and Resolution Control ===
            logger.AddLine($"{s2612B_Info} : START BIAS IDQ1 with PID Control (Resolution: {stepmin}V-{stepmax}V)")

            Dim finalVGG1 As Double = 0
            Dim finalIDQ1 As Double = 0
            Dim minIDQ1 As Double = CDbl(IDQ1_limitTarget1) - IDQ1_limitTolerance1
            Dim maxIDQ1 As Double = CDbl(IDQ1_limitTarget1) + IDQ1_limitTolerance1


            Dim addjust_idq1 = AdjustVGGAdaptiveStep("A", CDbl(IDQ1_limitTarget1), minIDQ1, maxIDQ1,
                                     VGG1_Start, VGG1_Stop, VGG1_Current,
                                     stepmin, stepmax,        ' ส่งค่า resolution
                                     300, 200,              ' timeout, settling delay
                                     finalVGG1, finalIDQ1, logger)

            logger.AddLine($"{s2612B_Info} : IDQ1 Result: VGG={finalVGG1:F4}V, IDQ={finalIDQ1:F3}mA")

            ' === IDQ2 Bias with PID and Resolution Control ===
            logger.AddLine($"{s2612B_Info} : START BIAS IDQ2 with PID Control (Resolution: {stepmin}V-{stepmax}V)")

            Dim finalVGG2 As Double = 0
            Dim finalIDQ2 As Double = 0
            Dim minIDQ2 As Double = CDbl(IDQ2_limitTarget2) - IDQ2_limitTolerance2
            Dim maxIDQ2 As Double = CDbl(IDQ2_limitTarget2) + IDQ2_limitTolerance2


            Dim addjust_idq2 = AdjustVGGAdaptiveStep("B", CDbl(IDQ2_limitTarget2), minIDQ2, maxIDQ2,
                                     VGG2_Start, VGG2_Stop, VGG2_Current,
                                     stepmin, stepmax,        ' ส่งค่า resolution
                                     300, 200,              ' timeout, settling delay
                                     finalVGG2, finalIDQ2, logger)

            logger.AddLine($"{s2612B_Info} : IDQ2 Result: VGG={finalVGG2:F4}V, IDQ={finalIDQ2:F3}mA")



            If addjust_idq1 And addjust_idq2 Then
                ok = True
            Else
                ok = False
            End If

END_TEST:
            logger.AddLine("")
            logger.AddLine("")
            logger.AddLine("==============================================")
            logger.AddLine($"{stepName} {description} END")
            logger.AddLine("==============================================")
            logger.AddLine("")
            logger.AddLine("")

            If ok Then
                logger.AddLine("BIAS PA setup completed successfully")
                Return New TestResult With {.Value = "P", .Status = "P", .Message = ""}
            Else
                logger.AddLine("BIAS PA setup failed")
                Return New TestResult With {.Value = "F", .Status = "F", .Message = "BIAS-PA Failed"}
            End If

        Catch ex As Exception
            logger.AddLine($"{stepName} {description} Error: {ex.Message}")
            logger.AddLine("")
            logger.AddLine("")
            logger.AddLine("==============================================")
            logger.AddLine($"{stepName} {description} END")
            logger.AddLine("==============================================")
            logger.AddLine("")
            logger.AddLine("")
            Return New TestResult With {.Value = "ERROR", .Status = "ERROR", .Message = $"{ex.Message}"}
        End Try

    End Function

    Public Function ExecuteATSCal(stepName As String, description As String, Optional logger As Logger = Nothing) As TestResult
        If logger Is Nothing Then logger = _loggingO

        logger.AddLine("==============================================")
        logger.AddLine("ATS CALIBRATION START")
        logger.AddLine("==============================================")

        Dim ok As Boolean = False
        Dim ThrowIfFalse As Action(Of Boolean, String, String) =
        Sub(cond As Boolean, msg_fail As String, msg_true As String)
            If Not cond Then
                Throw New ApplicationException($"{sVNA_Info}: {msg_fail}")
            Else
                logger.AddLine($"{sVNA_Info}: {msg_true}")
            End If
        End Sub
        Dim selectedProfile As String = ""
        Dim dlg As New ATSCalibrationSelectForm()
        If dlg.ShowDialog() = DialogResult.OK Then
            selectedProfile = dlg.SelectedProfile
            MessageBox.Show("Selected: " & selectedProfile)
            ' ใช้ค่า selectedProfile ต่อไป
        Else
            MessageBox.Show("No profile selected. Operation cancelled.")
            Return New TestResult With {.Value = "ABORT", .Status = "", .Message = "Operation aborted by user."}
        End If

        Dim sMainSection = Main_Section & " " & sProduct_Select & " " & selectedProfile
        Dim sWindow As String = "1"
        Dim sWindowMeasurenames As New List(Of String)
        Dim markerFreqs As New List(Of Double)
        Dim markerYValues As New List(Of VNA_MarkerValue)
        Dim stepMappings As New Dictionary(Of String, String)

        Dim sVNA_CAL_NAME = Class_InI.ReadCfgFile(sMainSection, "VNA_Cal_Name")
        Dim sVNA_CAL_PATH = Class_InI.ReadCfgFile(sMainSection, "VNA_Cal_Path")
        Dim sVNA_CAL_LAST_FILE = GetLatestWorkingLogPaths(sVNA_CAL_PATH, ".cal")
        Dim sVNA_CAL_PATH_FILE = Path.Combine(sVNA_CAL_PATH, sVNA_CAL_LAST_FILE(0))

        Dim sXFreqValue As String() = Nothing
        Dim exportData As New Dictionary(Of String, String)
        Dim sFreqString As String = ""
        Dim filename As String = $""

        Try

            ' อ่านค่ามาตรฐานและสร้าง List ชื่อ Measurement
            Dim sBuf = Class_InI.ReadCfgFile(sMainSection, "VNA_Measurement").Trim()
            Dim sMeasurements As String() = If(String.IsNullOrWhiteSpace(sBuf), Array.Empty(Of String)(), sBuf.Split(","c))
            sWindowMeasurenames.Clear()
            For Each smea In sMeasurements
                sWindowMeasurenames.Add($"CH{sWindow}_{smea}")
            Next

            ' อ่านค่า Frequency Start, Stop และ Step
            Dim FreqStart = ParseFrequency(Class_InI.ReadCfgFile(sMainSection, "VNA_Fmin").Trim())
            Dim FreqStop = ParseFrequency(Class_InI.ReadCfgFile(sMainSection, "VNA_Fmax").Trim())
            Dim FreqStep = ParseFrequency(Class_InI.ReadCfgFile(sMainSection, "VNA_Fstep").Trim())

            logger.AddLine($"VNA Frequency Start: {FreqStart} Hz, Stop: {FreqStop} Hz, Step: {FreqStep} Hz")
            logger.AddLine($"Calibration folder: {sVNA_CAL_PATH}")
            logger.AddLine($"Calibration name: {sVNA_CAL_NAME}")
            logger.AddLine($"Calibration file: {sVNA_CAL_PATH_FILE}")

            ' เริ่มกระบวนการ Setup VNA
            ThrowIfFalse(Class_VNA_Preset(), "VNA Preset Failed", "VNA Preset Success")
            ThrowIfFalse(Class_VNA_Create_Window(sWindow, True), "VNA Create Window Failed", "VNA Create Window Success")

            Dim i As Integer = 1
            For Each smea In sMeasurements
                Dim sWindowMeasurename = $"CH{sWindow}_{smea}"
                ThrowIfFalse(Class_VNA_Create_Measurement_Name(smea, i, sWindowMeasurename),
                         $"Create Measurement {sWindowMeasurename} Failed",
                         $"Create Measurement {sWindowMeasurename} Success")
                i += 1
            Next

            logger.AddLine("Deleting all calibration sets...")
            ThrowIfFalse(Class_VNA_CSET_DELETE_ALL(), "Delete All CalSet Failed", "Delete All CalSet Success")
            logger.AddLine("Restoring calibration file...")
            ThrowIfFalse(Class_VNA_CSET_LOAD(sVNA_CAL_PATH_FILE), $"Restore CalSet {sVNA_CAL_PATH_FILE} Failed", $"Restore CalSet {sVNA_CAL_PATH_FILE} Success")
            ThrowIfFalse(Class_VNA_CSET_CAL_ACTIVE(sVNA_CAL_NAME, True), $"Activate CalSet {sVNA_CAL_NAME} Failed", $"Activate CalSet {sVNA_CAL_NAME} Success")

            Dim sResultGPIB As String = ""
            ThrowIfFalse(Class_VNA_Query($"SENS:CORR:CSET:ACT? name", sResultGPIB), "VNA Query Failed", $"VNA Query Success : {sResultGPIB.Trim()}")

            Delay_mSec(2000)

            ' ตั้งค่า Frequency ของ VNA
            ThrowIfFalse(Class_VNA_Set_Frequency_Start(FreqStart), "Set Frequency Start Failed", $"Set Frequency Start {FreqStart} Success")
            ThrowIfFalse(Class_VNA_Set_Frequency_Stop(FreqStop), "Set Frequency Stop Failed", $"Set Frequency Stop {FreqStop} Success")
            ThrowIfFalse(Class_VNA_Set_Frequency_Step(FreqStep), "Set Frequency Step Failed", $"Set Frequency Step {FreqStep} Success")

            ' ตรวจสอบข้อมูล Frequency
            For i = 0 To 2
                sResultGPIB = ""
                ThrowIfFalse(Class_VNA_Query($"CALC{sWindow}:MEASURE1:X:VALUES?", sResultGPIB), "VNA Query Failed", "VNA Query Success")
                If Not String.IsNullOrEmpty(sResultGPIB) Then
                    sXFreqValue = sResultGPIB.Split(","c)
                    If FreqStop = Convert.ToDouble(sXFreqValue.Last().Trim()) Then
                        logger.AddLine($"Frequency validation passed on attempt {i + 1}")
                        sFreqString = String.Join(",", sXFreqValue.Select(Function(f) f.Trim()))
                        logger.AddLine($"Frequency data collected for export ({sXFreqValue.Length} points): {sFreqString}")
                        Exit For
                    Else
                        logger.AddLine($"Frequency validation failed on attempt {i + 1}")
                        If i = 2 Then Continue For
                    End If
                Else
                    Continue For
                End If
            Next

            ' Trigger measurement
            ThrowIfFalse(Class_VNA_Trigger(VNA_Trigger.sCONTinuous), "VNA Trigger Continuous Failed", "VNA Trigger Continuous Success")
            Delay_mSec(2000)
            ThrowIfFalse(Class_VNA_Trigger(VNA_Trigger.sSingle), "VNA Trigger Single Failed", "VNA Trigger Single Success")

            Dim sCal_Type As New List(Of String) From {"ADAPTOR_FEMALE1", "ADAPTOR_FEMALE2", "OUTPUT", "INPUT", "COUPLER"}
            Dim ats_cal_path_history = Class_InI.ReadCfgFile(sMainSection, "ATS_Cal_Path_History")
            Dim ats_path = Class_InI.ReadCfgFile(sMainSection, "ATS_Cal_Path")

            Class_tools_T.Root_Create_Root(ats_path)

            Class_tools_T.Root_Create_Root(ats_cal_path_history)
            Dim timestamp As String = DateTime.Now.ToString("yyyyMMdd_HHmmss")
            Dim fullPath As String = ""

            ' วนเก็บข้อมูลแต่ละชนิด calibration
            For Each caltype In sCal_Type
                ThrowIfFalse(Class_VNA_Trigger(VNA_Trigger.sCONTinuous), "VNA Trigger Continuous Failed", "VNA Trigger Continuous Success")
                logger.AddLine("==============================================")
                logger.AddLine($"SHOW PICTURE FOR CAL {caltype} PATH")
                logger.AddLine("==============================================")
                MsgBox($"Please connect the {caltype} calibration standard and click OK to continue.", MessageBoxButtons.OK, "Calibration Step")
                exportData(caltype) = ""

                Dim sFilename = selectedProfile & "_ATS_CAL_" & caltype & ".csv"
                fullPath = Path.Combine(ats_cal_path_history, "ATS_CAL_" & timestamp, sFilename)
                Dim ats_main_path = Path.Combine(ats_path, sFilename)
                Directory.CreateDirectory(Path.GetDirectoryName(fullPath))
                ThrowIfFalse(Class_VNA_Export_Data(VNA_File_Tap.Corrected, fullPath, VNA_File_TYPE.CSV, VNA_File_SCOPE.Displayed, VNA_File_FORMAT.Displayed, -1),
                    $"Export {fullPath} Data to VNA Failed", $"Export {fullPath} Data to VNA Success")

                ' คัดลอกไฟล์ไปยังโฟลเดอร์เป้าหมาย
                If Class_tools_T.File_Copy(fullPath, ats_main_path) Then
                    logger.AddLine($"Copy file to {ats_main_path} Success")
                Else
                    logger.AddLine($"Copy file to {ats_main_path} Failed")
                End If
            Next


            Dim data As New Dictionary(Of String, Dictionary(Of String, Double))


            For Each freq In sXFreqValue
                data.Add(freq, New Dictionary(Of String, Double))
                For Each caltype In sCal_Type
                    data(freq)(caltype) = 0.0
                    Dim sFilename = selectedProfile & "_ATS_CAL_" & caltype & ".csv"
                    fullPath = Path.Combine(ats_cal_path_history, "ATS_CAL_" & timestamp, sFilename)

                    Dim result = ExtractDataByFreq(fullPath, Convert.ToDouble(freq))
                    If result.HasValue Then
                        data(freq)(caltype) = result.Value.Value
                        logger.AddLine("Cal Type: " & caltype & " Freq: " & result.Value.Key & ", Value: " & result.Value.Value)
                    Else
                        logger.AddLine("Freq not found")
                    End If
                Next
            Next

            ' สร้าง List สำหรับเก็บค่าที่คำนวณแล้ว
            Dim outputValues As New List(Of String)
            Dim inputValues As New List(Of String)
            Dim couplerValues As New List(Of String)

            For Each freq In sXFreqValue
                Dim adap1 = data(freq)("ADAPTOR_FEMALE1")
                Dim adap2 = data(freq)("ADAPTOR_FEMALE2")
                Dim output = data(freq)("OUTPUT") - (adap1 + adap2)
                Dim input = data(freq)("INPUT") - (adap1 + adap2)
                Dim coupler = data(freq)("COUPLER") - (adap1 + adap2)

                outputValues.Add(output.ToString())
                inputValues.Add(input.ToString())
                couplerValues.Add(coupler.ToString())

                logger.AddLine($"Freq: {freq}, OUTPUT: {output}, INPUT: {input}, COUPLER: {coupler}")
            Next

            ' สร้าง Dictionary สำหรับ export
            exportData.Clear()
            exportData("OUTPUT") = String.Join(",", outputValues)
            exportData("INPUT") = String.Join(",", inputValues)
            exportData("COUPLER") = String.Join(",", couplerValues)


            '' Export CSV หลังคำนวณ
            filename = selectedProfile & "_ATS_CAL.csv"
            fullPath = Path.Combine(ats_cal_path_history, $"ATS_CAL_{timestamp}", filename)

            If exportData.Count > 0 AndAlso Not String.IsNullOrEmpty(sFreqString) Then
                Dim exportResult As Boolean = ExportATSCalToCSV(sFreqString, exportData, sProduct_Select, fullPath)
                logger.AddLine(If(exportResult, "Data exported to CSV successfully", "Failed to export data to CSV"))
            Else
                logger.AddLine("No data available for CSV export")
            End If

            '' คัดลอกไฟล์ไปยังโฟลเดอร์เป้าหมาย

            Dim new_full_name = Path.Combine(ats_path, filename)

            Directory.CreateDirectory(Path.GetDirectoryName(new_full_name))

            If Class_tools_T.File_Copy(fullPath, new_full_name) Then
                logger.AddLine($"Copy file to {new_full_name} Success")
            Else
                logger.AddLine($"Copy file to {new_full_name} Failed")
            End If

            ok = True

        Catch ex As Exception
            logger.AddLine($"ERROR - {ex.Message}")
            MarkVNAStepsAsError(stepMappings, ex.Message)
            ok = False
        Finally
            Try
                Class_VNA_Trigger(VNA_Trigger.sHOLD)
            Catch
                ' ไม่ต้องทำอะไรเพิ่ม
            End Try
        End Try

        logger.AddLine("==============================================")
        logger.AddLine("ATS CALIBRATION END")
        logger.AddLine("==============================================")

        Return If(ok, New TestResult With {.Value = "P", .Status = "", .Message = ""}, New TestResult With {.Value = "F", .Status = "", .Message = ""})
    End Function

    Public Function ExecuteBiasPA_Normal_State(stepName As String, description As String, Optional logger As Logger = Nothing) As TestResult
        Dim ok = True
        Dim result As TestResult
        Dim iRetry = 0

        Dim ThrowIfFalse As Action(Of Boolean, String, String) =
        Sub(cond As Boolean, msg_fail As String, msg_true As String)
            If Not cond Then
                Throw New ApplicationException(msg_fail)
            Else
                logger.AddLine(msg_true)
            End If
        End Sub

        If logger Is Nothing Then
            logger = _loggingO
        End If

        Try
            logger.AddLine("")
            logger.AddLine("")
            logger.AddLine("==============================================")
            logger.AddLine("BIAS-PA NORMAL START")
            logger.AddLine("==============================================")
            logger.AddLine("")
            logger.AddLine("")

            Dim success = Set_Normal_State_VGG(-4, -0.05, 200, 0.001, -4, 0.001, -4, logger)

            If success Then
                ok = True
            Else
                ok = False
            End If

END_TEST:
            logger.AddLine("")
            logger.AddLine("")
            logger.AddLine("==============================================")
            logger.AddLine("BIAS-PA END")
            logger.AddLine("==============================================")
            logger.AddLine("")
            logger.AddLine("")

            If ok Then
                logger.AddLine("BIAS PA setup normally completed successfully")
                Return New TestResult With {.Value = "P", .Status = "P", .Message = ""}
            Else
                logger.AddLine("BIAS PA setup normally failed")
                Return New TestResult With {.Value = "F", .Status = "F", .Message = "BIAS-PA NORMAL Failed"}
            End If

        Catch ex As Exception
            logger.AddLine($"BIAS PA NORMAL Error: {ex.Message}")
            logger.AddLine("")
            logger.AddLine("")
            logger.AddLine("==============================================")
            logger.AddLine("BIAS-PA NORMAL END")
            logger.AddLine("==============================================")
            logger.AddLine("")
            logger.AddLine("")
            Return New TestResult With {.Value = "ERROR", .Status = "ERROR", .Message = $"{ex.Message}"}
        End Try
    End Function

    Private Function ExecuteGeneralTest(stepName As String, description As String) As TestResult
        ' ✅ Default behavior สำหรับ unknown tests
        Return New TestResult With {.Value = "P", .Status = "", .Message = ""}
    End Function

    Private Function ExecuteLSGain(stepName As String, description As String, Optional logger As Logger = Nothing) As TestResult
        Dim ok = True
        Dim result As TestResult
        Dim iRetry = 0

        Dim ThrowIfFalse As Action(Of Boolean, String, String) =
        Sub(cond As Boolean, msg_fail As String, msg_true As String)
            If Not cond Then
                Throw New ApplicationException(msg_fail)
            Else
                _loggingO.AddLine(msg_true)
            End If
        End Sub

        If logger Is Nothing Then
            logger = _loggingO
        End If

        Try
            logger.AddLine("")
            logger.AddLine("")
            logger.AddLine("==============================================")
            logger.AddLine($"{stepName} {description} START")
            logger.AddLine("==============================================")
            logger.AddLine("")
            logger.AddLine("")

            ' ✅ Get row และ parse config จาก DataGridView
            Dim rowIndex = rowNameToIndexMap(stepName)
            Dim row = dgvTestSteps.Rows(rowIndex)

            _loggingO.AddLine($"Getting the parameter")
            Dim config = ParseTestConfigFromRow(row, "hz")
            If config Is Nothing OrElse Not config.IsValid Then
                Return New TestResult With {
                .Value = "ERROR",
                .Status = "ERROR",
                .Message = "Invalid LS_Gain config"
            }
            End If
            Dim section = Main_Section & " " & sProduct_Select
            Dim Pin_str = Class_InI.ReadCfgFile(section, "LS_Gain_Power_In")
            Dim Pin As Double = 0
            Dim Pin_Tolerance As Double = 0
            Dim sATS_CAL_PATH = Class_InI.ReadCfgFile(section, "ATS_Cal_Path")
            Dim sATS_CAL_LAST_FILE = GetLatestWorkingLogPaths(sATS_CAL_PATH, ".csv")
            Dim sATS_CAL_PATH_FILE = Path.Combine(sATS_CAL_PATH, sATS_CAL_LAST_FILE(0))


            Dim Pout As Double = 0
            Dim Pout_Tolerance As Double = 0

            Dim Pout_str = Class_InI.ReadCfgFile(section, "LS_Gain_Power_Out")
            Dim WTM_Modulation = Class_InI.ReadCfgFile(section, "WTM_Modulation").Trim()

            Dim txfreq As Double = config.Frequency
            Dim rxfreq As Double = ParseFrequency(Class_InI.ReadCfgFile(section, "WTM_RX_FREQ").Trim(), "Mhz")

            ThrowIfFalse(ExtractLargeGain(Pin_str, Pin, Pin_Tolerance), "Getting power in parameter failed", $"Getting power in parameter Pin:{Pin},Tolerance:{Pin_Tolerance} success")

            ThrowIfFalse(ExtractLargeGain(Pout_str, Pout, Pout_Tolerance), "Getting power out parameter failed", $"Getting power out parameter Pout:{Pout},Tolerance:{Pout_Tolerance} success")

            _loggingO.AddLine($"The ATS calibration folder path : {sATS_CAL_PATH}")
            _loggingO.AddLine($"The ATS calibration file : {sATS_CAL_PATH_FILE}")

            Dim Data_ATS_CAL = GetCsvDataByFreq(sATS_CAL_PATH_FILE, txfreq)
            _loggingO.AddLine($"Using setup calibration values,COUPLER: {Data_ATS_CAL("COUPLER")}, INPUT: {Data_ATS_CAL("INPUT")}, OUTPUT: {Data_ATS_CAL("OUTPUT")}")
            logger.AddLine($"LS_GAIN Measurement: Pin: {Pin}±{Pin_Tolerance}, Pout: {Pout}±{Pout_Tolerance} ,TX freq: {ParseFrequency(txfreq, "mhz")} MHz ,RX freq: {rxfreq} MHz")
            logger.AddLine($"Start large signal gain measure")


            logger.AddLine("SETTING TX MUTE ON")
            ThrowIfFalse(_Comport_WTM4k.TxMute(">", True), "Set TX MUTE ON Failed", "Set TX MUTE ON Success")

            Dim state_port2_pm = Class_InI.ReadCfgFile(Main_Section, "PORT2_PM_STATE_Relay")
            Dim state_coupler_pm = Class_InI.ReadCfgFile(Main_Section, "COUPLER_PM_STATE_Relay")

            logger.AddLine($"SETTING POSITION SWITCH: {state_coupler_pm}")
            ThrowIfFalse(Set_RELAY_STATE(state_coupler_pm, logger), $"Set position {state_coupler_pm} Failed", $"Set position {state_coupler_pm} Success")


            logger.AddLine($"SETTING PROFILE : {profile_set_wtm.PROFILE}")
            Dim sPROFILE_ID = _Comport_WTM4k.GetProfileID(">").Trim()

            If sPROFILE_ID = "N/A" Then
                Throw New ApplicationException("Get Profile ID Failed")
            End If
            If sPROFILE_ID = profile_set_wtm.PROFILE Then
                logger.AddLine($"This profile is already set : {sPROFILE_ID}")
            Else
                ThrowIfFalse(_Comport_WTM4k.ProfileSet(">", profile_set_wtm.BANDWITH, 1, profile_set_wtm.PRBS, profile_set_wtm.PROFILE_SKU), "Set Profile ID Failed", $"Set Profile ID to {profile_set_wtm.PROFILE} Success")
            End If

            logger.AddLine($"SETTING FREQUENCY : Tx:{ParseFrequency(txfreq, "mhz")} MHz, Rx:{rxfreq} MHz, BW:{profile_set_wtm.BANDWITH}")

            ThrowIfFalse(_Comport_WTM4k.FreqSet_PA(">", ParseFrequency(txfreq, "mhz"), rxfreq, profile_set_wtm.BANDWITH), $"SETTING FREQUENCY : Tx:{ParseFrequency(txfreq, "mhz")} MHz, Rx:{rxfreq} MHz, BW:{profile_set_wtm.BANDWITH} FAILED", $"SETTING FREQUENCY : Tx:{ParseFrequency(txfreq, "mhz")} MHz, Rx:{rxfreq} MHz, BW:{profile_set_wtm.BANDWITH} Success")


            logger.AddLine($"SETTING TX POWER Initial : {Pin}")
            ThrowIfFalse(_Comport_WTM4k.TxPowerSet(">", Pin, 0), $"SETTING TX POWER Initial : {Pin} FAILED", $"SETTING TX POWER Initial : {Pin} Success")


            logger.AddLine($"SETTING Modulation : {WTM_Modulation}")
            ThrowIfFalse(_Comport_WTM4k.SetModulation(">", WTM_Modulation), $"SETTING Modulation : {WTM_Modulation} FAILED", $"SETTING Modulation : {WTM_Modulation} Success")

            logger.AddLine($"SETTING TX MUTE OFF")
            ThrowIfFalse(_Comport_WTM4k.TxMute(">", False), "Set TX MUTE OFF Failed", "Set TX MUTE OFF Success")

            logger.AddLine($"Waiting for 30 seconds for the IRU TX power to set correctly")

            Dim rc = 0
            rc = BoontonRTP5000.PwrSnsr_SetFrequency(BoontonRTP5000.devicehandle, "CH1", txfreq)
            BoontonRTP5000.CheckResultCode(rc, $"Setting channel {"CH1"} frequency to {txfreq} Hz")
            Delay_mSec(30000)
            Dim peak_avg As Double
            ThrowIfFalse(ReadStableCWArray(BoontonRTP5000.devicehandle, "CH1", Pin_Tolerance, 5, peak_avg, logger), "Read Power Sensor Failed", $"Read Power Sensor Success : {peak_avg} dBm")
            logger.AddLine($"Measuring large signal gain")



            logger.AddLine($"Setting output power to {Pout}, tolerance {Pin_Tolerance}")
            logger.AddLine($"SETTING POSITION SWITCH: {state_port2_pm}")
            ThrowIfFalse(Set_RELAY_STATE(state_port2_pm, logger), $"Set position {state_port2_pm} Failed", $"Set position {state_port2_pm} Success")

            ThrowIfFalse(ReadStableCWArray(BoontonRTP5000.devicehandle, "CH1", Pin_Tolerance, 1, peak_avg, logger), "Read Power Sensor Failed", $"Read Power Sensor Success : {peak_avg} dBm")

            'cal_output
            Dim output_rf_current = peak_avg + If(String.IsNullOrEmpty(Data_ATS_CAL("OUTPUT")), 0, CDbl(Data_ATS_CAL("OUTPUT")))
            'check ref
            logger.AddLine($"Cal Output: {output_rf_current} (Measured: {peak_avg} + Cal: {Data_ATS_CAL("OUTPUT")})")
            logger.AddLine($"Checking if output power is within tolerance")
            Dim output_ref_min = Pout - Pout_Tolerance
            Dim output_ref_max = Pout + Pout_Tolerance
            Dim Pout_WITHIN_TOLERANCE As Boolean = False
            If output_rf_current >= output_ref_min OrElse output_rf_current <= output_ref_max Then
                logger.AddLine($"Output power is within tolerance: {output_rf_current} (Expected: {Pout}±{Pout_Tolerance})")
                Pout_WITHIN_TOLERANCE = True

            Else
                logger.AddLine($"Output power is NOT within of tolerance: {output_rf_current} (Expected: {Pout}±{Pout_Tolerance})")
                Pout_WITHIN_TOLERANCE = False
            End If

            logger.AddLine($"Measuring DUT output power on the rf output")
            Do
                Dim tx_power_current = _Comport_WTM4k.GetPower(">")
                logger.AddLine($"Current TX Power setting: {tx_power_current}")
                Dim tx_power_diff = Math.Round(Pout - output_rf_current, 2)
                logger.AddLine($"Calculated power difference({tx_power_diff}) = required power({Pout}) - rf output power({output_rf_current})")
                Dim tx_Pin_new = Math.Round((Convert.ToDouble(tx_power_current) + Convert.ToDouble(tx_power_diff)), 2)
                logger.AddLine($"Calculated new TX power({tx_Pin_new}) = current TX power({tx_power_current}) + power difference({tx_power_diff})")

                logger.AddLine($"SETTING TX POWER to {tx_Pin_new}")
                ThrowIfFalse(_Comport_WTM4k.TxPowerSet(">", tx_Pin_new, 0), $"SETTING TX POWER to {tx_Pin_new} FAILED", $"SETTING TX POWER to {tx_Pin_new} Success")

                If ReadStableCWArray(BoontonRTP5000.devicehandle, "CH1", Pin_Tolerance, 5, peak_avg, logger) Then
                    logger.AddLine($"Measuring DUT output power on rf output")
                    ReadStableCWArray(BoontonRTP5000.devicehandle, "CH1", Pin_Tolerance, 1, peak_avg, logger)

                    output_rf_current = peak_avg + If(String.IsNullOrEmpty(Data_ATS_CAL("OUTPUT")), 0, CDbl(Data_ATS_CAL("OUTPUT")))
                    'check ref
                    logger.AddLine($"Calculate Output: {output_rf_current} (Measured: {peak_avg} + Cal: {Data_ATS_CAL("OUTPUT")})")
                    logger.AddLine($"Checking if output power is within tolerance")
                    output_ref_min = Pout - Pout_Tolerance
                    output_ref_max = Pout + Pout_Tolerance

                    If output_rf_current >= output_ref_min And output_rf_current <= output_ref_max Then
                        logger.AddLine($"Output power is within tolerance: {output_rf_current} (Expected: {Pout}±{Pout_Tolerance})")
                        rc = BoontonRTP5000.PwrSnsr_SetFilterState(BoontonRTP5000.devicehandle, "CH1", Boonton5000.PwrSnsrFilterStateEnum.PwrSnsrFilterStateOn)
                        BoontonRTP5000.CheckResultCode(rc, $"Setting channel {"CH1"} filter state to {Boonton5000.PwrSnsrFilterStateEnum.PwrSnsrFilterStateOn.ToString}")
                        rc = BoontonRTP5000.PwrSnsr_SetFilterTime(BoontonRTP5000.devicehandle, "CH1", 2)
                        BoontonRTP5000.CheckResultCode(rc, $"Setting channel {"CH1"} filter time to {2} second")
                        ReadStableCWArray(BoontonRTP5000.devicehandle, "CH1", Pin_Tolerance, 1, peak_avg, logger)

                        rc = BoontonRTP5000.PwrSnsr_SetFilterState(BoontonRTP5000.devicehandle, "CH1", Boonton5000.PwrSnsrFilterStateEnum.PwrSnsrFilterStateAuto)
                        BoontonRTP5000.CheckResultCode(rc, $"Setting channel {"CH1"} filter state to {Boonton5000.PwrSnsrFilterStateEnum.PwrSnsrFilterStateAuto.ToString}")
                        rc = BoontonRTP5000.PwrSnsr_SetFilterTime(BoontonRTP5000.devicehandle, "CH1", 0.5)
                        BoontonRTP5000.CheckResultCode(rc, $"Setting channel {"CH1"} filter time to {0.5} second")
                        logger.AddLine($"Measured power on power meter: {peak_avg}")

                        output_rf_current = peak_avg + If(String.IsNullOrEmpty(Data_ATS_CAL("OUTPUT")), 0, CDbl(Data_ATS_CAL("OUTPUT")))
                        'check ref
                        logger.AddLine($"Calculate Output: {output_rf_current} (Measured: {peak_avg} + Cal: {Data_ATS_CAL("OUTPUT")})")
                        Pout_WITHIN_TOLERANCE = True

                    Else
                        logger.AddLine($"Output power is NOT within of tolerance: {output_rf_current} (Expected: {Pout}±{Pout_Tolerance})")
                        Pout_WITHIN_TOLERANCE = False
                    End If

                End If



            Loop While Pout_WITHIN_TOLERANCE = False

            logger.AddLine($"SETTING POSITION SWITCH: {state_coupler_pm}")
            ThrowIfFalse(Set_RELAY_STATE(state_coupler_pm, logger), $"Set position {state_coupler_pm} Failed", $"Set position {state_coupler_pm} Success")

            logger.AddLine($"Measuring DUT output power on rf input")
            rc = BoontonRTP5000.PwrSnsr_SetFilterState(BoontonRTP5000.devicehandle, "CH1", Boonton5000.PwrSnsrFilterStateEnum.PwrSnsrFilterStateOn)
            BoontonRTP5000.CheckResultCode(rc, $"Setting channel {"CH1"} filter state to {Boonton5000.PwrSnsrFilterStateEnum.PwrSnsrFilterStateOn.ToString}")
            rc = BoontonRTP5000.PwrSnsr_SetFilterTime(BoontonRTP5000.devicehandle, "CH1", 2)
            BoontonRTP5000.CheckResultCode(rc, $"Setting channel {"CH1"} filter time to {2} second")
            ReadStableCWArray(BoontonRTP5000.devicehandle, "CH1", Pin_Tolerance, 1, peak_avg, logger)
            rc = BoontonRTP5000.PwrSnsr_SetFilterState(BoontonRTP5000.devicehandle, "CH1", Boonton5000.PwrSnsrFilterStateEnum.PwrSnsrFilterStateAuto)
            BoontonRTP5000.CheckResultCode(rc, $"Setting channel {"CH1"} filter state to {Boonton5000.PwrSnsrFilterStateEnum.PwrSnsrFilterStateAuto.ToString}")
            rc = BoontonRTP5000.PwrSnsr_SetFilterTime(BoontonRTP5000.devicehandle, "CH1", 0.5)
            BoontonRTP5000.CheckResultCode(rc, $"Setting channel {"CH1"} filter time to {0.5} second")


            logger.AddLine($"Measured power input on power meter: {peak_avg}")

            Dim input_rf_current = peak_avg + If(String.IsNullOrEmpty(Data_ATS_CAL("COUPLER")), 0, CDbl(Data_ATS_CAL("COUPLER")))

            Dim LS_GAIN_current = output_rf_current - input_rf_current
            logger.AddLine($"Calculate Input: {input_rf_current}  (Measured: {peak_avg} + Cal: {Data_ATS_CAL("COUPLER")})")
            logger.AddLine($"Calculate LS_GAIN: {LS_GAIN_current} = Output({output_rf_current}) - Input({input_rf_current})")


END_TEST:

            logger.AddLine($"Measured LS_Gain: {LS_GAIN_current}")

            logger.AddLine("SETTING TX MUTE ON")
            ThrowIfFalse(_Comport_WTM4k.TxMute(">", True), "Set TX MUTE ON Failed", "Set TX MUTE ON Success")
            logger.AddLine("")
            logger.AddLine("")
            logger.AddLine("==============================================")
            logger.AddLine($"{stepName} {description} END")
            logger.AddLine("==============================================")
            logger.AddLine("")
            logger.AddLine("")


            Return New TestResult With {
            .Value = LS_GAIN_current,
             .Status = "", .Message = ""}




        Catch ex As Exception
            logger.AddLine($"{stepName} {description} ERROR: {ex.Message}")
            logger.AddLine("")
            logger.AddLine("")
            logger.AddLine("==============================================")
            logger.AddLine($"{stepName} {description} END")
            logger.AddLine("==============================================")
            logger.AddLine("")
            logger.AddLine("")
            Return New TestResult With {
            .Value = "ERROR",
            .Status = "ERROR",
            .Message = ex.Message
        }
        End Try
    End Function

    Private Function ExecutePsat(stepName As String, description As String, Optional logger As Logger = Nothing) As TestResult
        Dim ok = True
        Dim result As TestResult
        Dim iRetry = 0

        Dim ThrowIfFalse As Action(Of Boolean, String, String) =
        Sub(cond As Boolean, msg_fail As String, msg_true As String)
            If Not cond Then
                Throw New ApplicationException(msg_fail)
            Else
                logger.AddLine(msg_true)
            End If
        End Sub

        If logger Is Nothing Then
            logger = _loggingO
        End If

        Try
            logger.AddLine("")
            logger.AddLine("")
            logger.AddLine("==============================================")
            logger.AddLine($"{stepName} {description} START")
            logger.AddLine("==============================================")
            logger.AddLine("")
            logger.AddLine("")

            ' ✅ Get row และ parse config จาก DataGridView
            Dim rowIndex = rowNameToIndexMap(stepName)
            Dim row = dgvTestSteps.Rows(rowIndex)

            _loggingO.AddLine($"Getting the parameter")
            Dim config = ParseTestConfigFromRow(row, "hz")
            If config Is Nothing OrElse Not config.IsValid Then
                Return New TestResult With {
                .Value = "ERROR",
                .Status = "ERROR",
                .Message = "Invalid LS_Gain config"
            }
            End If
            Dim section = Main_Section & " " & sProduct_Select
            Dim Pin_str = Class_InI.ReadCfgFile(section, "LS_Gain_Power_In")
            Dim Pin As Double = 0
            Dim Pin_Tolerance As Double = 0
            Dim sATS_CAL_PATH = Class_InI.ReadCfgFile(section, "ATS_Cal_Path")
            Dim sATS_CAL_LAST_FILE = GetLatestWorkingLogPaths(sATS_CAL_PATH, ".csv")
            Dim sATS_CAL_PATH_FILE = Path.Combine(sATS_CAL_PATH, sATS_CAL_LAST_FILE(0))


            Dim Pout As Double = 0
            Dim Pout_Tolerance As Double = 0

            Dim Pout_str = Class_InI.ReadCfgFile(section, "LS_Gain_Power_Out")
            Dim WTM_Modulation = Class_InI.ReadCfgFile(section, "WTM_Modulation").Trim()

            Dim txfreq As Double = config.Frequency
            Dim rxfreq As Double = ParseFrequency(Class_InI.ReadCfgFile(section, "WTM_RX_FREQ").Trim(), "Mhz")

            ThrowIfFalse(ExtractLargeGain(Pin_str, Pin, Pin_Tolerance), "Getting power in parameter failed", $"Getting power in parameter Pin:{Pin},Tolerance:{Pin_Tolerance} success")

            ThrowIfFalse(ExtractLargeGain(Pout_str, Pout, Pout_Tolerance), "Getting power out parameter failed", $"Getting power out parameter Pout:{Pout},Tolerance:{Pout_Tolerance} success")

            _loggingO.AddLine($"The ATS calibration folder path : {sATS_CAL_PATH}")
            _loggingO.AddLine($"The ATS calibration file : {sATS_CAL_PATH_FILE}")

            Dim Data_ATS_CAL = GetCsvDataByFreq(sATS_CAL_PATH_FILE, txfreq)
            _loggingO.AddLine($"Using setup calibration values,COUPLER: {Data_ATS_CAL("COUPLER")}, INPUT: {Data_ATS_CAL("INPUT")}, OUTPUT: {Data_ATS_CAL("OUTPUT")}")
            logger.AddLine($"LS_GAIN Measurement: Pin: {Pin}±{Pin_Tolerance}, Pout: {Pout}±{Pout_Tolerance} ,TX freq: {ParseFrequency(txfreq, "mhz")} MHz ,RX freq: {rxfreq} MHz")
            logger.AddLine($"Start large signal gain measure")


            logger.AddLine("SETTING TX MUTE ON")
            ThrowIfFalse(_Comport_WTM4k.TxMute(">", True), "Set TX MUTE ON Failed", "Set TX MUTE ON Success")

            Dim state_port2_pm = Class_InI.ReadCfgFile(Main_Section, "PORT2_PM_STATE_Relay")
            Dim state_coupler_pm = Class_InI.ReadCfgFile(Main_Section, "COUPLER_PM_STATE_Relay")

            logger.AddLine($"SETTING POSITION SWITCH: {state_coupler_pm}")
            ThrowIfFalse(Set_RELAY_STATE(state_coupler_pm, logger), $"Set position {state_coupler_pm} Failed", $"Set position {state_coupler_pm} Success")


            logger.AddLine($"SETTING PROFILE : {profile_set_wtm.PROFILE}")
            Dim sPROFILE_ID = _Comport_WTM4k.GetProfileID(">").Trim()

            If sPROFILE_ID = "N/A" Then
                Throw New ApplicationException("Get Profile ID Failed")
            End If
            If sPROFILE_ID = profile_set_wtm.PROFILE Then
                logger.AddLine($"This profile is already set : {sPROFILE_ID}")
            Else
                ThrowIfFalse(_Comport_WTM4k.ProfileSet(">", profile_set_wtm.BANDWITH, 1, profile_set_wtm.PRBS, profile_set_wtm.PROFILE_SKU), "Set Profile ID Failed", $"Set Profile ID to {profile_set_wtm.PROFILE} Success")
            End If

            logger.AddLine($"SETTING FREQUENCY : Tx:{ParseFrequency(txfreq, "mhz")} MHz, Rx:{rxfreq} MHz, BW:{profile_set_wtm.BANDWITH}")

            ThrowIfFalse(_Comport_WTM4k.FreqSet_PA(">", ParseFrequency(txfreq, "mhz"), rxfreq, profile_set_wtm.BANDWITH), $"SETTING FREQUENCY : Tx:{ParseFrequency(txfreq, "mhz")} MHz, Rx:{rxfreq} MHz, BW:{profile_set_wtm.BANDWITH} FAILED", $"SETTING FREQUENCY : Tx:{ParseFrequency(txfreq, "mhz")} MHz, Rx:{rxfreq} MHz, BW:{profile_set_wtm.BANDWITH} Success")


            logger.AddLine($"SETTING TX POWER Initial : {Pin}")
            ThrowIfFalse(_Comport_WTM4k.TxPowerSet(">", Pin, 0), $"SETTING TX POWER Initial : {Pin} FAILED", $"SETTING TX POWER Initial : {Pin} Success")


            logger.AddLine($"SETTING Modulation : {WTM_Modulation}")
            ThrowIfFalse(_Comport_WTM4k.SetModulation(">", WTM_Modulation), $"SETTING Modulation : {WTM_Modulation} FAILED", $"SETTING Modulation : {WTM_Modulation} Success")

            logger.AddLine($"SETTING TX MUTE OFF")
            ThrowIfFalse(_Comport_WTM4k.TxMute(">", False), "Set TX MUTE OFF Failed", "Set TX MUTE OFF Success")

            logger.AddLine($"Waiting for 30 seconds for the IRU TX power to set correctly")

            Dim rc = 0
            rc = BoontonRTP5000.PwrSnsr_SetFrequency(BoontonRTP5000.devicehandle, "CH1", txfreq)
            BoontonRTP5000.CheckResultCode(rc, $"Setting channel {"CH1"} frequency to {txfreq} Hz")
            Delay_mSec(30000)
            Dim peak_avg As Double
            ThrowIfFalse(ReadStableCWArray(BoontonRTP5000.devicehandle, "CH1", Pin_Tolerance, 5, peak_avg, logger), "Read Power Sensor Failed", $"Read Power Sensor Success : {peak_avg} dBm")
            logger.AddLine($"Measuring large signal gain")



            logger.AddLine($"Setting output power to {Pout}, tolerance {Pin_Tolerance}")
            logger.AddLine($"SETTING POSITION SWITCH: {state_port2_pm}")
            ThrowIfFalse(Set_RELAY_STATE(state_port2_pm, logger), $"Set position {state_port2_pm} Failed", $"Set position {state_port2_pm} Success")

            ThrowIfFalse(ReadStableCWArray(BoontonRTP5000.devicehandle, "CH1", Pin_Tolerance, 1, peak_avg, logger), "Read Power Sensor Failed", $"Read Power Sensor Success : {peak_avg} dBm")

            'cal_output
            Dim output_rf_current = peak_avg + If(String.IsNullOrEmpty(Data_ATS_CAL("OUTPUT")), 0, CDbl(Data_ATS_CAL("OUTPUT")))
            'check ref
            logger.AddLine($"Cal Output: {output_rf_current} (Measured: {peak_avg} + Cal: {Data_ATS_CAL("OUTPUT")})")
            logger.AddLine($"Checking if output power is within tolerance")
            Dim output_ref_min = Pout - Pout_Tolerance
            Dim output_ref_max = Pout + Pout_Tolerance
            Dim Pout_WITHIN_TOLERANCE As Boolean = False
            If output_rf_current >= output_ref_min OrElse output_rf_current <= output_ref_max Then
                logger.AddLine($"Output power is within tolerance: {output_rf_current} (Expected: {Pout}±{Pout_Tolerance})")
                Pout_WITHIN_TOLERANCE = True

            Else
                logger.AddLine($"Output power is NOT within of tolerance: {output_rf_current} (Expected: {Pout}±{Pout_Tolerance})")
                Pout_WITHIN_TOLERANCE = False
            End If

            logger.AddLine($"Measuring DUT output power on the rf output")
            Do
                Dim tx_power_current = _Comport_WTM4k.GetPower(">")
                logger.AddLine($"Current TX Power setting: {tx_power_current}")
                Dim tx_power_diff = Math.Round(Pout - output_rf_current, 2)
                logger.AddLine($"Calculated power difference({tx_power_diff}) = required power({Pout}) - rf output power({output_rf_current})")
                Dim tx_Pin_new = Math.Round((Convert.ToDouble(tx_power_current) + Convert.ToDouble(tx_power_diff)), 2)
                logger.AddLine($"Calculated new TX power({tx_Pin_new}) = current TX power({tx_power_current}) + power difference({tx_power_diff})")

                logger.AddLine($"SETTING TX POWER to {tx_Pin_new}")
                ThrowIfFalse(_Comport_WTM4k.TxPowerSet(">", tx_Pin_new, 0), $"SETTING TX POWER to {tx_Pin_new} FAILED", $"SETTING TX POWER to {tx_Pin_new} Success")

                If ReadStableCWArray(BoontonRTP5000.devicehandle, "CH1", Pin_Tolerance, 5, peak_avg, logger) Then
                    logger.AddLine($"Measuring DUT output power on rf output")
                    ReadStableCWArray(BoontonRTP5000.devicehandle, "CH1", Pin_Tolerance, 1, peak_avg, logger)

                    output_rf_current = peak_avg + If(String.IsNullOrEmpty(Data_ATS_CAL("OUTPUT")), 0, CDbl(Data_ATS_CAL("OUTPUT")))
                    'check ref
                    logger.AddLine($"Calculate Output: {output_rf_current} (Measured: {peak_avg} + Cal: {Data_ATS_CAL("OUTPUT")})")
                    logger.AddLine($"Checking if output power is within tolerance")
                    output_ref_min = Pout - Pout_Tolerance
                    output_ref_max = Pout + Pout_Tolerance

                    If output_rf_current >= output_ref_min And output_rf_current <= output_ref_max Then
                        logger.AddLine($"Output power is within tolerance: {output_rf_current} (Expected: {Pout}±{Pout_Tolerance})")
                        rc = BoontonRTP5000.PwrSnsr_SetFilterState(BoontonRTP5000.devicehandle, "CH1", Boonton5000.PwrSnsrFilterStateEnum.PwrSnsrFilterStateOn)
                        BoontonRTP5000.CheckResultCode(rc, $"Setting channel {"CH1"} filter state to {Boonton5000.PwrSnsrFilterStateEnum.PwrSnsrFilterStateOn.ToString}")
                        rc = BoontonRTP5000.PwrSnsr_SetFilterTime(BoontonRTP5000.devicehandle, "CH1", 2)
                        BoontonRTP5000.CheckResultCode(rc, $"Setting channel {"CH1"} filter time to {2} second")
                        ReadStableCWArray(BoontonRTP5000.devicehandle, "CH1", Pin_Tolerance, 1, peak_avg, logger)

                        rc = BoontonRTP5000.PwrSnsr_SetFilterState(BoontonRTP5000.devicehandle, "CH1", Boonton5000.PwrSnsrFilterStateEnum.PwrSnsrFilterStateAuto)
                        BoontonRTP5000.CheckResultCode(rc, $"Setting channel {"CH1"} filter state to {Boonton5000.PwrSnsrFilterStateEnum.PwrSnsrFilterStateAuto.ToString}")
                        rc = BoontonRTP5000.PwrSnsr_SetFilterTime(BoontonRTP5000.devicehandle, "CH1", 0.5)
                        BoontonRTP5000.CheckResultCode(rc, $"Setting channel {"CH1"} filter time to {0.5} second")
                        logger.AddLine($"Measured power on power meter: {peak_avg}")

                        output_rf_current = peak_avg + If(String.IsNullOrEmpty(Data_ATS_CAL("OUTPUT")), 0, CDbl(Data_ATS_CAL("OUTPUT")))
                        'check ref
                        logger.AddLine($"Calculate Output: {output_rf_current} (Measured: {peak_avg} + Cal: {Data_ATS_CAL("OUTPUT")})")
                        Pout_WITHIN_TOLERANCE = True

                    Else
                        logger.AddLine($"Output power is NOT within of tolerance: {output_rf_current} (Expected: {Pout}±{Pout_Tolerance})")
                        Pout_WITHIN_TOLERANCE = False
                    End If

                End If



            Loop While Pout_WITHIN_TOLERANCE = False

            logger.AddLine($"SETTING POSITION SWITCH: {state_coupler_pm}")
            ThrowIfFalse(Set_RELAY_STATE(state_coupler_pm, logger), $"Set position {state_coupler_pm} Failed", $"Set position {state_coupler_pm} Success")

            logger.AddLine($"Measuring DUT output power on rf input")
            rc = BoontonRTP5000.PwrSnsr_SetFilterState(BoontonRTP5000.devicehandle, "CH1", Boonton5000.PwrSnsrFilterStateEnum.PwrSnsrFilterStateOn)
            BoontonRTP5000.CheckResultCode(rc, $"Setting channel {"CH1"} filter state to {Boonton5000.PwrSnsrFilterStateEnum.PwrSnsrFilterStateOn.ToString}")
            rc = BoontonRTP5000.PwrSnsr_SetFilterTime(BoontonRTP5000.devicehandle, "CH1", 2)
            BoontonRTP5000.CheckResultCode(rc, $"Setting channel {"CH1"} filter time to {2} second")
            ReadStableCWArray(BoontonRTP5000.devicehandle, "CH1", Pin_Tolerance, 1, peak_avg, logger)
            rc = BoontonRTP5000.PwrSnsr_SetFilterState(BoontonRTP5000.devicehandle, "CH1", Boonton5000.PwrSnsrFilterStateEnum.PwrSnsrFilterStateAuto)
            BoontonRTP5000.CheckResultCode(rc, $"Setting channel {"CH1"} filter state to {Boonton5000.PwrSnsrFilterStateEnum.PwrSnsrFilterStateAuto.ToString}")
            rc = BoontonRTP5000.PwrSnsr_SetFilterTime(BoontonRTP5000.devicehandle, "CH1", 0.5)
            BoontonRTP5000.CheckResultCode(rc, $"Setting channel {"CH1"} filter time to {0.5} second")


            logger.AddLine($"Measured power input on power meter: {peak_avg}")

            Dim input_rf_current = peak_avg + If(String.IsNullOrEmpty(Data_ATS_CAL("COUPLER")), 0, CDbl(Data_ATS_CAL("COUPLER")))

            Dim LS_GAIN_current = output_rf_current - input_rf_current
            logger.AddLine($"Calculate Input: {input_rf_current}  (Measured: {peak_avg} + Cal: {Data_ATS_CAL("COUPLER")})")
            logger.AddLine($"Calculate LS_GAIN: {LS_GAIN_current} = Output({output_rf_current}) - Input({input_rf_current})")


END_TEST:

            logger.AddLine($"Measured LS_Gain: {LS_GAIN_current}")

            logger.AddLine("SETTING TX MUTE ON")
            ThrowIfFalse(_Comport_WTM4k.TxMute(">", True), "Set TX MUTE ON Failed", "Set TX MUTE ON Success")
            logger.AddLine("")
            logger.AddLine("")
            logger.AddLine("==============================================")
            logger.AddLine($"{stepName} {description} END")
            logger.AddLine("==============================================")
            logger.AddLine("")
            logger.AddLine("")


            Return New TestResult With {
            .Value = LS_GAIN_current,
             .Status = "", .Message = ""}




        Catch ex As Exception
            logger.AddLine($"{stepName} {description} ERROR: {ex.Message}")
            logger.AddLine("")
            logger.AddLine("")
            logger.AddLine("==============================================")
            logger.AddLine($"{stepName} {description} END")
            logger.AddLine("==============================================")
            logger.AddLine("")
            logger.AddLine("")
            Return New TestResult With {
            .Value = "ERROR",
            .Status = "ERROR",
            .Message = ex.Message
        }
        End Try
    End Function

    Public Sub ExecuteTestStep(stepName As String)
        If abortRequested Then
            ApplyAbortToStep(stepName)
            Return
        End If
        Try
            If Not rowNameToIndexMap.ContainsKey(stepName) Then
                _loggingO.AddLine($"Step {stepName} not found")
                Return
            End If

            Dim rowIndex = rowNameToIndexMap(stepName)
            Dim row = dgvTestSteps.Rows(rowIndex)

            ' ✅ ดึงข้อมูลจาก DataGridView
            Dim description = GetCellString(row, "Description").ToUpper()
            Dim unit = GetCellString(row, "Unit").ToUpper()
            Dim category = DetermineTestCategory(stepName, description, unit)

            _loggingO.AddLine($"Executing {stepName}: {description} (Category: {category})")

            ' ✅ Route ไปยัง test method ที่เหมาะสม
            Dim result = ExecuteByCategory(stepName, category, description)

            ' ✅ อัปเดตผลลัพธ์ (Auto-handle ทุก type)
            AddDataToDataGridView(stepName, result.Value, result.Status, result.Message)

            If abortRequested Then
                ' ✅ ใช้ AddDataToDataGridView แทน SetCellValue
                AddDataToDataGridView(stepName, "", "ABORT", "Test aborted by user")
                Return
            End If

        Catch ex As Exception
            AddDataToDataGridView(stepName, "ERROR", "ERROR", ex.Message)
            _loggingO.AddLine($"Error executing {stepName}: {ex.Message}")
        End Try
    End Sub

    Private Function DetermineTestCategory(stepName As String, description As String, unit As String) As String
        Dim descUpper = description.ToUpper().Trim()

        If descUpper.Contains("PRETEST") Then
            Return "PRETEST"
        ElseIf descUpper.Contains("LS_GAIN") Then
            Return "LS_GAIN"
        ElseIf descUpper.IndexOf("S21") > -1 OrElse descUpper.IndexOf("S11") > -1 OrElse descUpper.IndexOf("S12") > -1 OrElse descUpper.IndexOf("S22") > -1 Then
            Return "VNA"
        ElseIf descUpper.Contains("SETUP PA NORMAL STATE") Then
            Return "SETUP PA NORMAL STATE"
        ElseIf descUpper.Contains("SETUP PA") Then
            Return "SETUP PA"
        ElseIf descUpper.Contains("ATS CALIBRATION") Then
            Return "ATS CAL"
        ElseIf descUpper.Contains("VNA CALIBRATION") Then
            Return "VNA CAL"
        ElseIf unit = "V" OrElse descUpper.Contains("VOLTAGE") Then
            Return "POWER"
        ElseIf unit = "A" OrElse descUpper.Contains("CURRENT") Then
            Return "CURRENT"
        ElseIf unit = "C" OrElse descUpper.Contains("TEMP") Then
            Return "TEMPERATURE"
        ElseIf unit = "DBM" OrElse descUpper.Contains("POWER") Then
            Return "RF_POWER"
        Else
            Return "GENERAL"
        End If
    End Function

    Private Function ExecuteByCategory(stepName As String, category As String, description As String) As TestResult
        Select Case category.ToUpper()
            Case "PRETEST"
                Return ExecutePreTest()

            Case "VNA"
                If Not vnaExecuted Then
                    _loggingO.AddLine("First VNA step - running full VNA measurement")
                    If VNA_STEP() Then
                        _loggingO.AddLine("VNA measurement completed")
                    Else
                        _loggingO.AddLine("VNA measurement failed")
                    End If
                    vnaExecuted = True
                End If
                Return ExecuteVNAMeasurement(stepName, description)

            Case "LS_GAIN"
                Return ExecuteLSGain(stepName, description)

            Case "SETUP PA"
                Return ExecuteBiasPA(stepName, description)
            Case "ATS CAL"
                Return ExecuteATSCal(stepName, description)

            Case "SETUP PA NORMAL STATE"
                Return ExecuteBiasPA_Normal_State(stepName, description)

            Case Else
                Return ExecuteGeneralTest(stepName, description)
        End Select
    End Function

    Private Function VNA_STEP() As Boolean
        _loggingO.AddLine("==============================================")
        _loggingO.AddLine("VNA MEASUREMENT START")
        _loggingO.AddLine("==============================================")

        Dim ok As Boolean = False
        Dim ThrowIfFalse As Action(Of Boolean, String, String) =
           Sub(cond As Boolean, msg_fail As String, msg_true As String)
               If Not cond Then
                   Throw New ApplicationException($"{sVNA_Info}: {msg_fail}")
               Else
                   _loggingO.AddLine($"{sVNA_Info}: {msg_true}")
               End If
           End Sub

        Dim sMainSection = Main_Section & " " & sProduct_Select
        Dim sWindow As String = "1"
        Dim sWindowMeasurenames As New List(Of String)
        Dim markerFreqs As New List(Of Double)
        Dim markerYValues As New List(Of VNA_MarkerValue)
        Dim stepMappings As New Dictionary(Of String, String)

        Dim sVNA_CAL_NAME = Class_InI.ReadCfgFile(sMainSection, "VNA_Cal_Name")
        Dim sVNA_CAL_PATH = Class_InI.ReadCfgFile(sMainSection, "VNA_Cal_Path")
        Dim sVNA_CAL_LAST_FILE = GetLatestWorkingLogPaths(sVNA_CAL_PATH, ".cal")
        Dim sVNA_CAL_PATH_FILE = Path.Combine(sVNA_CAL_PATH, sVNA_CAL_LAST_FILE(0))

        ' Dim sVNA_CAL_PATH_FILE = ""




        Dim sXFreqValue As String() = Nothing
        Dim exportData As New Dictionary(Of String, String)
        Dim sFreqString As String = ""
        Try
            ' ✅ CONFIG
            Dim sBuf As String = Class_InI.ReadCfgFile(sMainSection, "VNA_Marker").Trim()
            Dim sMarkers As String() = If(String.IsNullOrWhiteSpace(sBuf), Array.Empty(Of String)(), sBuf.Split(","c))

            markerFreqs.Clear()
            For Each s In sMarkers
                Dim hz = ParseFrequency(s.Trim())
                markerFreqs.Add(hz)
            Next

            sBuf = Class_InI.ReadCfgFile(sMainSection, "VNA_Measurement").Trim()
            Dim sMeasurements As String() = If(String.IsNullOrWhiteSpace(sBuf), Array.Empty(Of String)(), sBuf.Split(","c))

            sWindowMeasurenames.Clear()
            For Each smea In sMeasurements
                Dim name = $"CH{sWindow}_{smea}"
                sWindowMeasurenames.Add(name)
            Next

            ' ✅ สร้าง mapping
            CreateSmartVNAMapping(stepMappings, sMeasurements, markerFreqs.Count, sWindow)

            ' ✅ VNA SETUP (ใช้ functions จาก Module_Variable)
            Dim FreqStart = ParseFrequency(Class_InI.ReadCfgFile(sMainSection, "VNA_Fmin").Trim())
            Dim FreqStop = ParseFrequency(Class_InI.ReadCfgFile(sMainSection, "VNA_Fmax").Trim())
            Dim FreqStep = ParseFrequency(Class_InI.ReadCfgFile(sMainSection, "VNA_Fstep").Trim())
            Dim NPoints = Class_InI.ReadCfgFile(sMainSection, "VNA_Npoint").Trim()

            ' ✅ VNA EXECUTION
            Dim sResultGPIB As String
            ThrowIfFalse(Class_VNA_Preset(), "VNA Preset Failed", "VNA Preset Success")
            ThrowIfFalse(Class_VNA_Create_Window(sWindow, True), "VNA Create Window Failed", "VNA Create Window Success")

            Dim i As Integer = 1
            For Each smea In sMeasurements
                Dim sWindowMeasurename = $"CH{sWindow}_{smea}"
                ThrowIfFalse(Class_VNA_Create_Measurement_Name(smea, i, sWindowMeasurename), $"VNA Create Measurement {sWindowMeasurename} Failed", $"VNA Create Measurement {sWindowMeasurename} Success")
                i += 1
            Next

            'delete all cal set

            _loggingO.AddLine($"The network analyzer calibration folder path : {sVNA_CAL_PATH}")
            _loggingO.AddLine($"The network analyzer calibration name : {sVNA_CAL_NAME}")
            _loggingO.AddLine($"The network analyzer calibration file : {sVNA_CAL_PATH_FILE}")


            _loggingO.AddLine("deleting all cal set")
            ThrowIfFalse(Class_VNA_CSET_DELETE_ALL(), "VNA Delete All CalSet Failed", "VNA Delete All CalSet Success")
            _loggingO.AddLine("Restoring calibration file")
            ThrowIfFalse(Class_VNA_CSET_LOAD(sVNA_CAL_PATH_FILE), $"VNA Restore CalSet {sVNA_CAL_PATH_FILE} Failed", $"VNA Restore CalSet {sVNA_CAL_PATH_FILE} Success")
            ThrowIfFalse(Class_VNA_CSET_CAL_ACTIVE(sVNA_CAL_NAME, True), $"VNA Active CalSet {sVNA_CAL_NAME} Failed", $"VNA Active CalSet {sVNA_CAL_NAME} Success")
            sResultGPIB = ""
            ThrowIfFalse(Class_VNA_Query($"SENS:CORR:CSET:ACT? name", sResultGPIB), "VNA Query Failed", $"VNA Query Success : {sResultGPIB.Trim()}")

            Delay_mSec(2000)

            ThrowIfFalse(Class_VNA_Set_Frequency_Start(FreqStart), "VNA Set Frequency Start Failed", $"VNA Set Frequency Start {FreqStart} Success")

            ThrowIfFalse(Class_VNA_Set_Frequency_Stop(FreqStop), "VNA Set Frequency Stop Failed", $"VNA Set Frequency Stop {FreqStop} Success")
            ThrowIfFalse(Class_VNA_Set_Frequency_Step(FreqStep), "VNA Set Frequency Step Failed", $"VNA Set Frequency Step {FreqStep} Success")
            ThrowIfFalse(Class_VNA_Set_Npoint(NPoints, sWindow), "VNA Set NPoints Failed", $"VNA Set NPoints {NPoints} Success")

            ' ✅ Frequency validation loop for CSV export
            For i = 0 To 2
                sResultGPIB = ""
                ThrowIfFalse(Class_VNA_Query($"CALC{sWindow}:MEASURE1:X:VALUES?", sResultGPIB), "VNA Query Failed", "VNA Query Success")
                If sResultGPIB <> "" Then
                    sXFreqValue = sResultGPIB.Split(","c)
                    If FreqStop = Convert.ToDouble(sXFreqValue.Last().Trim()) Then
                        _loggingO.AddLine($"Frequency validation passed on attempt {i + 1}")
                        If sXFreqValue IsNot Nothing AndAlso sXFreqValue.Length > 0 Then
                            sFreqString = String.Join(",", sXFreqValue.Select(Function(f) f.Trim()))
                            _loggingO.AddLine($"Frequency data collected for export ({sXFreqValue.Length} points) return {sFreqString}")
                        End If
                        Exit For
                    Else
                        _loggingO.AddLine($"Frequency validation failed on attempt {i + 1}")
                        If i = 2 Then Continue For
                    End If
                Else
                    Continue For
                End If
            Next

            ' ✅ Create Markers
            For Each sname In sWindowMeasurenames
                i = 1
                For Each hz In markerFreqs
                    ThrowIfFalse(Class_VNA_Create_Marker(i, bState:=True, hz, sname, sWindow), $"VNA Create Marker{i} on {sname} Failed", $"VNA Create Marker{i} on {sname} Success")
                    i += 1
                Next
            Next

            ' ✅ Trigger
            ThrowIfFalse(Class_VNA_Trigger(VNA_Trigger.sCONTinuous), "VNA Trigger Continuous Failed", "VNA Trigger Continuous Success")
            Delay_mSec(2000)
            ThrowIfFalse(Class_VNA_Trigger(VNA_Trigger.sSingle), "VNA Trigger Single Failed", "VNA Trigger Single Success")


            ' ✅ Get measurement data for export
            i = 1
            For Each smea In sMeasurements
                sResultGPIB = ""
                _loggingO.AddLine($"Getting all measured values for channel {sWindow} and measurement {smea}")
                ThrowIfFalse(Class_VNA_Query($"CALC{sWindow}:MEASURE{i}:DATA:FDATA?", sResultGPIB), "VNA Query Failed", "VNA Query Success")
                If sResultGPIB <> "" Then
                    exportData(smea) = sResultGPIB
                    _loggingO.AddLine($"{smea} data collected for export return {sResultGPIB.Trim()}")
                End If
                i += 1
            Next


            ' === 4. GATHER MARKER VALUES ===
            markerYValues.Clear()
            For Each meas In sWindowMeasurenames
                i = 1
                For Each hz In markerFreqs
                    Dim sbuf_value = ""
                    Dim sbuf_xvalue = ""
                    ThrowIfFalse(Class_VNA_Get_Marker_Y(i.ToString(), meas, sbuf_value, sWindow), $"VNA Get Marker {i} on {meas} Failed", $"VNA Get Marker {i} on {meas} Success")
                    ThrowIfFalse(Class_VNA_Get_Marker_X(i.ToString(), meas, sbuf_xvalue, sWindow), $"VNA Get Marker {i} on {meas} Failed", $"VNA Get Marker {i} on {meas} Success")


                    Dim val As Double = ParseReal_Marker_Y(sbuf_value)
                    Dim xval As Double = Double.Parse(sbuf_xvalue)
                    val = Math.Round(val, 2)

                    Dim markerValue As New VNA_MarkerValue With {
                    .Name = $"{meas}_MARK{i}",
                    .yValue = val,
                    .xValue = xval
                }
                    markerYValues.Add(markerValue)

                    _loggingO.AddLine($"VNA Query {meas} Marker{i} X:{xval} Y: {val}")
                    i += 1
                Next
            Next

            ' ✅ UPDATE DATAGRIDVIEW
            UpdateDataGridViewWithNameMapping(markerYValues, stepMappings)

            ' ✅ เพิ่มส่วนนี้ - เก็บ VNA results ใน cache
            vnaDataCache.Clear()
            For Each mv In markerYValues
                If stepMappings.ContainsKey(mv.Name) Then
                    Dim stepID = stepMappings(mv.Name)
                    vnaDataCache(stepID) = mv.yValue
                    _loggingO.AddLine($"Cached {stepID}: {mv.yValue}")
                End If
            Next
            _loggingO.AddLine($"VNA data cached for {vnaDataCache.Count} steps")

            ' ✅ === 6. EXPORT CSV ===
            If exportData.Count > 0 AndAlso Not String.IsNullOrEmpty(sFreqString) Then
                Dim exportResult As Boolean = ExportVNADataToCSV(sFreqString, exportData, sProduct_Select)
                If exportResult Then
                    _loggingO.AddLine("Data exported to CSV successfully")
                Else
                    _loggingO.AddLine("Failed to export data to CSV")
                End If
            Else
                _loggingO.AddLine("No data available for CSV export")
            End If
            ok = True

        Catch ex As Exception
            _loggingO.AddLine($"ERROR - {ex.Message}")
            MarkVNAStepsAsError(stepMappings, ex.Message)
            ok = False
        Finally
            Try
                Class_VNA_Trigger(VNA_Trigger.sHOLD)
            Catch
            End Try
        End Try

        _loggingO.AddLine("==============================================")
        _loggingO.AddLine("VNA MEASUREMENT END")
        _loggingO.AddLine("==============================================")
        Return ok
    End Function

    Private Sub CreateSmartVNAMapping(ByRef stepMappings As Dictionary(Of String, String),
                                  sMeasurements As String(),
                                  markerCount As Integer, sWindow As String)
        stepMappings.Clear()

        ' ✅ อ่าน marker frequencies จาก INI
        Dim sMainSection = Main_Section & " " & sProduct_Select
        Dim sBuf As String = Class_InI.ReadCfgFile(sMainSection, "VNA_Marker").Trim()
        Dim sMarkers As String() = If(String.IsNullOrWhiteSpace(sBuf), Array.Empty(Of String)(), sBuf.Split(","c))

        Dim markerFreqsGHz As New List(Of Double)
        For Each s In sMarkers
            Dim hz = ParseFrequency(s.Trim(), "ghz")
            markerFreqsGHz.Add(hz)  ' Convert to GHz
        Next

        _loggingO.AddLine($"Marker frequencies: {String.Join(", ", markerFreqsGHz.Select(Function(f) f.ToString("F1") & "GHz"))}")

        ' ✅ อ่าน config จาก DataGridView
        Dim testConfigs As New Dictionary(Of String, TestConfig)

        For Each kvp In rowNameToIndexMap.OrderBy(Function(x) x.Key)
            Dim stepName = kvp.Key
            Dim rowIndex = kvp.Value

            If rowIndex < dgvTestSteps.Rows.Count Then
                Dim row = dgvTestSteps.Rows(rowIndex)

                ' ✅ ใช้ function ใหม่ที่ดึงจาก row โดยตรง
                Dim config = ParseTestConfigFromRow(row, "GHz")

                If config IsNot Nothing AndAlso config.IsValid AndAlso config.Frequency > 0 Then
                    ' ✅ Filter เฉพาะ S-parameter
                    If config.MeasurementType.IndexOf("S21") > -1 OrElse
                   config.MeasurementType.IndexOf("S11") > -1 OrElse
                   config.MeasurementType.IndexOf("S22") > -1 OrElse
                      config.MeasurementType.IndexOf("S12") > -1 Then
                        testConfigs(stepName) = config
                        _loggingO.AddLine($"VNA config: {stepName} -> {config.MeasurementType} @ {config.Frequency}GHz (Target: {config.Target} {config.Unit})")
                    ElseIf config.MeasurementType = "LS_GAIN" Then

                    End If
                End If
            End If
        Next

        ' ✅ สร้าง mapping
        For Each kvp In testConfigs
            Dim stepName = kvp.Key
            Dim config = kvp.Value

            ' ✅ หา measurement index
            Dim measIndex = Array.IndexOf(sMeasurements, config.MeasurementType)
            If measIndex < 0 Then
                _loggingO.AddLine($"Warning: {config.MeasurementType} not in measurements")
                Continue For
            End If

            ' ✅ หา marker ที่ใกล้เคียงกับความถี่
            Dim closestMarkerIdx As Integer = -1
            Dim minDiff As Double = Double.MaxValue

            For i As Integer = 0 To markerFreqsGHz.Count - 1
                Dim diff = Math.Abs(markerFreqsGHz(i) - config.Frequency)
                If diff < minDiff Then
                    minDiff = diff
                    closestMarkerIdx = i + 1  ' Marker index starts from 1
                End If
            Next

            If closestMarkerIdx > 0 Then
                Dim markerName = $"CH{sWindow}_{config.MeasurementType}_MARK{closestMarkerIdx}"
                stepMappings(markerName) = stepName
                _loggingO.AddLine($"Mapped: {markerName} -> {stepName} (Target: {config.Frequency}GHz, diff: {minDiff * 1000:F1}MHz)")
            Else
                _loggingO.AddLine($"Warning: No marker found for {stepName} @ {config.Frequency}GHz")
            End If
        Next

        _loggingO.AddLine($"Mapping completed: {stepMappings.Count} steps mapped")
    End Sub

    Private Sub UpdateDataGridViewWithNameMapping(markerYValues As List(Of VNA_MarkerValue),
                                                  stepMappings As Dictionary(Of String, String))
        For Each mv In markerYValues
            If stepMappings.ContainsKey(mv.Name) Then
                Dim stepID = stepMappings(mv.Name)
                If rowNameToIndexMap.ContainsKey(stepID) Then
                    AddDataToDataGridView(stepID, mv.yValue)
                    _loggingO.AddLine($"{stepID} ({mv.Name}): {mv.yValue}")
                Else
                    _loggingO.AddLine($"Step {stepID} not found in mapping, skipping {mv.Name}")
                End If
            Else
                _loggingO.AddLine($"No step mapping found for {mv.Name}")
            End If
        Next
    End Sub

    Public Function Check_Result_DatagridView() As Boolean
        Dim allPass As Boolean = True
        Dim passCnt As Integer = 0
        Dim failCnt As Integer = 0
        Dim errCnt As Integer = 0
        Dim abortCnt As Integer = 0
        Dim unknownCnt As Integer = 0

        For Each row As DataGridViewRow In dgvTestSteps.Rows
            If row.IsNewRow Then Continue For

            Dim stepName As String = GetCellString(row, "Step")
            Dim resultRaw As String = GetCellString(row, "Result").ToUpperInvariant()
            Dim errMsg As String = GetCellString(row, "ErrorMessage")

            Select Case resultRaw
                Case "P", "PASS"
                    passCnt += 1
                    _loggingO.AddLine($"{stepName}: PASSED")

                Case "F", "FAIL"
                    failCnt += 1
                    allPass = False
                    _loggingO.AddLine($"{stepName}: FAILED")

                Case "ERROR"
                    errCnt += 1
                    allPass = False
                    _loggingO.AddLine($"{stepName}: ERROR -> {If(String.IsNullOrWhiteSpace(errMsg), "(no detail)", errMsg)}")

                Case "ABORT", "ABORTED"  ' ✅ เพิ่ม case สำหรับ ABORT
                    abortCnt += 1
                    allPass = False
                    _loggingO.AddLine($"{stepName}: ABORTED")

                Case Else
                    unknownCnt += 1
                    allPass = False
                    _loggingO.AddLine($"{stepName}: UNKNOWN -> '{resultRaw}'")
            End Select
        Next

        _loggingO.AddLine($"Summary: PASS={passCnt}, FAIL={failCnt}, ERROR={errCnt}, ABORT={abortCnt}, UNKNOWN={unknownCnt}, TOTAL={passCnt + failCnt + errCnt + abortCnt + unknownCnt}")
        Return allPass AndAlso (passCnt > 0) AndAlso (abortCnt = 0)  ' ✅ ต้องไม่มี abort ด้วย
    End Function

    Private Sub btnStart_Click(sender As Object, e As EventArgs) Handles btnStart.Click

        If isTestRunning OrElse testWorker.IsBusy Then
            MsgBox("Test is already running!", vbExclamation, "Test In Progress")
            Return
        End If


        If String.IsNullOrWhiteSpace(txtSerial.Text) Then
            MsgBox("Please enter Serial Number", vbExclamation, "Serial Number Required")
            txtSerial.Focus()
            Return
        End If

        isTestRunning = True
        abortRequested = False


        EnableTestControls(False)


        UpdateLabel(test_result_lbl, "Test Result : TESTING...", Color.Blue)


        testWorker.RunWorkerAsync()

    End Sub

    Private Sub testWorker_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles testWorker.DoWork

        Try
            ' ✅ เรียก Test_Full โดยส่ง worker เข้าไป
            Dim result = Test_Full(testWorker)

            ' ✅ ส่งผลลัพธ์กลับ
            e.Result = result

            ' ตรวจสอบ cancellation
            If result IsNot Nothing AndAlso result.Length > 1 AndAlso CBool(result(1)) = True Then
                e.Cancel = True
            End If

        Catch ex As Exception
            _loggingO?.AddLine($"Error in testWorker_DoWork: {ex.Message}")
            e.Result = New Object() {False, False, ex}
        End Try
    End Sub

    ' ✅ Event: Report Progress (ทำงานใน UI Thread)
    Private Sub testWorker_ProgressChanged(sender As Object, e As System.ComponentModel.ProgressChangedEventArgs) Handles testWorker.ProgressChanged
        Try
            ' ✅ อัพเดท Progress Bar โดยใช้ค่า step จริง (e.ProgressPercentage = stepCount)
            If e.ProgressPercentage >= 0 AndAlso e.ProgressPercentage <= Main_pb.Maximum Then
                Main_pb.Value = e.ProgressPercentage
            End If

            ' ✅ อัพเดทข้อมูลเพิ่มเติม
            If e.UserState IsNot Nothing Then
                Dim data = e.UserState

                Dim rowIndex = data.RowIndex
                Dim stepName = data.StepName
                Dim stepNumber = data.StepNumber
                Dim totalSteps = data.TotalSteps
                Dim description = data.Description
                Dim progressPercent = data.ProgressPercent
                Dim elapsedTime = data.ElapsedTime

            End If

        Catch ex As Exception
            _loggingO?.AddLine($"Error in ProgressChanged: {ex.Message}")
        End Try
    End Sub

    ' ✅ Event: Completed (ทำงานใน UI Thread)
    Private Sub testWorker_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles testWorker.RunWorkerCompleted
        Try
            ' คืนสถานะ
            isTestRunning = False
            abortRequested = False
            EnableTestControls(True)

            If e.Error IsNot Nothing Then
                ' มี Exception
                UpdateLabel(test_result_lbl, "Test Result : ERROR", Color.DarkRed)
                MsgBox($"Test error:{vbCrLf}{e.Error.Message}", vbCritical, "Test Exception")
                _loggingO?.AddLine("Final Result: ERROR")

            ElseIf e.Cancelled Then
                ' ถูก Abort
                UpdateLabel(test_result_lbl, "Test Result : ABORTED", Color.DarkOrange)
                _loggingO?.AddLine("Final Result: ABORTED")

            ElseIf e.Result IsNot Nothing AndAlso TypeOf e.Result Is Object() Then
                ' ปกติ - ตรวจสอบผลลัพธ์
                Dim resultData = CType(e.Result, Object())
                Dim ok = CBool(resultData(0))
                Dim wasCancelled = CBool(resultData(1))

                If wasCancelled Then
                    UpdateLabel(test_result_lbl, "Test Result : ABORTED", Color.DarkOrange)
                    _loggingO?.AddLine("Final Result: ABORTED")
                ElseIf ok And Check_Result_DatagridView() = True Then
                    UpdateLabel(test_result_lbl, "Test Result : PASSED", Color.DarkGreen)
                    _loggingO?.AddLine("Final Result: PASSED ✓")
                Else
                    UpdateLabel(test_result_lbl, "Test Result : FAILED", Color.DarkRed)
                    _loggingO?.AddLine("Final Result: FAILED ✗")
                End If
            End If

            sEndTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")

            _loggingO?.AddLine($"Test Ended: {sEndTime}")
            _loggingO?.AddLine("=" & New String("=", 70))
            _loggingO?.AddLine("")
            _loggingO?.AddLine("Test sequence completed.")



        Catch ex As Exception
            _loggingO?.AddLine($"Error in RunWorkerCompleted: {ex.Message}")
            UpdateLabel(test_result_lbl, "Test Result : ERROR", Color.DarkRed)
        End Try

        Dim seconds As Double = (DateTime.Parse(sEndTime) - DateTime.Parse(sStartTime)).TotalSeconds

        _loggingO.AddLine("Saving log to server... " & sLog_Server_Path)
        _loggingO.Copy(sLog_Server_Path)
        Dim Results = "F"
        If (test_result_lbl.Text.IndexOf("PASSED") > -1) Then
            Results = "P"
        ElseIf (test_result_lbl.Text.IndexOf("FAILED") > -1) Then
            Results = "F"
        ElseIf (test_result_lbl.Text.IndexOf("ABORT") > -1) Then

            Results = "ABORT"
        End If

        If Not Results = "ABORT" Then
            Dim RepPath = IO.Path.Combine(sREP_Local_Path, "REP_" & txtSerial.Text.Trim() & "_" & DateTime.Parse(sStartTime).ToString("yyyy_mm_dd_HH_mm_ss") & $"_{Results}.log")
            Dim Rep = New Class_Report_AVIAT(RepPath)
            Rep.SetHeader(
                    serialODU:=txtSerial.Text.Trim(),
                    startTime:=sStartTime,
                    endTime:=sEndTime,
                    result:=Results,
                    username:="",
                    model:=sProduct_Select,
                    modelRev:="",
                    testTime:=seconds,
                    testTypeProduction:=test_type_lbl.Text.Trim(),
                    testSWRev:="",
                    ppdRev:="",
                    mfgLocID:="",
                    dev1:="",
                    dev2:="",
                    dev3:="",
                    sTypeTest:="RFTEST"
)

            'dgvTestSteps.Columns.Add("Step", "Step")
            'dgvTestSteps.Columns.Add("Description", "Description")
            'dgvTestSteps.Columns.Add("LowLimit", "Low")
            'dgvTestSteps.Columns.Add("HighLimit", "High")
            'dgvTestSteps.Columns.Add("Unit", "Unit")
            'dgvTestSteps.Columns.Add("CompareMode", "Compare")  ' ✅ ย่อชื่อ
            'dgvTestSteps.Columns.Add("Value", "Measured")
            'dgvTestSteps.Columns.Add("Result", "Result")
            'dgvTestSteps.Columns.Add("ErrorMessage", "Error Message")
            'dgvTestSteps.Columns.Add("Freq", "Freq")

            For Each row As DataGridViewRow In dgvTestSteps.Rows
                If row.IsNewRow Then Continue For
                Dim stepID As String = GetCellString(row, "Step")
                Dim description As String = GetCellString(row, "Description")
                Dim hi As String = GetCellString(row, "HighLimit")
                Dim lo As String = GetCellString(row, "LowLimit")
                Dim value As String = GetCellString(row, "Value")
                Dim unit As String = GetCellString(row, "Unit")
                Dim result As String = GetCellString(row, "Result")


                Rep.AddTest(testTime:="", testName:=$"{stepID} {description}", highLimit:=hi, lowLimit:=lo, reading:=value, result:=result, unit:=unit, "RFTEST")
            Next


            _loggingO.AddLine("Report saved to " & RepPath)

            Rep.CopyLogFileToFolder(sREP_Server_Path, True)
        End If




    End Sub

    Private Sub btnAbort_Click(sender As Object, e As EventArgs) Handles btnAbort.Click
        ' ตรวจสอบว่ามีการทดสอบอยู่หรือไม่
        If Not isTestRunning AndAlso Not testWorker.IsBusy Then
            MsgBox("No test is running.", vbInformation, "Abort Test")
            Return
        End If

        ' ยืนยันการ Abort
        Dim result = MessageBox.Show(
        "Are you sure you want to abort the test?" & vbCrLf & vbCrLf &
        "• All remaining steps will be marked as ABORTED" & vbCrLf &
        "• Test result will be invalid" & vbCrLf &
        "• This action cannot be undone",
        "Abort Test Confirmation",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Warning,
        MessageBoxDefaultButton.Button2
    )

        If result = DialogResult.Yes Then
            ' ✅ ส่งสัญญาณ cancellation
            abortRequested = True
            testWorker.CancelAsync()

            _loggingO?.AddLine("")
            _loggingO?.AddLine("=" & New String("=", 70))
            _loggingO?.AddLine("===== USER REQUESTED TEST ABORT =====")
            _loggingO?.AddLine($"Abort Time: {DateTime.Now:yyyy-MM-dd HH:mm:ss}")
            _loggingO?.AddLine("=" & New String("=", 70))

            ' อัพเดท UI
            UpdateButton(btnAbort, "Aborting...", False, Color.Orange)
            UpdateLabel(test_result_lbl, "Test Result : ABORTING...", Color.Orange)
        End If
    End Sub

#End Region

#Region "Logger"
    Private Sub Log(message As String)
        RichTextBox_Log.AppendText("[" & Now.ToString("HH:mm:ss") & "] " & message & vbCrLf)
        RichTextBox_Log.ScrollToCaret()
    End Sub
#End Region
#Region "UI Thread Safe"
    Private Sub EnableTestControls(enable As Boolean)
        If Me.InvokeRequired Then
            Me.Invoke(Sub() EnableTestControls(enable))
            Return
        End If

        Try
            ' ปุ่มหลัก
            btnStart.Enabled = enable
            btnAbort.Enabled = Not enable

            ' Text inputs
            txtSerial.Enabled = enable

            ' เปลี่ยนสีปุ่ม Abort
            If Not enable Then
                btnAbort.BackColor = Primary.Red500.ToColor()
                btnAbort.Text = "Abort Test"
            Else
                btnAbort.BackColor = Color.Gray
                btnAbort.Text = "Abort"
            End If

            ' Update cursor
            Me.Cursor = If(enable, Cursors.Default, Cursors.WaitCursor)

        Catch ex As Exception
            _loggingO?.AddLine($"Error in EnableTestControls: {ex.Message}")
        End Try
    End Sub

    ' ✅ Thread-safe: Update Label
    Private Sub UpdateLabel(lbl As Label, text As String, Optional color As Color = Nothing)
        If lbl.InvokeRequired Then
            lbl.Invoke(Sub() UpdateLabel(lbl, text, color))
        Else
            lbl.Text = text
            If color <> Nothing Then
                lbl.ForeColor = color
            End If
        End If
    End Sub

    ' ✅ Thread-safe: Update RichTextBox
    Private Sub UpdateRichTextBox(rtb As RichTextBox, text As String, Optional append As Boolean = True)
        If rtb.InvokeRequired Then
            rtb.Invoke(Sub() UpdateRichTextBox(rtb, text, append))
        Else
            If append Then
                rtb.AppendText(text & vbCrLf)
                rtb.SelectionStart = rtb.Text.Length
                rtb.ScrollToCaret()
            Else
                rtb.Text = text
            End If
        End If
    End Sub

    ' ✅ Thread-safe: Enable/Disable Control
    Private Sub SetControlEnabled(ctrl As Control, enabled As Boolean)
        If ctrl.InvokeRequired Then
            ctrl.Invoke(Sub() SetControlEnabled(ctrl, enabled))
        Else
            ctrl.Enabled = enabled
        End If
    End Sub

    ' ✅ Thread-safe: Set Button Properties
    Private Sub UpdateButton(btn As MaterialButton, text As String, enabled As Boolean, Optional backColor As Color = Nothing)
        If btn.InvokeRequired Then
            btn.Invoke(Sub() UpdateButton(btn, text, enabled, backColor))
        Else
            btn.Text = text
            btn.Enabled = enabled
            If backColor <> Nothing Then
                btn.BackColor = backColor
            End If
        End If
    End Sub

    ' ✅ Thread-safe: Update DataGridView Cell
    Private Sub UpdateDataGridViewCell(dgv As DataGridView, rowIndex As Integer, columnName As String, value As Object)
        If dgv.InvokeRequired Then
            dgv.Invoke(Sub() UpdateDataGridViewCell(dgv, rowIndex, columnName, value))
        Else
            If rowIndex >= 0 AndAlso rowIndex < dgv.Rows.Count Then
                dgv.Rows(rowIndex).Cells(columnName).Value = value
            End If
        End If
    End Sub


#End Region
End Class
