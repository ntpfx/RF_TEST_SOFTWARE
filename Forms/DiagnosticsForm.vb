
Imports System.IO
Imports System.Runtime.Remoting.Contexts
Imports System.Text
Imports Class_Equipments
Imports MaterialSkin
Imports MaterialSkin.Controls
Imports RF_TEST.Boonton5000
Imports RF_TEST.RF_TEST_Software

Public Class DiagnosticsForm
    Inherits MaterialSkin.Controls.MaterialForm
    Private materialSkinManager As MaterialSkinManager
    Private _loggingO_Relay As Logger
    Private _loggingO_Boonton As Logger
    Private _loggingO_VNA As Logger
    Private _loggingO_PS As Logger
    Private _loggingO_WTM As Logger

    Private _loggingO_PS_ODP8354 As Logger
    Private boonton As BoontonRTP5000
    Dim buttonStates As New Dictionary(Of PictureBox, Boolean)

    Private ThrowIfFalse As Action(Of Boolean, String, String, Logger) =
Sub(cond As Boolean, msg_fail As String, msg_true As String, _loggingO As Logger)
    If Not cond Then
        Throw New ApplicationException(msg_fail)
    Else
        _loggingO.AddLine(msg_true)
    End If
End Sub
    Private Sub DiagnosticsForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "Diagnostic"  ' ต้องมี title ถึงจะโชว์ปุ่ม

        LoadComPorts()

        LoadModulation()

        LoadProfile()

        LoadBandWidth()

        LoadRelay_Control()

        LoadPS_Unit()

        LoadPWR_Sensor_Boonton()

        LoadVNA()

        LoadPS()

        chA_current_unit_cb.SelectedIndex = 0
        chB_current_unit_cb.SelectedIndex = 0

        ps_Unit_chA_current_unit_cb.SelectedIndex = 0
        ps_Unit_chB_current_unit_cb.SelectedIndex = 0

        source_meter_address_txtbox.Text = Class_System_Source_2612B.GPIB_DeviceName


        ps_unit_address_txtbox.Text = Class_Power_Supply_UNIT.GPIB_DeviceName

        For Each pic In {source_meter_picbtn, ps_unit_picbtn}
            pic.Image = My.Resources.connect_plug
            pic.SizeMode = PictureBoxSizeMode.StretchImage
            pic.Cursor = Cursors.Hand

            ' เริ่มต้นสถานะเป็น False (ยังไม่ connect)
            buttonStates(pic) = False

            ' เพิ่ม handler แบบรวม
            AddHandler pic.Click, AddressOf PictureBox_Click
        Next


        chA_source_meter_measure_cb.Items.Clear()
        chA_source_meter_measure_cb.Items.Add("I")
        chA_source_meter_measure_cb.Items.Add("V")
        chA_source_meter_measure_cb.Items.Add("W")
        chA_source_meter_measure_cb.Items.Add("ohm")
        chA_source_meter_measure_cb.SelectedIndex = 1

        chB_source_meter_measure_cb.Items.Clear()
        chB_source_meter_measure_cb.Items.Add("I")
        chB_source_meter_measure_cb.Items.Add("V")
        chB_source_meter_measure_cb.Items.Add("W")
        chB_source_meter_measure_cb.Items.Add("ohm")
        chB_source_meter_measure_cb.SelectedIndex = 1

    End Sub

    Private Sub DiagnosticsForm_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        Me.Dispose()
    End Sub


    Private Sub LoadRelay_Control()

        MaterialSwitch1.Text = Arduino_COM.Com.ToString
        ''MsgBox(_trimChars.ToString)
        _loggingO_Relay = Logger.GetLogger("Relay_Control")
        '_loggingO.InitLogger(Application.StartupPath, $"test_{Now.ToString("yyyy-MM-dd_HH-mm-ss")}" & ".log")
        _loggingO_Relay.UseRichTextBox(relay_rtb)


        Class_Arduino = New Class_Arduino_Comport(Sub(msg) _loggingO_Relay.AddLine(msg))
        Class_Arduino.AutoOpenIfClosed = True
        Class_Arduino.AutoOpenPortName = MaterialSwitch1.Text  ' ตั้งให้ตรงเครื่องคุณ
        Class_Arduino.AutoOpenBaud = Arduino_COM.BaudRate

        Class_Arduino.RetryCount = 2
        Class_Arduino.RetryDelayMs = 200

        AddHandler relay_1_sw.CheckedChanged, AddressOf Set_Relay
        AddHandler relay_2_sw.CheckedChanged, AddressOf Set_Relay
        AddHandler relay_3_sw.CheckedChanged, AddressOf Set_Relay
        AddHandler relay_4_sw.CheckedChanged, AddressOf Set_Relay
        AddHandler relay_5_sw.CheckedChanged, AddressOf Set_Relay
        AddHandler relay_6_sw.CheckedChanged, AddressOf Set_Relay
        AddHandler relay_7_sw.CheckedChanged, AddressOf Set_Relay
        AddHandler relay_8_sw.CheckedChanged, AddressOf Set_Relay

        AddHandler relay_9_sw.CheckedChanged, AddressOf Set_Relay
        AddHandler relay_10_sw.CheckedChanged, AddressOf Set_Relay
        AddHandler relay_11_sw.CheckedChanged, AddressOf Set_Relay
        AddHandler relay_12_sw.CheckedChanged, AddressOf Set_Relay
        AddHandler relay_13_sw.CheckedChanged, AddressOf Set_Relay
        AddHandler relay_14_sw.CheckedChanged, AddressOf Set_Relay
        AddHandler relay_15_sw.CheckedChanged, AddressOf Set_Relay
        AddHandler relay_16_sw.CheckedChanged, AddressOf Set_Relay
    End Sub

    Private Sub LoadPS_Unit()

        MaterialSwitch2.Text = PS_ODP8354_COM.Com.ToString
        ''MsgBox(_trimChars.ToString)
        _loggingO_PS_ODP8354 = Logger.GetLogger("PS_ODP8354")
        '_loggingO.InitLogger(Application.StartupPath, $"test_{Now.ToString("yyyy-MM-dd_HH-mm-ss")}" & ".log")
        _loggingO_PS_ODP8354.UseRichTextBox(ps_odp8354_rtb)

    End Sub

    Private Sub LoadPWR_Sensor_Boonton()
        _loggingO_Boonton = Logger.GetLogger("BOONTON")
        '_loggingO.InitLogger(Application.StartupPath, $"test_{Now.ToString("yyyy-MM-dd_HH-mm-ss")}" & ".log")
        _loggingO_Boonton.UseRichTextBox(_logging_boonton_rtb)
        Try
            ' ตั้ง Logger ให้ BoontonRTP5000 ไปยัง RichTextBox หรือ Logger ภายนอก
            BoontonRTP5000.Logger = Sub(msg) _loggingO_Boonton.AddLine(msg)  ' หรือ Sub(m) debug_rtb.AppendText(m & vbCrLf)
            BoontonRTP5000.EnableLogging = True
            BoontonRTP5000.LogTag = "Boonton"

            ' ตั้ง DLL path (ถือว่า path ถูกต้อง)
            BoontonRTP5000.UseDllFolder(sBoonton_Path)

            Dim sb As New StringBuilder(4096)
            Dim rc = BoontonRTP5000.PwrSnsr_FindResources("|", sb.Capacity, sb)
            BoontonRTP5000.CheckResultCode(rc, "PwrSnsr_FindResources")
            Dim resources = sb.ToString().Split({"|"c}, StringSplitOptions.RemoveEmptyEntries)
            If resources.Length = 0 Then Throw New Exception("No resources found")
            boonton_resource_cb.Items.Clear()
            boonton_resource_cb.Items.AddRange(resources)
            If boonton_resource_cb.Items.Count > 0 Then
                boonton_resource_cb.SelectedIndex = 0 ' เลือกอันแรกเป็นค่า default
            End If
        Catch ex As Exception
            _loggingO_Boonton.AddLine("Error initializing BoontonRTP5000: " & ex.Message)

        End Try


    End Sub

    Private Sub LoadVNA()
        _loggingO_VNA = Logger.GetLogger("VNA")
        '_loggingO.InitLogger(Application.StartupPath, $"test_{Now.ToString("yyyy-MM-dd_HH-mm-ss")}" & ".log")
        _loggingO_VNA.UseRichTextBox(vna_rtb)

    End Sub

    Private Sub LoadPS()
        _loggingO_PS = Logger.GetLogger("PS")
        '_loggingO.InitLogger(Application.StartupPath, $"test_{Now.ToString("yyyy-MM-dd_HH-mm-ss")}" & ".log")
        _loggingO_PS.UseRichTextBox(source_meter_rtb)

    End Sub

    Private Function Source_Meter_Connect_DisConnect(isConnected As Boolean) As Boolean
        Class_System_Source_2612B.GPIB_DeviceName = source_meter_address_txtbox.Text.Trim()
        Class_System_Source_2612B.GPIB_Protocal = "NIVISA"
        Dim bResult = False
        If isConnected Then
            If Class_System_Source_2612B_System_Source_Open(_loggingO_PS) = True Then
                Class_System_Source_2612B.Command_Output_Enable_Disable("A", False)
                Class_System_Source_2612B.Command_Output_Enable_Disable("B", False)
                chA_source_meter_gb.Enabled = True
                chB_source_meter_gb.Enabled = True
                bResult = True
            End If
            If Class_System_Source_2612B.Command_UnLock_Front_Panel() = False Then
                bResult = False
            End If

        Else
            System_Source_Close()
        End If


        Return bResult
    End Function

    Private Sub PictureBox_Click(sender As Object, e As EventArgs)
        Dim pic As PictureBox = DirectCast(sender, PictureBox)
        Dim isConnected = buttonStates(pic)

        ' Toggle รูป
        If isConnected Then
            pic.Image = My.Resources.connect_plug
            buttonStates(pic) = False
        Else
            pic.Image = My.Resources.disconnect_plug
            buttonStates(pic) = True
        End If

        ' เรียกฟังก์ชันที่ตรงกับ PictureBox นั้น ๆ
        If pic Is source_meter_picbtn Then
            If Source_Meter_Connect_DisConnect(buttonStates(pic)) = False Then
                buttonStates(pic) = False
                pic.Image = My.Resources.connect_plug
                chA_source_meter_gb.Enabled = False
                chB_source_meter_gb.Enabled = False
            Else
                chA_source_meter_gb.Enabled = True
                chB_source_meter_gb.Enabled = True
            End If
        ElseIf pic Is ps_unit_picbtn Then
            If PS_UNIT_Connect_DisConnect(buttonStates(pic)) = False Then
                buttonStates(pic) = False
                pic.Image = My.Resources.connect_plug

            Else

            End If
        End If


    End Sub

    Private Function PS_UNIT_Connect_DisConnect(isConnected As Boolean) As Boolean
        Class_Power_Supply_UNIT.GPIB_DeviceName = ps_unit_address_txtbox.Text.Trim()

        Dim bResult = False
        If isConnected Then
            If Class_Power_Supply_UNIT_Open(_loggingO_PS) = True Then

                bResult = True
            End If
        Else
            Class_Power_Supply_UNIT_Close()
        End If

        Return bResult

    End Function

    Private Sub LoadComPorts()
        com_cb.Items.Clear()
        Dim ports As String() = GetComPorts()
        com_cb.Items.AddRange(ports)
        If com_cb.Items.Count > 0 Then
            com_cb.SelectedIndex = 0 ' เลือกอันแรกเป็นค่า default
        End If
    End Sub

    Private Sub LoadBandWidth()
        bw_cb.Items.Clear()
        bw_freq_cb.Items.Clear()
        For i = 1 To 100
            bw_cb.Items.Add(i.ToString("000"))
            bw_freq_cb.Items.Add(i.ToString("000"))
        Next
        If bw_cb.Items.Count > 0 And bw_freq_cb.Items.Count > 0 Then
            bw_cb.SelectedIndex = 0 ' เลือกอันแรกเป็นค่า default
            bw_freq_cb.SelectedIndex = 0 ' เลือกอันแรกเป็นค่า default
        End If
    End Sub

    Private Sub LoadProfile()
        profile_cb.Items.Clear()

        For i = 1 To 10
            profile_cb.Items.Add(i.ToString())
        Next
        If profile_cb.Items.Count > 0 Then
            profile_cb.SelectedIndex = 0 ' เลือกอันแรกเป็นค่า default
        End If
    End Sub

    Private Sub LoadModulation()
        modulation_cb.Items.Clear()

        modulation_cb.Items.AddRange(refModule)
        If modulation_cb.Items.Count > 0 Then
            modulation_cb.SelectedIndex = 0 ' เลือกอันแรกเป็นค่า default
        End If
    End Sub


    Private Sub connect_bt_Click(sender As Object, e As EventArgs) Handles connect_bt.Click
        Dim comPort As String = com_cb.SelectedItem.ToString()
        ''MsgBox(_trimChars.ToString)
        _loggingO_WTM = Logger.GetLogger("WTM4k")
        '_loggingO.InitLogger(Application.StartupPath, $"test_{Now.ToString("yyyy-MM-dd_HH-mm-ss")}" & ".log")
        _loggingO_WTM.UseRichTextBox(debug_rtb)
        _Comport_WTM4k = New Class_WTMK_Comport(comPort, 115200, _loggingO_WTM)
        If _Comport_WTM4k.Connect() Then
            _Comport_WTM4k.NoReadEcho = True          ' ถ้าอุปกรณ์ไม่ echo กลับ
            _Comport_WTM4k.LoginWTM4k_("#")
        Else


        End If
    End Sub

    Private Sub disconnect_bt_Click(sender As Object, e As EventArgs) Handles disconnect_bt.Click
        _Comport_WTM4k.Close()

    End Sub

    Private Sub gomodem_bt_Click(sender As Object, e As EventArgs) Handles gomodem_bt.Click
        If _Comport_WTM4k.GoToModem(">") Then
            _loggingO_WTM.AddLine("Go to Modem OK")
        End If
    End Sub

    Private Sub reset_hard_bt_Click(sender As Object, e As EventArgs) Handles reset_hard_bt.Click
        If _Comport_WTM4k.ModemResetHard(">") Then
            _loggingO_WTM.AddLine("Modem Reset Hard OK")
        End If
    End Sub

    Private Sub profile_set_cb_Click(sender As Object, e As EventArgs) Handles profile_set_cb.Click
        Dim profile = profile_cb.SelectedItem.ToString()
        Dim bw = bw_cb.SelectedItem.ToString()
        Dim profilesku = profile_sku_text.Text.Trim
        Dim prbs = Prbs_check.Checked

        If _Comport_WTM4k.ProfileSet(">", bw, profile, prbs, profilesku) Then
            _loggingO_WTM.AddLine("Set Profile OK")
        End If
    End Sub

    Private Sub mod_set_bt_Click(sender As Object, e As EventArgs) Handles mod_set_bt.Click
        Dim profile = profile_cb.SelectedItem.ToString()
        If _Comport_WTM4k.SetModulation(">", modulation_cb.SelectedItem.ToString(), profile) Then
            _loggingO_WTM.AddLine("Set Modulation OK")
        End If
    End Sub

    Private Sub tx_mute_bt_Click(sender As Object, e As EventArgs) Handles tx_mute_bt.Click
        Dim profile = profile_cb.SelectedItem.ToString()
        Dim state = tx_mute_ckeck.CheckState
        If _Comport_WTM4k.TxMute(">", state, profile) Then
            _loggingO_WTM.AddLine("Tx Mute OK")
        End If
    End Sub

    Private Sub freq_bt_Click(sender As Object, e As EventArgs) Handles freq_bt.Click
        Dim profile = profile_cb.SelectedItem.ToString()
        Dim tx_freq = freq_tx_txb.Text.Trim
        Dim rx_freq = freq_rx_txb.Text.Trim
        Dim bw = bw_freq_cb.SelectedItem.ToString()
        If _Comport_WTM4k.FreqSet_PA(">", tx_freq, rx_freq, bw) Then
            _loggingO_WTM.AddLine("FreqSet OK")
        End If
    End Sub

    Private Sub power_bt_Click(sender As Object, e As EventArgs) Handles power_bt.Click
        Dim profile = profile_cb.SelectedItem.ToString()
        Dim power = power_txb.Text.Trim

        If _Comport_WTM4k.TxPowerSet(">", power, 0, profile) Then
            _loggingO_WTM.AddLine("Power Set OK")
        End If
    End Sub


    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim sbuf = _Comport_WTM4k.GetTxMute(">")
        If sbuf <> "" Then
            _loggingO_WTM.AddLine($"Tx Mute : {sbuf.Trim()}")
        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim sbuf = _Comport_WTM4k.GetPower(">")
        If sbuf <> "" Then
            _loggingO_WTM.AddLine($"Get Power OK : {sbuf.Trim()}")
        End If
    End Sub


    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Dim sbuf = _Comport_WTM4k.GetMaxPower(">", modulation_cb.SelectedItem.ToString(), _Comport_WTM4k.GetStandard(">"))
        If sbuf <> CnsNaN Then
            _loggingO_WTM.AddLine($"Get Power Max OK : {sbuf}")
        End If
    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        Dim sbuf = _Comport_WTM4k.GetStandard(">")
        If sbuf <> "" Then
            _loggingO_WTM.AddLine($"Get Standard OK : {sbuf}")
        End If
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Dim sbuf = _Comport_WTM4k.GetModulation(">")
        If sbuf <> "" Then
            _loggingO_WTM.AddLine($"Get Modulation OK : {sbuf}")
        End If
    End Sub
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim sbuf = _Comport_WTM4k.GetProfileID(">")
        If sbuf <> "" Then
            _loggingO_WTM.AddLine($"Get Profile ID OK : {sbuf.Trim()}")
        End If
    End Sub

