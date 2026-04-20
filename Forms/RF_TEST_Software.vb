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
Imports System.Text.RegularExpressions


Public Class RF_TEST_Software

#Region "Fields"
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
    ' Framework components

    Private _profileLoader As ProfileLoader
    Private _sequenceRunner As SequenceRunner
    Private _testEngine As TestEngine
    Private _pathManager As PathManager

    ' Current state
    Private _selectedProfile As String = ""
    Private _selectedMode As String = ""

    ' Menu items
    Private profileSubMenus As New List(Of ToolStripMenuItem)
    Private modeSubMenus As New List(Of ToolStripMenuItem)


    Private ProfilePath As String = ""


    ' VNA State Management
    Private _vnaExecuted As Boolean = False
    Private _vnaMarkerValues As New List(Of VNA_MarkerValue)
    Private _vnaDataCache As New Dictionary(Of Integer, Double)  ' ← เปลี่ยนเป็น Integer
    Private _vnaStepMappings As New Dictionary(Of String, Integer)  ' ← เปลี่ยนเป็น Integer
    Private _vnaSweepData As VNA_SweepData = Nothing

    ' เพิ่ม abort flag
    Private _abortRequested As Boolean = False

    Private _sessionInfo As TestSessionInfo
    Public Property abortRequested As Boolean
        Get
            Return _abortRequested
        End Get
        Set(value As Boolean)
            _abortRequested = value
        End Set
    End Property


    ' ✅ Function สำหรับ reset flag

    ' ✅ ใช้ aliases จาก Module_Variable เพื่อไม่ให้ซ้ำ
    Private ReadOnly Property stepNameToRowMap As Dictionary(Of String, Integer)
        Get
            Return rowNameToIndexMap
        End Get
    End Property
    Private _stopOnFail As Boolean = False

    Private isTestRunning As Boolean = False

    Private WithEvents testWorker As New System.ComponentModel.BackgroundWorker()

    Private iLogInFail = 0

#End Region