#Region "Relay Control"
    Private Sub Set_Relay(sender As Object, e As EventArgs)
        Dim btn As MaterialSwitch = DirectCast(sender, MaterialSwitch)
        Dim iRelay As Integer = Convert.ToInt32(btn.Tag)
        Dim sState As Boolean = btn.Checked

        If Not MaterialSwitch1.Checked Then Return

        ' ✅ สร้าง relay string แล้วใช้ SetRelayState จาก Module_RelayControl
        Dim relayStr = $"RELAY{iRelay}"

        If SetRelayState(relayStr, sState, Class_Arduino, _loggingO_Relay) Then
            _loggingO_Relay.AddLine($"RELAY{iRelay} {If(sState, "ON", "OFF")} OK")
            Relay_LogAllStates(Class_Arduino, _loggingO_Relay)
        Else
            _loggingO_Relay.AddLine($"RELAY{iRelay} {If(sState, "ON", "OFF")} FAIL")
        End If
    End Sub


    Private Sub MaterialButton1_Click(sender As Object, e As EventArgs) Handles MaterialButton1.Click
        If MaterialSwitch1.Checked = True Then

            For iRelay = 1 To 8
                If Class_Arduino.RelayWrite($"{iRelay}", True) Then
                    _loggingO_Relay.AddLine($"{iRelay} {If(True, "ON", "OFF")} OK")
                    Dim result = Class_Arduino.RelayRead($"{iRelay}")
                    Dim states = result.Dict
                    Dim raw = result.Values

                    If states IsNot Nothing Then
                        For Each kv In states
                            _loggingO_Relay.AddLine($"Relay {kv.Key} = {(If(kv.Value, "ON", "OFF"))}")
                        Next
                    End If
                    If raw <> "" Then
                        _loggingO_Relay.AddLine($"{raw}")
                    End If
                Else
                    _loggingO_Relay.AddLine($"{iRelay} {If(True, "ON", "OFF")} FAIL")
                End If

                If Class_Arduino.RelayWrite($"{iRelay}", False) Then
                    _loggingO_Relay.AddLine($"{iRelay} {If(False, "ON", "OFF")} OK")
                    Dim result = Class_Arduino.RelayRead($"{iRelay}")
                    Dim states = result.Dict
                    Dim raw = result.Values

                    If states IsNot Nothing Then
                        For Each kv In states
                            _loggingO_Relay.AddLine($"Relay {kv.Key} = {(If(kv.Value, "ON", "OFF"))}")
                        Next
                    End If

                    If raw <> "" Then
                        _loggingO_Relay.AddLine($"{raw}")
                    End If
                Else
                    _loggingO_Relay.AddLine($"{iRelay} {If(False, "ON", "OFF")} FAIL")
                End If


            Next
        End If

    End Sub

    Private Sub MaterialButton2_Click(sender As Object, e As EventArgs) Handles MaterialButton2.Click
        Dim sList As New List(Of String)
        sList.Add("1,2,3,4,5,6,7,8")
        sList.Add("1,2,3,4,5,6,7")
        sList.Add("5,6,7,8")
        sList.Add("1,2,3,4")

        For Each list In sList
            If Class_Arduino.RelayWrite($"{list}", True) Then
                _loggingO_Relay.AddLine($"{list} {If(True, "ON", "OFF")} OK")
                Dim result = Class_Arduino.RelayRead($"{list}")
                Dim states = result.Dict
                Dim raw = result.Values

                If states IsNot Nothing Then
                    For Each kv In states
                        _loggingO_Relay.AddLine($"Relay {kv.Key} = {(If(kv.Value, "ON", "OFF"))}")
                    Next
                End If


                If raw <> "" Then
                    _loggingO_Relay.AddLine($"{raw}")
                End If
            Else
                _loggingO_Relay.AddLine($"{list} {If(True, "ON", "OFF")} FAIL")
            End If

            If Class_Arduino.RelayWrite($"{list}", False) Then
                _loggingO_Relay.AddLine($"{list} {If(False, "ON", "OFF")} OK")
                Dim result = Class_Arduino.RelayRead($"{list}")
                Dim states = result.Dict
                Dim raw = result.Values

                If states IsNot Nothing Then
                    For Each kv In states
                        _loggingO_Relay.AddLine($"Relay {kv.Key} = {(If(kv.Value, "ON", "OFF"))}")
                    Next
                End If


                If raw <> "" Then
                    _loggingO_Relay.AddLine($"{raw}")
                End If
            Else
                _loggingO_Relay.AddLine($"{list} {If(False, "ON", "OFF")} FAIL")
            End If

        Next
    End Sub

    Private Sub relay_vna_state_bt_Click(sender As Object, e As EventArgs) Handles relay_vna_state_bt.Click
        _loggingO_Relay.AddLine("Setting VNA State...")

        If Relay_ApplyVNAState(Class_Arduino, _loggingO_Relay) Then
            _loggingO_Relay.AddLine("✓ VNA State applied")

            ' อ่านกลับตรวจสอบ
            Relay_LogAllStates(Class_Arduino, _loggingO_Relay)
        Else
            _loggingO_Relay.AddLine("✗ Failed to apply VNA State")
        End If
    End Sub


    Private Sub relay_all_clear_bt_Click(sender As Object, e As EventArgs) Handles relay_all_clear_bt.Click
        _loggingO_Relay.AddLine("Relay All clear...")


        If Relay_AllOff(Class_Arduino, _loggingO_Relay) Then
            _loggingO_Relay.AddLine("✓ Relay all clear")

            ' อ่านกลับตรวจสอบ
            Relay_LogAllStates(Class_Arduino, _loggingO_Relay)
        Else
            _loggingO_Relay.AddLine("✗ Failed to relay all clear")
        End If

    End Sub

    Private Sub MaterialTabSelector1_Click(sender As Object, e As EventArgs) Handles MaterialTabSelector1.Click

    End Sub

    Private Sub MaterialSwitch1_CheckedChanged(sender As Object, e As EventArgs) Handles MaterialSwitch1.CheckedChanged
        If MaterialSwitch1.Checked = True Then
            If (Class_Arduino.Open(MaterialSwitch1.Text) = False) Then
                _loggingO_Relay.AddLine("Open Arduino Comport Error !!!")



                Return
            Else
                _loggingO_Relay.AddLine("Initial Arduino Comport Success")


            End If
        Else
            Class_Arduino.Close()
        End If
    End Sub

    Private Sub relay_1_sw_CheckedChanged(sender As Object, e As EventArgs) Handles relay_1_sw.CheckedChanged

    End Sub

    Private Sub MaterialButton3_Click(sender As Object, e As EventArgs) Handles MaterialButton3.Click
        relay_rtb.Text = ""
    End Sub


    Private Sub MaterialButton4_Click(sender As Object, e As EventArgs) Handles MaterialButton4.Click
        _loggingO_Relay.AddLine("--- VNA State Apply ---")

        ' อ่าน state ก่อน set
        _loggingO_Relay.AddLine("Before:")
        Relay_LogAllStates(Class_Arduino, _loggingO_Relay)

        ' Apply VNA state จาก INI
        If Not Relay_ApplyVNAState(Class_Arduino, _loggingO_Relay) Then
            _loggingO_Relay.AddLine("✗ Failed to apply VNA State")
            Return
        End If

        ' อ่านกลับหลัง set
        _loggingO_Relay.AddLine("After:")
        Relay_LogAllStates(Class_Arduino, _loggingO_Relay)

        _loggingO_Relay.AddLine("✓ VNA State applied successfully")
    End Sub

    Private Sub MaterialButton5_Click(sender As Object, e As EventArgs) Handles MaterialButton5.Click
        _loggingO_Relay.AddLine("--- PORT2 PM State Apply ---")

        _loggingO_Relay.AddLine("Before:")
        Relay_LogAllStates(Class_Arduino, _loggingO_Relay)

        If Not Relay_ApplyPort2PMState(Class_Arduino, _loggingO_Relay) Then
            _loggingO_Relay.AddLine("✗ Failed to apply PORT2 PM State")
            Return
        End If

        _loggingO_Relay.AddLine("After:")
        Relay_LogAllStates(Class_Arduino, _loggingO_Relay)

        _loggingO_Relay.AddLine("✓ PORT2 PM State applied successfully")
    End Sub


    Private Sub MaterialButton6_Click(sender As Object, e As EventArgs) Handles MaterialButton6.Click
        _loggingO_Relay.AddLine("--- COUPLER PM State Apply ---")

        _loggingO_Relay.AddLine("Before:")
        Relay_LogAllStates(Class_Arduino, _loggingO_Relay)

        If Not Relay_ApplyCouplerPMState(Class_Arduino, _loggingO_Relay) Then
            _loggingO_Relay.AddLine("✗ Failed to apply COUPLER PM State")
            Return
        End If

        _loggingO_Relay.AddLine("After:")
        Relay_LogAllStates(Class_Arduino, _loggingO_Relay)

        _loggingO_Relay.AddLine("✓ COUPLER PM State applied successfully")
    End Sub


#End Region

#Region "PS ODP8354"
    Private Sub Read_VI_All_Click(sender As Object, e As EventArgs) Handles Read_VI_All.Click
        Dim sVolt_CH1 = ""
        Dim sVolt_CH2 = ""
        Dim sVolt_CH3 = ""
        Dim sVolt_CH4 = ""
        If Not Class_Power_Supply_ODP8354_Measure_Channel_Volt_All(sVolt_CH1, sVolt_CH2, sVolt_CH3, sVolt_CH4, _loggingO_PS_ODP8354) Then
            _loggingO_PS_ODP8354.AddLine("PS_ODP8354 Measure Channel Volt All Fail")
        End If

        Dim sCurr_CH1 = ""
        Dim sCurr_CH2 = ""
        Dim sCurr_CH3 = ""
        Dim sCurr_CH4 = ""
        If Not Class_Power_Supply_ODP8354_Measure_Channel_Current_All(sCurr_CH1, sCurr_CH2, sCurr_CH3, sCurr_CH4, _loggingO_PS_ODP8354) Then
            _loggingO_PS_ODP8354.AddLine("PS_ODP8354 Measure Channel Current All Fail")
        End If
        _loggingO_PS_ODP8354.AddLine($"PS_ODP8354 Measure Channel Volt All : CH1={sVolt_CH1} V,{sCurr_CH1} A")
        _loggingO_PS_ODP8354.AddLine($"PS_ODP8354 Measure Channel Volt All : CH2={sVolt_CH2} V,{sCurr_CH2} A")
        _loggingO_PS_ODP8354.AddLine($"PS_ODP8354 Measure Channel Volt All : CH3={sVolt_CH3} V,{sCurr_CH3} A")
        _loggingO_PS_ODP8354.AddLine($"PS_ODP8354 Measure Channel Volt All : CH4={sVolt_CH4} V,{sCurr_CH4} A")





    End Sub

    Private Sub MaterialSwitch2_CheckedChanged(sender As Object, e As EventArgs) Handles MaterialSwitch2.CheckedChanged
        If MaterialSwitch2.Checked = True Then

            If (Class_Power_Supply_ODP8354_Open(_loggingO_PS_ODP8354) = False) Then
                _loggingO_PS_ODP8354.AddLine("Open PS_ODP8354 Comport Error !!!")

            Else
                _loggingO_PS_ODP8354.AddLine("Initial PS_ODP8354 Comport Success")


            End If
        Else
            Class_Power_Supply_ODP8354_Close()
        End If
    End Sub

    Private Sub OUTPUT_Bt_CheckedChanged(sender As Object, e As EventArgs) Handles OUTPUT_Bt.CheckedChanged
        Dim mess = ""
        If OUTPUT_Bt.Checked = True Then
            If Not Class_Power_Supply_ODP8354_Set_Output("CH1", True, _loggingO_PS_ODP8354) Then
                _loggingO_PS_ODP8354.AddLine("PS_ODP8354 Set Output CH1 ON Fail")
            Else
                _loggingO_PS_ODP8354.AddLine("PS_ODP8354 Set Output CH1 ON Success")
            End If
        Else
            If Not Class_Power_Supply_ODP8354_Set_Output("CH1", False, _loggingO_PS_ODP8354) Then
                _loggingO_PS_ODP8354.AddLine("PS_ODP8354 Set Output CH1 ON Fail")
            Else
                _loggingO_PS_ODP8354.AddLine("PS_ODP8354 Set Output CH1 ON Success")
            End If
        End If
    End Sub

    Private Sub OUTPUT_Ch2_Bt_CheckedChanged(sender As Object, e As EventArgs) Handles OUTPUT_Ch2_Bt.CheckedChanged
        Dim mess = ""
        If OUTPUT_Ch2_Bt.Checked = True Then
            If Not Class_Power_Supply_ODP8354_Set_Output("CH2", True, _loggingO_PS_ODP8354) Then
                _loggingO_PS_ODP8354.AddLine("PS_ODP8354 Set Output CH2 ON Fail")
            Else
                _loggingO_PS_ODP8354.AddLine("PS_ODP8354 Set Output CH2 ON Success")
            End If
        Else
            If Not Class_Power_Supply_ODP8354_Set_Output("CH2", False, _loggingO_PS_ODP8354) Then
                _loggingO_PS_ODP8354.AddLine("PS_ODP8354 Set Output CH2 ON Fail")
            Else
                _loggingO_PS_ODP8354.AddLine("PS_ODP8354 Set Output CH2 ON Success")
            End If
        End If
    End Sub

    Private Sub OUTPUT_Ch3_Bt_CheckedChanged(sender As Object, e As EventArgs) Handles OUTPUT_Ch3_Bt.CheckedChanged
        Dim mess = ""
        If OUTPUT_Ch3_Bt.Checked = True Then
            If Not Class_Power_Supply_ODP8354_Set_Output("CH3", True, _loggingO_PS_ODP8354) Then
                _loggingO_PS_ODP8354.AddLine("PS_ODP8354 Set Output Ch3 ON Fail")
            Else
                _loggingO_PS_ODP8354.AddLine("PS_ODP8354 Set Output Ch3 ON Success")
            End If
        Else
            If Not Class_Power_Supply_ODP8354_Set_Output("CH3", False, _loggingO_PS_ODP8354) Then
                _loggingO_PS_ODP8354.AddLine("PS_ODP8354 Set Output Ch3 ON Fail")
            Else
                _loggingO_PS_ODP8354.AddLine("PS_ODP8354 Set Output Ch3 ON Success")
            End If
        End If
    End Sub

    Private Sub OUTPUT_Ch4_Bt_CheckedChanged(sender As Object, e As EventArgs) Handles OUTPUT_Ch4_Bt.CheckedChanged
        Dim mess = ""
        If OUTPUT_Ch4_Bt.Checked = True Then
            If Not Class_Power_Supply_ODP8354_Set_Output("CH4", True, _loggingO_PS_ODP8354) Then
                _loggingO_PS_ODP8354.AddLine("PS_ODP8354 Set Output Ch4 ON Fail")
            Else
                _loggingO_PS_ODP8354.AddLine("PS_ODP8354 Set Output Ch4 ON Success")
            End If
        Else
            If Not Class_Power_Supply_ODP8354_Set_Output("CH4", False, _loggingO_PS_ODP8354) Then
                _loggingO_PS_ODP8354.AddLine("PS_ODP8354 Set Output Ch4 ON Fail")
            Else
                _loggingO_PS_ODP8354.AddLine("PS_ODP8354 Set Output Ch4 ON Success")
            End If
        End If
    End Sub

    Private Sub Set_CH1_V_I_Bt_Click(sender As Object, e As EventArgs) Handles Set_CH1_V_I_Bt.Click
        Dim voltage As String = CH1_Voltage_txb.Text.Trim
        Dim voltage_Limit As String = CH1_Voltage_Limit_txb.Text.Trim
        Dim current As String = CH1_Current_txb.Text.Trim
        Dim current_Limit As String = CH1_Current_Limit_txb.Text.Trim

        If Not Class_Power_Supply_ODP8354_APPLY("1", voltage, current, _loggingO_PS_ODP8354) Then
            _loggingO_PS_ODP8354.Warning("Set CH1 Voltage and Current Fail")
        Else
            If Not Class_Power_Supply_ODP8354_Protection("1", voltage_Limit, current_Limit, _loggingO_PS_ODP8354) Then
                _loggingO_PS_ODP8354.Warning("Set CH1 Voltage Limit and Current Fail Limit")
            End If
        End If

    End Sub

    Private Sub Set_CH2_V_I_Bt_Click(sender As Object, e As EventArgs) Handles Set_CH2_V_I_Bt.Click
        Dim voltage As String = CH2_Voltage_txb.Text.Trim
        Dim voltage_Limit As String = CH2_Voltage_Limit_txb.Text.Trim
        Dim current As String = CH2_Current_txb.Text.Trim
        Dim current_Limit As String = CH2_Current_Limit_txb.Text.Trim

        If Not Class_Power_Supply_ODP8354_APPLY("2", voltage, current, _loggingO_PS_ODP8354) Then
            _loggingO_PS_ODP8354.Warning("Set CH2 Voltage and Current Fail")
        Else
            If Not Class_Power_Supply_ODP8354_Protection("2", voltage_Limit, current_Limit, _loggingO_PS_ODP8354) Then
                _loggingO_PS_ODP8354.Warning("Set CH2 Voltage Limit and Current Fail Limit")
            End If
        End If

    End Sub

    Private Sub Set_CH3_V_I_Bt_Click(sender As Object, e As EventArgs) Handles Set_CH3_V_I_Bt.Click
        Dim voltage As String = CH3_Voltage_txb.Text.Trim
        Dim voltage_Limit As String = CH3_Voltage_Limit_txb.Text.Trim
        Dim current As String = CH3_Current_txb.Text.Trim
        Dim current_Limit As String = CH3_Current_Limit_txb.Text.Trim

        If Not Class_Power_Supply_ODP8354_APPLY("3", voltage, current, _loggingO_PS_ODP8354) Then
            _loggingO_PS_ODP8354.Warning("Set CH3 Voltage and Current Fail")
        Else
            If Not Class_Power_Supply_ODP8354_Protection("3", voltage_Limit, current_Limit, _loggingO_PS_ODP8354) Then
                _loggingO_PS_ODP8354.Warning("Set CH3 Voltage Limit and Current Fail Limit")
            End If
        End If

    End Sub

    Private Sub Set_CH4_V_I_Bt_Click(sender As Object, e As EventArgs) Handles Set_CH4_V_I_Bt.Click
        Dim voltage As String = CH4_Voltage_txb.Text.Trim
        Dim voltage_Limit As String = CH4_Voltage_Limit_txb.Text.Trim
        Dim current As String = CH4_Current_txb.Text.Trim
        Dim current_Limit As String = CH4_Current_Limit_txb.Text.Trim

        If Not Class_Power_Supply_ODP8354_APPLY("4", voltage, current, _loggingO_PS_ODP8354) Then
            _loggingO_PS_ODP8354.Warning("Set CH4 Voltage and Current Fail")
        Else
            If Not Class_Power_Supply_ODP8354_Protection("4", voltage_Limit, current_Limit, _loggingO_PS_ODP8354) Then
                _loggingO_PS_ODP8354.Warning("Set CH4 Voltage Limit and Current Fail Limit")
            End If
        End If

    End Sub

    Private Sub Read_CH1_V_I_Bt_Click(sender As Object, e As EventArgs) Handles Read_CH1_V_I_Bt.Click
        Dim v = Class_Power_Supply_ODP8354.Command_Meas_Voltage_CH("1")

        If Class_Power_Supply_ODP8354.Data_Variables.Error Then
            _loggingO_PS_ODP8354.AddLine($"Read CH1 Voltage Fail {Class_Power_Supply_ODP8354.Data_Variables.Error_MSG}")
            Return
        End If
        Dim i = Class_Power_Supply_ODP8354.Command_Meas_Current_CH("1")
        If Class_Power_Supply_ODP8354.Data_Variables.Error Then
            _loggingO_PS_ODP8354.AddLine($"Read CH1 Current Fail {Class_Power_Supply_ODP8354.Data_Variables.Error_MSG}")
            Return
        End If
        _loggingO_PS_ODP8354.AddLine($"CH1 Voltage = {v.Trim} V , Current = {i.Trim} A")
    End Sub

    Private Sub Read_CH2_V_I_Bt_Click(sender As Object, e As EventArgs) Handles Read_CH2_V_I_Bt.Click
        Dim v = Class_Power_Supply_ODP8354.Command_Meas_Voltage_CH("2")

        If Class_Power_Supply_ODP8354.Data_Variables.Error Then
            _loggingO_PS_ODP8354.AddLine($"Read CH2 Voltage Fail {Class_Power_Supply_ODP8354.Data_Variables.Error_MSG}")
            Return
        End If
        Dim i = Class_Power_Supply_ODP8354.Command_Meas_Current_CH("2")
        If Class_Power_Supply_ODP8354.Data_Variables.Error Then
            _loggingO_PS_ODP8354.AddLine($"Read CH2 Current Fail {Class_Power_Supply_ODP8354.Data_Variables.Error_MSG}")
            Return
        End If
        _loggingO_PS_ODP8354.AddLine($"CH2 Voltage = {v.Trim} V , Current = {i.Trim} A")
    End Sub

    Private Sub Read_CH3_V_I_Bt_Click(sender As Object, e As EventArgs) Handles Read_CH3_V_I_Bt.Click
        Dim v = Class_Power_Supply_ODP8354.Command_Meas_Voltage_CH("3")

        If Class_Power_Supply_ODP8354.Data_Variables.Error Then
            _loggingO_PS_ODP8354.AddLine($"Read CH3 Voltage Fail {Class_Power_Supply_ODP8354.Data_Variables.Error_MSG}")
            Return
        End If
        Dim i = Class_Power_Supply_ODP8354.Command_Meas_Current_CH("3")
        If Class_Power_Supply_ODP8354.Data_Variables.Error Then
            _loggingO_PS_ODP8354.AddLine($"Read CH3 Current Fail {Class_Power_Supply_ODP8354.Data_Variables.Error_MSG}")
            Return
        End If
        _loggingO_PS_ODP8354.AddLine($"CH3 Voltage = {v.Trim} V , Current = {i.Trim} A")
    End Sub

    Private Sub Read_CH4_V_I_Bt_Click(sender As Object, e As EventArgs) Handles Read_CH4_V_I_Bt.Click
        Dim v = Class_Power_Supply_ODP8354.Command_Meas_Voltage_CH("4")

        If Class_Power_Supply_ODP8354.Data_Variables.Error Then
            _loggingO_PS_ODP8354.AddLine($"Read CH4 Voltage Fail {Class_Power_Supply_ODP8354.Data_Variables.Error_MSG}")
            Return
        End If
        Dim i = Class_Power_Supply_ODP8354.Command_Meas_Current_CH("4")
        If Class_Power_Supply_ODP8354.Data_Variables.Error Then
            _loggingO_PS_ODP8354.AddLine($"Read CH4 Current Fail {Class_Power_Supply_ODP8354.Data_Variables.Error_MSG}")
            Return
        End If
        _loggingO_PS_ODP8354.AddLine($"CH4 Voltage = {v.Trim} V , Current = {i.Trim} A")
    End Sub