#Region "Form Initialization"
    Private Sub Form_Main_Activated(sender As Object, e As EventArgs) Handles MyBase.Activated
        txtSerial.Focus()
        txtSerial.SelectAll()
    End Sub

    Private Sub Form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.CenterToScreen()
        Me.Text = "RF Test Software"

        materialSkinManager = MaterialSkin.MaterialSkinManager.Instance
        materialSkinManager.AddFormToManage(Me)
        materialSkinManager.Theme = MaterialSkinManager.Themes.LIGHT
        materialSkinManager.ColorScheme = New ColorScheme(Primary.Green600, Primary.Green700,
                                                      Primary.Green200, Accent.Red100, TextShade.WHITE)

        test_result_lbl.Text = "READY"
        test_result_lbl.ForeColor = Color.Black
        test_result_lbl.BackColor = Color.LightGray

        btnStart.Enabled = False    ' ✅ ปิดไว้ก่อน รอ PreTest เสร็จ
        btnAbort.Enabled = False

        Try
            Load_Variable()
            InitializeFramework()
            InitialLogger()
            InitDataGridView()
            InitialMenuStrip()
        Catch ex As Exception
            MessageBox.Show($"Init error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End Try

        If PFS4.PFS_Data_Server.sPFS_Enable = "Y" Then
            PFS_Login()
            PFS4.Read_File_Login(PFS4.PFS_Data_Server.sPFS_Login_File_Name)
            _mainLogger.Info($"PFS USER={PFS4.PFS_Data_Server.sPFS_User_Name}")
            _mainLogger.Info($"PFS OP={PFS4.PFS_Data_Varirable.sPFS_OperationCode}")
            _mainLogger.Info($"Work Center={PFS4.PFS_Data_Varirable.sPFS_Work_Center}")

            If PFS4.PFS_Data_Server.bPFS_Simulate Then
                PFS4.PFS_Data_Server.sPFS_User_Name = "PFS Simulate Mode"
            End If
        End If

        'Dim result = ExecutePreTest()


        'If result.Status = "P" Then
        '                               test_result_lbl.Text = "READY"
        '                               test_result_lbl.ForeColor = Color.White
        '                               test_result_lbl.BackColor = Color.Green
        '                               btnStart.Enabled = True
        '                           Else
        '                               test_result_lbl.Text = "PRE-TEST FAIL"
        '                               test_result_lbl.ForeColor = Color.White
        '                               test_result_lbl.BackColor = Color.Red
        '                               btnStart.Enabled = False
        '                               MessageBox.Show($"Pre-test failed:{Environment.NewLine}{result.ErrorMessage}",
        '                    "Equipment Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        '                           End If

        'CloseAllEquipment(_mainLogger)

        btnStart.Enabled = True    ' ✅ ปิดไว้ก่อน รอ PreTest เสร็จ
        btnAbort.Enabled = True

        txtSerial.Focus()
        txtSerial.SelectAll()
    End Sub


    Private Sub InitializeFramework()
        Try
            ' Create Logger
            _mainLogger = Logger.GetLogger("Communicator")


            ' Attach RichTextBox
            If RichTextBox_Log IsNot Nothing Then
                _mainLogger.UseRichTextBox(RichTextBox_Log)
            End If

            _mainLogger.Info("========================================")
            _mainLogger.Info("RF Test Framework Initialized")
            _mainLogger.Info("Version: 1.0.0")
            _mainLogger.Info("========================================")

            _sessionInfo = New TestSessionInfo With {
            .StartTime = DateTime.Now,
            .Station = Environment.MachineName
        }

            ' Create components
            _profileLoader = New ProfileLoader(Class_InI, _mainLogger)
            _sequenceRunner = New SequenceRunner(dgvTestSteps, _mainLogger, Me, _sessionInfo)
            _testEngine = New TestEngine(_mainLogger)
            _pathManager = New PathManager(Class_InI, _mainLogger)

            _testEngine.StopOnFail = _stopOnFail

            _pathManager.CreateAllFolders()

            ' ✅ Subscribe to ALL events
            AddHandler _testEngine.TestCompleted, AddressOf OnTestCompleted
            AddHandler _testEngine.TestError, AddressOf OnTestError
            AddHandler _testEngine.StepCompleted, AddressOf OnStepCompleted
            AddHandler _testEngine.ProgressChanged, AddressOf OnProgressChanged


            _mainLogger.Info("All event handlers subscribed successfully")
            _mainLogger.Info("Framework components initialized successfully")

        Catch ex As Exception
            ErrorHandler.ShowErrorDialog("Initialization Error", ex)
            Throw
        End Try
    End Sub

#End Region

#Region "MenuStrip Initialization"

    Private Sub InitialMenuStrip()
        Try
            Dim fileMenu As New ToolStripMenuItem("File")
            Dim ProfileMenu As New ToolStripMenuItem("Profile")
            Dim Setting As New ToolStripMenuItem("Setting")
            Dim DIAGMenu As New ToolStripMenuItem("Diagnostics")
            Dim Mode As New ToolStripMenuItem("Mode")

            ' Create Profile menu items
            For Each model In Model_List
                Dim profileSubItem As New ToolStripMenuItem(model)
                profileSubItem.CheckOnClick = True
                AddHandler profileSubItem.Click, AddressOf ProfileSub_Click
                profileSubMenus.Add(profileSubItem)
                ProfileMenu.DropDownItems.Add(profileSubItem)
            Next

            ' Create Mode menu items
            For Each sMode In Mode_List
                Dim modeSubItem As New ToolStripMenuItem(sMode)
                modeSubItem.CheckOnClick = True
                AddHandler modeSubItem.Click, AddressOf ModeSub_Click
                modeSubMenus.Add(modeSubItem)
                Mode.DropDownItems.Add(modeSubItem)
            Next

            Dim stopOnFail As New ToolStripMenuItem("Stop on Fail")
            Setting.DropDownItems.Add(stopOnFail)

            ' Add to menu strip
            Main_Menu_Strip.Items.Add(fileMenu)
            Main_Menu_Strip.Items.Add(ProfileMenu)
            Main_Menu_Strip.Items.Add(Mode)
            Main_Menu_Strip.Items.Add(DIAGMenu)
            Main_Menu_Strip.Items.Add(Setting)

            AddHandler stopOnFail.Click, AddressOf stopOnFail_Click
            AddHandler DIAGMenu.Click, AddressOf DiagMenu_Click

            ' Set defaults
            stopOnFail.Checked = True
            stopOnFail.PerformClick()

            ' Select first profile
            If profileSubMenus.Count > 0 Then
                profileSubMenus(0).Checked = True
                profileSubMenus(0).PerformClick()
            End If

            ' Select first mode
            If modeSubMenus.Count > 0 Then
                modeSubMenus(0).Checked = True
                modeSubMenus(0).PerformClick()
            End If

        Catch ex As Exception
            _mainLogger.Error("InitialMenuStrip error: " & ex.Message)
        End Try
    End Sub

#End Region

#Region "Menu Click Handlers"

    Private Sub ProfileSub_Click(sender As Object, e As EventArgs)
        Try
            Dim clickedItem As ToolStripMenuItem = DirectCast(sender, ToolStripMenuItem)

            ' Uncheck other items
            For Each item In profileSubMenus

                item.Checked = False

            Next
            clickedItem.Checked = True
            _selectedProfile = clickedItem.Text

            _mainLogger.Info("")
            _mainLogger.Info("=== Profile Selected ===")
            _mainLogger.Info("Profile: " & _selectedProfile)
            Profile_Select_Label.Text = _selectedProfile

            ResetTxtSerial()
            ' Load profilee
            If _profileLoader.LoadProfile(_selectedProfile, dgvTestSteps) Then
                _mainLogger.Info("Profile loaded successfully")
                Me.Text = "RF Test Software - " & _selectedProfile
            Else
                _mainLogger.Error("Failed to load profile")
                MessageBox.Show("Failed to load profile: " & _selectedProfile,
                              "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If

        Catch ex As Exception
            ErrorHandler.LogError(_mainLogger, "ProfileSub_Click", ex)
            ErrorHandler.ShowErrorDialog("Profile Load Error", ex)
        End Try
    End Sub


    Private Sub ModeSub_Click(sender As Object, e As EventArgs)
        Try
            Dim clickedItem As ToolStripMenuItem = DirectCast(sender, ToolStripMenuItem)

            ' Uncheck other items
            For Each item In modeSubMenus

                item.Checked = False

            Next
            clickedItem.Checked = True
            _selectedMode = clickedItem.Text
            test_type_lbl.Text = _selectedMode
            _mainLogger.Info("Mode selected: " & _selectedMode)

        Catch ex As Exception
            _mainLogger.Error("ModeSub_Click error: " & ex.Message)
        End Try
    End Sub


    Private Sub stopOnFail_Click(sender As Object, e As EventArgs)
        Try
            Dim item As ToolStripMenuItem = DirectCast(sender, ToolStripMenuItem)
            item.Checked = Not item.Checked
            ' Toggle และเก็บค่า
            _stopOnFail = item.Checked

            ' Pass ค่าไปที่ TestEngine
            If _testEngine IsNot Nothing Then
                _testEngine.StopOnFail = _stopOnFail
            End If

            _mainLogger.Info("Stop on Fail: " & If(_stopOnFail, "Enabled", "Disabled"))

        Catch ex As Exception
            _mainLogger.Error("stopOnFail_Click error: " & ex.Message)
        End Try
    End Sub


    Private Sub DiagMenu_Click(sender As Object, e As EventArgs)
        Try
            _mainLogger.Info("Diagnostics menu clicked")
            Dim diagForm As New DiagnosticsForm()
            diagForm.ShowDialog()
        Catch ex As Exception
            _mainLogger.Error("DiagMenu_Click error: " & ex.Message)
        End Try
    End Sub

#End Region

#Region "Test Execution"

    Private Sub Set_Default_System()
        Try

            If Class_Arduino Is Nothing Then
                Class_Arduino = New Class_Arduino_Comport(Sub(m) _mainLogger.AddLine(m))
                _mainLogger.AddLine($"{Class_Arduino.Prefix_String} : Created new Arduino instance")
                Class_Arduino.AutoOpenIfClosed = False
            End If

            If Not Class_Arduino.Open(sComport_Arduino, 115200) Then
                Throw New Exception($"{Class_Arduino.Prefix_String} : Failed to open Arduino COM port: {sComport_Arduino}")
            Else
                _mainLogger.AddLine($"{Class_Arduino.Prefix_String} : COM port opened successfully (115200 baud)")
                If Not Class_Arduino.RelayAllClear() Then
                    Throw New Exception($"{Class_Arduino.Prefix_String} : Failed to clear all relays")

                End If


                Class_Arduino.Close()
                _mainLogger.AddLine($"{Class_Arduino.Prefix_String} : All relays cleared successfully")
                _mainLogger.AddLine($"{Class_Arduino.Prefix_String} : ✅ Arduino/Relay Control: PASS")
            End If



            ' Clear all relays


        Catch ex As Exception
            _mainLogger.AddLine($"{Class_Arduino.Prefix_String} : ❌ Arduino/Relay Control: FAILED - {ex.Message}")
        End Try

    End Sub

    Private Sub btnStart_Click(sender As Object, e As EventArgs) Handles btnStart.Click
        Try
            txtSerial.Enabled = False
            If _testEngine.IsRunning Then
                MessageBox.Show("Test is already running!", "Warning",
                          MessageBoxButtons.OK, MessageBoxIcon.Warning)
                ResetTxtSerial()
                Return
            End If

            If dgvTestSteps.Rows.Count = 0 Then
                MessageBox.Show("Please load a profile first", "Warning",
                          MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtSerial.Focus()
                ResetTxtSerial()
                Return
            End If

            If txtSerial.Text = "" And Not _selectedProfile.Contains("Calibration") Then
                MessageBox.Show("Please scan the serial number", "Warning",
                          MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtSerial.Focus()
                ResetTxtSerial()
                Return
            End If


            If (PFS4.PFS_Data_Server.sPFS_Enable = "Y") Then
                PFS_Query()
                If (PFS4.PFS_Data_Varirable.bPFS_Query = False) Then

                    test_result_lbl.Text = "Abort"
                    ResetTxtSerial()
                    Return
                End If
            End If



            ' Update session info ก่อนเริ่ม test
            _sessionInfo.StartTime = DateTime.Now
            _sessionInfo.SerialNumber = txtSerial.Text.Trim()  ' ← จาก textbox
            _sessionInfo.Profile = _selectedProfile
            _sessionInfo.Mode = _selectedMode
            _sessionInfo.OperatorName = Environment.UserName  ' หรือจาก login
            _sessionInfo.RepName = "REP_" & _sessionInfo.SerialNumber & "_" & _sessionInfo.StartTime.ToString("yyyyMMdd_HHmmss")
            _sessionInfo.LogName = "LOG_" & _sessionInfo.SerialNumber & "_" & _sessionInfo.StartTime.ToString("yyyyMMdd_HHmmss")
            _sessionInfo.CalName = "CAL_" & _sessionInfo.SerialNumber & "_" & _sessionInfo.StartTime.ToString("yyyyMMdd_HHmmss")


            _mainLogger = Logger.GetLogger("Communicator")
            _mainLogger.InitLogger(_pathManager.GetLogPath_Local,
                              "LOG_" & $"{txtSerial.Text.Trim()}_" & _sessionInfo.StartTime.ToString("yyyyMMdd_HHmmss") & ".log",
                              Logger.LogTarget.Both)


            ' Attach RichTextBox
            If RichTextBox_Log IsNot Nothing Then
                _mainLogger.UseRichTextBox(RichTextBox_Log)
                RichTextBox_Log.Text = ""
            End If

            ' Log session info
            _mainLogger.Info("==============================================")
            _mainLogger.Info("TEST SESSION START")
            _mainLogger.Info($"Serial Number: {_sessionInfo.SerialNumber}")
            _mainLogger.Info($"Start Time: {_sessionInfo.StartTime:yyyy-MM-dd HH:mm:ss}")
            _mainLogger.Info($"Profile: {_sessionInfo.Profile}")
            _mainLogger.Info($"Mode: {_sessionInfo.Mode}")
            _mainLogger.Info($"Operator: {_sessionInfo.OperatorName}")
            _mainLogger.Info($"Station: {_sessionInfo.Station}")
            _mainLogger.Info($"Report Name: {_sessionInfo.RepName}")
            _mainLogger.Info($"Log Name: {_sessionInfo.LogName}")
            _mainLogger.Info("==============================================")


            ClearTestResults()

            ' Reset states...
            abortRequested = False
            _vnaExecuted = False
            _vnaDataCache.Clear()

            ' Update UI...
            test_result_lbl.Text = "TESTING..."
            test_result_lbl.ForeColor = Color.White
            test_result_lbl.BackColor = Color.Blue

            btnStart.Enabled = False
            btnAbort.Enabled = True

            ' Run test in background
            Dim testTask As New Threading.Tasks.Task(Sub()
                                                         Try
                                                             Dim sequence = _sequenceRunner.BuildSequence("Test: " & _selectedProfile)

                                                             If sequence IsNot Nothing AndAlso sequence.Steps.Count > 0 Then
                                                                 _testEngine.ExecuteSequence(sequence)
                                                             Else
                                                                 Throw New Exception("Failed to build test sequence")
                                                             End If

                                                         Catch ex As Exception
                                                             ErrorHandler.LogError(_mainLogger, "Test Execution", ex)
                                                             ' ... error handling ...
                                                         End Try
                                                     End Sub)

            testTask.Start()

        Catch ex As Exception
            ErrorHandler.LogError(_mainLogger, "Button_Start_Click", ex)
            ErrorHandler.ShowErrorDialog("Start Test Error", ex)
            btnStart.Enabled = True
            btnAbort.Enabled = False
            ResetTxtSerial()
        End Try
    End Sub

    Private Sub btnAbort_Click(sender As Object, e As EventArgs) Handles btnAbort.Click
        Try
            If Not _testEngine.IsRunning Then
                MessageBox.Show("No test is running", "Info",
                          MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            ' ขอ confirmation
            Dim result = MessageBox.Show(
            "Are you sure you want to abort the current test?" & vbCrLf & vbCrLf &
            "The test will stop after the current step completes.",
            "Abort Test",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning)

            If result = DialogResult.Yes Then
                _mainLogger.Info("==============================================")
                _mainLogger.Info("USER REQUESTED ABORT")
                _mainLogger.Info("==============================================")

                ' Set abort flag
                abortRequested = True

                ' Disable abort button (ป้องกันกดซ้ำ)
                btnAbort.Enabled = False
                btnAbort.Text = "ABORTING..."

                _mainLogger.Info("Abort request sent - waiting for current step to complete...")
            End If

        Catch ex As Exception
            ErrorHandler.LogError(_mainLogger, "btnAbort_Click", ex)
            MessageBox.Show("Error requesting abort: " & ex.Message,
                      "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
#End Region

#Region "Test Functions"

    Public Sub CloseAllEquipment(logger As Logger)
        logger.AddLine("==============================================")
        logger.AddLine("CLOSING ALL EQUIPMENT")
        logger.AddLine("==============================================")

        ' Arduino / Relay
        Try
            If Class_Arduino IsNot Nothing Then
                Relay_AllOff(Class_Arduino, logger)
                Class_Arduino.Close()
                logger.AddLine("Arduino closed")
            End If
        Catch ex As Exception
            logger.AddLine($"✗ Arduino close error: {ex.Message}")
        End Try

        ' VNA
        Try
            If Class_VNA IsNot Nothing AndAlso Class_VNA.Connected Then
                Class_VNA.Close()
                logger.AddLine("VNA closed")
            End If
        Catch ex As Exception
            logger.AddLine($"✗ VNA close error: {ex.Message}")
        End Try

        ' Power Supply 2612B
        Try
            If Class_System_Source_2612B IsNot Nothing Then
                Class_System_Source_2612B.Close()
                logger.AddLine("PS 2612B closed")
            End If
        Catch ex As Exception
            logger.AddLine($"✗ PS 2612B close error: {ex.Message}")
        End Try

        ' Power Supply UNIT
        Try
            If Class_Power_Supply_UNIT IsNot Nothing Then
                Class_Power_Supply_UNIT_Close()
                logger.AddLine("PS UNIT closed")
            End If
        Catch ex As Exception
            logger.AddLine($"✗ PS UNIT close error: {ex.Message}")
        End Try

        ' Boonton
        Try
            If BoontonRTP5000.devicehandle <> 0 Then
                BoontonRTP5000.PwrSnsr_close(BoontonRTP5000.devicehandle)
                logger.AddLine("Boonton closed")
            End If
        Catch ex As Exception
            logger.AddLine($"✗ Boonton close error: {ex.Message}")
        End Try

        ' WTM4K
        Try
            If _Comport_WTM4k IsNot Nothing Then
                _Comport_WTM4k.Close()
                logger.AddLine("WTM4K closed")
            End If
        Catch ex As Exception
            logger.AddLine($"✗ WTM4K close error: {ex.Message}")
        End Try

        logger.AddLine("==============================================")
        logger.AddLine("ALL EQUIPMENT CLOSED")
        logger.AddLine("==============================================")
    End Sub

    Public Function ExecutePreTest(Optional rowData As TestRowData = Nothing, Optional ByVal logger As Logger = Nothing) As StepResult
        Dim retryCount As Integer = 0
        Const MAX_RETRIES As Integer = 3

        If logger Is Nothing Then logger = _mainLogger

        logger.AddLine("==============================================")
        logger.AddLine("PRE-TEST START")
        logger.AddLine("==============================================")

RetryTest:
        Try
            Dim allSystemsOk As Boolean = True
            Dim failedSystems As New List(Of String)
            Dim primaryErrorCode As String = ""

            logger.AddLine("1. Initializing Arduino/Relay Control...")
            If abortRequested Then GoTo AbortPreTest

            Try
                If Class_Arduino IsNot Nothing Then
                    Class_Arduino.Close()
                    logger.AddLine($"{Class_Arduino.Prefix_String} : Closing previous connection")
                End If

                Class_Arduino = New Class_Arduino_Comport(Sub(m) logger.AddLine(m))

                If Not Class_Arduino.Open(Arduino_COM.Com, Arduino_COM.BaudRate) Then
                    Throw New Exception($"Failed to open Arduino COM port: {Arduino_COM.Com}")
                End If
                logger.AddLine($"{Class_Arduino.Prefix_String} : COM port opened ({Arduino_COM.BaudRate} baud)")

                Delay_mSec(500) ' Short delay to ensure connection is stable

                If Relay_AllOff(Class_Arduino, logger) Then
                    logger.AddLine("Relay all clear")

                    ' อ่านกลับตรวจสอบ
                    'Relay_LogAllStates(Class_Arduino, _mainlogger_Relay)
                Else
                    Throw New Exception("✗ Failed to relay all clear")
                End If
                logger.AddLine($"{Class_Arduino.Prefix_String} : ✅ Arduino/Relay Control: PASS")

            Catch ex As Exception
                allSystemsOk = False
                failedSystems.Add("Arduino/Relay")
                logger.AddLine($"{If(Class_Arduino IsNot Nothing, Class_Arduino.Prefix_String, "Arduino")} : ❌ FAILED - {ex.Message}")
            End Try

            logger.AddLine("2. Initializing VNA...")
            If abortRequested Then GoTo AbortPreTest

            Try
                Dim vnaResult = Initial_VNA(logger)
                If Not vnaResult.Result Then Throw New Exception("VNA initialization failed")
                logger.AddLine($"{sVNA_Info} : VNA connection established")

                Dim vnaInfoOk As Boolean = False
                For vnaInfoRetry As Integer = 1 To 10
                    If abortRequested Then GoTo AbortPreTest
                    If Class_VNA_OPEN(logger) Then
                        vnaInfoOk = True
                        logger.AddLine($"{sVNA_Info} : VNA information retrieved")
                        Exit For
                    End If
                    logger.AddLine($"{sVNA_Info} : Failed to get VNA info (Attempt {vnaInfoRetry}/10)")
                    If vnaInfoRetry < 10 Then Delay_Sec(5)
                Next

                If Not vnaInfoOk Then
                    logger.AddLine($"{sVNA_Info} : Warning: Could not retrieve VNA info after 10 attempts")
                End If

                If Class_VNA Is Nothing OrElse Not Class_VNA.Connected Then
                    Throw New Exception("VNA communication verification failed")
                End If
                logger.AddLine($"{sVNA_Info} : ✅ VNA: PASS")

            Catch ex As Exception
                allSystemsOk = False
                failedSystems.Add("VNA")
                logger.AddLine($"{sVNA_Info} : ❌ FAILED - {ex.Message}")
            End Try

            logger.AddLine("3. Initializing Power Supply 2612B...")
            If abortRequested Then GoTo AbortPreTest

            Try
                If Not Class_System_Source_2612B_System_Source_Open(logger) Then
                    Throw New Exception("PS 2612B initialization failed")
                End If
                logger.AddLine($"{s2612B_Info} : PS 2612B connection established")

                If Not Class_System_Source_2612B__Get_Information(logger) Then
                    logger.AddLine($"{s2612B_Info} : Warning: Could not retrieve PS 2612B information")
                End If
                logger.AddLine($"{s2612B_Info} : ✅ PS 2612B: PASS")

            Catch ex As Exception
                allSystemsOk = False
                failedSystems.Add("PS 2612B")
                logger.AddLine($"{s2612B_Info} : ❌ FAILED - {ex.Message}")
            End Try

            logger.AddLine("4. Initializing Power Supply UNIT...")
            If abortRequested Then GoTo AbortPreTest

            Try
                If Not Class_Power_Supply_UNIT_Open(logger) Then
                    Throw New Exception("PS UNIT initialization failed")
                End If
                logger.AddLine($"{sUnit_Info} : PS UNIT connection established")

                If Not Class_Power_Supply_UNIT_Get_Information(logger) Then
                    logger.AddLine($"{sUnit_Info} : Warning: Could not retrieve PS UNIT information")
                End If
                logger.AddLine($"{sUnit_Info} : ✅ PS UNIT: PASS")

            Catch ex As Exception
                allSystemsOk = False
                failedSystems.Add("PS UNIT")
                logger.AddLine($"{sUnit_Info} : ❌ FAILED - {ex.Message}")
            End Try

            logger.AddLine("5. Initializing BOONTON Power meter...")
            If abortRequested Then GoTo AbortPreTest

            Try
                BoontonRTP5000.Logger = Sub(msg) logger.AddLine(msg)
                BoontonRTP5000.EnableLogging = True
                BoontonRTP5000.LogTag = "Boonton"
                BoontonRTP5000.UseDllFolder(sBoonton_Path)

                Dim sb As New StringBuilder(4096)
                Dim rc = BoontonRTP5000.PwrSnsr_FindResources("|", sb.Capacity, sb)
                BoontonRTP5000.CheckResultCode(rc, "PwrSnsr_FindResources")
                Dim resources = sb.ToString().Split({"|"c}, StringSplitOptions.RemoveEmptyEntries)
                If resources.Length = 0 Then Throw New Exception("No resources found")
                logger.AddLine($"Found {resources(0)} Boonton resources")
                If resources(0).Trim = sBoonton_VISA Then
                    logger.AddLine($"Resource matched: {sBoonton_VISA}")
                End If

                If BoontonRTP5000.devicehandle <> 0 Then
                    BoontonRTP5000.PwrSnsr_close(BoontonRTP5000.devicehandle)
                End If

                rc = BoontonRTP5000.PwrSnsr_init(sBoonton_VISA, BoontonRTP5000.devicehandle)
                BoontonRTP5000.CheckResultCode(rc, $"PwrSnsr_init device id = {BoontonRTP5000.devicehandle}")

                rc = BoontonRTP5000.PwrSnsr_SetEnabled(BoontonRTP5000.devicehandle, "CH1", 1)
                BoontonRTP5000.CheckResultCode(rc, "Setting channel 1 to enabled")

                rc = BoontonRTP5000.PwrSnsr_SetBandwidth(BoontonRTP5000.devicehandle, "CH1", Boonton5000.PwrSnsrBandwidthEnum.PwrSnsrBandwidthHigh)
                BoontonRTP5000.CheckResultCode(rc, "Setting bandwidth channel 1 to HIGH")

                Dim bandwidth As Boonton5000.PwrSnsrBandwidthEnum
                rc = BoontonRTP5000.PwrSnsr_GetBandwidth(BoontonRTP5000.devicehandle, "CH1", bandwidth)
                BoontonRTP5000.CheckResultCode(rc, "Read bandwidth channel 1")
                logger.AddLine($"Bandwidth CH1: {bandwidth.ToString()}")

                rc = BoontonRTP5000.PwrSnsr_SetUnits(BoontonRTP5000.devicehandle, "CH1", Boonton5000.PwrSnsrUnitsEnum.PwrSnsrUnitsdBm)
                BoontonRTP5000.CheckResultCode(rc, "Setting channel 1 unit to DBM")

                Dim unit As Boonton5000.PwrSnsrUnitsEnum
                rc = BoontonRTP5000.PwrSnsr_GetUnits(BoontonRTP5000.devicehandle, "CH1", unit)
                BoontonRTP5000.CheckResultCode(rc, $"Getting channel 1 unit {unit.ToString}")

                rc = BoontonRTP5000.PwrSnsr_SetAverage(BoontonRTP5000.devicehandle, "CH1", 128)
                BoontonRTP5000.CheckResultCode(rc, "Setting averaging samples CH1 to 128")

                Dim sbuf As Integer
                rc = BoontonRTP5000.PwrSnsr_GetAverage(BoontonRTP5000.devicehandle, "CH1", sbuf)
                BoontonRTP5000.CheckResultCode(rc, $"Read averaging samples CH1: {sbuf}")

                Dim state As Boonton5000.PwrSnsrFilterStateEnum
                rc = BoontonRTP5000.PwrSnsr_GetFilterState(BoontonRTP5000.devicehandle, "CH1", state)
                BoontonRTP5000.CheckResultCode(rc, "Read filter state CH1")
                logger.AddLine($"Filter state CH1: {state.ToString()}")

                Dim filter_time As Single
                rc = BoontonRTP5000.PwrSnsr_GetFilterTime(BoontonRTP5000.devicehandle, "CH1", filter_time)
                BoontonRTP5000.CheckResultCode(rc, "Read filter time CH1")
                logger.AddLine($"Filter time CH1: {filter_time} seconds")

                rc = BoontonRTP5000.PwrSnsr_SetTermAction(BoontonRTP5000.devicehandle, "CH1", Boonton5000.PwrSnsrTermActionEnum.PwrSnsrTermActionStop)
                BoontonRTP5000.CheckResultCode(rc, "Setting termination action CH1 to STOP")

                Dim term_action As Boonton5000.PwrSnsrTermActionEnum
                rc = BoontonRTP5000.PwrSnsr_GetTermAction(BoontonRTP5000.devicehandle, "CH1", term_action)
                BoontonRTP5000.CheckResultCode(rc, $"Read termination action CH1: {term_action.ToString}")

                rc = BoontonRTP5000.PwrSnsr_SetTermTime(BoontonRTP5000.devicehandle, "CH1", 3)
                BoontonRTP5000.CheckResultCode(rc, "Setting termination time CH1 to 3 seconds")

                Dim term_time As Single
                rc = BoontonRTP5000.PwrSnsr_GetTermTime(BoontonRTP5000.devicehandle, "CH1", term_time)
                BoontonRTP5000.CheckResultCode(rc, $"Read termination time CH1: {term_time} seconds")

                rc = BoontonRTP5000.PwrSnsr_SetTermCount(BoontonRTP5000.devicehandle, "CH1", 4096.0)
                BoontonRTP5000.CheckResultCode(rc, "Setting termination count CH1 to 4096")

                Dim term_count As Double
                rc = BoontonRTP5000.PwrSnsr_GetTermCount(BoontonRTP5000.devicehandle, "CH1", term_count)
                BoontonRTP5000.CheckResultCode(rc, $"Read termination count CH1: {term_count}")

                rc = BoontonRTP5000.PwrSnsr_SetGating(BoontonRTP5000.devicehandle, "CH1", Boonton5000.PwrSnsrStatGatingEnum.PwrSnsrStatGatingFreeRun)
                BoontonRTP5000.CheckResultCode(rc, "Setting gating CH1 to FREE RUN")

                rc = BoontonRTP5000.PwrSnsr_SetInitiateContinuous(BoontonRTP5000.devicehandle, 1)
                BoontonRTP5000.CheckResultCode(rc, "Setting initiate to CONTINUOUS")

                logger.AddLine("Boonton: ✅ BOONTON: PASS")

            Catch ex As Exception
                allSystemsOk = False
                failedSystems.Add("BOONTON")
                logger.AddLine($"Boonton: ❌ FAILED - {ex.Message}")
            Finally
                If BoontonRTP5000.devicehandle = 0 Then
                    Try
                        BoontonRTP5000.PwrSnsr_close(BoontonRTP5000.devicehandle)
                        logger.AddLine("Boonton: Device handle closed")
                    Catch closeEx As Exception
                        logger.AddLine($"Boonton: Error closing device - {closeEx.Message}")
                    End Try
                End If
            End Try

            If abortRequested Then GoTo AbortPreTest



            If Not _selectedProfile.IndexOf("Calibration") > -1 Then
                logger.AddLine("6. Initializing WTM4K...")


                Try
                    If String.IsNullOrWhiteSpace(WTM_COM.Com) Then
                        logger.AddLine("WTM4K COM not configured - SKIPPED")
                    Else
                        If Not Relay_ApplyWTMPS(_sessionInfo.Profile, Class_Arduino, _mainLogger) Then
                            Throw New Exception($"Failed to turn on PS WTM")
                        End If

                        logger.AddLine("Waiting the WTM4K boot...")
                        Delay_Sec(30)
                        If _Comport_WTM4k IsNot Nothing Then
                            _Comport_WTM4k.Close()
                            logger.AddLine($"{_Comport_WTM4k.Prefix_String} : Closing previous connection")
                        End If

                        _Comport_WTM4k = New Class_WTMK_Comport(WTM_COM.Com, WTM_COM.BaudRate, WTM_COM.Databit, WTM_COM._Parity, WTM_COM.Stopbit, logger)

                        If Not _Comport_WTM4k.Connect() Then
                            Throw New Exception($"Failed to connect to WTM4K on {WTM_COM.Com}")
                        End If



                        _Comport_WTM4k.NoReadEcho = True

                        If Not _Comport_WTM4k.LoginWTM4k_("#") Then
                            Throw New Exception($"Failed to login to WTM4K on {WTM_COM.Com}")
                        End If
                        logger.AddLine($"{_Comport_WTM4k.Prefix_String} : Connected on {WTM_COM.Com}")

                        Dim fruRfm1 = _Comport_WTM4k.GetFRURfm("#")
                        Dim ret = Convert.ToDouble(_Comport_WTM4k.GetBordBand(fruRfm1))
                        logger.AddLine($"{_Comport_WTM4k.Prefix_String} : FREQUENCY BAND: {ret}")

                        'Dim boardband = ret.ToString("000")
                        'If Not _selectedProfile.EndsWith(boardband) Then
                        '    Throw New Exception($"WTM4K BAND '{boardband}' does not match product '{_selectedProfile}'")
                        'End If
                        'logger.AddLine($"{_Comport_WTM4k.Prefix_String} : BAND '{boardband}' matches '{_selectedProfile}'")

                        If Not _Comport_WTM4k.GoToModem(">") Then
                            Throw New Exception("Failed to switch WTM4K to MODEM")
                        End If

                        If Not _Comport_WTM4k.ModemResetHard(">") Then
                            Throw New Exception("Failed to reset WTM4K MODEM")
                        End If

                        If Not _Comport_WTM4k.ProfileSet(">", profile_set_wtm.BANDWITH, 1, profile_set_wtm.PRBS, profile_set_wtm.PROFILE_SKU) Then
                            Throw New Exception($"Failed to set PROFILE ID: {profile_set_wtm.PROFILE}")
                        End If
                        logger.AddLine($"{_Comport_WTM4k.Prefix_String} : Profile set: {profile_set_wtm.PROFILE}")

                        If Not _Comport_WTM4k.TxMute(">", True) Then
                            Throw New Exception("Failed to set TX MUTE ON")
                        End If

                        logger.AddLine($"{_Comport_WTM4k.Prefix_String} : ✅ WTM4K: PASS")
                    End If

                Catch ex As Exception
                    allSystemsOk = False
                    failedSystems.Add("WTM4K")
                    logger.AddLine($"{If(_Comport_WTM4k IsNot Nothing, _Comport_WTM4k.Prefix_String, "WTM4K")} : ❌ FAILED - {ex.Message}")
                End Try
            End If

            If abortRequested Then GoTo AbortPreTest

            If Not _selectedProfile.IndexOf("Calibration") > -1 Then
                Try
                    logger.AddLine("7. Validating ATS Calibration...")
                    Dim section = $"{Main_Section} {_selectedProfile}"
                    Dim sFile_Name = Class_InI.ReadCfgFile(section, "ATS_Cal_File")
                    Dim sATS_CAL_PATH = _pathManager.GetATSCalPath
                    Dim sATS_CAL_LAST_FILE = GetLatestWorkingLogPaths(sATS_CAL_PATH, sFile_Name & ".csv")
                    Dim sATS_CAL_PATH_FILE = Path.Combine(sATS_CAL_PATH, sATS_CAL_LAST_FILE(0))

                    If IsCalibrationExpired(sATS_CAL_PATH_FILE, Class_InI.ReadCfgFile(Main_Section, "ATS_Calibration_Period_Time")) Then
                        Throw New Exception("Calibration expired! Please recalibrate.")
                    End If
                    logger.AddLine("ATS Calibration: ✅ VALID")

                Catch ex As Exception
                    allSystemsOk = False
                    failedSystems.Add("ATS Calibration")
                    logger.AddLine($"ATS Calibration: ❌ FAILED - {ex.Message}")
                End Try

                Try
                    logger.AddLine("8. Validating VNA Calibration...")
                    Dim sVNA_CAL_PATH = _pathManager.GetVNACalPath
                    Dim sVNA_CAL_LAST_FILE = GetLatestWorkingLogPaths(sVNA_CAL_PATH, ".cal")
                    Dim sVNA_CAL_PATH_FILE = Path.Combine(sVNA_CAL_PATH, sVNA_CAL_LAST_FILE(0))

                    If IsCalibrationExpired(sVNA_CAL_PATH_FILE, Class_InI.ReadCfgFile(Main_Section, "VNA_Calibration_Period_Time")) Then
                        Throw New Exception("Calibration expired! Please recalibrate.")
                    End If
                    logger.AddLine("VNA Calibration: ✅ VALID")

                Catch ex As Exception
                    allSystemsOk = False
                    failedSystems.Add("VNA Calibration")
                    logger.AddLine($"VNA Calibration: ❌ FAILED - {ex.Message}")
                End Try
            End If

            logger.AddLine("")
            logger.AddLine("System Status Summary:")
            If allSystemsOk Then
                logger.AddLine("   ✅ All systems initialized successfully")
            Else
                logger.AddLine($"   ❌ Equipment not ready: {String.Join(", ", failedSystems)}")
            End If
            logger.AddLine("==============================================")
            logger.AddLine($"PRE-TEST END - {If(allSystemsOk, "PASS", "ERROR")}")
            logger.AddLine("==============================================")

            ' ✅ ถ้าไม่มี rowData ให้ return ตาม allSystemsOk เลย
            If rowData Is Nothing Then
                Return If(allSystemsOk,
                StepResult.CreatePass(0, "PRE-TEST", "P", ""),
                StepResult.CreateError(0, "PRE-TEST", ErrorCodes.EQUIPMENT_ERROR,
                    $"Equipment not ready: {String.Join(", ", failedSystems)}"))
            End If

            Dim measuredValue As String = If(allSystemsOk, "P", "ERROR")
            Dim evalResult = EvaluateResult(measuredValue, rowData.LowLimit, rowData.HighLimit, rowData.Unit, rowData.Compare, _mainLogger)
            logger.AddLine($"EvaluateResult: Pass={evalResult.Pass}, Status={evalResult.sStatus}")

            If evalResult.Pass Then
                Return StepResult.CreatePass(rowData.RowIndex, rowData.Description, measuredValue, "")
            ElseIf measuredValue = "ERROR" Then
                If String.IsNullOrEmpty(primaryErrorCode) Then primaryErrorCode = ErrorCodes.EQUIPMENT_ERROR
                Return StepResult.CreateError(rowData.RowIndex, rowData.Description, primaryErrorCode,
                $"Equipment not ready: {String.Join(", ", failedSystems)}")
            Else
                Return StepResult.CreateFail(rowData.RowIndex, rowData.Description, measuredValue, evalResult.Message)
            End If

        Catch ex As Exception
            logger.AddLine($"❌ CRITICAL ERROR: {ex.Message}")
            logger.AddLine($"   Stack Trace: {ex.StackTrace}")

            If retryCount < MAX_RETRIES AndAlso Not abortRequested Then
                retryCount += 1
                logger.AddLine("==============================================")
                logger.AddLine($"RETRYING PRE-TEST... Attempt {retryCount}/{MAX_RETRIES}")
                logger.AddLine("==============================================")
                Threading.Thread.Sleep(1000)
                GoTo RetryTest
            End If

            logger.AddLine("==============================================")
            logger.AddLine($"PRE-TEST FAILED after {MAX_RETRIES} retries")
            logger.AddLine("==============================================")

            Dim ri = If(rowData IsNot Nothing, rowData.RowIndex, 0)
            Dim rd = If(rowData IsNot Nothing, rowData.Description, "PRE-TEST")
            Return StepResult.CreateError(ri, rd, ErrorCodes.UNKNOWN_ERROR, $"Critical error: {ex.Message}")
        End Try

AbortPreTest:
        logger.AddLine("==============================================")
        logger.AddLine("PRE-TEST ABORTED BY USER")
        logger.AddLine("==============================================")
        Dim ari = If(rowData IsNot Nothing, rowData.RowIndex, 0)
        Dim ard = If(rowData IsNot Nothing, rowData.Description, "PRE-TEST")
        Return StepResult.CreateError(ari, ard, ErrorCodes.TEST_ABORTED, "Pre-test aborted")
    End Function


#Region "BIAS PA"

    'Public Function ExecuteBiasPA(rowData As TestRowData) As StepResult
    '    Dim config As BiasConfig = LoadBiasConfig(_mainLogger)
    '    Try
    '        _mainLogger.Info($"[Row {rowData.RowIndex}] Executing Bias PA: {rowData.Description}")
    '        _mainLogger.Info("==============================================")
    '        _mainLogger.Info("BIAS PA SETUP - START")
    '        _mainLogger.Info("==============================================")

    '        ' Check abort
    '        If _abortRequested Then
    '            Return StepResult.CreateError(rowData.RowIndex, rowData.Description,
    '            ErrorCodes.TEST_ABORTED, "Bias PA aborted by user")
    '        End If

    '        ' Load configuration

    '        LogBiasConfig(config, _mainLogger)

    '        ' Setup Initial VGG
    '        If Not SetupInitialVGG(config, _mainLogger) Then
    '            Throw New ApplicationException("Failed to setup initial VGG")
    '        End If

    '        ' Check abort
    '        If _abortRequested Then
    '            Return StepResult.CreateError(rowData.RowIndex, rowData.Description,
    '            ErrorCodes.TEST_ABORTED, "Bias PA aborted after VGG setup")
    '        End If

    '        ' Setup VDD
    '        If Not SetupVDD(config, _mainLogger) Then
    '            Throw New ApplicationException("Failed to setup VDD")
    '        End If

    '        ' Enable outputs
    '        If Not EnableBiasOutputs(_mainLogger) Then
    '            Throw New ApplicationException("Failed to enable bias outputs")
    '        End If

    '        ' Check abort
    '        If _abortRequested Then
    '            Return StepResult.CreateError(rowData.RowIndex, rowData.Description,
    '            ErrorCodes.TEST_ABORTED, "Bias PA aborted after output enable")
    '        End If

    '        ' Adjust IDQ for Channel A
    '        Dim finalVGG1 As Double = 0
    '        Dim finalIDQ1 As Double = 0

    '        _mainLogger.Info("")
    '        _mainLogger.Info($"Adjusting IDQ1 (Target: {config.A_IDQ_Target:F3} mA ± {config.A_IDQ_Tolerance:F3} mA)")

    '        Dim idq1Success As Boolean = AdjustVGGAdaptiveStep("A",
    '                                 config.A_IDQ_Target,
    '                                 config.A_IDQ_Target - config.A_IDQ_Tolerance,
    '                                 config.A_IDQ_Target + config.A_IDQ_Tolerance,
    '                                 config.A_VGG_Start, config.A_VGG_Stop, config.A_VGG_Current,
    '                                 config.StepMin, config.StepMax,
    '                                 300, 5,
    '                                 finalVGG1, finalIDQ1, _mainLogger)

    '        _mainLogger.Info($"IDQ1 Result: VGG={finalVGG1:F4}V, IDQ={finalIDQ1:F3}mA, Status={If(idq1Success, "PASS", "FAIL")}")
    '        If Not idq1Success Then
    '            Throw New Exception("IDQ1 adjustment failed")
    '        End If

    '        ' Check abort
    '        If _abortRequested Then
    '            Return StepResult.CreateError(rowData.RowIndex, rowData.Description,
    '            ErrorCodes.TEST_ABORTED, "Bias PA aborted after IDQ1 adjustment")
    '        End If

    '        ' Adjust IDQ for Channel B
    '        Dim finalVGG2 As Double = 0
    '        Dim finalIDQ2 As Double = 0

    '        _mainLogger.Info("")
    '        _mainLogger.Info($"Adjusting IDQ2 (Target: {config.B_IDQ_Target:F3} mA ± {config.B_IDQ_Tolerance:F3} mA)")

    '        Dim idq2Success As Boolean = AdjustVGGAdaptiveStep("B",
    '                                 config.B_IDQ_Target,
    '                                 config.B_IDQ_Target - config.B_IDQ_Tolerance,
    '                                 config.B_IDQ_Target + config.B_IDQ_Tolerance,
    '                                 config.B_VGG_Start, config.B_VGG_Stop, config.B_VGG_Current,
    '                                 config.StepMin, config.StepMax,
    '                                 300, 5,
    '                                 finalVGG2, finalIDQ2, _mainLogger)

    '        _mainLogger.Info($"IDQ2 Result: VGG={finalVGG2:F4}V, IDQ={finalIDQ2:F3}mA, Status={If(idq2Success, "PASS", "FAIL")}")

    '        ' Summary
    '        _mainLogger.Info("")
    '        _mainLogger.Info("==============================================")
    '        _mainLogger.Info("BIAS PA SETUP - SUMMARY")
    '        _mainLogger.Info("==============================================")
    '        _mainLogger.Info($"Channel A: VGG1={finalVGG1:F4}V, IDQ1={finalIDQ1:F3}mA - {If(idq1Success, "PASS", "❌ FAIL")}")
    '        _mainLogger.Info($"Channel B: VGG2={finalVGG2:F4}V, IDQ2={finalIDQ2:F3}mA - {If(idq2Success, "PASS", "❌ FAIL")}")
    '        _mainLogger.Info("==============================================")

    '        If Not (idq1Success And idq2Success) Then
    '            Throw New ApplicationException($"IDQ adjustment failed - A:{If(idq1Success, "PASS", "FAIL")}, B:{If(idq2Success, "PASS", "FAIL")}")
    '        End If

    '        _mainLogger.Info("BIAS PA setup completed successfully")
    '        _mainLogger.Info("==============================================")
    '        _mainLogger.Info("BIAS PA SETUP - COMPLETED")
    '        _mainLogger.Info("==============================================")

    '        Return StepResult.CreatePass(rowData.RowIndex, rowData.Description, "P")

    '    Catch ex As Exception



    '        _mainLogger.Error($"Bias PA Error: {ex.Message}")
    '        _mainLogger.Error($"Stack trace: {ex.StackTrace}")
    '        _mainLogger.Info("==============================================")
    '        _mainLogger.Info("BIAS PA SETUP - ERROR")
    '        _mainLogger.Info("==============================================")

    '        _mainLogger.Info("==============================================")
    '        _mainLogger.Info("POWER DOWN BIAS")
    '        PowerDownBias(config.VGG_Initial, config.A_VGG_Current, _mainLogger)
    '        _mainLogger.Info("==============================================")


    '        Return StepResult.CreateError(rowData.RowIndex, rowData.Description,
    '        ErrorCodes.BIAS_SETUP_ERROR, ex.Message)
    '    End Try
    'End Function

    Public Function ExecuteBiasPA(rowData As TestRowData) As StepResult
        Dim config As BiasConfig = LoadBiasConfig(_mainLogger)
        Dim overallStartTime As DateTime = DateTime.Now

        Try
            _mainLogger.Info($"[Row {rowData.RowIndex}] Executing Bias PA: {rowData.Description}")
            _mainLogger.Info("==============================================")
            _mainLogger.Info("BIAS PA SETUP - START")

            If _abortRequested Then Return StepResult.CreateError(rowData.RowIndex, rowData.Description, ErrorCodes.TEST_ABORTED, "Bias PA aborted by user")

            LogBiasConfig(config, _mainLogger)

            If Not Relay_ApplyFanOn(Class_Arduino, _mainLogger) Then Throw New ApplicationException("Failed to apply FAN ON relay state")

            If Not SetupInitialVGG(config, _mainLogger) Then Throw New ApplicationException("Failed to setup initial VGG")
            If _abortRequested Then Return StepResult.CreateError(rowData.RowIndex, rowData.Description, ErrorCodes.TEST_ABORTED, "Aborted after VGG setup")

            If Not SetupVDD(config, _mainLogger) Then Throw New ApplicationException("Failed to setup VDD")
            If Not EnableBiasOutputs(_mainLogger) Then Throw New ApplicationException("Failed to enable bias outputs")
            If _abortRequested Then Return StepResult.CreateError(rowData.RowIndex, rowData.Description, ErrorCodes.TEST_ABORTED, "Aborted after output enable")

            ' ── Channel A ──────────────────────────────────────────────────────
            Dim finalVGG1 As Double = 0
            Dim finalIDQ1 As Double = 0
            Dim failReason1 As String = ""
            Dim timeoutPerChannel As Integer = 18

            _mainLogger.Info($"Adjusting IDQ1 (Target: {config.A_IDQ_Target:F3} mA ± {config.A_IDQ_Tolerance:F3} mA)")

            Dim idq1Success As Boolean = AdjustVGGAdaptiveStep("A",
                             config.A_IDQ_Target,
                             config.A_IDQ_Target - config.A_IDQ_Tolerance,
                             config.A_IDQ_Target + config.A_IDQ_Tolerance,
                             config.A_VGG_Start, config.A_VGG_Stop, config.A_VGG_Current,
                             config.StepMin, config.StepMax,
                             timeoutPerChannel, 10, (config.A_VDD_I - 10),
                             finalVGG1, finalIDQ1, failReason1, _mainLogger)   ' ✅

            _mainLogger.Info($"IDQ1 Result: VGG={finalVGG1:F4}V, IDQ={finalIDQ1:F3}mA, Status={If(idq1Success, "PASS ✓", "FAIL ✗")}")

            If Not idq1Success Then
                Throw New ApplicationException($"IDQ1 adjustment failed — {failReason1}")   ' ✅ ชัดเจน
            End If

            If _abortRequested Then Return StepResult.CreateError(rowData.RowIndex, rowData.Description, ErrorCodes.TEST_ABORTED, "Aborted after IDQ1")

            ' ── Channel B ──────────────────────────────────────────────────────
            Dim finalVGG2 As Double = 0
            Dim finalIDQ2 As Double = 0
            Dim failReason2 As String = ""

            _mainLogger.Info($"Adjusting IDQ2 (Target: {config.B_IDQ_Target:F3} mA ± {config.B_IDQ_Tolerance:F3} mA)")

            Dim idq2Success As Boolean = AdjustVGGAdaptiveStep("B",
                             config.B_IDQ_Target,
                             config.B_IDQ_Target - config.B_IDQ_Tolerance,
                             config.B_IDQ_Target + config.B_IDQ_Tolerance,
                             config.B_VGG_Start, config.B_VGG_Stop, config.B_VGG_Current,
                             config.StepMin, config.StepMax,
                             timeoutPerChannel, 10, (config.B_VDD_I - 10),
                             finalVGG2, finalIDQ2, failReason2, _mainLogger)   ' ✅

            _mainLogger.Info($"IDQ2 Result: VGG={finalVGG2:F4}V, IDQ={finalIDQ2:F3}mA, Status={If(idq2Success, "PASS ✓", "FAIL ✗")}")

            If Not idq2Success Then
                Throw New ApplicationException($"IDQ2 adjustment failed — {failReason2}")   ' ✅ ชัดเจน
            End If

            ' ── Summary ────────────────────────────────────────────────────────
            Dim totalExecutionTime As Double = (DateTime.Now - overallStartTime).TotalSeconds

            _mainLogger.Info("==============================================")
            _mainLogger.Info("BIAS PA SETUP - SUMMARY")
            _mainLogger.Info("==============================================")
            _mainLogger.Info($"Channel A: VGG1={finalVGG1:F4}V, IDQ1={finalIDQ1:F3}mA ✓")
            _mainLogger.Info($"Channel B: VGG2={finalVGG2:F4}V, IDQ2={finalIDQ2:F3}mA ✓")
            _mainLogger.Info($"Total Execution Time: {totalExecutionTime:F1}s")

            If totalExecutionTime > 40 Then
                _mainLogger.Warning($"⚠ Bias setup took {totalExecutionTime:F1}s (exceeded 40s target)")
            End If

            _mainLogger.Info("==============================================")
            _mainLogger.Info("BIAS PA SETUP - COMPLETED (PASS)")
            _mainLogger.Info("==============================================")

            Return StepResult.CreatePass(rowData.RowIndex, rowData.Description, "P", $"VGG1={finalVGG1:F4}V,IDQ1={finalIDQ1:F3}mA,VGG2={finalVGG2:F4}V,IDQ2={finalIDQ2:F3}mA")

        Catch ex As Exception
            _mainLogger.Error($"Bias PA Error: {ex.Message}")
            _mainLogger.Error($"Stack trace: {ex.StackTrace}")
            _mainLogger.Info("==============================================")
            _mainLogger.Info("POWER DOWN BIAS")
            PowerDownBias(config.VGG_Initial, config.A_VGG_Current, _mainLogger)  ' ✅
            _mainLogger.Info("==============================================")
            _mainLogger.Info("BIAS PA SETUP - ERROR")
            _mainLogger.Info("==============================================")
            Return StepResult.CreateError(rowData.RowIndex, rowData.Description, ErrorCodes.BIAS_SETUP_ERROR, ex.Message)
        End Try
    End Function


    Public Function ExecuteBiasPA_Normal_State(Optional rowData As TestRowData = Nothing) As StepResult
        Try
            _mainLogger.Info("==============================================")
            _mainLogger.Info("BIAS-PA NORMAL START")
            _mainLogger.Info("==============================================")

            If rowData IsNot Nothing Then
                _mainLogger.Info($"[Row {rowData.RowIndex}] Executing Bias PA Normal STATE: {rowData.Description}")
            End If

            Dim success As Boolean = Set_Normal_State_VGG(-4, -0.05, 200, 0.001, -4, 0.001, -4, _mainLogger)

            If Not Relay_ApplyFanOff(Class_Arduino, _mainLogger) Then
                _mainLogger.Warning("Failed to apply FAN OFF relay state")
                success = False
            End If

            Dim measuredValue As String = If(success, "P", "F")

            _mainLogger.Info("==============================================")
            _mainLogger.Info($"BIAS-PA END - {measuredValue}")
            _mainLogger.Info("==============================================")

            ' ✅ ถ้าไม่มี rowData → return ตาม success เลย
            If rowData Is Nothing Then
                Return If(success,
                StepResult.CreatePass(0, "BIAS-PA", measuredValue, ""),
                StepResult.CreateFail(0, "BIAS-PA", measuredValue, "Bias PA setup failed"))
            End If

            Dim compareOp As String = If(String.IsNullOrWhiteSpace(rowData.Compare), "EQ", rowData.Compare.Trim().ToUpper())
            Dim evalResult = EvaluateResult(measuredValue, rowData.LowLimit, rowData.HighLimit, rowData.Unit, compareOp, _mainLogger)
            _mainLogger.Info($"EvaluateResult: Pass={evalResult.Pass}, Status={evalResult.sStatus}, Message={evalResult.Message}")

            If evalResult.Pass Then
                _mainLogger.Info("Bias PA setup completed successfully")
                Return StepResult.CreatePass(rowData.RowIndex, rowData.Description, measuredValue, "")
            Else
                _mainLogger.Warning("Bias PA setup failed")
                Return StepResult.CreateFail(rowData.RowIndex, rowData.Description, measuredValue, evalResult.Message)
            End If

        Catch ex As Exception
            _mainLogger.Error($"Bias PA Error: {ex.Message}")
            _mainLogger.Error($"Stack trace: {ex.StackTrace}")
            _mainLogger.Info("==============================================")
            _mainLogger.Info("BIAS-PA END - ERROR")
            _mainLogger.Info("==============================================")

            Dim ri = If(rowData IsNot Nothing, rowData.RowIndex, 0)
            Dim rd = If(rowData IsNot Nothing, rowData.Description, "BIAS-PA")
            Return StepResult.CreateError(ri, rd, ErrorCodes.MEASUREMENT_ERROR, ex.Message)
        End Try
    End Function

    '    Public Function ExecuteATSCal(rowData As TestRowData, Optional ByVal logger As Logger = Nothing) As StepResult
    '        If logger Is Nothing Then logger = _mainlogger

    '        logger.AddLine("==============================================")
    '        logger.AddLine("ATS CALIBRATION START")
    '        logger.AddLine("==============================================")

    '        Dim ok As Boolean = False
    '        Dim ThrowIfFalse As Action(Of Boolean, String, String) =
    '        Sub(cond As Boolean, msg_fail As String, msg_true As String)
    '            If Not cond Then
    '                Throw New ApplicationException($"{sVNA_Info}: {msg_fail}")
    '            Else
    '                logger.Info($"{sVNA_Info}: {msg_true}")
    '            End If
    '        End Sub
    '        Dim selectedProfile As String = ""
    '        Dim dlg As New ATSCalibrationSelectForm()
    '        If dlg.ShowDialog() = DialogResult.OK Then
    '            selectedProfile = dlg.SelectedProfile
    '            MessageBox.Show("Selected: " & selectedProfile)
    '            ' ใช้ค่า selectedProfile ต่อไป
    '        Else
    '            MessageBox.Show("No profile selected. Operation cancelled.")
    '            GoTo AbortPreTest
    '        End If

    '        If abortRequested Then GoTo AbortPreTest

    '        Dim sMainSection = Main_Section & " " & _sessionInfo.Profile & " " & selectedProfile
    '        Dim sWindow As String = "1"
    '        Dim sWindowMeasurenames As New List(Of String)
    '        Dim markerFreqs As New List(Of Double)
    '        Dim markerYValues As New List(Of VNA_MarkerValue)
    '        Dim stepMappings As New Dictionary(Of String, String)

    '        Dim sVNA_CAL_NAME = Class_InI.ReadCfgFile(sMainSection, "VNA_Cal_Name")
    '        Dim sVNA_CAL_PATH = Class_InI.ReadCfgFile(sMainSection, "VNA_Cal_Path")
    '        Dim sVNA_CAL_LAST_FILE = GetLatestWorkingLogPaths(sVNA_CAL_PATH, ".cal")
    '        Dim sVNA_CAL_PATH_FILE = Path.Combine(sVNA_CAL_PATH, sVNA_CAL_LAST_FILE(0))

    '        Dim sXFreqValue As String() = Nothing
    '        Dim exportData As New Dictionary(Of String, String)
    '        Dim sFreqString As String = ""
    '        Dim filename As String = $""

    '        Try
    '            If abortRequested Then GoTo AbortPreTest
    '            ' อ่านค่ามาตรฐานและสร้าง List ชื่อ Measurement
    '            Dim sBuf = Class_InI.ReadCfgFile(sMainSection, "VNA_Measurement").Trim()
    '            Dim sMeasurements As String() = If(String.IsNullOrWhiteSpace(sBuf), Array.Empty(Of String)(), sBuf.Split(","c))
    '            sWindowMeasurenames.Clear()
    '            For Each smea In sMeasurements
    '                sWindowMeasurenames.Add($"CH{sWindow}_{smea}")
    '            Next

    '            ' อ่านค่า Frequency Start, Stop และ Step
    '            Dim FreqStart = ParseFrequency(Class_InI.ReadCfgFile(sMainSection, "VNA_Fmin").Trim())
    '            Dim FreqStop = ParseFrequency(Class_InI.ReadCfgFile(sMainSection, "VNA_Fmax").Trim())
    '            Dim FreqStep = ParseFrequency(Class_InI.ReadCfgFile(sMainSection, "VNA_Fstep").Trim())

    '            logger.AddLine($"VNA Frequency Start: {FreqStart} Hz, Stop: {FreqStop} Hz, Step: {FreqStep} Hz")
    '            logger.AddLine($"Calibration folder: {sVNA_CAL_PATH}")
    '            logger.AddLine($"Calibration name: {sVNA_CAL_NAME}")
    '            logger.AddLine($"Calibration file: {sVNA_CAL_PATH_FILE}")
    '            v
    '            ' เริ่มกระบวนการ Setup VNA
    '            ThrowIfFalse(Class_VNA_Preset(), "VNA Preset Failed", "VNA Preset Success")
    '            ThrowIfFalse(Class_VNA_Create_Window(sWindow, True), "VNA Create Window Failed", "VNA Create Window Success")

    '            Dim i As Integer = 1
    '            For Each smea In sMeasurements
    '                Dim sWindowMeasurename = $"CH{sWindow}_{smea}"
    '                ThrowIfFalse(Class_VNA_Create_Measurement_Name(smea, i, sWindowMeasurename),
    '                         $"Create Measurement {sWindowMeasurename} Failed",
    '                         $"Create Measurement {sWindowMeasurename} Success")
    '                i += 1
    '            Next
    '            If abortRequested Then GoTo AbortPreTest
    '            logger.AddLine("Deleting all calibration sets...")
    '            ThrowIfFalse(Class_VNA_CSET_DELETE_ALL(), "Delete All CalSet Failed", "Delete All CalSet Success")
    '            logger.AddLine("Restoring calibration file...")
    '            ThrowIfFalse(Class_VNA_CSET_LOAD(sVNA_CAL_PATH_FILE), $"Restore CalSet {sVNA_CAL_PATH_FILE} Failed", $"Restore CalSet {sVNA_CAL_PATH_FILE} Success")
    '            ThrowIfFalse(Class_VNA_CSET_CAL_ACTIVE(sVNA_CAL_NAME, True), $"Activate CalSet {sVNA_CAL_NAME} Failed", $"Activate CalSet {sVNA_CAL_NAME} Success")

    '            Dim sResultGPIB As String = ""
    '            ThrowIfFalse(Class_VNA_Query($"SENS:CORR:CSET:ACT? name", sResultGPIB), "VNA Query Failed", $"VNA Query Success : {sResultGPIB.Trim()}")
    '            If abortRequested Then GoTo AbortPreTest
    '            Delay_mSec(2000)

    '            ' ตั้งค่า Frequency ของ VNA
    '            ThrowIfFalse(Class_VNA_Set_Frequency_Start(FreqStart), "Set Frequency Start Failed", $"Set Frequency Start {FreqStart} Success")
    '            ThrowIfFalse(Class_VNA_Set_Frequency_Stop(FreqStop), "Set Frequency Stop Failed", $"Set Frequency Stop {FreqStop} Success")
    '            ThrowIfFalse(Class_VNA_Set_Frequency_Step(FreqStep), "Set Frequency Step Failed", $"Set Frequency Step {FreqStep} Success")

    '            ' ตรวจสอบข้อมูล Frequency
    '            For i = 0 To 2
    '                sResultGPIB = ""
    '                ThrowIfFalse(Class_VNA_Query($"CALC{sWindow}:MEASURE1:X:VALUES?", sResultGPIB), "VNA Query Failed", "VNA Query Success")
    '                If Not String.IsNullOrEmpty(sResultGPIB) Then
    '                    sXFreqValue = sResultGPIB.Split(","c)
    '                    If FreqStop = Convert.ToDouble(sXFreqValue.Last().Trim()) Then
    '                        logger.AddLine($"Frequency validation passed on attempt {i + 1}")
    '                        sFreqString = String.Join(",", sXFreqValue.Select(Function(f) f.Trim()))
    '                        logger.AddLine($"Frequency data collected for export ({sXFreqValue.Length} points): {sFreqString}")
    '                        Exit For
    '                    Else
    '                        logger.AddLine($"Frequency validation failed on attempt {i + 1}")
    '                        If i = 2 Then Continue For
    '                    End If
    '                Else
    '                    Continue For
    '                End If
    '            Next
    '            If abortRequested Then GoTo AbortPreTest
    '            ' Trigger measurement
    '            ThrowIfFalse(Class_VNA_Trigger(VNA_Trigger.sCONTinuous), "VNA Trigger Continuous Failed", "VNA Trigger Continuous Success")
    '            Delay_mSec(2000)
    '            ThrowIfFalse(Class_VNA_Trigger(VNA_Trigger.sSingle), "VNA Trigger Single Failed", "VNA Trigger Single Success")

    '            Dim sCal_Type As New List(Of String) From {"ADAPTOR_FEMALE1", "ADAPTOR_FEMALE2", "OUTPUT", "INPUT", "COUPLER"}
    '            Dim ats_cal_path_history = Class_InI.ReadCfgFile(sMainSection, "ATS_Cal_Path_History")
    '            Dim ats_path = Class_InI.ReadCfgFile(sMainSection, "ATS_Cal_Path")

    '            Class_tools_T.Root_Create_Root(ats_path)

    '            Class_tools_T.Root_Create_Root(ats_cal_path_history)
    '            Dim timestamp As String = DateTime.Now.ToString("yyyyMMdd_HHmmss")
    '            Dim fullPath As String = ""

    '            ' วนเก็บข้อมูลแต่ละชนิด calibration
    '            For Each caltype In sCal_Type
    '                ThrowIfFalse(Class_VNA_Trigger(VNA_Trigger.sCONTinuous), "VNA Trigger Continuous Failed", "VNA Trigger Continuous Success")
    '                logger.AddLine("==============================================")
    '                logger.AddLine($"SHOW PICTURE FOR CAL {caltype} PATH")
    '                logger.AddLine("==============================================")
    '                MsgBox($"Please connect the {caltype} calibration standard and click OK to continue.", MessageBoxButtons.OK, "Calibration Step")
    '                exportData(caltype) = ""

    '                Dim sFilename = selectedProfile & "_ATS_CAL_" & caltype & ".csv"
    '                fullPath = Path.Combine(ats_cal_path_history, "ATS_CAL_" & timestamp, sFilename)
    '                Dim ats_main_path = Path.Combine(ats_path, sFilename)
    '                Directory.CreateDirectory(Path.GetDirectoryName(fullPath))
    '                ThrowIfFalse(Class_VNA_Export_Data(VNA_File_Tap.Corrected, fullPath, VNA_File_TYPE.CSV, VNA_File_SCOPE.Displayed, VNA_File_FORMAT.Displayed, -1),
    '                    $"Export {fullPath} Data to VNA Failed", $"Export {fullPath} Data to VNA Success")

    '                ' คัดลอกไฟล์ไปยังโฟลเดอร์เป้าหมาย
    '                If Class_tools_T.File_Copy(fullPath, ats_main_path) Then
    '                    logger.AddLine($"Copy file to {ats_main_path} Success")
    '                Else
    '                    logger.AddLine($"Copy file to {ats_main_path} Failed")
    '                End If
    '            Next
    '            If abortRequested Then GoTo AbortPreTest

    '            Dim data As New Dictionary(Of String, Dictionary(Of String, Double))


    '            For Each freq In sXFreqValue
    '                data.Add(freq, New Dictionary(Of String, Double))
    '                For Each caltype In sCal_Type
    '                    data(freq)(caltype) = 0.0
    '                    Dim sFilename = selectedProfile & "_ATS_CAL_" & caltype & ".csv"
    '                    fullPath = Path.Combine(ats_cal_path_history, "ATS_CAL_" & timestamp, sFilename)

    '                    Dim result = ExtractDataByFreq(fullPath, Convert.ToDouble(freq))
    '                    If result.HasValue Then
    '                        data(freq)(caltype) = result.Value.Value
    '                        logger.AddLine("Cal Type: " & caltype & " Freq: " & result.Value.Key & ", Value: " & result.Value.Value)
    '                    Else
    '                        logger.AddLine("Freq not found")
    '                    End If
    '                Next
    '            Next

    '            ' สร้าง List สำหรับเก็บค่าที่คำนวณแล้ว
    '            Dim outputValues As New List(Of String)
    '            Dim inputValues As New List(Of String)
    '            Dim couplerValues As New List(Of String)

    '            For Each freq In sXFreqValue
    '                Dim adap1 = data(freq)("ADAPTOR_FEMALE1")
    '                Dim adap2 = data(freq)("ADAPTOR_FEMALE2")
    '                Dim output = data(freq)("OUTPUT") - (adap1 + adap2)
    '                Dim input = data(freq)("INPUT") - (adap1 + adap2)
    '                Dim coupler = data(freq)("COUPLER") - (adap1 + adap2)

    '                outputValues.Add(output.ToString())
    '                inputValues.Add(input.ToString())
    '                couplerValues.Add(coupler.ToString())

    '                logger.AddLine($"Freq: {freq}, OUTPUT: {output}, INPUT: {input}, COUPLER: {coupler}")
    '            Next

    '            ' สร้าง Dictionary สำหรับ export
    '            exportData.Clear()
    '            exportData("OUTPUT") = String.Join(",", outputValues)
    '            exportData("INPUT") = String.Join(",", inputValues)
    '            exportData("COUPLER") = String.Join(",", couplerValues)


    '            '' Export CSV หลังคำนวณ
    '            filename = selectedProfile & "_ATS_CAL.csv"
    '            fullPath = Path.Combine(ats_cal_path_history, $"ATS_CAL_{timestamp}", filename)

    '            If exportData.Count > 0 AndAlso Not String.IsNullOrEmpty(sFreqString) Then
    '                Dim exportResult As Boolean = ExportATSCalToCSV(sFreqString, exportData, sProduct_Select, fullPath)
    '                logger.AddLine(If(exportResult, "Data exported to CSV successfully", "Failed to export data to CSV"))
    '            Else
    '                logger.AddLine("No data available for CSV export")
    '            End If

    '            '' คัดลอกไฟล์ไปยังโฟลเดอร์เป้าหมาย

    '            Dim new_full_name = Path.Combine(ats_path, filename)

    '            Directory.CreateDirectory(Path.GetDirectoryName(new_full_name))

    '            If Class_tools_T.File_Copy(fullPath, new_full_name) Then
    '                logger.AddLine($"Copy file to {new_full_name} Success")
    '            Else
    '                logger.AddLine($"Copy file to {new_full_name} Failed")
    '            End If

    '            ok = True

    '        Catch ex As Exception
    '            logger.AddLine($"ERROR - {ex.Message}")
    '            MarkVNAStepsAsError(stepMappings, ex.Message)
    '            ok = False
    '        Finally
    '            Try
    '                Class_VNA_Trigger(VNA_Trigger.sHOLD)
    '            Catch
    '                ' ไม่ต้องทำอะไรเพิ่ม
    '            End Try
    '        End Try

    '        logger.AddLine("==============================================")
    '        logger.AddLine("ATS CALIBRATION END")
    '        logger.AddLine("==============================================")

    '        Return If(ok, New TestResult With {.Value = "P", .Status = "", .Message = ""}, New TestResult With {.Value = "F", .Status = "", .Message = ""})
    'AbortPreTest:
    '        logger.AddLine("==============================================")
    '        logger.AddLine("ATS CAL ABORTED BY USER")
    '        logger.AddLine("==============================================")
    '        Return StepResult.CreateError(rowData.RowIndex, rowData.Description,
    '        ErrorCodes.TEST_ABORTED, "Pre-test aborted")
    '    End Function

    ''' <summary>
    ''' Load Bias Configuration from INI
    ''' </summary>
    Private Function LoadBiasConfig(logger As Logger) As BiasConfig
        Try
            logger.Info("Loading Bias PA configuration...")

            Dim section As String = $"{Main_Section} {_sessionInfo.Profile}"
            Dim config As New BiasConfig()

            ' VGG Initial
            Dim vggInit = Class_InI.ReadCfgFile(Main_Section, "Set_Initial_VGG")
            config.VGG_Initial = If(String.IsNullOrEmpty(vggInit), -4.0, CDbl(vggInit))

            ' Step configuration
            Dim stepCfg = Class_InI.ReadCfgFile(Main_Section, "Step_Adjust_VGG")
            If Not String.IsNullOrEmpty(stepCfg) Then
                ExtractVGGStepConfig(stepCfg, config.StepMin, config.StepMax)
            End If

            ' Settling time
            Dim settlingCfg = Class_InI.ReadCfgFile(Main_Section, "IDQ_Settling_Time_Ms")
            If Not String.IsNullOrEmpty(settlingCfg) Then
                config.SettlingTime = CInt(settlingCfg)
            End If

            ' Channel A
            Dim a_vdd = Class_InI.ReadCfgFile(section, "A_Set_VDD")
            ExtractSetVDD(a_vdd, config.A_VDD_V, config.A_VDD_I, config.A_VDD_Delay)

            Dim a_vdd_limit = Class_InI.ReadCfgFile(section, "A_Limit_VDD")
            Dim dummyName As String = "", dummyTarget As Double, dummyUnit As String = ""
            ExtractLimit(a_vdd_limit, dummyName, dummyTarget, config.A_VDD_Tolerance, dummyUnit)

            Dim a_idq_limit = Class_InI.ReadCfgFile(section, "A_Limit_IDQ")
            ExtractLimit(a_idq_limit, dummyName, dummyTarget, config.A_IDQ_Tolerance, dummyUnit)
            config.A_IDQ_Target = CDbl(dummyTarget)

            Dim a_vgg = Class_InI.ReadCfgFile(section, "A_Set_VGG")
            ExtractSetVGG(a_vgg, config.A_VGG_Start, config.A_VGG_Stop, config.A_VGG_Current, config.A_VGG_Delay)

            ' Channel B
            Dim b_vdd = Class_InI.ReadCfgFile(section, "B_Set_VDD")
            ExtractSetVDD(b_vdd, config.B_VDD_V, config.B_VDD_I, config.B_VDD_Delay)

            Dim b_vdd_limit = Class_InI.ReadCfgFile(section, "B_Limit_VDD")
            ExtractLimit(b_vdd_limit, dummyName, dummyTarget, config.B_VDD_Tolerance, dummyUnit)

            Dim b_idq_limit = Class_InI.ReadCfgFile(section, "B_Limit_IDQ")
            ExtractLimit(b_idq_limit, dummyName, dummyTarget, config.B_IDQ_Tolerance, dummyUnit)
            config.B_IDQ_Target = CDbl(dummyTarget)

            Dim b_vgg = Class_InI.ReadCfgFile(section, "B_Set_VGG")
            ExtractSetVGG(b_vgg, config.B_VGG_Start, config.B_VGG_Stop, config.B_VGG_Current, config.B_VGG_Delay)

            logger.Info("Bias PA configuration loaded")
            Return config

        Catch ex As Exception
            logger.Error($"Load bias config error: {ex.Message}")
            Throw
        End Try
    End Function

    ''' <summary>
    ''' Log Bias Configuration
    ''' </summary>
    Private Sub LogBiasConfig(config As BiasConfig, logger As Logger)
        logger.Info("Bias PA Configuration:")
        logger.Info($"  VGG Initial: {config.VGG_Initial:F3} V")
        logger.Info($"  Step Range: {config.StepMin:F4} - {config.StepMax:F3} V")
        logger.Info($"  Settling Time: {config.SettlingTime} ms")
        logger.Info("")
        logger.Info("Channel A:")
        logger.Info($"  VDD: {config.A_VDD_V:F2} V @ {config.A_VDD_I:F1} mA (±{config.A_VDD_Tolerance:F2} V)")
        logger.Info($"  IDQ Target: {config.A_IDQ_Target:F3} mA (±{config.A_IDQ_Tolerance:F3} mA)")
        logger.Info($"  VGG Range: {config.A_VGG_Start:F3} to {config.A_VGG_Stop:F3} V @ {config.A_VGG_Current:F1} mA")
        logger.Info("")
        logger.Info("Channel B:")
        logger.Info($"  VDD: {config.B_VDD_V:F2} V @ {config.B_VDD_I:F1} mA (±{config.B_VDD_Tolerance:F2} V)")
        logger.Info($"  IDQ Target: {config.B_IDQ_Target:F3} mA (±{config.B_IDQ_Tolerance:F3} mA)")
        logger.Info($"  VGG Range: {config.B_VGG_Start:F3} to {config.B_VGG_Stop:F3} V @ {config.B_VGG_Current:F1} mA")
    End Sub

    ''' <summary>
    ''' Setup Initial VGG
    ''' </summary>
    Private Function SetupInitialVGG(config As BiasConfig, logger As Logger) As Boolean
        Try
            logger.Info("")
            logger.Info("Setting up initial VGG...")

            ' Channel A
            If Not Set_Source_Supply("A", config.VGG_Initial, Set_Limit_Voltage(config.VGG_Initial),
                                 config.A_VGG_Current, Set_Limit_Current(config.A_VGG_Current), "I", logger) Then
                Throw New ApplicationException("Failed to set VGG1 initial")
            End If
            logger.Info($"VGG1 Initial: {config.VGG_Initial:F3} V @ {config.A_VGG_Current:F1} mA")

            ' Channel B
            If Not Set_Source_Supply("B", config.VGG_Initial, Set_Limit_Voltage(config.VGG_Initial),
                                 config.B_VGG_Current, Set_Limit_Current(config.B_VGG_Current), "I", logger) Then
                Throw New ApplicationException("Failed to set VGG2 initial")
            End If
            logger.Info($"VGG2 Initial: {config.VGG_Initial:F3} V @ {config.B_VGG_Current:F1} mA")

            Return True

        Catch ex As Exception
            logger.Error($"Setup initial VGG error: {ex.Message}")
            Return False
        End Try
    End Function

    Private Function SetupInitialVGG_ODP8354(config As BiasConfig, logger As Logger) As Boolean
        Try
            logger.Info("")
            logger.Info("Setting up initial VGG...")

            ' Channel A
            If Not Class_Power_Supply_ODP8354_APPLY("CH3", config.VGG_Initial, config.A_VGG_Current, logger) Then
                logger.AddLine($"{sPS_ODP8354}: [CH3] Failed to set initial VGG")
                Return False
            End If


            logger.Info($"VGG1 Initial: {config.VGG_Initial:F3} V @ {config.A_VGG_Current:F1} mA")

            ' Channel B
            ' Channel A
            If Not Class_Power_Supply_ODP8354_APPLY("CH4", config.VGG_Initial, config.B_VGG_Current, logger) Then
                logger.AddLine($"{sPS_ODP8354}: [CH4] Failed to set initial VGG")
                Return False
            End If
            logger.Info($"VGG2 Initial: {config.VGG_Initial:F3} V @ {config.B_VGG_Current:F1} mA")

            Return True

        Catch ex As Exception
            logger.Error($"Setup initial VGG error: {ex.Message}")
            Return False
        End Try
    End Function

    ''' <summary>
    ''' Setup VDD for both channels
    ''' </summary>
    Private Function SetupVDD(config As BiasConfig, logger As Logger) As Boolean
        Try
            logger.Info("")
            logger.Info("Setting up VDD...")

            ' Channel A (CH1)
            If Not Class_Power_Supply_UNIT.Command_Set_Volt(config.A_VDD_V, "CH1") Then
                Throw New ApplicationException("Failed to set VDD1 voltage")
            End If
            If Not Class_Power_Supply_UNIT.Command_Set_Current(config.A_VDD_I / 1000, "CH1") Then
                Throw New ApplicationException("Failed to set VDD1 current")
            End If
            If Not Class_Power_Supply_UNIT.Command_Set_Volt_Limit(Set_Limit_Voltage(config.A_VDD_V), "CH1") Then
                Throw New ApplicationException("Failed to set VDD1 voltage limit")
            End If
            'If Not Class_Power_Supply_UNIT.Command_Set_Current_Limit(Set_Limit_Current(config.A_VDD_I / 1000), "CH1") Then
            '    Throw New ApplicationException("Failed to set VDD1 current limit")
            'End If
            logger.Info($"VDD1: {config.A_VDD_V:F2} V @ {config.A_VDD_I:F1} mA")

            ' Channel B (CH2)
            If Not Class_Power_Supply_UNIT.Command_Set_Volt(config.B_VDD_V, "CH2") Then
                Throw New ApplicationException("Failed to set VDD2 voltage")
            End If
            If Not Class_Power_Supply_UNIT.Command_Set_Current(config.B_VDD_I / 1000, "CH2") Then
                Throw New ApplicationException("Failed to set VDD2 current")
            End If
            If Not Class_Power_Supply_UNIT.Command_Set_Volt_Limit(Set_Limit_Voltage(config.B_VDD_V), "CH2") Then
                Throw New ApplicationException("Failed to set VDD2 voltage limit")
            End If
            'If Not Class_Power_Supply_UNIT.Command_Set_Current_Limit(Set_Limit_Current(config.B_VDD_I / 1000), "CH2") Then
            '    Throw New ApplicationException("Failed to set VDD2 current limit")
            'End If
            logger.Info($"VDD2: {config.B_VDD_V:F2} V @ {config.B_VDD_I:F1} mA")

            Return True

        Catch ex As Exception
            logger.Error($"Setup VDD error: {ex.Message}")
            Return False
        End Try
    End Function

    Private Function SetupVDD_ODP8354(config As BiasConfig, logger As Logger) As Boolean
        Try
            logger.Info("")
            logger.Info("Setting up VDD...")

            ' Channel A (CH1)
            If Not Class_Power_Supply_UNIT.Command_Set_Volt(config.A_VDD_V, "CH1") Then
                Throw New ApplicationException("Failed to set VDD1 voltage")
            End If
            If Not Class_Power_Supply_UNIT.Command_Set_Current(config.A_VDD_I / 1000, "CH1") Then
                Throw New ApplicationException("Failed to set VDD1 current")
            End If
            If Not Class_Power_Supply_UNIT.Command_Set_Volt_Limit(Set_Limit_Voltage(config.A_VDD_V), "CH1") Then
                Throw New ApplicationException("Failed to set VDD1 voltage limit")
            End If
            If Not Class_Power_Supply_UNIT.Command_Set_Current_Limit(Set_Limit_Current(config.A_VDD_I / 1000), "CH1") Then
                Throw New ApplicationException("Failed to set VDD1 current limit")
            End If
            logger.Info($"VDD1: {config.A_VDD_V:F2} V @ {config.A_VDD_I:F1} mA")

            ' Channel B (CH2)
            If Not Class_Power_Supply_UNIT.Command_Set_Volt(config.B_VDD_V, "CH2") Then
                Throw New ApplicationException("Failed to set VDD2 voltage")
            End If
            If Not Class_Power_Supply_UNIT.Command_Set_Current(config.B_VDD_I / 1000, "CH2") Then
                Throw New ApplicationException("Failed to set VDD2 current")
            End If
            If Not Class_Power_Supply_UNIT.Command_Set_Volt_Limit(Set_Limit_Voltage(config.B_VDD_V), "CH2") Then
                Throw New ApplicationException("Failed to set VDD2 voltage limit")
            End If
            If Not Class_Power_Supply_UNIT.Command_Set_Current_Limit(Set_Limit_Current(config.B_VDD_I / 1000), "CH2") Then
                Throw New ApplicationException("Failed to set VDD2 current limit")
            End If
            logger.Info($"VDD2: {config.B_VDD_V:F2} V @ {config.B_VDD_I:F1} mA")

            Return True

        Catch ex As Exception
            logger.Error($"Setup VDD error: {ex.Message}")
            Return False
        End Try
    End Function

    ''' <summary>
    ''' Enable bias outputs
    ''' </summary>
    Private Function EnableBiasOutputs(logger As Logger) As Boolean
        Try
            logger.Info("")
            logger.Info("Enabling outputs...")

            ' Enable 2612B outputs (VGG)
            If Not Class_System_Source_2612B.Command_Output_Enable_Disable("A", True) Then
                Throw New ApplicationException($"Failed to enable VGG1 output: {Class_System_Source_2612B.Error_MSG}")
            End If
            logger.Info("VGG1 output enabled")

            If Not Class_System_Source_2612B.Command_Output_Enable_Disable("B", True) Then
                Throw New ApplicationException($"Failed to enable VGG2 output: {Class_System_Source_2612B.Error_MSG}")
            End If
            logger.Info("VGG2 output enabled")

            Threading.Thread.Sleep(50)

            ' Enable power supply outputs (VDD)
            If Not Class_Power_Supply_UNIT.Command_Output_Enable_Disable(True) Then
                Throw New ApplicationException($"Failed to enable VDD outputs: {Class_Power_Supply_UNIT.Error_MSG}")
            End If
            logger.Info("VDD outputs enabled")

            Threading.Thread.Sleep(50)

            Return True

        Catch ex As Exception
            logger.Error($"Enable outputs error: {ex.Message}")
            Return False
        End Try
    End Function

#End Region

#Region "VNA Test Functions - Complete with CSV Parsing"

    ''' <summary>
    ''' VNA Sweep Data - เก็บข้อมูล VNA sweep ทั้งหมด
    ''' </summary>


    Public Class VNA_SweepData
        Public Property Frequencies As List(Of Double)  ' Hz
        Public Property S21_Data As List(Of Double)     ' dB
        Public Property S11_Data As List(Of Double)     ' dB
        Public Property S22_Data As List(Of Double)     ' dB
        Public Property S12_Data As List(Of Double)     ' dB

        Public Sub New()
            Frequencies = New List(Of Double)
            S21_Data = New List(Of Double)
            S11_Data = New List(Of Double)
            S22_Data = New List(Of Double)
            S12_Data = New List(Of Double)
        End Sub

        ''' <summary>
        ''' Get value at specific frequency
        ''' </summary>
        Public Function GetValue(sParam As String, freqGHz As Double) As Double
            Dim targetFreqHz As Double = freqGHz * 1000000000.0

            ' Find closest frequency index
            Dim idx As Integer = FindClosestFrequencyIndex(targetFreqHz)

            If idx < 0 Then
                Throw New Exception($"Frequency {freqGHz:F2} GHz not found in sweep data")
            End If

            ' Return value based on S-parameter
            Select Case sParam.ToUpper()
                Case "S21"
                    Return S21_Data(idx)
                Case "S11"
                    Return S11_Data(idx)
                Case "S22"
                    Return S22_Data(idx)
                Case "S12"
                    Return S12_Data(idx)
                Case Else
                    Throw New Exception($"Unknown S-parameter: {sParam}")
            End Select
        End Function

        Private Function FindClosestFrequencyIndex(targetFreqHz As Double) As Integer
            If Frequencies.Count = 0 Then Return -1

            Dim minDiff As Double = Double.MaxValue
            Dim closestIdx As Integer = -1

            For i As Integer = 0 To Frequencies.Count - 1
                Dim diff As Double = Math.Abs(Frequencies(i) - targetFreqHz)
                If diff < minDiff Then
                    minDiff = diff
                    closestIdx = i
                End If
            Next

            Return closestIdx
        End Function
    End Class

    ''' <summary>
    ''' Execute VNA Test - Main function
    ''' </summary>
    Public Function ExecuteVNATest(rowData As TestRowData) As StepResult  ' ← ใช้ TestRowData
        Try
            _mainLogger.Info($"[Row {rowData.RowIndex}] Executing VNA Test: {rowData.Description}")

            Dim configVNArelaySTATE = Class_InI.ReadCfgFile(Main_Section, "VNA_STATE_Relay").Trim().ToUpper()

            ' ✅ ใช้ ApplyRelayState จาก Module_RelayControl
            If Not ApplyRelayState(configVNArelaySTATE, Class_Arduino, _mainLogger) Then
                Throw New ApplicationException($"Failed to set relay to: {configVNArelaySTATE}")
            End If
            _mainLogger.Info($"Relay set to VNA Path: {configVNArelaySTATE}")

            ' Run VNA measurement ครั้งแรก
            If Not _vnaExecuted Then
                _mainLogger.Info("First VNA step - running full VNA measurement")

                If Not RunVNAMeasurement() Then
                    Return StepResult.CreateError(rowData.RowIndex, rowData.Description,
                    ErrorCodes.EQUIPMENT_ERROR, "VNA measurement failed")
                End If

                _vnaExecuted = True
            End If

            ' Load VNA data from CSV
            _vnaSweepData = New VNA_SweepData

            Dim filename As String = $"{_sessionInfo.RepName}.csv"
            Dim vna_data_csv As String = Path.Combine(_pathManager.GetReportPath_Local, filename)

            If Not File.Exists(vna_data_csv) Then
                Throw New Exception("VNA data file not found: " & vna_data_csv)
            End If

            _mainLogger.Info("Reading VNA sweep data from CSV: " & vna_data_csv)
            _vnaSweepData = ReadVNASweepDataFromCSV(vna_data_csv)
            _mainLogger.Info($"VNA sweep data loaded: {_vnaSweepData.Frequencies.Count} frequency points")


            ' Parse description
            Dim sParam As String = ""
            Dim freqGHz As Double = 0

            If Not ParseVNADescription(rowData.Description, sParam, freqGHz) Then
                Return StepResult.CreateError(rowData.RowIndex, rowData.Description,
                ErrorCodes.UNKNOWN_ERROR, $"Cannot parse VNA description")
            End If

            ' Get measured value
            Dim measuredValue As Double = _vnaSweepData.GetValue(sParam, freqGHz)
            _mainLogger.Info($"Row {rowData.RowIndex}: Measured {sParam} @ {freqGHz:F2} GHz = {measuredValue:F2} dB")

            ' Parse limits from rowData
            Dim lowLimit As Double = ParseLimit(rowData.LowLimit)
            Dim highLimit As Double = ParseLimit(rowData.HighLimit)
            Dim compareOp As String = If(String.IsNullOrWhiteSpace(rowData.Compare), "InRange", rowData.Compare.Trim().ToUpper())

            ' Evaluate
            Dim result = EvaluateResult(measuredValue, rowData.LowLimit, rowData.HighLimit, rowData.Unit, rowData.Compare, _mainLogger)

            If result.Pass Then
                Return StepResult.CreatePass(rowData.RowIndex, rowData.Description, measuredValue, "")
            ElseIf result.sStatus = "ERROR" Then
                Return StepResult.CreateError(rowData.RowIndex, rowData.Description, ErrorCodes.EQUIPMENT_ERROR, result.Message)
            Else
                Return StepResult.CreateFail(rowData.RowIndex, rowData.Description, measuredValue, result.Message)
            End If

        Catch ex As Exception
            _mainLogger.Error($"Row {rowData.RowIndex}: Error - {ex.Message}")
            Return StepResult.CreateError(rowData.RowIndex, rowData.Description,
            ErrorCodes.MEASUREMENT_ERROR, ex.Message)
        End Try
    End Function

    ''' <summary>
    ''' Parse limit value from string
    ''' </summary>
    Private Function ParseLimit(limitStr As String) As Double
        If String.IsNullOrWhiteSpace(limitStr) Then
            Return 0.0
        End If

        Dim value As Double
        If Double.TryParse(limitStr.Trim(), value) Then
            Return value
        Else
            Return 0.0
        End If
    End Function

    ''' <summary>
    ''' Parse VNA description - Support multiple formats
    ''' </summary>
    Private Function ParseVNADescription(description As String,
                                     ByRef sParam As String,
                                     ByRef freqGHz As Double) As Boolean
        Try
            description = description.Trim()

            ' Format 1: "SS_GAIN(S21/5.9GHz)" or "Input_RL(S11/6.5GHz)"
            ' Pattern: xxx(Sxx/xxxGHz)
            Dim regex1 As New System.Text.RegularExpressions.Regex("\(([Ss]\d{2})/(\d+\.?\d*)\s*GHz\)",
            System.Text.RegularExpressions.RegexOptions.IgnoreCase)
            Dim match1 = regex1.Match(description)

            If match1.Success Then
                sParam = match1.Groups(1).Value.ToUpper()  ' S21
                freqGHz = Double.Parse(match1.Groups(2).Value)  ' 5.9
                Return True
            End If

            ' Format 2: "S21(5.9)" or "S11(6.5)"
            ' Pattern: Sxx(xxx)
            Dim regex2 As New System.Text.RegularExpressions.Regex("([Ss]\d{2})\s*\((\d+\.?\d*)\)",
            System.Text.RegularExpressions.RegexOptions.IgnoreCase)
            Dim match2 = regex2.Match(description)

            If match2.Success Then
                sParam = match2.Groups(1).Value.ToUpper()  ' S21
                freqGHz = Double.Parse(match2.Groups(2).Value)  ' 5.9
                Return True
            End If

            ' Format 3: "S21 @ 5.9GHz" or "S11 @ 6.5 GHz"
            ' Pattern: Sxx @ xxxGHz
            Dim regex3 As New System.Text.RegularExpressions.Regex("([Ss]\d{2})\s*@\s*(\d+\.?\d*)\s*GHz",
            System.Text.RegularExpressions.RegexOptions.IgnoreCase)
            Dim match3 = regex3.Match(description)

            If match3.Success Then
                sParam = match3.Groups(1).Value.ToUpper()  ' S21
                freqGHz = Double.Parse(match3.Groups(2).Value)  ' 5.9
                Return True
            End If

            ' ไม่ match format ใดๆ
            _mainLogger.Warning($"ParseVNADescription: Cannot parse '{description}'")
            Return False

        Catch ex As Exception
            _mainLogger.Error($"ParseVNADescription error: {ex.Message}")
            Return False
        End Try
    End Function

    ''' <summary>
    ''' Read VNA Sweep Data from CSV file
    ''' </summary>
    Private Function ReadVNASweepDataFromCSV(csvFilePath As String) As VNA_SweepData
        Try
            Dim sweepData As New VNA_SweepData()
            Dim inDataSection As Boolean = False
            Dim headerParsed As Boolean = False
            Dim s21Index As Integer = -1
            Dim s11Index As Integer = -1
            Dim s22Index As Integer = -1
            Dim s12Index As Integer = -1

            _mainLogger.Info("Parsing CSV file: " & csvFilePath)

            Using reader As New StreamReader(csvFilePath)
                Dim line As String

                While Not reader.EndOfStream
                    line = reader.ReadLine()

                    If line Is Nothing Then Continue While
                    line = line.Trim()

                    ' เจอ BEGIN CH1_DATA
                    If line.StartsWith("BEGIN CH1_DATA", StringComparison.OrdinalIgnoreCase) Then
                        inDataSection = True
                        _mainLogger.Info("Found BEGIN CH1_DATA")
                        Continue While
                    End If

                    ' เจอ END
                    If line.StartsWith("END", StringComparison.OrdinalIgnoreCase) Then
                        inDataSection = False
                        _mainLogger.Info("Found END - data section complete")
                        Exit While
                    End If

                    ' อยู่ใน data section
                    If inDataSection Then
                        ' Parse header line
                        If Not headerParsed Then
                            ' Header format: Freq(Hz),S21 Log Mag(dB),S11 Log Mag(dB),S22 Log Mag(dB)
                            Dim headers = line.Split(","c)

                            For i As Integer = 0 To headers.Length - 1
                                Dim header = headers(i).Trim().ToUpper()

                                If header.Contains("S21") Then
                                    s21Index = i
                                    _mainLogger.Info($"S21 column index: {i}")
                                ElseIf header.Contains("S11") Then
                                    s11Index = i
                                    _mainLogger.Info($"S11 column index: {i}")
                                ElseIf header.Contains("S22") Then
                                    s22Index = i
                                    _mainLogger.Info($"S22 column index: {i}")
                                ElseIf header.Contains("S12") Then
                                    s12Index = i
                                    _mainLogger.Info($"S12 column index: {i}")
                                End If
                            Next

                            headerParsed = True
                            Continue While
                        End If

                        ' Parse data line
                        If headerParsed AndAlso Not String.IsNullOrWhiteSpace(line) Then
                            Dim values = line.Split(","c)

                            If values.Length >= 2 Then
                                Try
                                    ' Frequency (Hz)
                                    Dim freq As Double = Double.Parse(values(0).Trim())
                                    sweepData.Frequencies.Add(freq)

                                    ' S21
                                    If s21Index >= 0 AndAlso s21Index < values.Length Then
                                        sweepData.S21_Data.Add(Double.Parse(values(s21Index).Trim()))
                                    Else
                                        sweepData.S21_Data.Add(0)
                                    End If

                                    ' S11
                                    If s11Index >= 0 AndAlso s11Index < values.Length Then
                                        sweepData.S11_Data.Add(Double.Parse(values(s11Index).Trim()))
                                    Else
                                        sweepData.S11_Data.Add(0)
                                    End If

                                    ' S22
                                    If s22Index >= 0 AndAlso s22Index < values.Length Then
                                        sweepData.S22_Data.Add(Double.Parse(values(s22Index).Trim()))
                                    Else
                                        sweepData.S22_Data.Add(0)
                                    End If

                                    ' S12
                                    If s12Index >= 0 AndAlso s12Index < values.Length Then
                                        sweepData.S12_Data.Add(Double.Parse(values(s12Index).Trim()))
                                    Else
                                        sweepData.S12_Data.Add(0)
                                    End If

                                Catch parseEx As Exception
                                    _mainLogger.Warning($"Skip invalid line: {line}")
                                End Try
                            End If
                        End If
                    End If
                End While
            End Using

            _mainLogger.Info($"CSV parsed successfully: {sweepData.Frequencies.Count} frequency points loaded")
            _mainLogger.Info($"Frequency range: {(sweepData.Frequencies.First() / 1000000000.0):F2} - {(sweepData.Frequencies.Last() / 1000000000.0):F2} GHz")

            Return sweepData

        Catch ex As Exception
            _mainLogger.Error($"ReadVNASweepDataFromCSV error: {ex.Message}")
            Throw
        End Try
    End Function

    Private Function RunVNAMeasurement() As Boolean
        _mainLogger.AddLine("==============================================")
        _mainLogger.AddLine("VNA MEASUREMENT START")
        _mainLogger.AddLine("==============================================")

        Try
            Dim ThrowIfFalse As Action(Of Boolean, String, String) =
            Sub(cond, msg_fail, msg_true)
                If Not cond Then Throw New ApplicationException($"{sVNA_Info}: {msg_fail}")
                _mainLogger.AddLine($"{sVNA_Info}: {msg_true}")
            End Sub

            ' 1. Read Config
            Dim sMainSection = Main_Section & " " & _selectedProfile
            Dim sWindow As String = "1"

            Dim sMeasurements As String() = Class_InI.ReadCfgFile(sMainSection, "VNA_Measurement").Split(","c)
            Dim sMarkerStr As String() = Class_InI.ReadCfgFile(sMainSection, "VNA_Marker").Split(","c)
            Dim sMagOffsetStr As String = Class_InI.ReadCfgFile(Main_Section, "ATTEND_FIX")

            Dim markerFreqs As New List(Of Double)
            For Each s In sMarkerStr
                markerFreqs.Add(ParseFrequency(s.Trim()))
            Next

            _mainLogger.Info($"VNA Measurements: {String.Join(", ", sMeasurements)}")
            _mainLogger.Info($"VNA Markers: {String.Join(", ", markerFreqs.Select(Function(f) f.ToString("F1")))}")

            ' 2. Setup VNA (ใช้ functions ที่มีอยู่แล้ว)
            Dim FreqStart = ParseFrequency(Class_InI.ReadCfgFile(sMainSection, "VNA_Fmin").Trim())
            Dim FreqStop = ParseFrequency(Class_InI.ReadCfgFile(sMainSection, "VNA_Fmax").Trim())
            Dim FreqStep = ParseFrequency(Class_InI.ReadCfgFile(sMainSection, "VNA_Fstep").Trim())
            Dim NPoints = Class_InI.ReadCfgFile(sMainSection, "VNA_Npoint").Trim()

            ' Calibration
            Dim sVNA_CAL_NAME = Class_InI.ReadCfgFile(sMainSection, "VNA_Cal_Name")
            Dim sVNA_CAL_PATH = _pathManager.GetVNACalPath
            Dim sVNA_CAL_FILES = GetLatestWorkingLogPaths(sVNA_CAL_PATH, ".cal")
            Dim sVNA_CAL_FILE = Path.Combine(sVNA_CAL_PATH, sVNA_CAL_FILES(0))

            ' VNA Setup
            ThrowIfFalse(Class_VNA_Preset(), "Preset Failed", "Preset OK")
            ThrowIfFalse(Class_VNA_Create_Window(sWindow, True), "Create Window Failed", "Create Window OK")

            Dim i As Integer = 1
            For Each smea In sMeasurements
                Dim sWindowMeasurename = $"CH{sWindow}_{smea.Trim()}"
                ThrowIfFalse(Class_VNA_Create_Measurement_Name(smea.Trim(), i, sWindowMeasurename),
                $"Create {sWindowMeasurename} Failed", $"Create {sWindowMeasurename} OK")
                i += 1
            Next

            ' Calibration
            ThrowIfFalse(Class_VNA_CSET_DELETE_CAL_BY_NAME(sVNA_CAL_FILE), $"Delete CalSet {sVNA_CAL_FILE} Failed", $"Delete CalSet {sVNA_CAL_FILE} OK")


            ThrowIfFalse(Class_VNA_CSET_LOAD(sVNA_CAL_FILE), "Load CalSet Failed", "Load CalSet OK")
            ThrowIfFalse(Class_VNA_CSET_CAL_ACTIVE(sVNA_CAL_NAME, True), "Activate CalSet Failed", "Activate CalSet OK")

            Delay_mSec(2000)

            ' Frequency
            ThrowIfFalse(Class_VNA_Set_Frequency_Start(FreqStart), "Set Freq Start Failed", $"Set Freq Start {FreqStart} OK")
            ThrowIfFalse(Class_VNA_Set_Frequency_Stop(FreqStop), "Set Freq Stop Failed", $"Set Freq Stop {FreqStop} OK")
            ThrowIfFalse(Class_VNA_Set_Frequency_Step(FreqStep), "Set Freq Step Failed", $"Set Freq Step {FreqStep} OK")
            ThrowIfFalse(Class_VNA_Set_Npoint(NPoints, sWindow), "Set NPoints Failed", $"Set NPoints {NPoints} OK")

            ' 3. Create Markers
            For Each smea In sMeasurements
                i = 1
                Dim sWindowMeasurename = $"CH{sWindow}_{smea.Trim()}"
                '   MsgBox("TESTTTTTTTTTTTTTTTTTTTt")
                For Each hz In markerFreqs
                    ThrowIfFalse(Class_VNA_Create_Marker(i, True, hz, sWindowMeasurename, sWindow),
                    $"Create Marker{i} Failed", $"Create Marker{i} OK")
                    i += 1
                Next


            Next


            Dim sParam_ADD_OFFSET_EN() = Class_InI.ReadCfgFile(Main_Section, "VNA_PARAM_ADD_OFFSET_EN").Trim().ToUpper().Split(","c)


            i = 1
            ' 3. Set off set
            For Each smea In sMeasurements



                Dim sWindowMeasurename = $"CH{sWindow}_{smea.Trim()}"

                For Each param_en In sParam_ADD_OFFSET_EN
                    If smea.Trim().ToUpper() = param_en Then
                        ThrowIfFalse(Class_VNA_Set_Mag_Offset(sMagOffsetStr, i, sWindowMeasurename, sWindow),
                        $"Set Offset {sWindowMeasurename} Failed", $"Set Offset {sWindowMeasurename} OK")
                    End If
                Next

                'If smea = "S22" Or smea = "S21" Then
                '        ThrowIfFalse(Class_VNA_Set_Mag_Offset(sMagOffsetStr, i, sWindowMeasurename, sWindow),
                '  $"Set Offset {sWindowMeasurename} Failed", $"Set Offset {sWindowMeasurename} OK")
                '    End If
                i += 1
            Next

            ThrowIfFalse(Class_VNA_RF_ON_OFF(True), "RF Turn on Failed", "RF Turn on OK")


            ' 4. Trigger
            ThrowIfFalse(Class_VNA_Trigger(VNA_Trigger.sCONTinuous,, True), "Trigger Cont Failed", "Trigger Cont OK")
            Delay_mSec(2000)
            ThrowIfFalse(Class_VNA_Trigger(VNA_Trigger.sSingle,, True), "Trigger Single Failed", "Trigger Single OK")


            '' 5. Read Marker Values
            '_vnaMarkerValues.Clear()
            'For Each smea In sMeasurements
            '    i = 1
            '    Dim sWindowMeasurename = $"CH{sWindow}_{smea.Trim()}"
            '    For Each hz In markerFreqs
            '        Dim sbuf_value = ""
            '        Dim sbuf_xvalue = ""

            '        ThrowIfFalse(Class_VNA_Get_Marker_Y(i.ToString(), sWindowMeasurename, sbuf_value, sWindow),
            '        $"Get Marker Y Failed", $"Get Marker Y OK")
            '        ThrowIfFalse(Class_VNA_Get_Marker_X(i.ToString(), sWindowMeasurename, sbuf_xvalue, sWindow),
            '        $"Get Marker X Failed", $"Get Marker X OK")

            '        Dim val As Double = ParseReal_Marker_Y(sbuf_value)
            '        Dim xval As Double = Double.Parse(sbuf_xvalue)
            '        val = Math.Round(val, 2)

            '        Dim markerValue As New VNA_MarkerValue With {
            '        .Name = $"{smea.Trim()}_MARK{i}",
            '        .yValue = val,
            '        .xValue = xval,
            '        .SPara = smea.Trim(),
            '        .FreqGHz = xval / 1000000000.0
            '    }
            '        _vnaMarkerValues.Add(markerValue)

            '        _mainLogger.AddLine($"Marker: {markerValue.Name} = {val} @ {markerValue.FreqGHz:F1} GHz")
            '        i += 1
            '    Next
            'Next

            '' 6. Map to DGV rows
            'MapVNAToDGV()

            Dim filename = $"{_sessionInfo.RepName}.csv"
            Dim fullPath_local As String = Path.Combine(_pathManager.GetReportPath_Local, filename)
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath_local))
            ThrowIfFalse(Class_VNA_Export_Data(VNA_File_Tap.Formatted, fullPath_local, VNA_File_TYPE.CSV, VNA_File_SCOPE.Displayed, VNA_File_FORMAT.Displayed, -1),
                    $"Export {fullPath_local} Data to VNA Failed", $"Export {fullPath_local} Data to VNA Success")
            Dim fullPath_server As String = Path.Combine(_pathManager.GetReportPath_Server, filename)
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath_server))

            ThrowIfFalse(Class_tools_T.File_Copy(fullPath_local, fullPath_server),
                    $"Copy VNA file to server failed: {fullPath_server}", $"Copy VNA file to server success: {fullPath_server}")


            _mainLogger.AddLine("==============================================")
            _mainLogger.AddLine("VNA MEASUREMENT END - SUCCESS")
            _mainLogger.AddLine("==============================================")

            Return True

        Catch ex As Exception
            _mainLogger.AddLine($"ERROR: {ex.Message}")
            _mainLogger.AddLine("==============================================")
            _mainLogger.AddLine("VNA MEASUREMENT END - FAILED")
            _mainLogger.AddLine("==============================================")
            Return False
        Finally
            Try
                Class_VNA_Trigger(VNA_Trigger.sHOLD)
                Delay_mSec(500)
                Class_VNA_RF_ON_OFF(False)
            Catch
            End Try
        End Try
    End Function

    Public Class VNACalConfig
        Public Property CalEnable As Boolean = True

        Public Property CalName As String = "VNA_SParameter"

        Public Property CalRelayEnable As Boolean = True
        Public Property CalKit As String = "85052D"
        Public Property CalMethod As String = "SOLT2"
        Public Property CalPorts As String = "1,2"
        Public Property CalType As String = "Manual"

        Public Property FMin As Double = 5000000000.0        ' Hz
        Public Property FMax As Double = 9000000000.0        ' Hz
        Public Property FStep As Double = 100000000.0     ' Hz
        Public Property Points As Integer = 201

        Public Property Power As Double = 0         ' dBm
        Public Property IFBW As Double = 1000       ' Hz

        Public Property CalKitLabel As String = ""
        Public Property CalKitPath As String = ""

        Public Property ECalModule As String = ""
        Public Property ECalTimeout As Integer = 120

        Public Property TraceFormat As String = "MLOG"
        Public Property SweepType As String = "LIN"
        Public Property Average As Integer = 1

        Public Property CalVerify As Boolean = True
        Public Property CalVerifyTolerance As Double = 0.5
        Public Property CalVerifyReference As Double = 0.0
        Public Property CalVerifySParam As String = ""

        Public Property CalExpiryDays As Integer = 7
        Public Property CalLastDate As DateTime = DateTime.MinValue

        Public Property LocalCalPath As String = ""

        Public Property ServerCalPath As String = ""

        Public Property LimitHighCal As Double = 0.2

        Public Property LimitLowCal As Double = -0.2


    End Class

    Public Function LoadVNACalConfig(iniFile As Class_Ini_File_Process.Class_Ini_File_Process) As VNACalConfig
        Try
            Dim config As New VNACalConfig()
            Dim section As String = Main_Section & " " & _selectedProfile

            ' Cal Settings
            config.CalEnable = (iniFile.ReadCfgFile(section, "CAL_Enable") = "1")
            config.CalRelayEnable = (iniFile.ReadCfgFile(section, "CAL_RELAY") = "1")
            config.CalKit = iniFile.ReadCfgFile(section, "CAL_Kit")
            config.CalMethod = iniFile.ReadCfgFile(section, "CAL_Method")
            config.CalPorts = iniFile.ReadCfgFile(section, "CAL_Ports")
            config.CalType = iniFile.ReadCfgFile(section, "CAL_Type")
            config.CalVerifySParam = iniFile.ReadCfgFile(section, "CAL_VerifySParam")
            config.CalName = _selectedProfile


            ' Frequency Settings
            config.FMin = ParseFrequency(iniFile.ReadCfgFile(section, "VNA_Fmin"))
            config.FMax = ParseFrequency(iniFile.ReadCfgFile(section, "VNA_Fmax"))
            config.FStep = ParseFrequency(iniFile.ReadCfgFile(section, "VNA_Fstep"))

            Dim LimitHighCal = ParseFrequency(iniFile.ReadCfgFile(section, "CAL_LimitHighCal"))
            If Not String.IsNullOrEmpty(LimitHighCal) Then
                config.LimitHighCal = CDbl(LimitHighCal)
            End If
            Dim LimitLowCal = ParseFrequency(iniFile.ReadCfgFile(section, "CAL_LimitLowCal"))
            If Not String.IsNullOrEmpty(LimitLowCal) Then
                config.LimitLowCal = CDbl(LimitLowCal)
            End If


            Dim pointsStr As String = iniFile.ReadCfgFile(section, "VNA_Points")
            If Not String.IsNullOrEmpty(pointsStr) Then
                config.Points = CInt(pointsStr)
            End If

            ' Power Settings
            Dim powerStr As String = iniFile.ReadCfgFile(section, "VNA_Power")
            If Not String.IsNullOrEmpty(powerStr) Then
                config.Power = CDbl(powerStr)
            End If

            Dim ifbwStr As String = iniFile.ReadCfgFile(section, "VNA_IF_BW")
            If Not String.IsNullOrEmpty(ifbwStr) Then
                config.IFBW = CDbl(ifbwStr)
            End If

            ' Cal Kit Details
            config.CalKitLabel = iniFile.ReadCfgFile(section, "CAL_Kit_Label")
            config.CalKitPath = iniFile.ReadCfgFile(section, "CAL_Kit_Path")

            ' ECal Settings
            config.ECalModule = iniFile.ReadCfgFile(section, "ECal_Module")
            Dim ecalTimeoutStr As String = iniFile.ReadCfgFile(section, "ECal_Timeout")
            If Not String.IsNullOrEmpty(ecalTimeoutStr) Then
                config.ECalTimeout = CInt(ecalTimeoutStr)
            End If

            ' Measurement Settings
            config.TraceFormat = iniFile.ReadCfgFile(section, "VNA_Trace_Format")
            config.SweepType = iniFile.ReadCfgFile(section, "VNA_Sweep_Type")
            Dim avgStr As String = iniFile.ReadCfgFile(section, "VNA_Average")
            If Not String.IsNullOrEmpty(avgStr) Then
                config.Average = CInt(avgStr)
            End If

            ' Cal Verification
            config.CalVerify = (iniFile.ReadCfgFile(section, "CAL_Verify") = "1")
            Dim tolStr As String = iniFile.ReadCfgFile(section, "CAL_Verify_Tolerance")
            If Not String.IsNullOrEmpty(tolStr) Then
                config.CalVerifyTolerance = CDbl(tolStr)
            End If
            Dim refCal As String = iniFile.ReadCfgFile(section, "Cal_Verify_Ref")
            If Not String.IsNullOrEmpty(refCal) Then
                config.CalVerifyReference = refCal
            End If

            ' Cal Expiry
            Dim expiryStr As String = iniFile.ReadCfgFile(section, "CAL_Expiry_Days")
            If Not String.IsNullOrEmpty(expiryStr) Then
                config.CalExpiryDays = CInt(expiryStr)
            End If

            Dim lastDateStr As String = iniFile.ReadCfgFile(section, "CAL_Last_Date")
            If Not String.IsNullOrEmpty(lastDateStr) Then
                DateTime.TryParse(lastDateStr, config.CalLastDate)
            End If

            Return config

        Catch ex As Exception
            Throw New ApplicationException($"Failed to load VNA Cal Config: {ex.Message}")
        End Try
    End Function

    Public Function ExecuteVNACalibration(rowData As TestRowData) As StepResult

        Try
            _mainLogger.Info($"[Row {rowData.RowIndex}] Executing VNA Calibration: {rowData.Description}")
            _mainLogger.Info("==============================================")
            _mainLogger.Info("VNA SMART CAL - START")
            _mainLogger.Info("==============================================")


            ' 1. Show profile selection dialog
            Dim selectedProfiles As String()
            Dim dlg As New VNACalibrationSelectForm()

            If dlg.ShowDialog() = DialogResult.OK Then
                selectedProfiles = dlg.SelectedProfile.Split(","c).Select(Function(p) p.Trim()).ToArray()
                _mainLogger.Info($"Selected VNA Calibration Profile(s): {String.Join(", ", selectedProfiles)}")
            Else
                _mainLogger.Warning("No profile selected - ATS Calibration cancelled")
                Return StepResult.CreateError(rowData.RowIndex, rowData.Description,
                ErrorCodes.TEST_ABORTED, "No calibration profile selected")
            End If

            Dim config As VNACalConfig

            For Each profile In selectedProfiles
                _selectedProfile = profile
                config = LoadVNACalConfig(Class_InI)

                If config Is Nothing Then
                    Throw New ApplicationException($"Failed to load config for profile: {profile}")
                End If

            Next


            ' 1. Load configuration


            If Not config.CalEnable Then
                _mainLogger.Info("VNA Calibration is disabled - skipping")
                Return StepResult.CreatePass(rowData.RowIndex, rowData.Description, "SKIPPED", "")
            End If

            ' Log config
            LogCalConfig(config, _mainLogger)
            _mainLogger.Info("Initializing Arduino/Relay Control...")



            Try
                If Class_Arduino Is Nothing Then
                    Class_Arduino = New Class_Arduino_Comport(Sub(m) _mainLogger.Info(m))
                    _mainLogger.Info($"{Class_Arduino.Prefix_String} : Created new Arduino instance")
                Else
                    Class_Arduino.Close()
                    _mainLogger.Info($"{Class_Arduino.Prefix_String} : Existing Arduino instance found, closing previous connection")
                    Class_Arduino = New Class_Arduino_Comport(Sub(m) _mainLogger.Info(m))
                    _mainLogger.Info($"{Class_Arduino.Prefix_String} : Created new Arduino instance")
                End If

                If Not Class_Arduino.Open(sComport_Arduino, 115200) Then
                    Throw New Exception($"{Class_Arduino.Prefix_String} : Failed to open Arduino COM port: {sComport_Arduino}")
                End If

                _mainLogger.Info($"{Class_Arduino.Prefix_String} : COM port opened successfully (115200 baud)")
                Delay_mSec(500)

                If Not Relay_AllOff(Class_Arduino, _mainLogger) Then
                    Throw New Exception($"{Class_Arduino.Prefix_String} : Failed to clear all relays")
                End If

                _mainLogger.Info($"{Class_Arduino.Prefix_String} : All relays cleared successfully")
                _mainLogger.Info($"{Class_Arduino.Prefix_String} : ✅ Arduino/Relay Control: PASS")

            Catch ex As Exception

                _mainLogger.Info($"{If(Class_Arduino IsNot Nothing, Class_Arduino.Prefix_String, "Arduino")} : ❌ Arduino/Relay Control: FAILED - {ex.Message}")
            End Try


            _mainLogger.Info("Initializing VNA...")

            Try
                Dim vnaResult = Initial_VNA(_mainLogger)
                If Not vnaResult.Result Then
                    Throw New Exception($"{sVNA_Info} : VNA initialization failed")
                End If

                _mainLogger.Info($"{sVNA_Info} : VNA connection established")

                Dim vnaInfoRetry As Integer = 1
                Dim vnaInfoOk As Boolean = False

                While vnaInfoRetry <= 10 AndAlso Not vnaInfoOk


                    If Class_VNA_OPEN(_mainLogger) Then
                        vnaInfoOk = True
                        _mainLogger.Info($"{sVNA_Info} : VNA information retrieved successfully")
                    Else
                        _mainLogger.Info($"{sVNA_Info} : Warning: Failed to get VNA info (Attempt {vnaInfoRetry}/10)")
                        If vnaInfoRetry < 10 Then
                            Delay_Sec(5)
                        End If
                        vnaInfoRetry += 1
                    End If
                End While

                If Not vnaInfoOk Then
                    _mainLogger.Info($"{sVNA_Info} : Warning: Could not retrieve VNA information after 10 attempts")
                End If

                If Class_VNA IsNot Nothing AndAlso Class_VNA.Connected Then
                    _mainLogger.Info($"{sVNA_Info} : ✅ VNA: PASS")
                Else
                    Throw New Exception($"{sVNA_Info} : VNA communication verification failed")
                End If

            Catch ex As Exception
                _mainLogger.Info($"{sVNA_Info} : ❌ VNA: FAILED - {ex.Message}")
            End Try

            ' 2. Check VNA connection
            If Not Class_VNA.Connected Then
                Throw New ApplicationException("VNA not connected!")
            End If

            Dim state_vna_relay = Class_InI.ReadCfgFile(Main_Section, "VNA_STATE_Relay")




            If config.CalRelayEnable Then
                _mainLogger.Info($"SETTING POSITION SWITCH: {state_vna_relay}")
                If Not ApplyRelayState(state_vna_relay, Class_Arduino, _mainLogger) Then
                    Throw New Exception("Failed to set relay state for VNA calibration: " & state_vna_relay)
                End If
            End If


            ' 3. Configure VNA for calibration
            ConfigureVNA_ForCalibration(config, _mainLogger)

            ' 4. Perform SmartCal
            Dim calSuccess As Boolean = PerformVNA_SmartCal(config, _mainLogger)

            ' 5. Update last cal date
            If calSuccess Then
                Class_InI.Write_File_INI($"{Main_Section} VNA Calibration",
                                  "CAL_Last_Date", DateTime.Now.ToString("yyyy-MM-dd"))
            End If

            _mainLogger.Info("==============================================")
            _mainLogger.Info($"VNA SMART CAL - {If(calSuccess, "COMPLETED", "FAILED")}")
            _mainLogger.Info("==============================================")

            If calSuccess Then
                Return StepResult.CreatePass(rowData.RowIndex, rowData.Description, "P", "")
            Else
                Return StepResult.CreateFail(rowData.RowIndex, rowData.Description, "F", "Calibration failed")
            End If

            _mainLogger.Info("Deconfigure the equipment")
            Class_Arduino.RelayAllClear()
            Class_Arduino.Close()

        Catch ex As Exception
            _mainLogger.Error($"VNA Calibration Error: {ex.Message}")
            _mainLogger.Error($"Stack trace: {ex.StackTrace}")
            Return StepResult.CreateError(rowData.RowIndex, rowData.Description,
            ErrorCodes.EQUIPMENT_ERROR, ex.Message)
        End Try
    End Function


    Private Sub ConfigureVNA_ForCalibration(config As VNACalConfig, logger As Logger)
        logger.Info("Configuring VNA for calibration...")
        If Not Class_VNA_Write("SYST:PRES", logger) Then
            Throw New ApplicationException("Failed to PRESET")
        End If

        ' Set frequency range
        If Not Class_VNA_Set_Frequency_Start(config.FMin.ToString()) Then
            Throw New ApplicationException("Failed to set start frequency")
        End If

        If Not Class_VNA_Set_Frequency_Stop(config.FMax.ToString()) Then
            Throw New ApplicationException("Failed to set stop frequency")
        End If

        ' Set number of points
        If Not Class_VNA_Set_Npoint(config.Points) Then
            Throw New ApplicationException("Failed to set number of points")
        End If

        ' Set number of points
        If Not Class_VNA_Set_Frequency_Step(config.FStep) Then
            Throw New ApplicationException("Failed to set step frequency")
        End If

        logger.Info($"Frequency: {config.FMin / 1000000000.0:F3} - {config.FMax / 1000000000.0:F3} GHz, Step: {ParseFrequency(config.FStep, "GHz")} GHz")
        logger.Info($"Points: {config.Points}")


        ' Set power
        If Not Class_VNA_Write($":SOUR:POW {config.Power}", logger) Then
            Throw New ApplicationException("Failed to set power")
        End If
        logger.Info($"Power: {config.Power} dBm")

        ' Set IF bandwidth
        If Not Class_VNA_Write($":SENS:BAND {config.IFBW}", logger) Then
            Throw New ApplicationException("Failed to set IF bandwidth")
        End If
        logger.Info($"IF Bandwidth: {config.IFBW} Hz")

        logger.Info("VNA configuration completed")
    End Sub


    Private Function PerformVNA_SmartCal(config As VNACalConfig, logger As Logger) As Boolean
        Try
            Dim timestamp As String = _sessionInfo.StartTime.ToString("yyyyMMdd_HHmmss")
            logger.Info("Starting SmartCal Guided Calibration...")



            ' --- 0) Enable SmartCal Display (optional) ---
            logger.Info("Enabling SmartCal display...")
            If Not Class_VNA_Write(":SENS:CORR:COLL:GUID:DISP:SMIT 1", logger) Then
                logger.Warning("Failed to enable SmartCal display (non-critical)")
            End If

            ' --- 1) Define Measurements (S-parameters) ---
            logger.Info("Defining measurements...")
            If Not Class_VNA_Write(":CALC1:PAR:DEF 'CH1_S11',S11", logger) Then
                Throw New ApplicationException("Failed to define S11")
            End If

            If Not Class_VNA_Write(":CALC1:PAR:DEF 'CH1_S21',S21", logger) Then
                Throw New ApplicationException("Failed to define S21")
            End If

            If Not Class_VNA_Write(":CALC1:PAR:DEF 'CH1_S12',S12", logger) Then
                Throw New ApplicationException("Failed to define S12")
            End If

            If Not Class_VNA_Write(":CALC1:PAR:DEF 'CH1_S22',S22", logger) Then
                Throw New ApplicationException("Failed to define S22")
            End If
            logger.Info("Measurements defined: S11, S21, S12, S22")

            ' --- 2) Select Connectors ---
            logger.Info("Selecting connector types...")

            ' Query available connectors (for logging)
            Dim connCat As String = ""
            If Class_VNA_Query("SENS:CORR:COLL:GUID:CONN:CAT?", connCat, logger) Then
                logger.Info($"Available connectors: {connCat}")
            End If

            ' Set connector type for each port
            Dim connectorType As String = config.CalKitLabel
            If String.IsNullOrEmpty(connectorType) Then
                connectorType = "APC 3.5 male"  ' Default for 85052D
            End If

            If Not Class_VNA_Write($"SENS1:CORR:COLL:GUID:CONN:PORT1 ""{connectorType}""", logger) Then
                Throw New ApplicationException("Failed to set Port 1 connector")
            End If

            If Not Class_VNA_Write($"SENS1:CORR:COLL:GUID:CONN:PORT2 ""{connectorType}""", logger) Then
                Throw New ApplicationException("Failed to set Port 2 connector")
            End If
            logger.Info($"Connectors set: {connectorType}")

            ' --- 3) Select Cal Kits ---
            logger.Info("Selecting cal kits...")

            ' Query available cal kits (for logging)
            Dim ckitCat As String = ""
            If Class_VNA_Query($":SENS1:CORR:COLL:GUID:CKIT:CAT? ""{connectorType}""", ckitCat, logger) Then
                logger.Info($"Available cal kits: {ckitCat}")
            End If

            ' Set cal kit for each port
            If Not Class_VNA_Write($":SENS1:CORR:COLL:GUID:CKIT:PORT1 ""{config.CalKit}""", logger) Then
                Throw New ApplicationException("Failed to set Port 1 cal kit")
            End If

            If Not Class_VNA_Write($":SENS1:CORR:COLL:GUID:CKIT:PORT2 ""{config.CalKit}""", logger) Then
                Throw New ApplicationException("Failed to set Port 2 cal kit")
            End If

            logger.Info($"Cal kits set: {config.CalKit}")

            ' --- 4) Override Cal Method (optional) ---
            If Not String.IsNullOrEmpty(config.CalMethod) Then
                logger.Info($"Setting calibration method: {config.CalMethod}")

                Dim ports() As String = config.CalPorts.Split(","c)
                Dim port1 As String = ports(0).Trim()
                Dim port2 As String = If(ports.Length > 1, ports(1).Trim(), port1)

                If Not Class_VNA_Write($"SENS1:CORR:COLL:GUID:PATH:CMET {port1},{port2},""{config.CalMethod}""", logger) Then
                    logger.Warning($"Failed to set cal method (using default)")
                Else
                    ' Verify

                End If
                Dim methodResult As String = ""

                If Class_VNA_Query($"SENS1:CORR:COLL:GUID:PATH:CMET? {port1},{port2}", methodResult, logger) Then
                    logger.Info($"Cal method confirmed: {methodResult}")
                End If
            End If



            ' --- 5) Initialize SmartCal ---
            logger.Info("Initializing SmartCal...")
            If Not Class_VNA_Write(":SENS1:CORR:COLL:GUID:INIT", logger) Then
                Throw New ApplicationException("Failed to initialize SmartCal")
            End If

            ' Wait for initialization
            Dim initOpc As String = ""
            If Not Class_VNA_Query("*OPC?", initOpc, logger) Then
                Throw New ApplicationException("SmartCal initialization timeout")
            End If
            logger.Info("SmartCal initialized")

            ' --- 6) Calibration Steps ---
            ' Get number of steps
            Dim numStepsStr As String = ""
            If Not Class_VNA_Query(":SENS1:CORR:COLL:GUID:STEP?", numStepsStr, logger) Then
                Throw New ApplicationException("Failed to query calibration steps")
            End If

            Dim numSteps As Integer = CInt(numStepsStr.Trim())
            logger.Info($"Total calibration steps: {numSteps}")
            Dim result As DialogResult
            ' Execute each step
            'For i As Integer = 1 To numSteps
            '    logger.Info("")
            '    logger.Info($"--- SmartCal Step {i}/{numSteps} ---")

            '    ' Get step description
            '    Dim description As String = ""
            '    If Not Class_VNA_Query($":SENS1:CORR:COLL:GUID:DESC? {i}", description, logger) Then
            '        Throw New ApplicationException($"Failed to get description for step {i}")
            '    End If

            '    description = description.Replace("""", "").Trim()
            '    logger.Info($"Instruction: {description}")

            '    ' Show message to user
            '    result = MessageBox.Show(
            '    $"SmartCal Step {i}/{numSteps}:{Environment.NewLine}{Environment.NewLine}" &
            '    $"{description}{Environment.NewLine}{Environment.NewLine}" &
            '    $"Click OK when ready to measure.",
            '    "VNA SmartCal Required",
            '    MessageBoxButtons.OKCancel,
            '    MessageBoxIcon.Information,
            '    MessageBoxDefaultButton.Button1,
            '    MessageBoxOptions.DefaultDesktopOnly)

            '    If result = DialogResult.Cancel Then
            '        logger.Warning("SmartCal cancelled by user")
            '        Return False
            '    End If

            '    ' Acquire standard
            '    logger.Info($"Acquiring standard {i}...")
            '    If Not Class_VNA_Write($":SENS1:CORR:COLL:GUID:PACQ STAN{i}", logger) Then
            '        Throw New ApplicationException($"Failed to acquire standard {i}")
            '    End If

            '    If Not Class_VNA_Write($":SENS1:CORR:COLL:GUID:ACQ STAN{i}", logger) Then
            '        Throw New ApplicationException($"Failed to acquire standard {i}")
            '    End If

            '    ' Wait for completion
            '    Dim acqOpc As String = ""
            '    If Not Class_VNA_Query("*OPC?", acqOpc, logger) Then
            '        Throw New ApplicationException($"Standard {i} acquisition timeout")
            '    End If

            '    logger.Info($"Step {i} completed")
            '    Threading.Thread.Sleep(500)
            'Next

            For i As Integer = 1 To numSteps
                logger.Info("")
                logger.Info($"SmartCal: Step {i}/{numSteps}")

                Dim imgPatha = $"Image_Cal\\PIC{i}.jpg"
                Dim description As String = ""

                If Not Class_VNA_Query($":SENS1:CORR:COLL:GUID:DESC? {i}", description, logger) Then
                    Throw New ApplicationException($"SmartCal Error: failed to get description step {i}")
                End If

                description = description.Replace("""", "").Trim()
                logger.Info($"SmartCal: Step {i} instruction = {description}")

                Dim dlgResult = Form_MessageDialog.ShowFromFile(
        $"VNA SmartCal - Step {i}/{numSteps}",
        description,
        imgPatha,
        showCancel:=True)

                If dlgResult = DialogResult.Cancel Then
                    logger.Info("SmartCal: Cancelled by user")
                    Return False
                End If

                logger.Info($"SmartCal: Pre-acquiring step {i}...")
                If Not Class_VNA_Write($":SENS1:CORR:COLL:GUID:PACQ STAN{i}", logger, waitOpc:=True) Then
                    Throw New ApplicationException($"SmartCal Error: failed to pre-acquire standard {i}")
                End If

                Delay_mSec(1000)

                logger.Info($"SmartCal: Acquiring step {i}...")
                Dim idelay = 0
                If i = 7 Then
                    idelay = 3500
                End If
                If Not Class_VNA_Write($":SENS1:CORR:COLL:GUID:ACQ STAN{i}", logger, idelay, waitOpc:=True) Then
                    Throw New ApplicationException($"SmartCal Error: failed to acquire standard {i}")
                End If

                logger.Info($"SmartCal: Step {i} completed")
            Next

            ' --- 7) Save Calibration ---
            logger.Info("")
            logger.Info("Saving SmartCal calibration...")

            '' Save to internal memory
            'If Not Class_VNA_Write(":SENS1:CORR:COLL:GUID:SAVE", logger) Then
            '    Throw New ApplicationException("Failed to save calibration")
            'End If




            ' Save with custom name (optional)
            Dim calSetName As String = $"CAL_{config.CalName}"

            If Not Class_VNA_CSET_DELETE_CAL_BY_NAME(calSetName) Then
                logger.Warning($"Failed to delete cal set {calSetName}")
            Else
                logger.Info($"Deleted Cal Set {calSetName}")
            End If

            If Not Class_VNA_Write($":SENS1:CORR:COLL:GUID:SAVE:CSET ""{calSetName}""", logger) Then
                logger.Warning("Failed to save cal set with custom name (using default)")
            Else
                logger.Info($"Cal set saved as: {calSetName}")
            End If

            Dim saveOpc As String = ""
            If Not Class_VNA_Query("*OPC?", saveOpc, logger) Then
                Throw New ApplicationException("Calibration save timeout")
            End If

            logger.Info("Validating cal set...")
            Dim imgPath = $"Image_Cal\PIC8.jpg"
            Dim resulta = Form_MessageDialog.ShowFromFile(
    "VNA SmartCal Required",
    $"Please connect port1 and port2 by adaptor female.{vbNewLine}Click OK when ready connect.",
    imgPath,
    showCancel:=True)

            If result = DialogResult.Cancel Then
                logger.Warning("SmartCal cancelled by user")
                Return False
            End If

            Dim calActive As String = ""
            If Not Class_VNA_Query($"SENS:CORR:CSET:ACT? name", calActive) Then

                logger.Warning("Failed to get cal set")
            Else
                logger.Info($"Cal set name as: {calActive}")
            End If
            ' Set frequency range
            If Not Class_VNA_Set_Frequency_Start(config.FMin.ToString()) Then
                Throw New ApplicationException("Failed to set start frequency")
            End If

            If Not Class_VNA_Set_Frequency_Stop(config.FMax.ToString()) Then
                Throw New ApplicationException("Failed to set stop frequency")
            End If

            ' Set number of points
            If Not Class_VNA_Set_Npoint(config.Points) Then
                Throw New ApplicationException("Failed to set number of points")
            End If

            If Not Class_VNA_CSET_CAL_ACTIVE(calSetName, True) Then
                Throw New ApplicationException($"Failed to activate cal set {calSetName}")
            End If

            ' --- 8) Verify Calibration (optional) ---
            Dim calBaseFileName = $"VNA_CALIBRATION_{calSetName}"
            Dim filename_data = $"{calBaseFileName}_Data_{timestamp}.csv"
            Dim subFolderLocal_History = Path.Combine(_pathManager.GetVNACalPathHistory, $"VNA_Cal_History_{timestamp}")
            _pathManager.CreateFolderIfNotExists(subFolderLocal_History)
            Dim subFolderServer_History = Path.Combine(_pathManager.GetVNACalPathHistory_Server, $"VNA_Cal_History_{timestamp}")
            _pathManager.CreateFolderIfNotExists(subFolderServer_History)

            Dim fullPath_local As String = Path.Combine(subFolderLocal_History, filename_data)

            Directory.CreateDirectory(Path.GetDirectoryName(fullPath_local))
            If Not Class_VNA_Export_Data(VNA_File_Tap.Corrected, fullPath_local, VNA_File_TYPE.CSV, VNA_File_SCOPE.Auto, VNA_File_FORMAT.Displayed, -1) Then
                Throw New ApplicationException("Export {fullPath_local} Data to VNA Failed")
            End If


            logger.Info($"CAL DATA copy to {subFolderServer_History}")
            Dim newFilePath As String = CopyCalFileWithoutTimestamp(fullPath_local, subFolderServer_History, logger)
            logger.Info($"New file path of CAL DATA: {newFilePath}")


            Dim CalVerifySParamList = config.CalVerifySParam.Trim.Split(","c)

            ' Load VNA data from CSV
            _vnaSweepData = New VNA_SweepData()


            Dim vna_data_csv As String = fullPath_local


            If Not File.Exists(vna_data_csv) Then
                Throw New Exception("VNA data file not found: " & vna_data_csv)
            Else
                logger.Info("VNA data file found: " & vna_data_csv)
            End If

            logger.Info("Reading VNA sweep data from CSV: " & vna_data_csv)
            _vnaSweepData = ReadVNASweepDataFromCSV(vna_data_csv)
            logger.Info($"VNA sweep data loaded: {_vnaSweepData.Frequencies.Count} frequency points")


            Dim verifySuccess As Boolean = True
            Dim data As New Dictionary(Of String, Dictionary(Of String, Double))
            Dim limitHigh As Double = config.CalVerifyReference + config.CalVerifyTolerance
            Dim limitLow As Double = config.CalVerifyReference - config.CalVerifyTolerance

            If config.CalVerify Then
                logger.Info("Verifying calibration...")
                logger.Info($"Reference: {config.CalVerifyReference:F4} dB")
                logger.Info($"Tolerance: ±{config.CalVerifyTolerance:F4} dB")
                logger.Info($"Accept Range: {limitLow:F4} to {limitHigh:F4} dB")

                ' Loop each S-parameter
                For Each CalVerifySParam In CalVerifySParamList
                    logger.Info($"Verifying {CalVerifySParam}...")

                    ' Loop each frequency
                    For Each freq In _vnaSweepData.Frequencies
                        ' Initialize frequency entry if not exists
                        If Not data.ContainsKey(freq) Then
                            data.Add(freq, New Dictionary(Of String, Double))
                        End If

                        ' Get measured value
                        Dim measuredValue As Double = _vnaSweepData.GetValue(CalVerifySParam, ParseFrequency(freq, "GHz"))

                        ' Store value
                        data(freq)(CalVerifySParam) = measuredValue

                        ' Log
                        logger.Info($"Freq: {freq} Hz, {CalVerifySParam} = {measuredValue:F4} dB")

                        ' ✅ เช็คว่าค่าอยู่ WITHIN range หรือไม่
                        If measuredValue < limitLow OrElse measuredValue > limitHigh Then
                            logger.Warning($"  ⚠️ OUT OF RANGE at {CalVerifySParam}({freq} Hz): {measuredValue:F4} dB NOT WITHIN {config.CalVerifyReference:F4}±{config.CalVerifyTolerance:F4}")
                            verifySuccess = False
                        Else
                            logger.Info($"  PASS at {CalVerifySParam}({freq} Hz): {measuredValue:F4} dB WITHIN {config.CalVerifyReference:F4}±{config.CalVerifyTolerance:F4}")
                        End If
                    Next
                Next



                ' Check result
                If Not verifySuccess Then
                    Throw New ApplicationException("Calibration verification failed - values out of acceptable range")
                End If

                logger.Info("Calibration verification passed - all values WITHIN acceptable range")
            Else
                logger.Info("Calibration verification skipped")
            End If



            Dim filenameCalfile = $"{calBaseFileName}_{timestamp}.cal"
            Dim fullPath_filenameCalfile_local = Path.Combine(subFolderLocal_History, filenameCalfile)
            logger.Info($"Saving the cal data file to {subFolderLocal_History}")


            If Not Class_VNA_Export_Cal_Set(fullPath_filenameCalfile_local) Then
                Throw New Exception("Failed to export cal file(.cal) to " & fullPath_filenameCalfile_local)
            Else
                logger.Info("Cal file exported successfully to " & fullPath_filenameCalfile_local)

            End If
            logger.Info("Copying to server" & subFolderServer_History)

            newFilePath = CopyCalFileWithoutTimestamp(fullPath_filenameCalfile_local, subFolderServer_History, logger)
            logger.Info($"New file path of CAL FILE to history folder: {newFilePath}")


            newFilePath = CopyCalFileWithoutTimestamp(fullPath_filenameCalfile_local, _pathManager.GetVNACalPath, logger, True)
            logger.Info($"New file path of CAL FILE: {newFilePath}")

            newFilePath = CopyCalFileWithoutTimestamp(fullPath_filenameCalfile_local, _pathManager.GetVNACalPath_Server, logger, True)
            logger.Info($"New file path of CAL FILE to server: {newFilePath}")
            newFilePath = CopyCalFileWithoutTimestamp(fullPath_local, _pathManager.GetVNACalPath, logger, True)
            logger.Info($"New file path of CAL DATA: {newFilePath}")

            newFilePath = CopyCalFileWithoutTimestamp(fullPath_local, _pathManager.GetVNACalPath_Server, logger, True)
            logger.Info($"New file path of CAL DATA to server: {newFilePath}")
            ' Apply calibration
            'logger.Info("Applying calibration...")
            'If Not Class_VNA_Write(":SENS1:CORR:STAT ON", logger) Then
            '    Throw New ApplicationException("Failed to apply calibration")
            'End If

            '' Verify
            'Dim calStatus As String = ""
            'If Not Class_VNA_Query(":SENS1:CORR:STAT?", calStatus, logger) Then
            '    Throw New ApplicationException("Failed to verify calibration status")
            'End If

            'If calStatus.Trim() <> "1" Then
            '    Throw New ApplicationException("Calibration is not enabled!")
            'End If

            'logger.Info("SmartCal calibration completed successfully")
            'logger.Info("Calibration Status: ON")

            Return True

        Catch ex As Exception
            logger.Error($"SmartCal Error: {ex.Message}")
            Return False
        End Try
    End Function

    Public Function CopyCalFileWithoutTimestamp(sourcePath As String, destinationFolder As String, Optional logger As Logger = Nothing, Optional removeTimeStamp As Boolean = False) As String
        Try
            If logger Is Nothing Then logger = _mainLogger

            ' ตรวจสอบว่าไฟล์ต้นฉบับมีอยู่จริง
            If Not IO.File.Exists(sourcePath) Then
                Throw New IO.FileNotFoundException($"Source file not found: {sourcePath}")
            End If

            logger.Info($"Source file: {sourcePath}")

            ' ดึงชื่อไฟล์จาก path
            ' จาก: VNA_CALIBRATION_20251023_135748.cal
            Dim fileName As String = IO.Path.GetFileName(sourcePath)
            logger.Info($"Original filename: {fileName}")

            ' ลบ timestamp ออกจากชื่อไฟล์
            ' Pattern: VNA_CALIBRATION_YYYYMMDD_HHMMSS.cal → VNA_CALIBRATION.cal
            Dim fileNameWithoutTimestamp As String = fileName
            If removeTimeStamp = True Then
                fileNameWithoutTimestamp = RemoveTimestampFromFilename(fileName)
                logger.Info($"New filename (without timestamp): {fileNameWithoutTimestamp}")

            End If

            ' สร้าง destination path
            If Not IO.Directory.Exists(destinationFolder) Then
                IO.Directory.CreateDirectory(destinationFolder)
                logger.Info($"Created destination folder: {destinationFolder}")
            End If

            Dim destinationPath As String = IO.Path.Combine(destinationFolder, fileNameWithoutTimestamp)
            logger.Info($"Destination path: {destinationPath}")

            ' Copy file (overwrite if exists)
            IO.File.Copy(sourcePath, destinationPath, True)
            logger.Info($"File copied successfully")

            Return destinationPath

        Catch ex As Exception
            If logger IsNot Nothing Then
                logger.Error($"CopyCalFileWithoutTimestamp error: {ex.Message}")
            End If
            Throw
        End Try
    End Function


    Private Function RemoveTimestampFromFilename(fileName As String) As String
        Try
            ' Pattern: VNA_CALIBRATION_20251023_135748.cal
            ' Remove: _20251023_135748
            ' Result: VNA_CALIBRATION.cal

            Dim fileNameWithoutExt As String = IO.Path.GetFileNameWithoutExtension(fileName)
            Dim extension As String = IO.Path.GetExtension(fileName)

            ' ใช้ Regex เพื่อลบ timestamp pattern (_YYYYMMDD_HHMMSS)
            Dim pattern As String = "_\d{8}_\d{6}$"
            Dim cleanFileName As String = System.Text.RegularExpressions.Regex.Replace(fileNameWithoutExt, pattern, "")

            ' เชื่อมกับ extension
            Return cleanFileName & extension

        Catch ex As Exception
            ' ถ้า Regex ล้มเหลว ให้ใช้วิธี substring แทน
            Return fileName.Replace("_20251023_135748", "")
        End Try
    End Function



    Private Sub LogCalConfig(config As VNACalConfig, logger As Logger)
        logger.Info("Calibration Configuration:")
        logger.Info($"  Cal Kit: {config.CalKit}")
        logger.Info($"  Cal Method: {config.CalMethod}")
        logger.Info($"  Cal Ports: {config.CalPorts}")
        logger.Info($"  Cal Type: {config.CalType}")
        logger.Info($"  Frequency: {config.FMin / 1000000000.0:F3} - {config.FMax / 1000000000.0:F3} GHz")
        logger.Info($"  Points: {config.Points}")
        logger.Info($"  Power: {config.Power} dBm")
        logger.Info($"  IF BW: {config.IFBW} Hz")
        logger.Info($"  Sweep Type: {config.SweepType}")

        If config.CalLastDate <> DateTime.MinValue Then
            Dim daysSinceCal As Integer = (DateTime.Now - config.CalLastDate).Days
            logger.Info($"  Last Cal Date: {config.CalLastDate:yyyy-MM-dd} ({daysSinceCal} days ago)")

            If daysSinceCal > config.CalExpiryDays Then
                logger.Warning($"  WARNING: Calibration expired ({daysSinceCal} days old, limit: {config.CalExpiryDays} days)")
            End If
        Else
            logger.Info("  Last Cal Date: Never")
        End If
    End Sub

#End Region



#Region "ATS CAL"

    ''' <summary>
    ''' Execute ATS Calibration - Optimized version (ต่อสายครั้งเดียวต่อ calType)
    ''' </summary>
    Public Function ExecuteATSCal(rowData As TestRowData) As StepResult
        Try
            _mainLogger.Info($"[Row {rowData.RowIndex}] Executing ATS Calibration: {rowData.Description}")
            _mainLogger.Info("==============================================")
            _mainLogger.Info("ATS CALIBRATION - START (OPTIMIZED)")
            _mainLogger.Info("==============================================")

            ' Check abort
            If _abortRequested Then
                Return StepResult.CreateError(rowData.RowIndex, rowData.Description,
                ErrorCodes.TEST_ABORTED, "ATS Calibration aborted by user")
            End If

            ' 1. Show profile selection dialog
            Dim selectedProfiles As String()
            Dim dlg As New ATSCalibrationSelectForm()

            If dlg.ShowDialog() = DialogResult.OK Then
                selectedProfiles = dlg.SelectedProfile.Split(","c).Select(Function(p) p.Trim()).ToArray()
                _mainLogger.Info($"Selected ATS Calibration Profile(s): {String.Join(", ", selectedProfiles)}")
            Else
                _mainLogger.Warning("No profile selected - ATS Calibration cancelled")
                Return StepResult.CreateError(rowData.RowIndex, rowData.Description,
                ErrorCodes.TEST_ABORTED, "No calibration profile selected")
            End If

            ' 2. Initialize instruments
            If Not InitializeInstrumentsForATSCal(_mainLogger) Then
                Throw New ApplicationException("Failed to initialize instruments")
            End If

            ' 3. Load configs for all profiles
            Dim configs As New List(Of ATSCalConfig)
            For Each profile In selectedProfiles
                Dim config = LoadATSCalConfigForProfile(profile, _mainLogger)
                If config Is Nothing Then
                    Throw New ApplicationException($"Failed to load config for profile: {profile}")
                End If
                configs.Add(config)
            Next

            ' Log all configs
            For i As Integer = 0 To selectedProfiles.Length - 1
                _mainLogger.Info("")
                _mainLogger.Info($"Config for {selectedProfiles(i)}:")
                LogATSCalConfig(configs(i), _mainLogger)
            Next

            '' 5. Load calibration file
            'If Not LoadVNACalibration(configs(0), _mainLogger) Then
            '    Throw New ApplicationException("Failed to load VNA calibration")
            'End If

            ' 4. Setup VNA with first profile settings
            If Not SetupVNA_ForATSCal(configs(0), _mainLogger) Then
                Throw New ApplicationException("VNA setup failed")
            End If

            ' Check abort
            If _abortRequested Then
                Return StepResult.CreateError(rowData.RowIndex, rowData.Description,
                ErrorCodes.TEST_ABORTED, "ATS Calibration aborted after VNA setup")
            End If



            ' 6. ✅ Acquire calibration data (OPTIMIZED - ต่อสายครั้งเดียวต่อ calType)
            Dim timestamp As String = DateTime.Now.ToString("yyyyMMdd_HHmmss")
            Dim allCalData = AcquireATSCalDataOptimized(configs, selectedProfiles, timestamp, _mainLogger)

            ' Check abort
            If _abortRequested Then
                Return StepResult.CreateError(rowData.RowIndex, rowData.Description,
                ErrorCodes.TEST_ABORTED, "ATS Calibration aborted during data acquisition")
            End If

            ' 7. ✅ Process and export data for each profile
            Dim allSuccess As Boolean = True
            For i As Integer = 0 To selectedProfiles.Length - 1
                Dim profile = selectedProfiles(i)
                Dim config = configs(i)

                Try
                    _mainLogger.Info("")
                    _mainLogger.Info("==============================================")
                    _mainLogger.Info($"PROCESSING DATA FOR PROFILE: {profile}")
                    _mainLogger.Info("==============================================")

                    ' Get data for this profile
                    Dim profileCalData As New Dictionary(Of String, String())
                    For Each calType In config.CalTypes
                        If allCalData.ContainsKey(calType) AndAlso allCalData(calType).ContainsKey(profile) Then
                            profileCalData(calType) = {allCalData(calType)(profile)}
                        End If
                    Next

                    ' Process and export
                    If Not ProcessAndExportATSCalDataForProfile(config, profileCalData, profile, timestamp, _mainLogger) Then
                        _mainLogger.Error($"Failed to process data for profile: {profile}")
                        allSuccess = False
                    End If

                Catch ex As Exception
                    _mainLogger.Error($"Error processing profile {profile}: {ex.Message}")
                    allSuccess = False
                End Try
            Next

            _mainLogger.Info("")
            _mainLogger.Info("==============================================")
            If allSuccess Then
                _mainLogger.Info("ATS CALIBRATION - ALL PROFILES COMPLETED SUCCESSFULLY")
            Else
                _mainLogger.Warning("ATS CALIBRATION - COMPLETED WITH SOME FAILURES")
            End If
            _mainLogger.Info("==============================================")

            If allSuccess Then
                Return StepResult.CreatePass(rowData.RowIndex, rowData.Description, "P", "")
            Else
                Return StepResult.CreateError(rowData.RowIndex, rowData.Description,
                ErrorCodes.MEASUREMENT_ERROR, "Some profiles failed calibration")
            End If

        Catch ex As Exception
            _mainLogger.Error($"ATS Calibration Error: {ex.Message}")
            _mainLogger.Error($"Stack trace: {ex.StackTrace}")
            _mainLogger.Info("==============================================")
            _mainLogger.Info("ATS CALIBRATION - ERROR")
            _mainLogger.Info("==============================================")

            Return StepResult.CreateError(rowData.RowIndex, rowData.Description,
            ErrorCodes.MEASUREMENT_ERROR, ex.Message)
        Finally
            Try
                Class_VNA_Trigger(VNA_Trigger.sHOLD)
                _mainLogger.Info("VNA trigger set to HOLD")
            Catch
            End Try
        End Try
    End Function

    ''' <summary>
    ''' ATS Calibration Configuration Class
    ''' </summary>
    Public Class ATSCalConfig
        Public Property VNA_Cal_Name As String
        Public Property VNA_Cal_Path As String
        Public Property ATS_Cal_Path As String
        Public Property ATS_Cal_Path_History As String
        Public Property ATS_Cal_Path_Server As String
        Public Property ATS_Cal_Path_History_Server As String
        Public Property VNA_Fmin As Double
        Public Property VNA_Fmax As Double
        Public Property VNA_Fstep As Double

        Public Property VNA_NPoint As Double
        Public Property VNA_Measurements As String()
        Public Property SelectedProfile As String
        Public Property CalTypes As String() = {"ADAPTOR_FEMALE1", "ADAPTOR_FEMALE2", "OUTPUT", "INPUT", "COUPLER"}

        ' Relay settings
        Public Property WTM_Relay As String
        Public Property Cal_ATS_Relay_Output As String
        Public Property Cal_ATS_Relay_Coupler As String

        ' Limits
        Public Property OutputLimitHigh As Double = 1
        Public Property OutputLimitLow As Double = -1
        Public Property InputLimitHigh As Double = 1
        Public Property InputLimitLow As Double = -1
        Public Property CouplerLimitHigh As Double = 1
        Public Property CouplerLimitLow As Double = -1
        Public Property VerifyEnabled As Boolean = True
    End Class

    ''' <summary>
    ''' Initialize instruments for ATS Calibration
    ''' </summary>
    Private Function InitializeInstrumentsForATSCal(logger As Logger) As Boolean
        Try
            logger.Info("Initializing instruments...")

            ' Initialize Arduino/Relay
            Try
                If Class_Arduino Is Nothing Then
                    Class_Arduino = New Class_Arduino_Comport(Sub(m) logger.Info(m))
                    logger.Info($"{Class_Arduino.Prefix_String}: Created new Arduino instance")
                Else
                    Class_Arduino.Close()
                    logger.Info($"{Class_Arduino.Prefix_String}: Closing previous connection")
                    Class_Arduino = New Class_Arduino_Comport(Sub(m) logger.Info(m))
                    logger.Info($"{Class_Arduino.Prefix_String}: Created new Arduino instance")
                End If

                If Not Class_Arduino.Open(sComport_Arduino, 115200) Then
                    Throw New Exception($"{Class_Arduino.Prefix_String}: Failed to open COM port: {sComport_Arduino}")
                End If
                logger.Info($"{Class_Arduino.Prefix_String}: COM port opened (115200 baud)")

                Delay_mSec(1000)

                If Not Relay_AllOff(Class_Arduino, logger) Then
                    Throw New Exception("Failed to clear all relays")
                End If
                logger.Info($"{Class_Arduino.Prefix_String}: All relays cleared")
                logger.Info($"{Class_Arduino.Prefix_String}: ✅ PASS")

            Catch ex As Exception
                logger.Error($"❌ Arduino/Relay Control: FAILED - {ex.Message}")
                Return False
            End Try

            ' Initialize VNA
            Try
                Dim vnaResult = Initial_VNA(logger)
                If Not vnaResult.Result Then
                    Throw New Exception($"{sVNA_Info}: VNA initialization failed")
                End If
                logger.Info($"{sVNA_Info}: VNA connection established")

                Dim vnaInfoRetry As Integer = 1
                Dim vnaInfoOk As Boolean = False

                While vnaInfoRetry <= 10 AndAlso Not vnaInfoOk
                    If Class_VNA_OPEN(logger) Then
                        vnaInfoOk = True
                        logger.Info($"{sVNA_Info}: VNA information retrieved")
                    Else
                        logger.Warning($"{sVNA_Info}: Failed to get VNA info (Attempt {vnaInfoRetry}/10)")
                        If vnaInfoRetry < 10 Then Threading.Thread.Sleep(5000)
                        vnaInfoRetry += 1
                    End If
                End While

                If Not vnaInfoOk Then
                    logger.Warning($"{sVNA_Info}: Could not retrieve VNA info after 10 attempts")
                End If

                If Class_VNA IsNot Nothing AndAlso Class_VNA.Connected Then
                    logger.Info($"{sVNA_Info}: ✅ PASS")
                Else
                    Throw New Exception($"{sVNA_Info}: VNA communication verification failed")
                End If

            Catch ex As Exception
                logger.Error($"❌ VNA: FAILED - {ex.Message}")
                Return False
            End Try

            Return True

        Catch ex As Exception
            logger.Error($"Initialize instruments error: {ex.Message}")
            Return False
        End Try
    End Function

    ''' <summary>
    ''' Load ATS Cal Config for specific profile
    ''' </summary>
    Private Function LoadATSCalConfigForProfile(profileName As String, logger As Logger) As ATSCalConfig
        Try
            Dim sMainSection As String = $"{Main_Section} {_sessionInfo.Profile}"
            Dim sProfileSection As String = $"{Main_Section} {_sessionInfo.Profile} {profileName}"
            Dim config As New ATSCalConfig()

            With config
                .SelectedProfile = profileName
                .VNA_Cal_Name = Class_InI.ReadCfgFile(sMainSection, "VNA_Cal_Name")
                .VNA_Cal_Path = _pathManager.GetVNACalPath
                .ATS_Cal_Path = _pathManager.GetATSCalPath
                .ATS_Cal_Path_History = _pathManager.GetATSCalPath_History
                .ATS_Cal_Path_Server = _pathManager.GetATSCalPath_Server
                .ATS_Cal_Path_History_Server = _pathManager.GetATSCalPathHistory_Server

                ' Load frequency settings
                .VNA_Fmin = ParseFrequency(Class_InI.ReadCfgFile(sProfileSection, "VNA_Fmin"))
                .VNA_Fmax = ParseFrequency(Class_InI.ReadCfgFile(sProfileSection, "VNA_Fmax"))
                .VNA_Fstep = ParseFrequency(Class_InI.ReadCfgFile(sProfileSection, "VNA_Fstep"))
                .VNA_NPoint = CDbl(Class_InI.ReadCfgFile(sProfileSection, "VNA_Npoint"))
                .VNA_Measurements = Class_InI.ReadCfgFile(sProfileSection, "VNA_Measurement").Split(","c)

                ' Load WTM relay
                .WTM_Relay = Class_InI.ReadCfgFile(sProfileSection, "WTM_Relay")

                ' Load limits
                Dim outputHigh = Class_InI.ReadCfgFile(sMainSection, "Cal_ATS_Ref_Output_Limit_High")
                If Not String.IsNullOrEmpty(outputHigh) Then .OutputLimitHigh = CDbl(outputHigh)

                Dim outputLow = Class_InI.ReadCfgFile(sMainSection, "Cal_ATS_Ref_Output_Limit_Low")
                If Not String.IsNullOrEmpty(outputLow) Then .OutputLimitLow = CDbl(outputLow)

                Dim inputHigh = Class_InI.ReadCfgFile(sMainSection, "Cal_ATS_Ref_Input_Limit_High")
                If Not String.IsNullOrEmpty(inputHigh) Then .InputLimitHigh = CDbl(inputHigh)

                Dim inputLow = Class_InI.ReadCfgFile(sMainSection, "Cal_ATS_Ref_Input_Limit_Low")
                If Not String.IsNullOrEmpty(inputLow) Then .InputLimitLow = CDbl(inputLow)

                Dim couplerHigh = Class_InI.ReadCfgFile(sMainSection, "Cal_ATS_Ref_Coupler_Limit_High")
                If Not String.IsNullOrEmpty(couplerHigh) Then .CouplerLimitHigh = CDbl(couplerHigh)

                Dim couplerLow = Class_InI.ReadCfgFile(sMainSection, "Cal_ATS_Ref_Coupler_Limit_Low")
                If Not String.IsNullOrEmpty(couplerLow) Then .CouplerLimitLow = CDbl(couplerLow)

                Dim verify = Class_InI.ReadCfgFile(sMainSection, "Cal_ATS_Verify")
                .VerifyEnabled = (verify = "1")

                ' Load cal types
                Dim calTypeList = Class_InI.ReadCfgFile(sMainSection, "ATS_Calibration_Type_List")
                If Not String.IsNullOrEmpty(calTypeList) Then
                    .CalTypes = calTypeList.Split(","c).Select(Function(t) t.Trim()).ToArray()
                End If

                ' Load relay states
                .Cal_ATS_Relay_Output = Class_InI.ReadCfgFile(sMainSection, "Cal_ATS_Relay_Output")
                .Cal_ATS_Relay_Coupler = Class_InI.ReadCfgFile(sMainSection, "Cal_ATS_Relay_Coupler")
            End With

            logger.Info($"Config loaded for profile: {profileName}")
            Return config

        Catch ex As Exception
            logger.Error($"Load config error: {ex.Message}")
            Return Nothing
        End Try
    End Function

    ''' <summary>
    ''' Setup VNA for ATS Calibration
    ''' </summary>
    Private Function SetupVNA_ForATSCal(config As ATSCalConfig, logger As Logger) As Boolean
        Try
            logger.Info("Setting up VNA...")

            ' Preset
            If Not Class_VNA_Preset() Then
                Throw New ApplicationException("VNA Preset failed")
            End If
            logger.Info("VNA preset")

            ' Create window
            If Not Class_VNA_Create_Window("1", True) Then
                Throw New ApplicationException("Create window failed")
            End If
            logger.Info("Window created")

            ' Create measurements
            Dim i As Integer = 1
            For Each meas In config.VNA_Measurements
                Dim measName As String = $"CH1_{meas.Trim()}"
                If Not Class_VNA_Create_Measurement_Name(meas.Trim(), i.ToString(), measName) Then
                    Throw New ApplicationException($"Create measurement {measName} failed")
                End If
                logger.Info($"Measurement: {measName}")
                i += 1
            Next

            logger.Info("Loading VNA calibration...")

            ' Get latest calibration file
            Dim calFiles = GetLatestWorkingLogPaths(config.VNA_Cal_Path, ".cal")
            If calFiles Is Nothing OrElse calFiles.Count = 0 Then
                Throw New ApplicationException("No calibration files found")
            End If

            Dim calFilePath As String = Path.Combine(config.VNA_Cal_Path, calFiles(0))
            logger.Info($"Cal file: {calFilePath}")

            ' Check expiration
            Dim periodConfig = Class_InI.ReadCfgFile(Main_Section, "VNA_Calibration_Period_Time")
            If IsCalibrationExpired(calFilePath, periodConfig) Then
                Throw New Exception("Calibration expired! Please recalibrate.")
            End If

            ' Delete existing cal sets
            If Not Class_VNA_CSET_DELETE_CAL_BY_NAME(config.VNA_Cal_Name) Then
                Throw New ApplicationException($"Delete cal sets {config.VNA_Cal_Name} failed")
            End If
            logger.Info($"Deleted cal sets ""{config.VNA_Cal_Name}""")

            ' Load calibration
            If Not Class_VNA_CSET_LOAD(calFilePath) Then
                Throw New ApplicationException($"Load cal file failed")
            End If
            logger.Info("Calibration loaded")

            ' Activate
            If Not Class_VNA_CSET_CAL_ACTIVE(config.VNA_Cal_Name, True) Then
                Throw New ApplicationException($"Activate cal set failed")
            End If
            logger.Info($"Calibration activated: {config.VNA_Cal_Name}")

            ' Verify
            Dim activeCalName As String = ""
            If Class_VNA_Query("SENS:CORR:CSET:ACT? name", activeCalName, logger) Then
                logger.Info($"Active cal: {activeCalName.Trim()}")
            End If

            Threading.Thread.Sleep(2000)

            ' Set frequency
            If Not Class_VNA_Set_Frequency_Start(config.VNA_Fmin.ToString()) Then
                Throw New ApplicationException("Set frequency start failed")
            End If
            logger.Info($"Freq start: {config.VNA_Fmin / 1000000000.0:F3} GHz")

            If Not Class_VNA_Set_Frequency_Stop(config.VNA_Fmax.ToString()) Then
                Throw New ApplicationException("Set frequency stop failed")
            End If
            logger.Info($"Freq stop: {config.VNA_Fmax / 1000000000.0:F3} GHz")

            If Not Class_VNA_Set_Frequency_Step(config.VNA_Fstep.ToString()) Then
                Throw New ApplicationException("Set frequency step failed")
            End If
            logger.Info($"Freq step: {config.VNA_Fstep / 1000000.0:F1} MHz")

            Return True

        Catch ex As Exception
            logger.Error($"VNA setup error: {ex.Message}")
            Return False
        End Try
    End Function

    ''' <summary>
    ''' Setup VNA Frequency Only
    ''' </summary>
    Private Function SetupVNA_FrequencyOnly(config As ATSCalConfig, logger As Logger) As Boolean
        Try
            If Not Class_VNA_Set_Frequency_Start(config.VNA_Fmin.ToString()) Then
                Throw New ApplicationException("Set frequency start failed")
            End If

            If Not Class_VNA_Set_Frequency_Stop(config.VNA_Fmax.ToString()) Then
                Throw New ApplicationException("Set frequency stop failed")
            End If

            If Not Class_VNA_Set_Npoint(config.VNA_NPoint.ToString()) Then
                Throw New ApplicationException("Set frequency step failed")
            End If

            logger.Info($"VNA Freq: {config.VNA_Fmin / 1000000000.0:F3} - {config.VNA_Fmax / 1000000000.0:F3} GHz (Step: {config.VNA_Fstep / 1000000.0:F1} MHz),NPoint: {config.VNA_NPoint}")

            Return True

        Catch ex As Exception
            logger.Error($"Setup VNA frequency error: {ex.Message}")
            Return False
        End Try
    End Function

    ''' <summary>
    ''' Load VNA Calibration
    ''' </summary>
    Private Function LoadVNACalibration(config As ATSCalConfig, logger As Logger) As Boolean
        Try
            logger.Info("Loading VNA calibration...")

            ' Get latest calibration file
            Dim calFiles = GetLatestWorkingLogPaths(config.VNA_Cal_Path, ".cal")
            If calFiles Is Nothing OrElse calFiles.Count = 0 Then
                Throw New ApplicationException("No calibration files found")
            End If

            Dim calFilePath As String = Path.Combine(config.VNA_Cal_Path, calFiles(0))
            logger.Info($"Cal file: {calFilePath}")

            ' Check expiration
            Dim periodConfig = Class_InI.ReadCfgFile(Main_Section, "VNA_Calibration_Period_Time")
            If IsCalibrationExpired(calFilePath, periodConfig) Then
                Throw New Exception("Calibration expired! Please recalibrate.")
            End If

            ' Delete existing cal sets
            If Not Class_VNA_CSET_DELETE_CAL_BY_NAME(config.VNA_Cal_Name) Then
                Throw New ApplicationException($"Delete cal sets {config.VNA_Cal_Name} failed")
            End If
            logger.Info($"Deleted cal sets ""{config.VNA_Cal_Name}""")

            ' Load calibration
            If Not Class_VNA_CSET_LOAD(calFilePath) Then
                Throw New ApplicationException($"Load cal file failed")
            End If
            logger.Info("Calibration loaded")

            ' Activate
            If Not Class_VNA_CSET_CAL_ACTIVE(config.VNA_Cal_Name, True) Then
                Throw New ApplicationException($"Activate cal set failed")
            End If
            logger.Info($"Calibration activated: {config.VNA_Cal_Name}")

            ' Verify
            Dim activeCalName As String = ""
            If Class_VNA_Query("SENS:CORR:CSET:ACT? name", activeCalName, logger) Then
                logger.Info($"Active cal: {activeCalName.Trim()}")
            End If

            Threading.Thread.Sleep(2000)
            Return True

        Catch ex As Exception
            logger.Error($"Load calibration error: {ex.Message}")
            Return False
        End Try
    End Function

    ''' <summary>
    ''' Acquire ATS Cal Data - Optimized (ต่อสายครั้งเดียวต่อ calType แล้ววน loop ทุก profile)
    ''' </summary>
    Private Function AcquireATSCalDataOptimized(configs As List(Of ATSCalConfig),
                                            selectedProfiles As String(),
                                            timestamp As String,
                                            logger As Logger) As Dictionary(Of String, Dictionary(Of String, String))
        Try
            Dim allCalData As New Dictionary(Of String, Dictionary(Of String, String))
            Dim mainConfig = configs(0)

            ' Create folders
            For Each profile In selectedProfiles
                Dim historyFolder = Path.Combine(mainConfig.ATS_Cal_Path_History, $"ATS_CAL_{profile}_{timestamp}")
                Directory.CreateDirectory(historyFolder)
                logger.Info($"Created: {historyFolder}")
            Next
            Directory.CreateDirectory(mainConfig.ATS_Cal_Path)


            ' Process each calType
            For Each calType In mainConfig.CalTypes
                If _abortRequested Then Throw New ApplicationException("Aborted by user")

                logger.Info("")
                logger.Info("==============================================")
                logger.Info($"ACQUIRING {calType} FOR ALL PROFILES")
                logger.Info("==============================================")

                allCalData(calType) = New Dictionary(Of String, String)

                ' ✅ Set relay ด้วย ApplyRelayState จาก Module_RelayControl
                Select Case calType
                    Case "OUTPUT"
                        logger.Info($"Relay → OUTPUT path: {mainConfig.Cal_ATS_Relay_Output}")
                        If Not ApplyRelayState(mainConfig.Cal_ATS_Relay_Output, Class_Arduino, logger) Then
                            Throw New Exception($"Failed to set relay for OUTPUT")
                        End If

                    Case "COUPLER", "INPUT"
                        logger.Info($"Relay → COUPLER path: {mainConfig.Cal_ATS_Relay_Coupler}")
                        If Not ApplyRelayState(mainConfig.Cal_ATS_Relay_Coupler, Class_Arduino, logger) Then
                            Throw New Exception($"Failed to set relay for {calType}")
                        End If

                    Case "ADAPTOR_FEMALE1", "ADAPTOR_FEMALE2"
                        logger.Info($"{calType} — no relay change")
                End Select

                Threading.Thread.Sleep(500)

                ' Show user prompt
                Dim userMessage As String
                Select Case calType
                    Case "ADAPTOR_FEMALE1", "ADAPTOR_FEMALE2", "OUTPUT"
                        userMessage = $"Please connect: {calType}{Environment.NewLine}{Environment.NewLine}" &
                                  $"Will be measured ONCE for ALL profiles.{Environment.NewLine}" &
                                  $"Click OK when ready."
                    Case Else
                        userMessage = $"Please connect: {calType}{Environment.NewLine}{Environment.NewLine}" &
                                  $"Profiles: {String.Join(", ", selectedProfiles)}{Environment.NewLine}" &
                                  $"Click OK when ready."
                End Select

                If MessageBox.Show(userMessage, "ATS Calibration",
                               MessageBoxButtons.OKCancel,
                               MessageBoxIcon.Information) = DialogResult.Cancel Then
                    Throw New ApplicationException("Cancelled by user")
                End If

                ' Measure for each profile
                For i As Integer = 0 To selectedProfiles.Length - 1
                    Dim profile = selectedProfiles(i)
                    Dim config = configs(i)

                    logger.Info($"--- Measuring {calType} for {profile} ---")

                    ' ✅ Set WTM relay ของ profile นี้
                    If Not String.IsNullOrEmpty(config.WTM_Relay) Then
                        If Not ApplyRelayState(config.WTM_Relay, Class_Arduino, logger) Then
                            Throw New Exception($"Failed to set WTM relay for {profile}")
                        End If
                    End If

                    If Not SetupVNA_FrequencyOnly(config, logger) Then
                        Throw New Exception($"Failed to setup VNA frequency for {profile}")
                    End If

                    If Not Class_VNA_Trigger(VNA_Trigger.sCONTinuous) Then
                        Throw New Exception($"Trigger failed for {calType} - {profile}")
                    End If

                    Threading.Thread.Sleep(1000)

                    ' Export
                    Dim historyFolder = Path.Combine(config.ATS_Cal_Path_History, $"ATS_CAL_{profile}_{timestamp}")
                    Dim filename = $"{profile}_ATS_CAL_{calType}.csv"
                    Dim fullPath = Path.Combine(historyFolder, filename)

                    If Not Class_VNA_Export_Data(VNA_File_Tap.Corrected, fullPath, VNA_File_TYPE.CSV,
                                             VNA_File_SCOPE.Displayed, VNA_File_FORMAT.Displayed, -1) Then
                        Throw New Exception($"Export failed: {calType} - {profile}")
                    End If

                    logger.Info($"Exported: {filename}")
                    allCalData(calType)(profile) = fullPath
                Next

                logger.Info($"{calType} completed for all profiles")
            Next

            ' ✅ Safe state หลังเสร็จ
            Relay_AllOff(Class_Arduino, logger)

            logger.Info("All calibration data acquired")
            Return allCalData

        Catch ex As Exception
            logger.Error($"Acquire cal data error: {ex.Message}")

            ' ✅ Safe state on error
            Try
                Relay_AllOff(Class_Arduino, logger)
            Catch
            End Try

            Throw
        End Try
    End Function


    ''' <summary>
    ''' Process and Export ATS Cal Data for specific profile (FIXED)
    ''' </summary>
    Private Function ProcessAndExportATSCalDataForProfile(config As ATSCalConfig, calData As Dictionary(Of String, String()),
                                                     profileName As String, timestamp As String, logger As Logger) As Boolean
        Try
            logger.Info($"Processing data for: {profileName}...")

            ' ✅ Get frequency points (improved error handling)
            Dim freqValues As String() = Nothing

            'Try
            '    ' Try to get from VNA first
            '    Dim freqResult As String = ""
            '    If Class_VNA_Query("CALC1:MEASURE1:X:VALUES?", freqResult, logger) Then
            '        freqValues = freqResult.Split(","c).Select(Function(f) f.Trim()).ToArray()
            '        logger.Info($"Got frequencies from VNA: {freqValues.Length} points")
            '    End If
            'Catch ex As Exception
            '    logger.Warning($"Failed to get frequencies from VNA: {ex.Message}")
            'End Try


            ' ✅ If VNA query failed, read from CSV file
            If freqValues Is Nothing OrElse freqValues.Length = 0 Then
                logger.Info("Reading frequencies from CSV file...")

                Dim firstFile = calData.Values.FirstOrDefault()
                logger.Info($"Using file: {firstFile(0)}")
                If firstFile IsNot Nothing AndAlso firstFile.Length > 0 Then

                    _vnaSweepData = New VNA_SweepData


                    If Not File.Exists(firstFile(0)) Then
                        Throw New Exception("VNA data file not found: " & firstFile(0))
                    End If

                    logger.Info("Reading VNA sweep data from CSV: " & firstFile(0))
                    _vnaSweepData = ReadVNASweepDataFromCSV(firstFile(0))
                    logger.Info($"VNA sweep data loaded: {_vnaSweepData.Frequencies.Count} frequency points")

                    ' ✅ Convert List(Of Double) to String()
                    Dim freqList = _vnaSweepData.Frequencies
                    If freqList IsNot Nothing AndAlso freqList.Count > 0 Then
                        freqValues = freqList.Select(Function(f) f.ToString()).ToArray()
                        logger.Info($"Got frequencies from CSV: {freqValues.Length} points")
                    Else
                        Throw New ApplicationException("No frequencies found in CSV file")
                    End If
                Else
                    Throw New ApplicationException("No calibration files available")
                End If
            End If

            If freqValues Is Nothing OrElse freqValues.Length = 0 Then
                Throw New ApplicationException("Failed to get frequency values")
            End If

            ' Process data
            Dim data As New Dictionary(Of String, Dictionary(Of String, Double))

            For Each freq In freqValues
                data.Add(freq, New Dictionary(Of String, Double))

                For Each calType In config.CalTypes
                    If Not calData.ContainsKey(calType) Then Continue For

                    Dim csvPath = calData(calType)(0)
                    logger.Info($"Extracting {calType} data at {CDbl(freq) / 1000000000.0:F3} GHz from {csvPath}")
                    Dim result = ExtractDataByFreq(csvPath, Convert.ToDouble(freq))

                    If result.HasValue Then
                        data(freq)(calType) = result.Value.Value
                    Else
                        logger.Warning($"Freq {freq} not found in {calType}")
                        Throw New ApplicationException("No calibration data")
                    End If
                Next
            Next

            ' Calculate corrected values
            Dim outputValues As New List(Of Double)
            Dim inputValues As New List(Of Double)
            Dim couplerValues As New List(Of Double)

            For Each freq In freqValues
                Dim adap1 = If(data(freq).ContainsKey("ADAPTOR_FEMALE1"), data(freq)("ADAPTOR_FEMALE1"), 0.0)
                Dim adap2 = If(data(freq).ContainsKey("ADAPTOR_FEMALE2"), data(freq)("ADAPTOR_FEMALE2"), 0.0)

                Dim output = data(freq)("OUTPUT") - (adap1 + adap2)
                Dim input = data(freq)("INPUT") - (adap1 + adap2)
                Dim coupler = data(freq)("COUPLER") - (adap1 + adap2)

                outputValues.Add(output)
                inputValues.Add(input)
                couplerValues.Add(coupler)

                logger.Info($"Freq: {CDbl(freq) / 1000000000.0:F3} GHz, OUT: {output:F3}, IN: {input:F3}, CPL: {coupler:F3}")
            Next

            ' Export
            Dim exportData As New Dictionary(Of String, String) From {
            {"OUTPUT", String.Join(",", outputValues.Select(Function(v) v.ToString("F6")))},
            {"INPUT", String.Join(",", inputValues.Select(Function(v) v.ToString("F6")))},
            {"COUPLER", String.Join(",", couplerValues.Select(Function(v) v.ToString("F6")))}
        }

            Dim freqString = String.Join(",", freqValues)
            Dim filename = $"{profileName}_ATS_CAL.csv"
            Dim historyPath = Path.Combine(config.ATS_Cal_Path_History, $"ATS_CAL_{profileName}_{timestamp}", filename)

            If Not ExportATSCalToCSV(freqString, exportData, profileName, historyPath) Then
                Throw New ApplicationException("Failed to export CSV")
            End If
            logger.Info($"Exported: {historyPath}")

            ' Verify
            If Not VerifyATSCalData(config, outputValues, inputValues, couplerValues, freqValues, logger) Then
                Throw New ApplicationException("Verification failed - values out of range")
            End If

            ' Copy to main folder
            If Not Class_tools_T.Root_Move_All_Files_to_Root(Path.GetDirectoryName(historyPath), config.ATS_Cal_Path, False) Then
                logger.Warning($"Failed to copy to: {config.ATS_Cal_Path}")
            Else
                logger.Info($"Copied to: {config.ATS_Cal_Path}")
            End If

            ' Copy to server folder
            logger.Info($"Copying to server folder...{_pathManager.GetATSCalPath_Server}")

            If Not CopyFolder(_pathManager.GetATSCalPath, _pathManager.GetATSCalPath_Server) Then
                logger.Warning($"Failed to copy to server: {_pathManager.GetATSCalPath_Server}")
            Else
                logger.Info($"Copied to server: {_pathManager.GetATSCalPath_Server}")
            End If

            'If Not Class_tools_T.Root_Move_All_Files_to_Root(_pathManager.GetAT, config.ATS_Cal_Path, False) Then
            '    logger.Warning($"Failed to copy to: {config.ATS_Cal_Path}")
            'Else
            '    logger.Info($"Copied to: {config.ATS_Cal_Path}")
            'End If

            logger.Info($"Processing completed for: {profileName}")
            Return True

        Catch ex As Exception
            logger.Error($"Process data error: {ex.Message}")
            Return False
        End Try
    End Function


    ''' <summary>
    ''' Verify ATS Cal Data
    ''' </summary>
    Private Function VerifyATSCalData(config As ATSCalConfig, outputValues As List(Of Double),
                                  inputValues As List(Of Double), couplerValues As List(Of Double),
                                  freqValues As String(), logger As Logger) As Boolean
        Try
            If Not config.VerifyEnabled Then
                logger.Info("Verification disabled")
                Return True
            End If

            logger.Info("")
            logger.Info("==============================================")
            logger.Info("ATS CALIBRATION VERIFICATION")
            logger.Info("==============================================")
            logger.Info($"OUTPUT: {config.OutputLimitLow:F2} to {config.OutputLimitHigh:F2} dB")
            logger.Info($"INPUT: {config.InputLimitLow:F2} to {config.InputLimitHigh:F2} dB")
            logger.Info($"COUPLER: {config.CouplerLimitLow:F2} to {config.CouplerLimitHigh:F2} dB")

            Dim verifySuccess = True
            Dim totalChecks = 0
            Dim failCount = 0

            ' Verify OUTPUT
            logger.Info("")
            logger.Info("Verifying OUTPUT...")
            For i = 0 To outputValues.Count - 1
                totalChecks += 1
                Dim value = outputValues(i)
                Dim freq = freqValues(i)

                If value < config.OutputLimitLow OrElse value > config.OutputLimitHigh Then
                    logger.Warning($"  ❌ FAIL - OUTPUT @ {CDbl(freq) / 1000000000.0:F3} GHz = {value:F3} dB")
                    verifySuccess = False
                    failCount += 1
                Else
                    logger.Info($"  PASS - OUTPUT @ {CDbl(freq) / 1000000000.0:F3} GHz = {value:F3} dB")
                End If
            Next

            ' Verify INPUT
            logger.Info("")
            logger.Info("Verifying INPUT...")
            For i = 0 To inputValues.Count - 1
                totalChecks += 1
                Dim value = inputValues(i)
                Dim freq = freqValues(i)

                If value < config.InputLimitLow OrElse value > config.InputLimitHigh Then
                    logger.Warning($"  ❌ FAIL - INPUT @ {CDbl(freq) / 1000000000.0:F3} GHz = {value:F3} dB")
                    verifySuccess = False
                    failCount += 1
                Else
                    logger.Info($"  PASS - INPUT @ {CDbl(freq) / 1000000000.0:F3} GHz = {value:F3} dB")
                End If
            Next

            ' Verify COUPLER
            logger.Info("")
            logger.Info("Verifying COUPLER...")
            For i = 0 To couplerValues.Count - 1
                totalChecks += 1
                Dim value = couplerValues(i)
                Dim freq = freqValues(i)

                If value < config.CouplerLimitLow OrElse value > config.CouplerLimitHigh Then
                    logger.Warning($"  ❌ FAIL - COUPLER @ {CDbl(freq) / 1000000000.0:F3} GHz = {value:F3} dB")
                    verifySuccess = False
                    failCount += 1
                Else
                    logger.Info($"  PASS - COUPLER @ {CDbl(freq) / 1000000000.0:F3} GHz = {value:F3} dB")
                End If
            Next

            ' Summary
            logger.Info("")
            logger.Info("==============================================")
            logger.Info("VERIFICATION SUMMARY")
            logger.Info("==============================================")
            logger.Info($"Total: {totalChecks}, Passed: {totalChecks - failCount}, Failed: {failCount}")
            logger.Info($"Result: {If(verifySuccess, "ALL PASSED", $"❌ {failCount} FAILED")}")
            logger.Info("==============================================")

            Return verifySuccess

        Catch ex As Exception
            logger.Error($"Verification error: {ex.Message}")
            Return False
        End Try
    End Function

    ''' <summary>
    ''' Log ATS Cal Config
    ''' </summary>
    Private Sub LogATSCalConfig(config As ATSCalConfig, logger As Logger)
        logger.Info($"  Profile: {config.SelectedProfile}")
        logger.Info($"  VNA Cal: {config.VNA_Cal_Name}")
        logger.Info($"  Freq: {config.VNA_Fmin / 1000000000.0:F3} - {config.VNA_Fmax / 1000000000.0:F3} GHz (Step: {config.VNA_Fstep / 1000000.0:F1} MHz)")
        logger.Info($"  Measurements: {String.Join(", ", config.VNA_Measurements)}")
        logger.Info($"  Cal Types: {String.Join(", ", config.CalTypes)}")
        logger.Info($"  WTM Relay: {config.WTM_Relay}")
    End Sub

#End Region

#Region "LS GAIN MEASUREMENT"

    Public Function ExecuteLSGain(rowData As TestRowData) As StepResult
        Try
            _mainLogger.Info($"[Row {rowData.RowIndex}] Executing LS Gain: {rowData.Description}")
            _mainLogger.Info("==============================================")
            _mainLogger.Info("LS GAIN MEASUREMENT - START")
            _mainLogger.Info("==============================================")

            ' Check abort
            If _abortRequested Then
                Return StepResult.CreateError(rowData.RowIndex, rowData.Description,
                ErrorCodes.TEST_ABORTED, "LS Gain measurement aborted by user")
            End If


            ' Load LS Gain configuration
            Dim lsConfig As LSGainConfig = LoadLSGainConfig(rowData, _mainLogger)
            LogLSGainConfig(lsConfig, rowData, _mainLogger)

            ' Setup WTM and prepare for measurement
            If Not SetupWTMForLSGain(lsConfig, _mainLogger) Then
                Throw New ApplicationException("Failed to setup WTM for LS Gain measurement")
            End If

            ' Check abort
            If _abortRequested Then
                Return StepResult.CreateError(rowData.RowIndex, rowData.Description,
                ErrorCodes.TEST_ABORTED, "LS Gain measurement aborted after WTM setup")
            End If

            ' Measure input power (coupler)
            Dim measuredInputPower As Double = 0
            If Not MeasureInputPower(lsConfig, lsConfig.TxFrequency, measuredInputPower, _mainLogger) Then
                Throw New ApplicationException("Failed to measure input power")
            End If

            ' Check abort
            If _abortRequested Then
                Return StepResult.CreateError(rowData.RowIndex, rowData.Description,
                ErrorCodes.TEST_ABORTED, "LS Gain measurement aborted after input power measurement")
            End If

            ' Adjust output power to target
            Dim measuredOutputPower As Double = 0
            measuredInputPower = 0
            Dim paprout As Double = 0

            Dim paprin As Double = 0
            If Not AdjustOutputPower(lsConfig, lsConfig.TxFrequency, measuredInputPower, measuredOutputPower, paprin, paprout, _mainLogger) Then
                Throw New ApplicationException("Failed to adjust output power to target")
            End If

            ' Calculate LS Gain
            Dim lsGain As Double = measuredOutputPower - measuredInputPower
            lsGain = Math.Round(lsGain, 3)

            _mainLogger.Info("")
            _mainLogger.Info("==============================================")
            _mainLogger.Info("LS GAIN MEASUREMENT - SUMMARY")
            _mainLogger.Info("==============================================")
            _mainLogger.Info($"Frequency    : {lsConfig.TxFrequency} GHz")
            _mainLogger.Info($"Input Power  : {measuredInputPower:F3} dBm")
            _mainLogger.Info($"PAPR INPUT  : {paprin:F2} dBm")
            _mainLogger.Info($"Output Power : {measuredOutputPower:F3} dBm")
            _mainLogger.Info($"PAPR OUTPUT : {paprout:F2} dBm")
            _mainLogger.Info($"LS Gain      : {lsGain:F3} dB")
            _mainLogger.Info($"Limit        : {rowData.LowLimit:F1} to {rowData.HighLimit:F1} dB")



            ' ✅ Evaluate ด้วย EvaluateResult เหมือน VNA
            Dim result = EvaluateResult(lsGain, rowData.LowLimit, rowData.HighLimit, rowData.Unit, rowData.Compare, _mainLogger)
            _mainLogger.Info($"Result       : {If(result.Pass, "PASS ✓", "FAIL ✗")}")
            _mainLogger.Info("==============================================")

            If Not _Comport_WTM4k.TxPowerSet(">", 0, 0) Then
                Throw New ApplicationException("Failed to set modulation")
            End If
            _mainLogger.Info($"Set Tx Power to 0")

            ' Mute TX
            If Not _Comport_WTM4k.TxMute(">", True) Then
                _mainLogger.Warning("Failed to mute TX (non-critical)")
            Else
                _mainLogger.Info("TX muted")
            End If

            _mainLogger.Info("LS Gain measurement completed successfully")
            _mainLogger.Info("==============================================")
            _mainLogger.Info($"LS GAIN MEASUREMENT - {If(result.Pass, "COMPLETED (PASS)", "COMPLETED (FAIL)")}")
            _mainLogger.Info("==============================================")

            ' ✅ Return เหมือน VNA
            If result.Pass Then
                Return StepResult.CreatePass(rowData.RowIndex, rowData.Description, lsGain, $"PIN: {measuredInputPower:F3} dBm , PAPRIN: {paprin:F2},POUT: {measuredOutputPower:F3} dBm, PAPROUT: {paprout:F2}")
            ElseIf result.sStatus = "ERROR" Then
                Return StepResult.CreateError(rowData.RowIndex, rowData.Description, ErrorCodes.EQUIPMENT_ERROR, result.Message)
            Else
                Return StepResult.CreateFail(rowData.RowIndex, rowData.Description, lsGain, $"PIN: {measuredInputPower:F3} dBm , PAPRIN: {paprin:F2},POUT: {measuredOutputPower:F3} dBm, PAPROUT: {paprout:F2}")
            End If

        Catch ex As Exception
            _mainLogger.Error($"LS Gain Measurement Error: {ex.Message}")
            _mainLogger.Error($"Stack trace: {ex.StackTrace}")
            _mainLogger.Info("==============================================")
            _mainLogger.Info("LS GAIN MEASUREMENT - ERROR")
            _mainLogger.Info("==============================================")

            ' Mute TX on error
            Try
                _Comport_WTM4k.TxMute(">", True)
            Catch
            End Try

            Return StepResult.CreateError(rowData.RowIndex, rowData.Description,
            ErrorCodes.MEASUREMENT_ERROR, ex.Message)
        End Try
    End Function

    Public Class LSGainConfig
        Public Property RxFrequency As Double

        Public Property TxFrequency As Double
        Public Property Bandwidth As String
        Public Property Modulation As String
        Public Property InputPower As Double

        Public Property InputPowerInitial As Double

        Public Property InputPowerStep As Double
        Public Property InputTolerance As Double
        Public Property OutputPower As Double
        Public Property OutputTolerance As Double
        Public Property ATSCalPath As String
        Public Property ProfileSKU As String
        Public Property ProfileID As String
        Public Property PRBS As String
        Public Property CouplerRelayState As String
        Public Property Port2RelayState As String

        ''' <summary>
        ''' Get ATS calibration data for specific frequency
        ''' </summary>
        Public Function GetATSCalData(frequency As Double, logger As Logger, Optional calName As String = "") As Dictionary(Of String, String)
            Try
                Dim calFiles As List(Of String)



                calFiles = GetLatestWorkingLogPaths(Me.ATSCalPath, calName & ".csv")
                If calFiles Is Nothing OrElse calFiles.Count = 0 Then
                    Throw New ApplicationException("No ATS calibration files found")
                End If

                Dim calFilePath = Path.Combine(Me.ATSCalPath, calFiles(0))
                logger.Info($"Loading ATS cal data from: {calFilePath}")

                Return GetCsvDataByFreq(calFilePath, frequency)

            Catch ex As Exception
                Throw New ApplicationException($"Failed to load ATS cal data for {frequency / 1000000.0:F3} MHz: {ex.Message}")
            End Try
        End Function
    End Class

    Private Function ParseLSGainDescription(description As String, ByRef freqGHz As Double) As Boolean
        Try
            description = description.Trim()

            ' Format 1: "LS_Gain(5.9GHz)" or "LS_GAIN(6.5GHz)"
            ' Pattern: LS_Gain(xxxGHz)
            Dim regex1 As New System.Text.RegularExpressions.Regex("LS[_\s]?Gain\s*\((\d+\.?\d*)\s*GHz\)",
            System.Text.RegularExpressions.RegexOptions.IgnoreCase)
            Dim match1 = regex1.Match(description)

            If match1.Success Then
                freqGHz = Double.Parse(match1.Groups(1).Value)  ' 5.9
                _mainLogger.Info($"Parsed LS_Gain frequency: {freqGHz} GHz (Format 1)")
                Return True
            End If

            ' Format 2: "LS_Gain(5.9)" or "LS_GAIN(6.5)" (without GHz)
            ' Pattern: LS_Gain(xxx)
            Dim regex2 As New System.Text.RegularExpressions.Regex("LS[_\s]?Gain\s*\((\d+\.?\d*)\)",
            System.Text.RegularExpressions.RegexOptions.IgnoreCase)
            Dim match2 = regex2.Match(description)

            If match2.Success Then
                freqGHz = Double.Parse(match2.Groups(1).Value)  ' 5.9
                _mainLogger.Info($"Parsed LS_Gain frequency: {freqGHz} GHz (Format 2)")
                Return True
            End If

            ' Format 3: "LS Gain @ 5.9GHz" or "LS_GAIN @ 6.5 GHz"
            ' Pattern: LS_Gain @ xxxGHz
            Dim regex3 As New System.Text.RegularExpressions.Regex("LS[_\s]?Gain\s*@\s*(\d+\.?\d*)\s*GHz",
            System.Text.RegularExpressions.RegexOptions.IgnoreCase)
            Dim match3 = regex3.Match(description)

            If match3.Success Then
                freqGHz = Double.Parse(match3.Groups(1).Value)  ' 5.9
                _mainLogger.Info($"Parsed LS_Gain frequency: {freqGHz} GHz (Format 3)")
                Return True
            End If

            ' Format 4: "LS_Gain 5.9" (space separated, no GHz)
            ' Pattern: LS_Gain xxx
            Dim regex4 As New System.Text.RegularExpressions.Regex("LS[_\s]?Gain\s+(\d+\.?\d*)\s*$",
            System.Text.RegularExpressions.RegexOptions.IgnoreCase)
            Dim match4 = regex4.Match(description)

            If match4.Success Then
                freqGHz = Double.Parse(match4.Groups(1).Value)  ' 5.9
                _mainLogger.Info($"Parsed LS_Gain frequency: {freqGHz} GHz (Format 4)")
                Return True
            End If

            ' Format 5: "Large Signal Gain(5.9GHz)" or "Large_Signal_Gain(6.5GHz)"
            ' Pattern: Large Signal Gain(xxxGHz)
            Dim regex5 As New System.Text.RegularExpressions.Regex("Large[_\s]?Signal[_\s]?Gain\s*\((\d+\.?\d*)\s*GHz\)",
            System.Text.RegularExpressions.RegexOptions.IgnoreCase)
            Dim match5 = regex5.Match(description)

            If match5.Success Then
                freqGHz = Double.Parse(match5.Groups(1).Value)  ' 5.9
                _mainLogger.Info($"Parsed LS_Gain frequency: {freqGHz} GHz (Format 5)")
                Return True
            End If

            ' ไม่ match format ใดๆ
            _mainLogger.Warning($"ParseLSGainDescription: Cannot parse '{description}'")
            _mainLogger.Warning("Expected formats: LS_Gain(5.9GHz), LS_GAIN(6.5), LS Gain @ 7.2GHz, LS_Gain 5.9")
            Return False

        Catch ex As Exception
            _mainLogger.Error($"ParseLSGainDescription error: {ex.Message}")
            Return False
        End Try
    End Function


    Private Function LoadLSGainConfig(rowData As TestRowData, logger As Logger) As LSGainConfig
        Try
            logger.Info("Loading LS Gain configuration...")

            Dim section As String = $"{Main_Section} {_sessionInfo.Profile}"
            Dim lsConfig As New LSGainConfig()

            If Not ParseLSGainDescription(rowData.Description, lsConfig.TxFrequency) Then
                _mainLogger.Error($"Failed to parse frequency from: {rowData.Description}")
                Throw New ApplicationException("Invalid LS Gain description format")
            End If

            ' RX Frequency
            lsConfig.TxFrequency = ParseFrequency(lsConfig.TxFrequency)
            lsConfig.RxFrequency = ParseFrequency(Class_InI.ReadCfgFile(section, "WTM_RX_FREQ"))

            ' Power settings
            Dim pinStr = Class_InI.ReadCfgFile(section, "LS_Gain_Power_In")
            ExtractLargeGain(pinStr, lsConfig.InputPower, lsConfig.InputTolerance)

            Dim pinIni = Class_InI.ReadCfgFile(section, "LS_Gain_Input_Initial")

            lsConfig.InputPowerInitial = If(String.IsNullOrEmpty(pinIni), lsConfig.InputPower, Double.Parse(pinIni))

            Dim poutStr = Class_InI.ReadCfgFile(section, "LS_Gain_Power_Out")
            ExtractLargeGain(poutStr, lsConfig.OutputPower, lsConfig.OutputTolerance)

            ' WTM Settings
            lsConfig.Bandwidth = Class_InI.ReadCfgFile(section, "WTM_BW")
            lsConfig.Modulation = Class_InI.ReadCfgFile(section, "WTM_Modulation")

            lsConfig.InputPowerStep = If(Double.TryParse(Class_InI.ReadCfgFile(section, "LS_Gain_Power_In_Step"), lsConfig.InputPowerStep),
                                        lsConfig.InputPowerStep, 0.5) ' default step 0.5 dB

            ' Profile
            lsConfig.ProfileSKU = profile_set_wtm.PROFILE_SKU
            lsConfig.ProfileID = profile_set_wtm.PROFILE
            lsConfig.PRBS = profile_set_wtm.PRBS

            ' Relay states
            lsConfig.CouplerRelayState = Class_InI.ReadCfgFile(Main_Section, "COUPLER_PM_STATE_Relay")
            lsConfig.Port2RelayState = Class_InI.ReadCfgFile(Main_Section, "PORT2_PM_STATE_Relay")

            ' ATS Cal path
            lsConfig.ATSCalPath = _pathManager.GetATSCalPath

            logger.Info("LS Gain configuration loaded")

            Return lsConfig

        Catch ex As Exception
            logger.Error($"Load LS Gain config error: {ex.Message}")
            Throw
        End Try
    End Function


    Private Sub LogLSGainConfig(config As LSGainConfig, testConfig As TestRowData, logger As Logger)
        logger.Info("LS Gain Configuration:")
        logger.Info($"  TX Frequency: {config.TxFrequency}")
        logger.Info($"  RX Frequency: {config.RxFrequency}")
        logger.Info($"  Bandwidth: {config.Bandwidth}")
        logger.Info($"  Modulation: {config.Modulation}")
        logger.Info($"  Input Power: {config.InputPower:F3} dBm (±{config.InputTolerance:F3} dBm)")
        logger.Info($"  Output Power: {config.OutputPower:F3} dBm (±{config.OutputTolerance:F3} dBm)")
        logger.Info($"  Profile: {config.ProfileID} (SKU: {config.ProfileSKU})")
        logger.Info($"  Expected Gain Range: {testConfig.LowLimit:F1} to {testConfig.HighLimit:F1} dB")
    End Sub


    Private Function SetupWTMForLSGain(config As LSGainConfig, logger As Logger) As Boolean
        Try
            logger.Info("")
            logger.Info("Setting up WTM...")

            ' Mute TX first
            If Not _Comport_WTM4k.TxMute(">", True) Then
                Throw New ApplicationException("Failed to mute TX")
            End If
            logger.Info("TX muted")

            ' ✅ ใช้ ApplyRelayState จาก Module_RelayControl
            If Not ApplyRelayState(config.CouplerRelayState, Class_Arduino, logger) Then
                Throw New ApplicationException($"Failed to set relay to: {config.CouplerRelayState}")
            End If
            logger.Info($"Relay set to: {config.CouplerRelayState}")

            If Not Relay_ApplyWTM(_sessionInfo.Profile, Class_Arduino, logger) Then
                Throw New ApplicationException($"Failed to set relay to: {_sessionInfo.Profile}")
            End If

            ' Check/Set profile
            Dim currentProfile = _Comport_WTM4k.GetProfileID(">").Trim()
            If currentProfile = "N/A" Then
                Throw New ApplicationException("Failed to get current profile ID")
            End If

            If currentProfile <> config.ProfileID Then
                If Not _Comport_WTM4k.ProfileSet(">", config.Bandwidth, 1, config.PRBS, config.ProfileSKU) Then
                    Throw New ApplicationException("Failed to set profile")
                End If
                logger.Info($"Profile set: {config.ProfileID}")
            Else
                logger.Info($"Profile already set: {currentProfile}")
            End If

            ' Set modulation
            If Not _Comport_WTM4k.SetModulation(">", config.Modulation) Then
                Throw New ApplicationException("Failed to set modulation")
            End If
            logger.Info($"Modulation set: {config.Modulation}")

            Dim currentModulation = _Comport_WTM4k.GetModulation(">").Trim()

            If currentModulation <> config.Modulation Or currentModulation = "N/A" Then
                Throw New ApplicationException($"Modulation verification failed. Expected: {config.Modulation}, Get: {currentModulation}")
            End If
            logger.Info($"Modulation get: {currentModulation}")

            Return True

        Catch ex As Exception
            logger.Error($"Setup WTM error: {ex.Message}")
            Return False
        End Try
    End Function



    Private Function MeasureInputPower(config As LSGainConfig, txFrequency As Double, ByRef measuredPower As Double, logger As Logger) As Boolean
        Try
            logger.Info("")
            logger.Info("Measuring input power...")
            Dim section = $"{Main_Section} {_selectedProfile}"
            Dim sFile_Name = Class_InI.ReadCfgFile(section, "ATS_Cal_File")

            Dim atsCalData = config.GetATSCalData(txFrequency, logger, sFile_Name)
            logger.Info($"ATS Cal values - COUPLER: {atsCalData("COUPLER")}, INPUT: {atsCalData("INPUT")}, OUTPUT: {atsCalData("OUTPUT")}")

            ' Set modulation
            If Not _Comport_WTM4k.SetModulation(">", config.Modulation) Then
                Throw New ApplicationException("Failed to set modulation")
            End If
            logger.Info($"Modulation set: {config.Modulation}")

            Dim currentModulation = _Comport_WTM4k.GetModulation(">").Trim()

            If currentModulation <> config.Modulation Or currentModulation = "N/A" Then
                Throw New ApplicationException($"Modulation verification failed. Expected: {config.Modulation}, Get: {currentModulation}")
            End If
            logger.Info($"Modulation get: {currentModulation}")


            ' Set frequency for TX
            If Not _Comport_WTM4k.FreqSet_PA(">", txFrequency / 1000000.0, config.RxFrequency / 1000000.0, config.Bandwidth) Then
                Throw New ApplicationException("Failed to set frequency")
            End If
            logger.Info($"Frequency set: TX={txFrequency / 1000000000.0:F3} GHz, RX={config.RxFrequency / 1000000000.0:F3} GHz")

            ' Set initial TX power
            If Not _Comport_WTM4k.TxPowerSet(">", config.InputPowerInitial - atsCalData("INPUT"), 0) Then
                Throw New ApplicationException("Failed to set initial TX power")
            End If
            logger.Info($"TX Power set: {config.InputPowerInitial:F3} - ({atsCalData("INPUT")}) = {config.InputPowerInitial - atsCalData("INPUT")} dBm")





            ' Unmute TX
            If Not _Comport_WTM4k.TxMute(">", False) Then
                Throw New ApplicationException("Failed to unmute TX")
            End If
            logger.Info("TX unmuted")

            ' Wait for settling
            logger.Info("Waiting 5 seconds for TX power settling...")
            Delay_mSec(5000)

            ' Set power meter frequency
            Dim rc = BoontonRTP5000.PwrSnsr_SetFrequency(BoontonRTP5000.devicehandle, "CH1", txFrequency)
            BoontonRTP5000.CheckResultCode(rc, $"Set power meter frequency to {txFrequency / 1000000.0:F3} MHz")

            ' Measure at coupler position
            Dim peak_avg As Double = 0
            Dim papr_out As Double = 0
            If Not ReadStableCWArray(BoontonRTP5000.devicehandle, "CH1", config.InputTolerance, 5, peak_avg, papr_out, logger) Then
                Throw New ApplicationException("Failed to read stable power")
            End If

            ' Load ATS calibration for this frequency


            ' Apply calibration
            measuredPower = peak_avg - If(String.IsNullOrEmpty(atsCalData("COUPLER")), 0, CDbl(atsCalData("COUPLER")))

            logger.Info($"Input power measured: {peak_avg:F3} dBm (raw) - {atsCalData("COUPLER")} dB (cal) = {measuredPower:F3} dBm")

            Return True

        Catch ex As Exception
            logger.Error($"Measure input power error: {ex.Message}")
            Return False
        End Try
    End Function


    Private Function AdjustOutputPower(config As LSGainConfig, txFrequency As Double, ByRef finalInputPower As Double, ByRef finalOutputPower As Double, ByRef finalpaprin As Double, ByRef finalpaprout As Double, logger As Logger) As Boolean
        Try
            logger.Info("")
            logger.Info($"Adjusting output power to target: {config.OutputPower:F3} dBm ±{config.OutputTolerance:F3} dBm")

            ' Set modulation
            If Not _Comport_WTM4k.SetModulation(">", config.Modulation) Then
                Throw New ApplicationException("Failed to set modulation")
            End If
            logger.Info($"Modulation set: {config.Modulation}")

            Dim currentModulation = _Comport_WTM4k.GetModulation(">").Trim()

            If currentModulation <> config.Modulation Or currentModulation = "N/A" Then
                Throw New ApplicationException($"Modulation verification failed. Expected: {config.Modulation}, Get: {currentModulation}")
            End If
            logger.Info($"Modulation get: {currentModulation}")

            Dim getTxmax = _Comport_WTM4k.GetMaxPower(">", currentModulation, _Comport_WTM4k.GetStandard(">"))

            If getTxmax = CnsNaN Then
                Throw New ApplicationException("Failed to get max TX power")
            End If

            logger.Info($"Max TX power: {getTxmax:F2} dBm")

            ' ✅ ใช้ ApplyRelayState จาก Module_RelayControl
            If Not ApplyRelayState(config.Port2RelayState, Class_Arduino, logger) Then
                Throw New ApplicationException($"Failed to set relay to: {config.Port2RelayState}")
            End If
            logger.Info($"Relay set to: {config.Port2RelayState}")


            Dim section = $"{Main_Section} {_selectedProfile}"
            Dim sFile_Name = Class_InI.ReadCfgFile(section, "ATS_Cal_File")

            ' Load ATS calibration
            Dim atsCalData = config.GetATSCalData(txFrequency, logger, sFile_Name)

            Dim maxIterations As Integer = 30
            Dim iteration As Integer = 0
            Dim withinTolerance As Boolean = False
            Dim txMaxLimit As Double = config.InputPower + Math.Abs(CDbl(atsCalData("INPUT"))) + 10 ' Max TX power limit to prevent damage

            Dim papr_out As Double = 0
            Do While Not withinTolerance
                iteration += 1
                ' logger.Info($"Adjustment iteration {iteration}/{maxIterations}")

                If _abortRequested Then
                    Throw New ApplicationException("Aborted by user")
                End If

                Dim peak_avg As Double = 0

                If Not ReadStableCWArray(BoontonRTP5000.devicehandle, "CH1", config.InputTolerance, 1, peak_avg, papr_out, logger) Then
                    Throw New ApplicationException("Failed to read output power")
                End If

                Dim currentOutput = peak_avg - If(String.IsNullOrEmpty(atsCalData("OUTPUT")), 0, CDbl(atsCalData("OUTPUT")))
                logger.Info($"Current output: {currentOutput:F3} dBm (Measured: {peak_avg:F3} - Cal: {atsCalData("OUTPUT")})")

                Dim outputMin = config.OutputPower - config.OutputTolerance
                Dim outputMax = config.OutputPower + config.OutputTolerance

                If currentOutput >= outputMin And currentOutput <= outputMax Then
                    logger.Info($"Output power within tolerance: {currentOutput:F3} dBm ({outputMin:F3} to {outputMax:F3})")
                    withinTolerance = True
                    finalOutputPower = currentOutput
                Else
                    logger.Info($"Output power out of tolerance, adjusting...")

                    Dim currentTxPower = CDbl(_Comport_WTM4k.GetPower(">"))
                    Dim powerDiff = Math.Round(config.OutputPower - currentOutput, 2)
                    Dim newTxPower = Math.Round(currentTxPower + powerDiff, 2)
                    Dim txmaxdiff = Math.Round(currentTxPower - newTxPower, 2)

                    If Math.Abs(txmaxdiff) > config.InputPowerStep Then
                        currentTxPower = currentTxPower + config.InputPowerStep
                        newTxPower = currentTxPower
                    End If

                    logger.Info($"TX Power adjustment: {newTxPower:F2}")


                    If newTxPower > getTxmax Then
                        logger.Warning($"New TX power actual = {newTxPower:F2} dBm exceeds max limit {getTxmax:F2} dBm, setting to max limit")
                        finalOutputPower = currentOutput
                        Exit Do
                    End If

                    If Not _Comport_WTM4k.TxPowerSet(">", newTxPower, 0) Then
                        Throw New ApplicationException("Failed to set new TX power")
                    End If

                    finalOutputPower = currentOutput

                    Threading.Thread.Sleep(2000)
                End If
            Loop


            ' Unmute TX
            If Not _Comport_WTM4k.TxMute(">", True) Then
                Throw New ApplicationException("Failed to mute TX")
            End If
            logger.Info("TX muted")

            If Not ApplyRelayState(config.CouplerRelayState, Class_Arduino, logger) Then
                Throw New ApplicationException($"Failed to set relay to: {config.CouplerRelayState}")
            End If
            logger.Info($"Relay set to: {config.CouplerRelayState}")

            Delay_mSec(500)


            ' Unmute TX
            If Not _Comport_WTM4k.TxMute(">", False) Then
                Throw New ApplicationException("Failed to unmute TX")
            End If
            logger.Info("TX unmuted")

            Delay_mSec(1000)

            Dim input_avg As Double = 0
            Dim papr_in As Double = 0
            If Not ReadStableCWArray(BoontonRTP5000.devicehandle, "CH1", config.InputTolerance, 1, input_avg, papr_in, logger) Then
                Throw New ApplicationException("Failed to read input power")
            End If

            Dim currentInput = input_avg - If(String.IsNullOrEmpty(atsCalData("COUPLER")), 0, CDbl(atsCalData("COUPLER"))) + If(String.IsNullOrEmpty(atsCalData("INPUT")), 0, CDbl(atsCalData("INPUT")))
            logger.Info($"Current input: {currentInput:F3} dBm , (Measure - Cal Coupler) + Cal Input = ({input_avg} - {atsCalData("COUPLER")}) + {atsCalData("INPUT")}")
            finalInputPower = currentInput

            finalpaprin = papr_in
            finalpaprout = papr_out


            If Not withinTolerance Then
                logger.Info($"Failed to adjust output power within {maxIterations} iterations,Output power = {finalOutputPower},Input power = {finalInputPower}")
            End If

            logger.Info($"Output power adjusted successfully: {finalOutputPower:F3} dBm")
            Return True

        Catch ex As Exception
            logger.Error($"Adjust output power error: {ex.Message}")
            Return False
        End Try
    End Function


#End Region

#Region "PSAT"
    Public Class PsatConfig
        Public Property RxFrequency As Double

        Public Property TxFrequency As Double
        Public Property Bandwidth As String
        Public Property Modulation As String
        Public Property InputPower As Double

        Public Property InputPowerStep As Double
        Public Property InputTolerance As Double
        Public Property OutputPower As Double
        Public Property OutputTolerance As Double

        Public Property InputPAPR As Double
        Public Property InputPAPRTolerance As Double

        Public Property OutputPAPR As Double
        Public Property OutputPAPRTolerance As Double

        Public Property ATSCalPath As String
        Public Property ProfileSKU As String
        Public Property ProfileID As String
        Public Property PRBS As String
        Public Property CouplerRelayState As String
        Public Property Port2RelayState As String

        ''' <summary>
        ''' Get ATS calibration data for specific frequency
        ''' </summary>
        Public Function GetATSCalData(frequency As Double, logger As Logger, Optional calname As String = "") As Dictionary(Of String, String)
            Try
                Dim calFiles As List(Of String)

                calFiles = GetLatestWorkingLogPaths(Me.ATSCalPath, calname & ".csv")
                If calFiles Is Nothing OrElse calFiles.Count = 0 Then
                    Throw New ApplicationException("No ATS calibration files found")
                End If

                Dim calFilePath = Path.Combine(Me.ATSCalPath, calFiles(0))
                logger.Info($"Loading ATS cal data from: {calFilePath}")

                Return GetCsvDataByFreq(calFilePath, frequency)

            Catch ex As Exception
                Throw New ApplicationException($"Failed to load ATS cal data for {frequency / 1000000.0:F3} MHz: {ex.Message}")
            End Try
        End Function
    End Class

    Private Function ParsePsatDescription(description As String, ByRef freqGHz As Double) As Boolean
        Try
            description = description.Trim()

            ' Format 1: "Psat(7.2GHz)"
            Dim regex1 As New Regex("Psat\s*\((\d+\.?\d*)\s*GHz\)", RegexOptions.IgnoreCase)
            Dim match1 = regex1.Match(description)
            If match1.Success Then
                freqGHz = Double.Parse(match1.Groups(1).Value)
                _mainLogger.Info($"Parsed Psat frequency: {freqGHz} GHz (Format 1)")
                Return True
            End If

            ' Format 2: "Psat(7.2)" (without GHz)
            Dim regex2 As New Regex("Psat\s*\((\d+\.?\d*)\)", RegexOptions.IgnoreCase)
            Dim match2 = regex2.Match(description)
            If match2.Success Then
                freqGHz = Double.Parse(match2.Groups(1).Value)
                _mainLogger.Info($"Parsed Psat frequency: {freqGHz} GHz (Format 2)")
                Return True
            End If

            ' Format 3: "Psat @ 7.2GHz"
            Dim regex3 As New Regex("Psat\s*@\s*(\d+\.?\d*)\s*GHz", RegexOptions.IgnoreCase)
            Dim match3 = regex3.Match(description)
            If match3.Success Then
                freqGHz = Double.Parse(match3.Groups(1).Value)
                _mainLogger.Info($"Parsed Psat frequency: {freqGHz} GHz (Format 3)")
                Return True
            End If

            ' Format 4: "Psat 7.2" (space separated, no GHz)
            Dim regex4 As New Regex("Psat\s+(\d+\.?\d*)\s*$", RegexOptions.IgnoreCase)
            Dim match4 = regex4.Match(description)
            If match4.Success Then
                freqGHz = Double.Parse(match4.Groups(1).Value)
                _mainLogger.Info($"Parsed Psat frequency: {freqGHz} GHz (Format 4)")
                Return True
            End If

            _mainLogger.Warning($"ParsePsatDescription: Cannot parse '{description}'")
            _mainLogger.Warning("Expected formats: Psat(7.2GHz), Psat(7.2), Psat @ 7.2GHz, Psat 7.2")
            Return False

        Catch ex As Exception
            _mainLogger.Error($"ParsePsatDescription error: {ex.Message}")
            Return False
        End Try
    End Function

    Private Function LoadPSatConfig(rowData As TestRowData, logger As Logger) As PsatConfig
        Try
            logger.Info("Loading Psat configuration...")

            Dim section As String = $"{Main_Section} {_sessionInfo.Profile}"
            Dim psatConfig As New PsatConfig()

            If Not ParsePsatDescription(rowData.Description, psatConfig.TxFrequency) Then
                _mainLogger.Error($"Failed to parse frequency from: {rowData.Description}")
                Throw New ApplicationException("Invalid Psat description format")
            End If

            ' RX Frequency
            psatConfig.TxFrequency = ParseFrequency(psatConfig.TxFrequency)
            psatConfig.RxFrequency = ParseFrequency(Class_InI.ReadCfgFile(section, "WTM_RX_FREQ"))

            ' Power settings
            Dim pinStr = Class_InI.ReadCfgFile(section, "Psat_Power_In")
            ExtractLargeGain(pinStr, psatConfig.InputPower, psatConfig.InputTolerance)




            Dim pinStepStr = Class_InI.ReadCfgFile(section, "Psat_Power_In_Step")
            psatConfig.InputPowerStep = pinStepStr.Trim()

            Dim poutStr = Class_InI.ReadCfgFile(section, "Psat_Power_Out")
            ExtractLargeGain(poutStr, psatConfig.OutputPower, psatConfig.OutputTolerance)


            Dim pinPAPRStr = Class_InI.ReadCfgFile(section, "Psat_PAPR_In")
            ExtractLargeGain(pinPAPRStr, psatConfig.InputPAPR, psatConfig.InputPAPRTolerance)

            Dim poutPAPRStr = Class_InI.ReadCfgFile(section, "Psat_PAPR_Out")
            ExtractLargeGain(poutPAPRStr, psatConfig.OutputPAPR, psatConfig.OutputPAPRTolerance)



            ' WTM Settings
            psatConfig.Bandwidth = Class_InI.ReadCfgFile(section, "WTM_BW")
            psatConfig.Modulation = Class_InI.ReadCfgFile(section, "WTM_Modulation")

            ' Profile
            psatConfig.ProfileSKU = profile_set_wtm.PROFILE_SKU
            psatConfig.ProfileID = profile_set_wtm.PROFILE
            psatConfig.PRBS = profile_set_wtm.PRBS

            ' Relay states
            psatConfig.CouplerRelayState = Class_InI.ReadCfgFile(Main_Section, "COUPLER_PM_STATE_Relay")
            psatConfig.Port2RelayState = Class_InI.ReadCfgFile(Main_Section, "PORT2_PM_STATE_Relay")

            ' ATS Cal path
            psatConfig.ATSCalPath = _pathManager.GetATSCalPath

            logger.Info("Psat configuration loaded")

            Return psatConfig

        Catch ex As Exception
            logger.Error($"Load Psat config error: {ex.Message}")
            Throw
        End Try
    End Function

    Private Sub LogPsatConfig(config As PsatConfig, testConfig As TestRowData, logger As Logger)
        logger.Info("Psat Configuration:")
        logger.Info($"  TX Frequency: {config.TxFrequency}")
        logger.Info($"  RX Frequency: {config.RxFrequency}")
        logger.Info($"  Bandwidth: {config.Bandwidth}")
        logger.Info($"  Modulation: {config.Modulation}")
        logger.Info($"  Input Power: {config.InputPower} dBm")
        logger.Info($"  Step Input Power: {config.InputPowerStep} dBm")
        logger.Info($"  Output Power: {config.OutputPower} dBm")
        logger.Info($"  PAPR Input Power: {config.InputPAPR} dBm)")
        logger.Info($"  PAPR Output Power: {config.OutputPAPR} dBm")
        logger.Info($"  Output Power: {config.OutputPower} dBm")
        logger.Info($"  Profile: {config.ProfileID} (SKU: {config.ProfileSKU})")
        logger.Info($"  Expected Gain Range: {testConfig.LowLimit:F1} to {testConfig.HighLimit:F1} dB")
    End Sub

    Private Function SetupWTMForPsat(config As PsatConfig, logger As Logger) As Boolean
        Try
            logger.Info("")
            logger.Info("Setting up WTM...")

            If Not _Comport_WTM4k.TxMute(">", True) Then
                Throw New ApplicationException("Failed to mute TX")
            End If
            logger.Info("TX muted")



            ' ✅ ใช้ ApplyRelayState จาก Module_RelayControl
            If Not ApplyRelayState(config.Port2RelayState, Class_Arduino, logger) Then
                Throw New ApplicationException($"Failed to set relay to: {config.CouplerRelayState}")
            End If

            If Not Relay_ApplyWTM(_sessionInfo.Profile, Class_Arduino, logger) Then
                Throw New ApplicationException($"Failed to set relay to: {_sessionInfo.Profile}")
            End If

            logger.Info($"Relay set to: {config.Port2RelayState}")

            Dim currentProfile = _Comport_WTM4k.GetProfileID(">").Trim()
            If currentProfile = "N/A" Then
                Throw New ApplicationException("Failed to get current profile ID")
            End If

            If currentProfile <> config.ProfileID Then
                If Not _Comport_WTM4k.ProfileSet(">", config.Bandwidth, 1, config.PRBS, config.ProfileSKU) Then
                    Throw New ApplicationException("Failed to set profile")
                End If
                logger.Info($"Profile set: {config.ProfileID}")
            Else
                logger.Info($"Profile already set: {currentProfile}")
            End If

            If Not _Comport_WTM4k.SetModulation(">", config.Modulation) Then
                Throw New ApplicationException("Failed to set modulation")
            End If
            logger.Info($"Modulation set: {config.Modulation}")

            If Not _Comport_WTM4k.TxPowerSet(">", 0, 0) Then
                Throw New ApplicationException("Failed to set modulation")
            End If
            logger.Info($"Set Tx Power to 0")


            If Not _Comport_WTM4k.FreqSet_PA(">", ParseFrequency(config.TxFrequency, "MHz"), ParseFrequency(config.RxFrequency, "MHz"), config.Bandwidth) Then
                Throw New ApplicationException("Failed to set Freq")
            End If
            logger.Info($"Freq set: TX:{config.TxFrequency}, RX:{config.RxFrequency}, BW:{config.Bandwidth}")

            Return True

        Catch ex As Exception
            logger.Error($"Setup WTM error: {ex.Message}")
            Return False
        End Try
    End Function


    Private Function AdjustPSAT(config As PsatConfig,
                             txFrequency As Double,
                             ByRef finalOutputPower As Double,
                                ByRef finalInputPower As Double,
                                ByRef PAPRInput As Double,
                                ByRef PAPROutout As Double,
                             logger As Logger) As Boolean
        finalOutputPower = 0
        Try
            logger.AddLine("AdjustPSAT: Start")
            logger.AddLine($"AdjustPSAT: Input Power Start  = {config.InputPower:F3} dBm")
            logger.AddLine($"AdjustPSAT: Input Power Step   = {config.InputPowerStep:F3} dBm")
            logger.AddLine($"AdjustPSAT: Output PAPR Target = {config.OutputPAPR:F3} dB, tolerance={config.OutputPAPRTolerance:F3} dB")
            logger.AddLine($"AdjustPSAT: Output Power Target= {config.OutputPower:F3} dBm, tolerance={config.OutputTolerance:F3} dBm")

            If Not ApplyRelayState(config.Port2RelayState, Class_Arduino, logger) Then
                Throw New ApplicationException($"AdjustPSAT Relay Error: failed to set {config.Port2RelayState}")
            End If

            ' Set modulation
            If Not _Comport_WTM4k.SetModulation(">", config.Modulation) Then
                Throw New ApplicationException("Failed to set modulation")
            End If
            logger.Info($"Modulation set: {config.Modulation}")

            Dim currentModulation = _Comport_WTM4k.GetModulation(">").Trim()

            If currentModulation <> config.Modulation Or currentModulation = "N/A" Then
                Throw New ApplicationException($"Modulation verification failed. Expected: {config.Modulation}, Get: {currentModulation}")
            End If
            logger.Info($"Modulation get: {currentModulation}")

            Dim getTxmax = _Comport_WTM4k.GetMaxPower(">", currentModulation, _Comport_WTM4k.GetStandard(">"))

            If getTxmax = CnsNaN Then
                Throw New ApplicationException("Failed to get max TX power")
            End If

            logger.Info($"Max TX power: {getTxmax:F2} dBm")

            Dim rc = BoontonRTP5000.PwrSnsr_SetFrequency(BoontonRTP5000.devicehandle, "CH1", txFrequency)
            BoontonRTP5000.CheckResultCode(rc, $"Set power meter frequency to {txFrequency / 1000000.0:F3} MHz")

            If Not _Comport_WTM4k.TxMute(">", False) Then
                Throw New ApplicationException("AdjustPSAT WTM Error: failed to unmute TX")
            End If
            logger.AddLine("AdjustPSAT: TX unmuted")

            Dim section = $"{Main_Section} {_selectedProfile}"
            Dim sFile_Name = Class_InI.ReadCfgFile(section, "ATS_Cal_File")


            Dim atsCalData = config.GetATSCalData(txFrequency, logger, sFile_Name)
            Dim inputCalOffset As Double = If(String.IsNullOrEmpty(atsCalData("INPUT")), 0, CDbl(atsCalData("INPUT")))
            Dim outputCalOffset As Double = If(String.IsNullOrEmpty(atsCalData("OUTPUT")), 0, CDbl(atsCalData("OUTPUT")))
            Dim couplerCalOffset As Double = If(String.IsNullOrEmpty(atsCalData("COUPLER")), 0, CDbl(atsCalData("COUPLER")))
            logger.AddLine($"AdjustPSAT: ATS Cal input={inputCalOffset:F3}, output={outputCalOffset:F3}, coupler={couplerCalOffset:F3}")

            logger.AddLine("AdjustPSAT: Input Power Sweep")

            Dim maxSweepSteps As Integer = 50
            Dim sweepStep As Integer = 0
            Dim psatFound As Boolean = False
            Dim outputMin = config.OutputPower - config.OutputTolerance
            Dim outputMax = config.OutputPower + config.OutputTolerance

            Dim paproutMax = config.OutputPAPR + config.OutputPAPRTolerance
            Dim paproutMin = config.OutputPAPR - config.OutputPAPRTolerance
            'Dim currentTxPower As Double = Math.Round(config.InputPower - inputCalOffset, 2)
            'logger.AddLine($"AdjustPSAT: Initial TX Power = {config.InputPower:F2} dBm - cal({inputCalOffset:F2}) = {currentTxPower:F2} dBm")

            Dim currentTxPower As Double = Math.Round(config.InputPower, 2)
            logger.AddLine($"AdjustPSAT: Initial TX Power = {config.InputPower:F2} dBm")

            Dim peak_avg As Single = 0
            Dim peak_max As Single = 0
            Dim papr_out As Single = 0

            Dim peak_avg_tx As Single = 0
            Dim peak_max_tx As Single = 0
            Dim papr_out_tx As Single = 0

            Do While Not psatFound
                sweepStep += 1
                If _abortRequested Then Throw New ApplicationException("AdjustPSAT: Aborted by user")

                logger.AddLine($"AdjustPSAT: Sweep {sweepStep}, TX Power = {currentTxPower:F2} dBm")

                If Not _Comport_WTM4k.TxPowerSet(">", currentTxPower, 0) Then
                    Throw New ApplicationException($"AdjustPSAT WTM Error: failed to set TX power={currentTxPower:F2} dBm")
                End If
                Threading.Thread.Sleep(500)



                ReadStablePAPR(BoontonRTP5000.devicehandle, "CH1",
                           peak_avg, peak_max,
                           config.OutputPAPR, 999.0F,
                           papr_out, logger)


                logger.AddLine($"AdjustPSAT: avg={peak_avg:F3} dBm, max={peak_max:F3} dBm, papr={papr_out:F3} dB, tolerance={config.OutputPAPRTolerance:F3} dB")

                Dim PsatPower = peak_max - atsCalData("OUTPUT")
                logger.AddLine($"AdjustPSAT: PSAT Power = peak_max({peak_max:F3} dBm) - cal({atsCalData("OUTPUT")}) = {PsatPower:F3} dBm")

                logger.AddLine($"AdjustPSAT: Checking if PAPR OUTPUT is within target...")

                'If PsatPower <= outputMax And PsatPower >= outputMin Then
                '    logger.AddLine($"AdjustPSAT: PSAT {PsatPower:F3} dBm WITHIN output max :{outputMax:F3} dBm and output min : {outputMin:F3} checking PAPR Output")
                '    If paprDiff <= (config.OutputPAPRTolerance - 0.3) Then
                '        psatFound = True
                '        logger.AddLine($"AdjustPSAT: PSAT found at TX={currentTxPower:F2} dBm, PAPR={papr_out:F3} dB")
                '    Else
                '        Dim nextTxPower = Math.Round(currentTxPower + config.InputPowerStep, 2)
                '        logger.AddLine($"AdjustPSAT: PAPR not at target, step {currentTxPower:F2} to {nextTxPower:F2} dBm")
                '        currentTxPower = nextTxPower
                '    End If
                'Else
                '    Dim nextTxPower = Math.Round(currentTxPower + config.InputPowerStep, 2)
                '    logger.AddLine($"AdjustPSAT: PAPR not at target, step {currentTxPower:F2} to {nextTxPower:F2} dBm")
                '    currentTxPower = nextTxPower
                'End If
                Dim errorPAPR As Double = papr_out - paproutMin
                Dim absError As Double = Math.Abs(errorPAPR)

                ' ถ้าเข้าใกล้ target มากพอ
                If absError <= (config.OutputPAPRTolerance - 0.2) Then

                    psatFound = True
                    logger.AddLine($"AdjustPSAT: PSAT found at TX={currentTxPower:F2} dBm, PAPR OUT={papr_out:F3} dB")


                    ' ถ้า PAPR ยังสูงกว่า min มาก ต้องเพิ่ม TX power ให้ PAPR ลดลง
                ElseIf papr_out > paproutMin + 0.2 Then
                    logger.AddLine("AdjustPSAT: PAPR OUTPUT above, stepping up TX power")
                    currentTxPower = Math.Round(currentTxPower + config.InputPowerStep, 2)   ' ↑ TX power → PAPR ↓


                    ' ถ้า PAPR ต่ำกว่า min มาก ต้องลด TX power ให้ PAPR ขึ้นมา
                ElseIf papr_out < paproutMin - 0.2 Then
                    logger.AddLine("AdjustPSAT: PAPR below min band, stepping down TX power")
                    currentTxPower = Math.Round(currentTxPower - config.InputPowerStep, 2)   ' ↓ TX power → PAPR ↑


                    ' ถ้าอยู่ใน near‑min band แต่ยังไม่ถึง tolerance
                ElseIf papr_out <= paproutMin + 0.2 AndAlso papr_out >= paproutMin - 0.2 Then
                    logger.AddLine("AdjustPSAT: PAPR in near‑min band, fine‑tuning TX power")

                    If papr_out > paproutMin Then
                        ' ยังสูงไป ให้เพิ่ม TX power นิดหน่อย PAPR จะลดลง
                        currentTxPower = Math.Round(currentTxPower + config.InputPowerStep, 2)
                    Else
                        ' ต่ำเกิน ให้ลด TX power นิดหน่อย PAPR จะขึ้น
                        currentTxPower = Math.Round(currentTxPower - config.InputPowerStep, 2)
                    End If
                End If

                If currentTxPower > getTxmax Then
                    logger.Info($"AdjustPSAT: Tx power({currentTxPower}) > Tx max limit({getTxmax})")
                    Exit Do
                End If



            Loop


            If Not ApplyRelayState(config.CouplerRelayState, Class_Arduino, logger) Then
                Throw New ApplicationException($"Failed to set relay to: {config.CouplerRelayState}")
            End If

            ReadStablePAPR(BoontonRTP5000.devicehandle, "CH1",
                           peak_avg_tx, peak_max_tx,
                           config.InputPAPR, 999.0F,
                           papr_out_tx, logger)


            If Not psatFound Then

                logger.AddLine($"AdjustPSAT: Last TX={currentTxPower:F2} dBm, PAPR Output={papr_out:F3} dB,PAPR Input={papr_out_tx:F3} ,PAPR Output target={config.OutputPAPR:F3} dB")

                finalOutputPower = peak_max - outputCalOffset

            End If

            logger.AddLine("AdjustPSAT:Output Power Verification")

            Dim currentOutput As Double = peak_max - outputCalOffset
            logger.AddLine($"AdjustPSAT: PSAT = peak_max({peak_max:F3} dBm) - cal output({outputCalOffset:F3} dB) = {currentOutput:F3} dBm")
            logger.AddLine($"AdjustPSAT: peak_avg = {peak_avg:F3} dBm (reference)")
            Dim currentInput As Double = (peak_avg_tx - couplerCalOffset) + inputCalOffset
            logger.AddLine($"AdjustPSAT: Input Power = (peak_avg_tx({peak_avg_tx:F3} dBm) - cal coupler({couplerCalOffset:F3} dB)) + cal input({inputCalOffset:F3} dB) = {currentInput:F3} dBm")



            If currentOutput >= outputMin AndAlso currentOutput <= outputMax Then
                logger.AddLine($"AdjustPSAT: Output within limit, value={currentOutput:F3} dBm, limit={outputMin:F3} to {outputMax:F3} dBm")
            Else
                logger.AddLine($"AdjustPSAT: Output outside limit, value={currentOutput:F3} dBm, limit={outputMin:F3} to {outputMax:F3} dBm")
            End If



            finalOutputPower = currentOutput
            finalInputPower = currentInput
            PAPRInput = Math.Round(papr_out_tx, 2)
            PAPROutout = Math.Round(papr_out, 2)
            logger.AddLine($"AdjustPSAT: Complete, Power Input={finalInputPower:F3} dBm Power Output={finalOutputPower:F3} dBm, PAPR Output={papr_out:F2}, PAPR Input={papr_out_tx:F2}")
            Return True

        Catch ex As Exception
            logger.AddLine($"AdjustPSAT Error: {ex.Message}")
            Throw
        End Try
    End Function



    Public Function ExecutePSat(rowData As TestRowData) As StepResult
        Try
            _mainLogger.Info("==============================================")
            _mainLogger.Info("PSAT MEASUREMENT - START")
            _mainLogger.Info("==============================================")
            _mainLogger.Info($"ExecutePSAT: Row={rowData.RowIndex}, Desc={rowData.Description}")

            If _abortRequested Then
                Return StepResult.CreateError(rowData.RowIndex, rowData.Description,
                ErrorCodes.TEST_ABORTED, "Aborted by user")
            End If

            Dim psatConfig As PsatConfig = LoadPSatConfig(rowData, _mainLogger)
            LogPsatConfig(psatConfig, rowData, _mainLogger)

            If Not SetupWTMForPsat(psatConfig, _mainLogger) Then
                Throw New ApplicationException("ExecutePSAT Equipment Error: WTM setup failed")
            End If

            If _abortRequested Then
                Return StepResult.CreateError(rowData.RowIndex, rowData.Description,
                ErrorCodes.TEST_ABORTED, "Aborted after WTM setup")
            End If

            Dim psat As Double = 0
            Dim pin As Double = 0
            Dim paprin As Double = 0
            Dim paprout As Double = 0
            ' ✅ แก้ bug: psatResult แทน If Not Then
            Dim psatFound = AdjustPSAT(psatConfig, psatConfig.TxFrequency, psat, pin, paprin, paprout, _mainLogger)

            If _abortRequested Then
                Return StepResult.CreateError(rowData.RowIndex, rowData.Description,
                ErrorCodes.TEST_ABORTED, "Aborted after measurement")
            End If

            If Not _Comport_WTM4k.TxPowerSet(">", 0, 0) Then
                Throw New ApplicationException("Failed to set Tx power")
            End If
            _mainLogger.Info($"Set Tx Power to 0")


            Try
                _Comport_WTM4k.TxMute(">", True)
                _mainLogger.Info("ExecutePSAT: TX muted")
            Catch
                _mainLogger.Info("ExecutePSAT: TX mute failed (non-critical)")
            End Try


            If Not psatFound Then
                _mainLogger.Info("ExecutePSAT: Result=FAIL, reason=PSAT not found within sweep range")
                _mainLogger.Info("==============================================")
                _mainLogger.Info("PSAT MEASUREMENT - FAIL")
                _mainLogger.Info("==============================================")
                Return StepResult.CreateFail(rowData.RowIndex, rowData.Description,
               psat, "PSAT not found within sweep range")
            End If

            _mainLogger.Info("==============================================")
            _mainLogger.Info("PSAT MEASUREMENT - SUMMARY")
            _mainLogger.Info("==============================================")
            _mainLogger.Info($"ExecutePSAT: Frequency        = {psatConfig.TxFrequency} GHz")
            _mainLogger.Info($"ExecutePSAT: PSAT             = {psat:F3} dBm")
            _mainLogger.Info($"ExecutePSAT: PIN              = {pin:F3} dBm")
            _mainLogger.Info($"ExecutePSAT: PAPR OUTPUT      = {paprout:F2}")
            _mainLogger.Info($"ExecutePSAT: PAPR INPUT       = {paprin:F2}")
            _mainLogger.Info($"ExecutePSAT: Limit     = {rowData.LowLimit} to {rowData.HighLimit} dBm")

            Dim evalResult = EvaluateResult(psat, rowData.LowLimit, rowData.HighLimit,
                                        rowData.Unit, rowData.Compare, _mainLogger)
            _mainLogger.Info($"ExecutePSAT: Result    = {If(evalResult.Pass, "PASS", "FAIL")}")
            _mainLogger.Info("==============================================")
            _mainLogger.Info($"PSAT MEASUREMENT - {If(evalResult.Pass, "COMPLETED PASS", "COMPLETED FAIL")}")
            _mainLogger.Info("==============================================")

            If evalResult.Pass Then
                Return StepResult.CreatePass(rowData.RowIndex, rowData.Description, CStr(Math.Round(psat, 3)), $"PIN: {pin:F3} dBm , PAPRIN: {paprin:F2},POUT: {psat:F3} dBm, PAPROUT: {paprout:F2}")
            Else
                Return StepResult.CreateFail(rowData.RowIndex, rowData.Description,
                CStr(Math.Round(psat, 3)), $"PIN: {pin:F3} dBm , PAPRIN: {paprin:F2},POUT: {psat:F3} dBm, PAPROUT: {paprout:F2}")
            End If

        Catch ex As Exception
            _mainLogger.Info($"ExecutePSAT Error: {ex.Message}")
            _mainLogger.Info($"ExecutePSAT Stack: {ex.StackTrace}")
            _mainLogger.Info("==============================================")
            _mainLogger.Info("PSAT MEASUREMENT - ERROR")
            _mainLogger.Info("==============================================")

            Try
                _Comport_WTM4k.TxMute(">", True)
            Catch
            End Try

            Return StepResult.CreateError(rowData.RowIndex, rowData.Description,
            ErrorCodes.EQUIPMENT_ERROR, ex.Message)
        End Try
    End Function

#End Region

#End Region

#Region "Test Engine Events"
    Private Sub OnStepCompleted(stepNumber As Integer, stepResult As StepResult)
        Try
            If InvokeRequired Then
                Invoke(New Action(Of Integer, StepResult)(AddressOf OnStepCompleted), stepNumber, stepResult)
                Return
            End If

            _mainLogger.Info($"OnStepCompleted: Step {stepNumber} = {stepResult.Status} ({stepResult.MeasuredValue})")

            ' Call SequenceRunner's public UpdateDGVRow method
            If _sequenceRunner IsNot Nothing Then
                _sequenceRunner.UpdateDGVRow(stepNumber, stepResult)
            Else
                _mainLogger.Warning("SequenceRunner is null - cannot update DGV")
            End If



        Catch ex As Exception
            _mainLogger.Error($"OnStepCompleted error: {ex.Message}")
        End Try
    End Sub


    Private Sub OnTestCompleted(result As TestResult, hasError As Boolean)
        Try
            If InvokeRequired Then
                Invoke(New Action(Of TestResult, Boolean)(AddressOf OnTestCompleted), result, hasError)
                Return
            End If

            result.EndTime = DateTime.Now


            ' Format test time (Duration)
            Dim testTime As String = FormatDuration(result.Duration)

            _mainLogger.Info("==============================================")
            _mainLogger.Info($"TEST COMPLETED - Status: {result.Status}, HasError: {hasError}")
            _mainLogger.Info($"Start Time: {result.StartTime:yyyy-MM-dd HH:mm:ss}")
            _mainLogger.Info($"End Time: {result.EndTime:yyyy-MM-dd HH:mm:ss}")
            _mainLogger.Info($"Duration: {testTime}")
            _mainLogger.Info("==============================================")


            If Not _selectedProfile.IndexOf("Cal") > -1 Then
                ExecuteBiasPA_Normal_State()
            End If

            Relay_AllOff(Class_Arduino, _mainLogger)

            CloseAllEquipment(_mainLogger)

            ' Update result label
            If hasError OrElse result.Status.ToUpper() = "ABORT" Or result.Status.ToUpper() = "A" Then
                test_result_lbl.Text = "ABORT"
                test_result_lbl.CustomTextColor = Color.Orange
                _mainLogger.Warning("Test result: ABORT (due to ERROR)")

            ElseIf result.Status.ToUpper() = "PASS" Or result.Status.ToUpper() = "P" Then
                test_result_lbl.Text = "PASS"
                test_result_lbl.CustomTextColor = Color.Green
                test_result_lbl.ForeColor = Color.White
                _mainLogger.Info("Test result: PASS")

            Else
                test_result_lbl.Text = "FAIL"
                test_result_lbl.CustomTextColor = Color.Red
                _mainLogger.Info("Test result: FAIL")
            End If

            ' Re-enable buttons
            btnStart.Enabled = True
            btnAbort.Enabled = False





            _mainLogger.Info("Generating test report file...")
            Dim RepPath = IO.Path.Combine(_pathManager.GetReportPath_Local, "REP_" & _sessionInfo.SerialNumber & "_" & _sessionInfo.StartTime.ToString("yyyy_MM_dd_HH_mm_ss") & $"_{result.Status.ToUpper()}.log")
            Dim Rep = New Class_Report_AVIAT(RepPath)

            Rep.SetHeader(
                serialODU:=txtSerial.Text.Trim(),
                startTime:=result.StartTime.ToString("yyyy-MM-dd HH:mm:ss"),
                station:=_sessionInfo.Station,
                endTime:=result.EndTime.ToString("yyyy-MM-dd HH:mm:ss"),
                result:=result.Status.ToUpper(),
                username:=_sessionInfo.OperatorName,
                model:=_sessionInfo.Profile,
                modelRev:="",
                testTime:=testTime,  ' ✅ ใส่ค่า testTime ที่ format แล้ว
                testTypeProduction:=_sessionInfo.Mode,
                testSWRev:="",
                ppdRev:="",
                mfgLocID:="",
                dev1:="",
                dev2:="",
                dev3:="",
                sTypeTest:="RFTEST"
            )

            For Each row As DataGridViewRow In dgvTestSteps.Rows
                If row.IsNewRow Then Continue For
                Dim stepID As String = GetCellString(row, "Step")
                Dim description As String = GetCellString(row, "Description")
                Dim hi As String = GetCellString(row, "HighLimit")
                Dim lo As String = GetCellString(row, "LowLimit")
                Dim value As String = GetCellString(row, "Value")
                Dim unit As String = GetCellString(row, "Unit")
                Dim stepResult As String = GetCellString(row, "Result")
                Dim iDuration As String = GetCellString(row, "Duration")
                Dim sMsg As String = GetCellString(row, "Message")
                Rep.AddTest(testTime:="", testName:=$"{stepID} {description}", highLimit:=hi, lowLimit:=lo, reading:=value, result:=stepResult, unit:=unit, duration:=iDuration, msg:=sMsg, "RFTEST")
            Next

            _mainLogger.Info("Report saved to " & RepPath)

            Rep.CopyLogFileToFolder(_pathManager.GetReportPath_Server, True)

            _mainLogger.RenameLogger(_sessionInfo.LogName & "_" & result.Status.ToUpper() & ".log")


            _mainLogger.Copy(_pathManager.GetLogPath_Server)

            ' Show message
            Dim resultMsg As String = test_result_lbl.Text
            MessageBox.Show($"Test completed: {resultMsg}{Environment.NewLine}Duration: {testTime}",
                   "Test Result",
                   MessageBoxButtons.OK,
                   If(hasError, MessageBoxIcon.Warning,
                      If(result.Status.ToUpper() = "PASS" Or result.Status.ToUpper() = "P", MessageBoxIcon.Information, MessageBoxIcon.Error)))

            If (PFS4.PFS_Data_Server.sPFS_Enable = "Y" And hasError = False) Then
                PFS4.PFS_Data_Varirable.sPFS_PassFail = result.Status.ToUpper()
                PFS_Send_Result()
                MsgBox("PFS SEND")
            Else

            End If
            ResetTxtSerial()
        Catch ex As Exception
            _mainLogger.Error($"OnTestCompleted error: {ex.Message}")
            ResetTxtSerial()
        End Try
    End Sub


    Private Function FormatDuration(duration As TimeSpan) As String
        Try
            ' Return total seconds with 2 decimal places
            ' Return duration.TotalSeconds.ToString("F2")

            ' หรือถ้าต้องการจำนวนเต็ม (ไม่มีทศนิยม)
            Return duration.TotalSeconds.ToString("F0")

        Catch
            Return "0"
        End Try
    End Function


    Private Sub OnTestError(errorMessage As String)
        Try
            If InvokeRequired Then
                Invoke(New Action(Of String)(AddressOf OnTestError), errorMessage)
                Return
            End If

            _mainLogger.Error($"Test Error: {errorMessage}")

            test_result_lbl.Text = "ERROR"
            test_result_lbl.BackColor = Color.Red
            test_result_lbl.ForeColor = Color.White

        Catch ex As Exception
            _mainLogger.Error($"OnTestError handler error: {ex.Message}")
        End Try
    End Sub


    Private Sub OnProgressChanged(currentStep As Integer, totalSteps As Integer, percentComplete As Integer)
        Try
            If InvokeRequired Then
                Invoke(New Action(Of Integer, Integer, Integer)(AddressOf OnProgressChanged),
                   currentStep, totalSteps, percentComplete)
                Return
            End If

            ' Update progress bar
            If Main_pb IsNot Nothing Then
                Main_pb.Maximum = 100
                Main_pb.Value = percentComplete
            End If

            _mainLogger.Info($"Progress: {currentStep}/{totalSteps} steps ({percentComplete}%)")

        Catch ex As Exception
            _mainLogger.Error($"OnProgressChanged error: {ex.Message}")
        End Try
    End Sub

#End Region

#Region "UI Initializations"
    Public Sub InitialLogger()
        _mainLogger = Logger.GetLogger("Communicator")
        _mainLogger.UseRichTextBox(RichTextBox_Log)
    End Sub

    Private Sub InitDataGridView()
        dgvTestSteps.Columns.Clear()

        dgvTestSteps.Columns.Add("Step", "Step")
        dgvTestSteps.Columns.Add("Description", "Description")
        dgvTestSteps.Columns.Add("LowLimit", "Low")
        dgvTestSteps.Columns.Add("HighLimit", "High")
        dgvTestSteps.Columns.Add("Unit", "Unit")
        dgvTestSteps.Columns.Add("Compare", "Compare")  ' ✅ ย่อชื่อ
        dgvTestSteps.Columns.Add("Value", "Measured")
        dgvTestSteps.Columns.Add("Result", "Result")
        dgvTestSteps.Columns.Add("Duration", "Duration")
        dgvTestSteps.Columns.Add("Message", "Message")
        dgvTestSteps.Columns.Add("Freq", "Freq")

        ' ✅ ตั้งค่าความกว้างให้เหมาะสม
        dgvTestSteps.Columns("Step").Width = 50
        dgvTestSteps.Columns("Description").Width = 180
        dgvTestSteps.Columns("LowLimit").Width = 70
        dgvTestSteps.Columns("HighLimit").Width = 70
        dgvTestSteps.Columns("Unit").Width = 60
        dgvTestSteps.Columns("Compare").Width = 80
        dgvTestSteps.Columns("Value").Width = 100
        dgvTestSteps.Columns("Result").Width = 80
        dgvTestSteps.Columns("Duration").Width = 80
        dgvTestSteps.Columns("Message").AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill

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
        dgvTestSteps.Columns("Compare").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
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
            If columnName = "Description" OrElse columnName = "Message" Then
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

                    If dgvTestSteps.Columns.Contains("Message") Then
                        row.Cells("Message").Value = ""
                    End If

                    If dgvTestSteps.Columns.Contains("Duration") Then
                        row.Cells("Duration").Value = ""
                    End If

                End If
            Next

            _mainLogger?.AddLine("Test results cleared - ready for new test")

        Catch ex As Exception
            _mainLogger?.AddLine($"Error clearing test results: {ex.Message}")
        End Try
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
        Dim sBuf = Class_InI.ReadCfgFile(Main_Section_sProduct, "WTM_COM")

        ParseComportConfig(sBuf, WTM_COM)


        Select Case sProduct
            Case "VNA Calibration"
                txtSerial.Text = "VNA_Calibration"
                txtSerial.Enabled = False
            Case "ATS Calibration"
                txtSerial.Text = "ATS_Calibration"
                txtSerial.Enabled = False
            Case Else
                txtSerial.Text = ""
                txtSerial.Enabled = True
                txtSerial.Focus()
                txtSerial.SelectAll()
        End Select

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
            Dim Compare = If(sDatas.Length > 4, sDatas(4).Trim(), "")
            Dim freq = If(sDatas.Length > 5, sDatas(5).Trim(), "")

            ' ✅ เพิ่ม row
            Dim rowIndex As Integer = dgvTestSteps.Rows.Add(stepName, description, lowLimit, highLimit, unit, Compare, "", "", "", freq)
            rowNameToIndexMap(stepName) = rowIndex
            indexToRowNameMap(rowIndex) = stepName
        Next

        If Not foundAnyData Then
            _mainLogger.AddLine("No data in profile " & sProduct)
        Else
            Main_pb.Step = 1
            Main_pb.Maximum = rowNameToIndexMap.Count
            _mainLogger.AddLine($"Loaded profile: {sProduct} ({rowNameToIndexMap.Count} steps)")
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
                Dim Compare = tokens(4).Trim()

                Dim rowIndex As Integer = dgvTestSteps.Rows.Add(stepName, lowLimit, highLimit, unit, Compare, "", "", "")
                rowNameToIndexMap(stepName) = rowIndex
                indexToRowNameMap(rowIndex) = stepName
            End If
        Next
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
            _mainLogger?.AddLine($"Error in EnableTestControls: {ex.Message}")
        End Try
    End Sub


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


    Private Sub SetControlEnabled(ctrl As Control, enabled As Boolean)
        If ctrl.InvokeRequired Then
            ctrl.Invoke(Sub() SetControlEnabled(ctrl, enabled))
        Else
            ctrl.Enabled = enabled
        End If
    End Sub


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


    Private Sub UpdateDataGridViewCell(dgv As DataGridView, rowIndex As Integer, columnName As String, value As Object)
        If dgv.InvokeRequired Then
            dgv.Invoke(Sub() UpdateDataGridViewCell(dgv, rowIndex, columnName, value))
        Else
            If rowIndex >= 0 AndAlso rowIndex < dgv.Rows.Count Then
                dgv.Rows(rowIndex).Cells(columnName).Value = value
            End If
        End If
    End Sub


    Private Sub ResetTxtSerial()
        Select Case _selectedProfile
            Case "VNA Calibration"
                txtSerial.Text = "VNA_Calibration"
                txtSerial.Enabled = False
            Case "ATS Calibration"
                txtSerial.Text = "ATS_Calibration"
                txtSerial.Enabled = False
            Case Else
                txtSerial.Text = ""
                txtSerial.Enabled = True
                txtSerial.Focus()
                txtSerial.SelectAll()
        End Select
    End Sub


#End Region

#Region "PFS"
    Private Sub Find_Data_From_PFS()
        txtSerial.Text = PFS4.PFS_Data_Varirable.sPFS_SN
        txtSerial.Refresh()

        PFS4.PFS_Data_Varirable.sPFS_Assy = ""

        'If (Check_PFS_Auto.Checked = True) Then
        '    PFS4.PFS_Get_PO("")

        'Else
        '    PFS4.PFS_Data_Varirable.sPFS_PO = Text_PO.Text
        'End If

        If (PFS4.PFS_Data_Varirable.bError = False) Then
            _mainLogger.Info("PFS OPERATIONCODE = " & PFS4.PFS_Data_Varirable.sPFS_OperationCode)
            _mainLogger.Info("PFS WORK CENTER = " & PFS4.PFS_Data_Varirable.sPFS_Work_Center)
            _mainLogger.Info("PFS PRODUCTION ORDER = " & PFS4.PFS_Data_Varirable.sPFS_PO)
        Else
            _mainLogger.Info(PFS4.PFS_Data_Varirable.sPFS_Response)
        End If
    End Sub

    Private Sub Find_Data_From_PFS(section As String)

        txtSerial.Refresh()

        PFS4.PFS_Data_Varirable.sPFS_Assy = ""




        PFS4.PFS_Data_Varirable.sPFS_SN = txtSerial.Text
        PFS4.PFS_Data_Varirable.sPFS_Return_Values = "Board_Number"

        PFS4.PFS_Get_UsageItems()

        ' PFS4.PFS_Data_Varirable.sPFS_Return_Values
        If (PFS4.PFS_Data_Varirable.bError = False) Then
            MsgBox(PFS4.PFS_Data_Varirable.sPFS_Response)
        Else
            _mainLogger.Info(PFS4.PFS_Data_Varirable.sPFS_Response)
        End If
    End Sub

    Private Sub Check_File_INI_Match()
        Dim hash_sha_256 As String = xClass_Security.sha_256(Class_InI._FileName).ToString()
        Dim hash_sha_256_old As String = My.Settings.INI_HASH

        PFS4.Register_GET_KEY()
        PFS4.Register_GET("Config", hash_sha_256_old)

        If (hash_sha_256_old = "") Then
            PFS4.Register_SET("Config", hash_sha_256)

        ElseIf (hash_sha_256 <> hash_sha_256_old) Then
            PFS4.PFS_Data_Server.sPFS_Pass_Entry = ""

            If (PFS4.PFS_Data_Varirable.sPFS_Tester_Name = "FCT_DEV9") Then
                PFS4.Register_SET("Config", hash_sha_256)
                Return
            End If

            Me.Enabled = False
            PFS4.PFS_Data_Varirable.sForm_Input_Password_Text = "Password for update " & CFGFILE
            PFS4.Form_Password()
            Me.Enabled = True
            'RichTextBox_Report.AppendText("Password=" & PFS4.PFS_Data_Server.sPFS_Pass_Entry)

            If (PFS4.PFS_Data_Server.sPFS_Pass_Entry = PFS4.PFS_Data_Server.sPFS_User_Pass_Disable_PFS) Then
                PFS4.Register_SET("Config", hash_sha_256)

                MsgBox("The " & Chr(34) & "config.ini" & Chr(34) & " file has been updated", vbInformation)
            Else
                MsgBox("Incorrect Password", vbCritical)
                End
            End If
        End If
    End Sub

    Private Sub PFS_Login()
        PFS4.Form_PFS_Login()

        _mainLogger.Info(PFS4.PFS_Data_Varirable.sPFS_Response)

        If (PFS4.PFS_Data_Varirable.bPFS_Button = False) Then
            End
        End If

        Check_File_INI_Match()

        If (PFS4.PFS_Data_Varirable.bPFS_Login = True) Then
            _mainLogger.Info("PFS USER=" & PFS4.PFS_Data_Server.sPFS_User_Name)
            _mainLogger.Info("PFS OP=" & PFS4.PFS_Data_Varirable.sPFS_OperationCode)
            _mainLogger.Info("Work Center=" & PFS4.PFS_Data_Varirable.sPFS_Work_Center)

            'RichTextBox_Report.AppendText(System.Environment.NewLine)
            _mainLogger.Info("Please scan RFID to start test...")

        Else


            'Check Log in fail <= 3
            iLogInFail = iLogInFail + 1
            If (iLogInFail > 2) Then
                End
            End If
        End If

        If (PFS4.PFS_Data_Server.sPFS_Enable = "N") Then
            _mainLogger.Info(System.Environment.NewLine)
            _mainLogger.Info("Please scan RFID to start test...")

        End If

    End Sub

    Private Sub PFS_Query(Optional logger As Logger = Nothing)
        Dim loggerToUse As Logger
        If logger Is Nothing Then
            loggerToUse = _mainLogger
        End If
        '================================= PFS       ================================================
        PFS4.PFS_Data_Varirable.sPFS_SN = txtSerial.Text
        Find_Data_From_PFS()

        If (PFS4.PFS_Data_Varirable.bError = False) Then
            _mainLogger.Info("PFS PO=" & PFS4.PFS_Data_Varirable.sPFS_PO)
            PFS4.PFS_Query()
            If (PFS4.PFS_Data_Varirable.bPFS_Query = True) Then
                _mainLogger.Info(PFS4.PFS_Data_Varirable.sPFS_Status)

            Else
                _mainLogger.Info(PFS4.PFS_Data_Varirable.sPFS_Response)
                MsgBox("PFS Error " & PFS4.PFS_Data_Varirable.sPFS_Response_Org)
            End If
        Else
            _mainLogger.Info(PFS4.PFS_Data_Varirable.sPFS_Response)
            MsgBox("PFS Error " & PFS4.PFS_Data_Varirable.sPFS_Response_Org)
        End If
        'End If

    End Sub

    Private Function PFS_Send_Result() As Boolean
        Dim bResult As Boolean = False
        'PFS Query
        'PFS4.PFS_Query()


        PFS4.PFS_Data_Varirable.IsPFS_Running = True



        If (PFS4.PFS_Data_Varirable.sPFS_PassFail = "FAIL") Then
            _mainLogger.Info(" FAILURE_CODE = " & PFS4.PFS_Data_Varirable.sPFS_Fail_Code &
                                        " FAILURE_COMMENT = " & PFS4.PFS_Data_Varirable.sPFS_Fail_Comment)
        End If
        If (PFS4.PFS_Data_Varirable.sPFS_Custom_Parameter <> "") Then
            _mainLogger.Info(" PFS Custom Parameter = " & PFS4.PFS_Data_Varirable.sPFS_Custom_Parameter)
        End If

        If PFS4.PFS_Data_Varirable.bPFS_Query = True Then
            PFS4.PFS_SendResult()
        Else
            PFS4.PFS_Data_Varirable.IsPFS_Running = False
            _mainLogger.Info(Now() & " S/N=" & PFS4.PFS_Data_Varirable.sPFS_SN &
                                            " " & PFS4.PFS_Data_Varirable.sPFS_Response)


            MsgBox("PFS Query FAIL S/N : " & PFS4.PFS_Data_Varirable.sPFS_SN & " " &
                    PFS4.PFS_Data_Varirable.sPFS_Response)
            PFS4.PFS_Data_Varirable.IsPFS_Running = False

            Return bResult
        End If
        PFS4.PFS_Data_Varirable.IsPFS_Running = False

        If (PFS4.PFS_Data_Server.bPFS_Enable_Confirm_Send_Fail = True) And (PFS4.PFS_Data_Varirable.bPFS_Button = False) And
            (PFS4.PFS_Data_Varirable.sPFS_PassFail.ToUpper() = "FAILED" Or (PFS4.PFS_Data_Varirable.sPFS_PassFail.ToUpper() = "FAIL")) Then
            'For Answer No send PFS Fail
            txtSerial.Text = PFS4.PFS_Data_Varirable.sPFS_SN


            _mainLogger.Info(Now() & " S/N=" & PFS4.PFS_Data_Varirable.sPFS_SN &
                                            " Test Result=" & PFS4.PFS_Data_Varirable.sPFS_PassFail &
                                            " Send PFS => NO")

        Else
            If Not (InStr(PFS4.PFS_Data_Varirable.sPFS_Response_Org, "OK") <> 0) Then
                _mainLogger.Info(Now() & " S/N=" & PFS4.PFS_Data_Varirable.sPFS_SN)
                _mainLogger.Info(" OK")



                MsgBox("PFS SEND RESULT ERROR S/N=" & PFS4.PFS_Data_Varirable.sPFS_SN & " " &
                       PFS4.PFS_Data_Varirable.sPFS_Response)

                Return False

            Else


                txtSerial.Text = PFS4.PFS_Data_Varirable.sPFS_SN
                _mainLogger.Info(Now() & " S/N=" & PFS4.PFS_Data_Varirable.sPFS_SN &
                                                " Test Result=" & PFS4.PFS_Data_Varirable.sPFS_PassFail & " Send PFS => ")
                _mainLogger.Info(PFS4.PFS_Data_Varirable.sPFS_Response_Org)

                bResult = True
            End If
        End If


        Return bResult
    End Function

    Private Sub Clear_Input_Send_PASS()
        'Bt_Query.BackColor = Color.Silver

        'TextBOX_SN.Focus()
        'TextBOX_SN.Select()
        'TextBOX_SN.SelectAll()
        'TextBOX_SN.Focus()

        ''Button_TEST.Enabled = False

        'Application.DoEvents()
    End Sub

    Public Function ExecuteTestPFSPass(rowData As TestRowData) As StepResult
        Try
            _mainLogger.Info($"[Row {rowData.RowIndex}] Executing PSat: {rowData.Description}")
            _mainLogger.Info("==============================================")
            _mainLogger.Info("PSAT MEASUREMENT - START")
            _mainLogger.Info("==============================================")

            ' Check abort
            If _abortRequested Then
                Return StepResult.CreateError(rowData.RowIndex, rowData.Description,
                ErrorCodes.TEST_ABORTED, "PSAT measurement aborted by user")
            End If

            ' Load PSAT configuration


            ' ✅ Evaluate ด้วย EvaluateResult เหมือน VNA
            Dim result = EvaluateResult(-8, rowData.LowLimit, rowData.HighLimit, rowData.Unit, rowData.Compare, _mainLogger)
            _mainLogger.Info($"Result    : {If(result.Pass, "PASS ✓", "FAIL ✗")}")
            _mainLogger.Info("==============================================")



            _mainLogger.Info("PSAT measurement completed successfully")
            _mainLogger.Info("==============================================")
            _mainLogger.Info($"PSAT MEASUREMENT - {If(result.Pass, "COMPLETED (PASS)", "COMPLETED (FAIL)")}")
            _mainLogger.Info("==============================================")

            ' ✅ Return เหมือน VNA
            If result.Pass Then
                Return StepResult.CreatePass(rowData.RowIndex, rowData.Description, -8, $"PFS PASS")
            ElseIf result.sStatus = "ERROR" Then
                Return StepResult.CreateError(rowData.RowIndex, rowData.Description, ErrorCodes.EQUIPMENT_ERROR, result.Message)
            Else
                Return StepResult.CreateFail(rowData.RowIndex, rowData.Description, -8, result.Message)
            End If

        Catch ex As Exception
            _mainLogger.Error($"PSAT Measurement Error: {ex.Message}")
            _mainLogger.Error($"Stack trace: {ex.StackTrace}")
            _mainLogger.Info("==============================================")
            _mainLogger.Info("PSAT MEASUREMENT - ERROR")
            _mainLogger.Info("==============================================")

            ' Mute TX on error
            Try
                _Comport_WTM4k.TxMute(">", True)
            Catch
            End Try

            Return StepResult.CreateError(rowData.RowIndex, rowData.Description,
            ErrorCodes.MEASUREMENT_ERROR, ex.Message)
        End Try
    End Function

    Public Function ExecuteTestPFSFail(rowData As TestRowData) As StepResult
        Try
            _mainLogger.Info($"[Row {rowData.RowIndex}] Executing PSat: {rowData.Description}")
            _mainLogger.Info("==============================================")
            _mainLogger.Info("PSAT MEASUREMENT - START")
            _mainLogger.Info("==============================================")

            ' Check abort
            If _abortRequested Then
                Return StepResult.CreateError(rowData.RowIndex, rowData.Description,
                ErrorCodes.TEST_ABORTED, "PSAT measurement aborted by user")
            End If

            ' Load PSAT configuration


            ' ✅ Evaluate ด้วย EvaluateResult เหมือน VNA
            Dim result = EvaluateResult(-6, rowData.LowLimit, rowData.HighLimit, rowData.Unit, rowData.Compare, _mainLogger)
            _mainLogger.Info($"Result    : {If(result.Pass, "PASS ✓", "FAIL ✗")}")
            _mainLogger.Info("==============================================")



            _mainLogger.Info("PSAT measurement completed successfully")
            _mainLogger.Info("==============================================")
            _mainLogger.Info($"PSAT MEASUREMENT - {If(result.Pass, "COMPLETED (PASS)", "COMPLETED (FAIL)")}")
            _mainLogger.Info("==============================================")

            ' ✅ Return เหมือน VNA
            If result.Pass Then
                Return StepResult.CreatePass(rowData.RowIndex, rowData.Description, -6, "PFS FAIL")
            ElseIf result.sStatus = "ERROR" Then
                Return StepResult.CreateError(rowData.RowIndex, rowData.Description, ErrorCodes.EQUIPMENT_ERROR, result.Message)
            Else
                Return StepResult.CreateFail(rowData.RowIndex, rowData.Description, -6, result.Message)
            End If

        Catch ex As Exception
            _mainLogger.Error($"PSAT Measurement Error: {ex.Message}")
            _mainLogger.Error($"Stack trace: {ex.StackTrace}")
            _mainLogger.Info("==============================================")
            _mainLogger.Info("PSAT MEASUREMENT - ERROR")
            _mainLogger.Info("==============================================")

            ' Mute TX on error
            Try
                _Comport_WTM4k.TxMute(">", True)
            Catch
            End Try

            Return StepResult.CreateError(rowData.RowIndex, rowData.Description,
            ErrorCodes.MEASUREMENT_ERROR, ex.Message)
        End Try
    End Function


#End Region
End Class