#End Region



#Region "BoontonRTP5000"
    Private Sub boonton_init_bt_Click(sender As Object, e As EventArgs) Handles boonton_init_bt.Click
        BoontonRTP5000.devicehandle = 0
        Try
            If boonton_resource_cb.SelectedItem Is Nothing Then
                Throw New Exception("No Boonton resource selected")
            End If
            Dim rc = BoontonRTP5000.PwrSnsr_init(boonton_resource_cb.SelectedItem.ToString(), BoontonRTP5000.devicehandle)
            BoontonRTP5000.CheckResultCode(rc, $"PwrSnsr_init device id = {BoontonRTP5000.devicehandle}")

            rc = BoontonRTP5000.PwrSnsr_SetEnabled(BoontonRTP5000.devicehandle, "CH1", 1)
            BoontonRTP5000.CheckResultCode(rc, $"Setting channel 1 to enabled")

            rc = BoontonRTP5000.PwrSnsr_SetBandwidth(BoontonRTP5000.devicehandle, "CH1", Boonton5000.PwrSnsrBandwidthEnum.PwrSnsrBandwidthHigh)
            BoontonRTP5000.CheckResultCode(rc, $"Setting bandwidth channel 1 to HIGH")
            Dim bandwidth As Boonton5000.PwrSnsrBandwidthEnum
            rc = BoontonRTP5000.PwrSnsr_GetBandwidth(BoontonRTP5000.devicehandle, "CH1", bandwidth)

            BoontonRTP5000.CheckResultCode(rc, $"Read bandwidth channel 1")
            _loggingO_Boonton.AddLine($"Bandwidth for channel 1 is {bandwidth.ToString()}")

            rc = BoontonRTP5000.PwrSnsr_SetUnits(BoontonRTP5000.devicehandle, "CH1", Boonton5000.PwrSnsrUnitsEnum.PwrSnsrUnitsdBm)
            BoontonRTP5000.CheckResultCode(rc, $"Setting channel 1 unit to DBM")

            rc = BoontonRTP5000.PwrSnsr_SetAverage(BoontonRTP5000.devicehandle, "CH1", 128)
            BoontonRTP5000.CheckResultCode(rc, $"Setting averaging samples for channel 1 to 128")

            Dim state As Boonton5000.PwrSnsrFilterStateEnum
            rc = BoontonRTP5000.PwrSnsr_GetFilterState(BoontonRTP5000.devicehandle, "CH1", state)
            BoontonRTP5000.CheckResultCode(rc, $"Read filter state AUTO for channel 1")
            _loggingO_Boonton.AddLine($"Filter state for channel 1 is {state.ToString()}")
            Dim filter_time As Single
            rc = BoontonRTP5000.PwrSnsr_GetFilterTime(BoontonRTP5000.devicehandle, "CH1", filter_time)
            BoontonRTP5000.CheckResultCode(rc, $"Read filter time for channel 1")
            _loggingO_Boonton.AddLine($"Filter time for channel 1 is {filter_time} seconds")

            rc = BoontonRTP5000.PwrSnsr_SetTermAction(BoontonRTP5000.devicehandle, "CH1", Boonton5000.PwrSnsrTermActionEnum.PwrSnsrTermActionStop)
            BoontonRTP5000.CheckResultCode(rc, $"Setting termination action on channel 1 to STOP")

            rc = BoontonRTP5000.PwrSnsr_SetTermTime(BoontonRTP5000.devicehandle, "CH1", 3)
            BoontonRTP5000.CheckResultCode(rc, $"Setting termination time on channel 1 to 3 seconds")

            rc = BoontonRTP5000.PwrSnsr_SetTermCount(BoontonRTP5000.devicehandle, "CH1", 4096.0)
            BoontonRTP5000.CheckResultCode(rc, $"Setting termination count on channel 1 to 4096 seconds")

            rc = BoontonRTP5000.PwrSnsr_SetGating(BoontonRTP5000.devicehandle, "CH1", Boonton5000.PwrSnsrStatGatingEnum.PwrSnsrStatGatingFreeRun)
            BoontonRTP5000.CheckResultCode(rc, $"Setting gating on channel 1 to FREE RUN")

            rc = BoontonRTP5000.PwrSnsr_SetInitiateContinuous(BoontonRTP5000.devicehandle, 1)
            BoontonRTP5000.CheckResultCode(rc, $"Setting initiate to CONTINUOUS")

            Dim hz As Single = 6.0F * 1_000_000_000.0F
            ' ตั้งความถี่ 5.9 GHz
            rc = BoontonRTP5000.PwrSnsr_SetFrequency(BoontonRTP5000.devicehandle, "CH1", hz)
            BoontonRTP5000.CheckResultCode(rc, $"Setting channel {"CH1"} frequency to {hz} Hz")

            ' ... ใช้งาน ...
        Catch ex As Exception
            _loggingO_Boonton.AddLine("Error initializing BoontonRTP5000: " & ex.Message)

        Finally
            If BoontonRTP5000.devicehandle = 0 Then
                Dim rcClose = BoontonRTP5000.PwrSnsr_close(BoontonRTP5000.devicehandle)
                ' ปกติไม่ throw ตอนปิดเพื่อไม่บัง error แรก
            End If
        End Try
    End Sub
    Private Sub boonton_read_CWarray_bt_Click(sender As Object, e As EventArgs) Handles boonton_read_CWarray_bt.Click
        Try
            If BoontonRTP5000.devicehandle = 0 Then Throw New Exception("Device not initialized. Please initialize first.")

            Dim vi As Integer = BoontonRTP5000.devicehandle
            Dim channel As String = "CH1"

            Dim ret As Integer
            Dim hz As Single = 6.0F * 1_000_000_000.0F
            ' ตั้งความถี่ 6.0 GHz
            ret = BoontonRTP5000.PwrSnsr_SetFrequency(vi, channel, hz)
            BoontonRTP5000.CheckResultCode(ret, $"Setting channel {channel} frequency to {hz} Hz")

            Const measurementCount As Integer = 5
            Const tolerance As Single = 0.1F
            Dim stable As Boolean = False
            Dim measurements As New List(Of Single)
            Dim iTimeout As Integer = 1

            Do
                measurements.Clear()
                For i As Integer = 1 To measurementCount
                    _loggingO_Boonton.AddLine($"Reading CW array for {channel}")

                    Dim peakAverage As Single = 0
                    Dim peakAverageValid As PwrSnsrCondCodeEnum
                    Dim peakMax As Single = 0
                    Dim peakMaxValid As PwrSnsrCondCodeEnum
                    Dim peakMin As Single = 0
                    Dim peakMinValid As PwrSnsrCondCodeEnum
                    Dim peakToAvgRatio As Single = 0
                    Dim peakToAvgRatioValid As PwrSnsrCondCodeEnum

                    ret = BoontonRTP5000.PwrSnsr_ReadCWArray(vi, channel,
                peakAverage, peakAverageValid,
                peakMax, peakMaxValid,
                peakMin, peakMinValid,
                peakToAvgRatio, peakToAvgRatioValid)

                    BoontonRTP5000.CheckResultCode(ret, "PwrSnsr_ReadCWArray")

                    _loggingO_Boonton.AddLine(
                $"Read CW array for {channel}: " &
                $"CWArray(peak_average={peakAverage}, peak_average_valid='{peakAverageValid}', " &
                $"peak_max={peakMax}, peak_max_valid='{peakMaxValid}', " &
                $"peak_min={peakMin}, peak_min_valid='{peakMinValid}', " &
                $"peak_to_avg_ratio={peakToAvgRatio}, peak_to_avg_ratio_valid='{peakToAvgRatioValid}')")

                    measurements.Add(peakAverage)

                    _loggingO_Boonton.AddLine($"Read current value: {peakAverage}")

                    Dim listStr As String = "[" & String.Join(", ", measurements) & "]"
                    _loggingO_Boonton.AddLine($"List of computed real power measurement till now: {listStr}")

                    If i < measurementCount Then Threading.Thread.Sleep(1000)
                Next

                Dim maxVal As Single = measurements.Max()
                Dim minVal As Single = measurements.Min()

                _loggingO_Boonton.AddLine($"Min last measurements: {minVal}, Max last measurements: {maxVal}")

                If (maxVal - minVal) <= tolerance Then
                    stable = True
                    _loggingO_Boonton.AddLine($"Measurement stable within tolerance {tolerance}. Values: [{String.Join(", ", measurements)}]")
                Else
                    stable = False
                    _loggingO_Boonton.AddLine($"Measurement NOT stable within tolerance {tolerance}. Values: [{String.Join(", ", measurements)}]. Reading again...")
                End If

                If iTimeout > 5 And Not stable Then
                    Throw New Exception($"Measurement not stable within tolerance {tolerance} after {iTimeout - 1} attempts.")
                End If

                iTimeout += 1
            Loop While Not stable

            If stable Then
                Dim peakAverage As Single = 0
                Dim peakAverageValid As PwrSnsrCondCodeEnum
                Dim peakMax As Single = 0
                Dim peakMaxValid As PwrSnsrCondCodeEnum
                Dim peakMin As Single = 0
                Dim peakMinValid As PwrSnsrCondCodeEnum
                Dim peakToAvgRatio As Single = 0
                Dim peakToAvgRatioValid As PwrSnsrCondCodeEnum

                ret = BoontonRTP5000.PwrSnsr_ReadCWArray(vi, channel,
                peakAverage, peakAverageValid,
                peakMax, peakMaxValid,
                peakMin, peakMinValid,
                peakToAvgRatio, peakToAvgRatioValid)

                BoontonRTP5000.CheckResultCode(ret, "PwrSnsr_ReadCWArray")

                _loggingO_Boonton.AddLine(
                $"Read CW array for {channel}: " &
                $"CWArray(peak_average={peakAverage}, peak_average_valid='{peakAverageValid}', " &
                $"peak_max={peakMax}, peak_max_valid='{peakMaxValid}', " &
                $"peak_min={peakMin}, peak_min_valid='{peakMinValid}', " &
                $"peak_to_avg_ratio={peakToAvgRatio}, peak_to_avg_ratio_valid='{peakToAvgRatioValid}')")
            End If

        Catch ex As Exception
            _loggingO_Boonton.AddLine("Error initializing BoontonRTP5000: " & ex.Message)

        End Try
    End Sub








#End Region



#Region "VNA"
    Private Sub init_VNA_BT_Click(sender As Object, e As EventArgs) Handles init_VNA_BT.Click
        Dim iRetry = 1
RetryTest:
        Try
            Dim l = Initial_VNA(_loggingO_VNA)

            If l.Result = False Then
                ThrowIfFalse(False, $"VNA Open Failed", "", _loggingO_VNA)

            Else
                ThrowIfFalse(True, "", $"VNA Open Success", _loggingO_VNA)

                ' ✅ Get VNA Information
                Dim iRetry_Get_Info_VNA = 1

Retry_VNA:

                If Class_VNA_Get_Information(_loggingO_VNA) = False Then
                    _loggingO_VNA.AddLine("Warning: Could not get VNA information")


                    If iRetry_Get_Info_VNA <= 3 Then
                        _loggingO_VNA.AddLine($"Retrying to get VNA information... Attempt {iRetry_Get_Info_VNA}/3")
                        iRetry_Get_Info_VNA += 1
                        GoTo Retry_VNA
                    Else
                        _loggingO_VNA.AddLine("Failed to get VNA information after 3 retries.")
                    End If
                End If
            End If
        Catch ex As Exception
            _loggingO_VNA.AddLine($"ERROR -> {ex.Message}")
            If iRetry > 3 Then

            Else
                _loggingO_VNA.AddLine($"Retrying Pre-Test... Attempt {iRetry + 1}/3")
                iRetry += 1
                GoTo RetryTest
            End If
        End Try

    End Sub

    Private Sub write_cmd_bt_Click(sender As Object, e As EventArgs) Handles write_cmd_bt.Click
        Dim cmd = cmd_vna_txb.Text.Trim()

        If Class_VNA_Execute(cmd, _loggingO_VNA) = False Then
            _loggingO_VNA.AddLine("Warning: Could not write command to VNA")
        End If
    End Sub

    Private Sub send_read_vna_bt_Click(sender As Object, e As EventArgs) Handles send_read_vna_bt.Click
        Dim cmd = cmd_vna_txb.Text.Trim()
        Dim sResult = ""
        If Class_VNA_Query(cmd, sResult, _loggingO_VNA) = False Then
            _loggingO_VNA.AddLine("Warning: Could not read response from VNA")
        Else
            _loggingO_VNA.AddLine($"Response: {sResult}")
        End If
    End Sub









#End Region


#Region "2612B"
#Region "Button Source CHA"
    Private Sub chA_source_meter_set_btn_Click(sender As Object, e As EventArgs) Handles chA_source_meter_set_btn.Click

        Dim dCurrentLimit As Double
        Dim dCurrent As Double


        Dim bautoRang As Boolean = chA_auto_range_checkbox.Checked
        Dim dVotlage As Double = Val(chA_Volt_txt.Text)
        Dim dVotlagelimit As Double = Val(chA_Limit_Volt_txt.Text)

        Dim rawLimit As Double
        Dim rawCurrent As Double

        If Not Double.TryParse(chA_Limit_Current_txt.Text, rawLimit) Then rawLimit = 0
        If Not Double.TryParse(chA_Current_txt.Text, rawCurrent) Then rawCurrent = 0

        Select Case chA_current_unit_cb.Text.Trim()
            Case "A"
                dCurrentLimit = rawLimit
                dCurrent = rawCurrent
            Case "mA"
                dCurrentLimit = rawLimit / 1000
                dCurrent = rawCurrent / 1000
            Case "uA"
                dCurrentLimit = rawLimit / 1000000
                dCurrent = rawCurrent / 1000000
            Case Else
                ' กรณีหน่วยไม่ถูกต้อง
                dCurrentLimit = 0
                dCurrent = 0
        End Select



        'Class_System_Source_2612B.Command_Set_SMU_Mode("A", True)



        'Class_System_Source_2612B.Command_Set_Volt_Current_Limit("A", dVotlage, dVotlagelimit, dCurrent, dCurrentLimit)

        'Class_System_Source_2612B.Command_Auto_Rang("A", bautoRang)
        'Class_System_Source_2612B.Command_Display_Measurement("A", "I")
        'Delay_mSec(100)
        'Class_System_Source_2612B.Command_Abort()
        Dim slog As New StringBuilder
        If Set_Source_Supply("A", dVotlage, dVotlagelimit, dCurrent, dCurrentLimit, "I", _loggingO_PS) = False Then
            _loggingO_PS.AddLine(slog.ToString)
        End If

        Delay_mSec(100)
        Class_System_Source_2612B.Command_Abort()

    End Sub


    Private Sub chA_source_meter_measure_btn_Click(sender As Object, e As EventArgs) Handles chA_source_meter_measure_btn.Click


        Class_System_Source_2612B.Command_Display_Measurement("A", chA_source_meter_measure_cb.Text)
        Class_System_Source_2612B.Command_Display_Show_Limit("X")
        Delay_mSec(100)
        Class_System_Source_2612B.Command_Abort()


    End Sub

    Private Sub chA_source_meter_output_btn_Click(sender As Object, e As EventArgs) Handles chA_source_meter_output_btn.Click


        If chA_source_meter_output_btn.Text = "Turn ON" Then
            ' สั่งให้เปิด
            Class_System_Source_2612B.Command_Output_Enable_Disable("A", True)
            chA_source_meter_output_btn.Text = "Turn OFF" ' กดครั้งหน้า = ปิด
        Else
            ' สั่งให้ปิด
            Class_System_Source_2612B.Command_Output_Enable_Disable("A", False)
            chA_source_meter_output_btn.Text = "Turn ON" ' กดครั้งหน้า = เปิด
        End If

        ' คำสั่งเพิ่มเติม
        Class_System_Source_2612B.Command_UnLock_Front_Panel()
        Delay_mSec(100)
        Class_System_Source_2612B.Command_Abort()
    End Sub

    Private Sub chA_source_meter_get_VI_btn_Click(sender As Object, e As EventArgs) Handles chA_source_meter_get_VI_btn.Click


        Dim sBuf_A As String = ""

        Class_System_Source_2612B.Command_Display_Measurement("A", "I")

        'sBuf_A = Source_Meter_2612B.Command_Get_Current("A", 1)
        sBuf_A = Class_System_Source_2612B.Command_Get_Voltage_Current("A", 1)

        _loggingO_PS.AddLine(" ----" & Now.ToString(Class_tools_T.Date_Formats_Print) & " ----")
        _loggingO_PS.AddLine("CHA=" & sBuf_A)


    End Sub

    Private Sub chA_source_meter_show_limit_btn_Click(sender As Object, e As EventArgs) Handles chA_source_meter_show_limit_btn.Click


        Class_System_Source_2612B.Command_Display_Show_Limit("A")
        Delay_mSec(100)
        Class_System_Source_2612B.Command_Abort()



    End Sub

#End Region

#Region "Button Source CHB"
    Private Sub chB_source_meter_set_btn_Click(sender As Object, e As EventArgs) Handles chB_source_meter_set_btn.Click

        Dim dCurrentLimit As Double
        Dim dCurrent As Double


        Dim bautoRang As Boolean = chB_auto_range_checkbox.Checked
        Dim dVotlage As Double = Val(chB_Volt_txt.Text)
        Dim dVotlagelimit As Double = Val(chB_Limit_Volt_txt.Text)

        Dim rawLimit As Double
        Dim rawCurrent As Double

        If Not Double.TryParse(chB_Limit_Current_txt.Text, rawLimit) Then rawLimit = 0
        If Not Double.TryParse(chB_Current_txt.Text, rawCurrent) Then rawCurrent = 0

        Select Case chB_current_unit_cb.Text.Trim()
            Case "A"
                dCurrentLimit = rawLimit
                dCurrent = rawCurrent
            Case "mA"
                dCurrentLimit = rawLimit / 1000
                dCurrent = rawCurrent / 1000
            Case "uA"
                dCurrentLimit = rawLimit / 1000000
                dCurrent = rawCurrent / 1000000
            Case Else
                ' กรณีหน่วยไม่ถูกต้อง
                dCurrentLimit = 0
                dCurrent = 0
        End Select




        'Class_System_Source_2612B.Command_Set_SMU_Mode("B", True)



        'Class_System_Source_2612B.Command_Set_Volt_Current_Limit("B", dVotlage, dVotlagelimit, dCurrent, dCurrentLimit)
        'Delay_mSec(100)
        'Class_System_Source_2612B.Command_Auto_Rang("B", bautoRang)
        'Class_System_Source_2612B.Command_Display_Measurement("B", "I")
        'Delay_mSec(100)
        'Class_System_Source_2612B.Command_Abort()

        Dim slog As New StringBuilder
        If Set_Source_Supply("B", dVotlage, dVotlagelimit, dCurrent, dCurrentLimit, "I", _loggingO_PS) = False Then
            _loggingO_PS.AddLine(slog.ToString)
        End If

        Delay_mSec(100)
        Class_System_Source_2612B.Command_Abort()



    End Sub


    Private Sub chB_source_meter_measure_btn_Click(sender As Object, e As EventArgs) Handles chB_source_meter_measure_btn.Click


        Class_System_Source_2612B.Command_Display_Measurement("B", chB_source_meter_measure_cb.Text)
        Class_System_Source_2612B.Command_Display_Show_Limit("X")
        Delay_mSec(100)
        Class_System_Source_2612B.Command_Abort()


    End Sub

    Private Sub chB_source_meter_output_btn_Click(sender As Object, e As EventArgs) Handles chB_source_meter_output_btn.Click


        If chB_source_meter_output_btn.Text = "Turn ON" Then
            ' สั่งให้เปิด
            Class_System_Source_2612B.Command_Output_Enable_Disable("B", True)
            chB_source_meter_output_btn.Text = "Turn OFF" ' กดครั้งหน้า = ปิด
        Else
            ' สั่งให้ปิด
            Class_System_Source_2612B.Command_Output_Enable_Disable("B", False)
            chB_source_meter_output_btn.Text = "Turn ON" ' กดครั้งหน้า = เปิด
        End If

        ' คำสั่งเพิ่มเติม
        Class_System_Source_2612B.Command_UnLock_Front_Panel()
        Delay_mSec(100)
        Class_System_Source_2612B.Command_Abort()
    End Sub

    Private Sub chB_source_meter_get_VI_btn_Click(sender As Object, e As EventArgs) Handles chB_source_meter_get_VI_btn.Click


        Dim sBuf_A As String = ""

        Class_System_Source_2612B.Command_Display_Measurement("B", "I")

        'sBuf_A = Source_Meter_2612B.Command_Get_Current("A", 1)
        sBuf_A = Class_System_Source_2612B.Command_Get_Voltage_Current("B", 1)

        _loggingO_PS.AddLine(" ----" & Now.ToString(Class_tools_T.Date_Formats_Print) & " ----")
        _loggingO_PS.AddLine("chB=" & sBuf_A)


    End Sub

    Private Sub chB_source_meter_show_limit_btn_Click(sender As Object, e As EventArgs) Handles chB_source_meter_show_limit_btn.Click


        Class_System_Source_2612B.Command_Display_Show_Limit("B")
        Delay_mSec(100)
        Class_System_Source_2612B.Command_Abort()



    End Sub

    Private Sub ps_odp_send_bt_Click(sender As Object, e As EventArgs) Handles ps_odp_send_bt.Click
        Dim cmd = ps_odp_cmd_txb.Text.Trim()

        If Class_Power_Supply_ODP8354_Execute(cmd, _loggingO_PS_ODP8354) = False Then
            _loggingO_PS_ODP8354.AddLine("Warning: Could not write command to ODP8354")
        End If
    End Sub

    Private Sub ps_odp_read_bt_Click(sender As Object, e As EventArgs) Handles ps_odp_read_bt.Click
        Dim cmd = ps_odp_cmd_txb.Text.Trim()
        Dim sResult = ""
        If Class_Power_Supply_ODP8354_Query(cmd, sResult, _loggingO_PS_ODP8354) = False Then
            _loggingO_PS_ODP8354.AddLine("Warning: Could not read response from ODP8354")
        Else
            _loggingO_PS_ODP8354.AddLine($"Response: {sResult}")
        End If
    End Sub



#End Region

#Region "Button Power Supply UNIT"



    Private Sub ps_Unit_output_bt_Click(sender As Object, e As EventArgs) Handles ps_Unit_output_bt.Click


        If ps_Unit_output_bt.Text = "Turn ON" Then
            ' สั่งให้เปิด
            Class_Power_Supply_UNIT.Command_Output_Enable_Disable(True)
            Delay_mSec(100)

            ps_Unit_output_bt.Text = "Turn OFF" ' กดครั้งหน้า = ปิด
        Else
            ' สั่งให้ปิด
            Class_Power_Supply_UNIT.Command_Output_Enable_Disable(False)
            ps_Unit_output_bt.Text = "Turn ON" ' กดครั้งหน้า = เปิด
        End If

        ' คำสั่งเพิ่มเติม

        Delay_mSec(100)

    End Sub

    Private Sub get_ps_unit_status_bt_Click(sender As Object, e As EventArgs) Handles get_ps_unit_status_bt.Click


        Dim status = Class_Power_Supply_UNIT.Command_Read_System_Status
        Dim check_CC_CH1 As String = GetSystemStatus(status, "CH1")
        Dim check_CC_CH2 As String = GetSystemStatus(status, "CH2")

        If Class_Power_Supply_UNIT.Error Then
            _loggingO_PS.AddLine(Class_Power_Supply_UNIT.Error_MSG)
        Else

            _loggingO_PS.AddLine($"PS UNIT CH1 Status --> {check_CC_CH1}")
            _loggingO_PS.AddLine($"PS UNIT CH2 Status --> {check_CC_CH2}")
        End If


        ' คำสั่งเพิ่มเติม

        Delay_mSec(100)

    End Sub

    Private Sub ps_unit_A_set_bt_Click(sender As Object, e As EventArgs) Handles ps_unit_A_set_bt.Click

        Dim dCurrentLimit As Double
        Dim dCurrent As Double



        Dim dVotlage As Double = Val(Unit_chA_Volt_txt.Text)
        Dim dVotlagelimit As Double = Val(Unit_chA_Limit_Volt_txt.Text)

        Dim rawLimit As Double
        Dim rawCurrent As Double

        If Not Double.TryParse(Unit_chA_Limit_CUR_txt.Text, rawLimit) Then rawLimit = 0
        If Not Double.TryParse(Unit_chA_CUR_txt.Text, rawCurrent) Then rawCurrent = 0

        Select Case ps_Unit_chA_current_unit_cb.Text.Trim()
            Case "A"
                dCurrentLimit = rawLimit
                dCurrent = rawCurrent
            Case "mA"
                dCurrentLimit = rawLimit / 1000
                dCurrent = rawCurrent / 1000
            Case "uA"
                dCurrentLimit = rawLimit / 1000000
                dCurrent = rawCurrent / 1000000
            Case Else
                ' กรณีหน่วยไม่ถูกต้อง
                dCurrentLimit = 0
                dCurrent = 0
        End Select




        If Class_Power_Supply_UNIT.Connected Then
            If Not Class_Power_Supply_UNIT.Command_Set_Volt(dVotlage, "CH1") Then
                _loggingO_PS.AddLine(Class_Power_Supply_UNIT.Error_MSG)
            End If

            If Not Class_Power_Supply_UNIT.Command_Set_Current(dCurrent, "CH1") Then
                _loggingO_PS.AddLine(Class_Power_Supply_UNIT.Error_MSG)
            End If

            If Not Class_Power_Supply_UNIT.Command_Set_Volt_Limit(dVotlagelimit, "CH1") Then
                _loggingO_PS.AddLine(Class_Power_Supply_UNIT.Error_MSG)
            End If

            If Not Class_Power_Supply_UNIT.Command_Set_Current_Limit(dCurrentLimit, "CH1") Then
                _loggingO_PS.AddLine(Class_Power_Supply_UNIT.Error_MSG)
            End If
        End If


        Delay_mSec(100)




    End Sub

    Private Sub get_VI_ChA_bt_Click(sender As Object, e As EventArgs) Handles get_VI_ChA_bt.Click




        Dim Volt = Class_Power_Supply_UNIT.Command_Read_Volt("CH1")
        If Class_Power_Supply_UNIT.Error Then
            _loggingO_PS.AddLine(Class_Power_Supply_UNIT.Error_MSG)
        End If

        Dim Current = Class_Power_Supply_UNIT.Command_Read_Current("CH1")

        If Class_Power_Supply_UNIT.Error Then
            _loggingO_PS.AddLine(Class_Power_Supply_UNIT.Error_MSG)
        End If



        _loggingO_PS.AddLine($"CH1 -> V = {Volt} V , I = {Current} A")
        Delay_mSec(100)




    End Sub

    Private Sub get_VI_ChB_bt_Click(sender As Object, e As EventArgs) Handles get_VI_ChB_bt.Click




        Dim Volt = Class_Power_Supply_UNIT.Command_Read_Volt("CH2")
        If Class_Power_Supply_UNIT.Error Then
            _loggingO_PS.AddLine(Class_Power_Supply_UNIT.Error_MSG)
        End If

        Dim Current = Class_Power_Supply_UNIT.Command_Read_Current("CH2")

        If Class_Power_Supply_UNIT.Error Then
            _loggingO_PS.AddLine(Class_Power_Supply_UNIT.Error_MSG)
        End If



        _loggingO_PS.AddLine($"CH2 -> V = {Volt} V , I = {Current} A")
        Delay_mSec(100)




    End Sub

    Private Sub ps_unit_B_set_bt_Click(sender As Object, e As EventArgs) Handles ps_unit_B_set_bt.Click

        Dim dCurrentLimit As Double
        Dim dCurrent As Double



        Dim dVotlage As Double = Val(Unit_chB_VOLT_txt.Text)
        Dim dVotlagelimit As Double = Val(Unit_chB_Limit_VOLT_txt.Text)

        Dim rawLimit As Double
        Dim rawCurrent As Double

        If Not Double.TryParse(Unit_chB_Limit_CUR_txt.Text, rawLimit) Then rawLimit = 0
        If Not Double.TryParse(Unit_chB_CUR_txt.Text, rawCurrent) Then rawCurrent = 0

        Select Case ps_Unit_chB_current_unit_cb.Text.Trim()
            Case "A"
                dCurrentLimit = rawLimit
                dCurrent = rawCurrent
            Case "mA"
                dCurrentLimit = rawLimit / 1000
                dCurrent = rawCurrent / 1000
            Case "uA"
                dCurrentLimit = rawLimit / 1000000
                dCurrent = rawCurrent / 1000000
            Case Else
                ' กรณีหน่วยไม่ถูกต้อง
                dCurrentLimit = 0
                dCurrent = 0
        End Select





        If Not Class_Power_Supply_UNIT.Command_Set_Volt(dVotlage, "CH2") Then
            _loggingO_PS.AddLine(Class_Power_Supply_UNIT.Error_MSG)
        End If

        If Not Class_Power_Supply_UNIT.Command_Set_Current(dCurrent, "CH2") Then
            _loggingO_PS.AddLine(Class_Power_Supply_UNIT.Error_MSG)
        End If

        If Not Class_Power_Supply_UNIT.Command_Set_Volt_Limit(dVotlagelimit, "CH2") Then
            _loggingO_PS.AddLine(Class_Power_Supply_UNIT.Error_MSG)
        End If

        If Not Class_Power_Supply_UNIT.Command_Set_Current_Limit(dCurrentLimit, "CH2") Then
            _loggingO_PS.AddLine(Class_Power_Supply_UNIT.Error_MSG)
        End If

        Delay_mSec(100)




    End Sub






#End Region

    Private Sub ps_bias_pa_bt_Click(sender As Object, e As EventArgs) Handles ps_bias_pa_bt.Click
        'RF_TEST_Software.ExecuteBiasPA("T000", "DEBUG", _loggingO_PS)
    End Sub

    Private Sub ps_de_bias_pa_bt_Click(sender As Object, e As EventArgs) Handles ps_de_bias_pa_bt.Click
        Dim success = Set_Normal_State_VGG(-4, -0.05, 200, 0.001, -4, 0.001, -4, _loggingO_PS)


    End Sub

    Private Sub MaterialButton7_Click(sender As Object, e As EventArgs) Handles MaterialButton7.Click
        Dim imgPath = $"Image_Cal\PIC8.jpg"
        Dim resulta = Form_MessageDialog.ShowFromFile(
"VNA SmartCal Required",
$"Please connect port1 and port2 by adaptor female.{vbNewLine}Click OK when ready connect.",
imgPath,
showCancel:=True)

        If resulta = DialogResult.Cancel Then
            _loggingO_VNA.Warning("SmartCal cancelled by user")

        End If
    End Sub






















#End Region

End Class