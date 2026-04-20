Imports System.Text
Imports System.Text.RegularExpressions

Public Class FormBoontonSIMPLE
    Inherits Form
    ' UI Controls
    Private lblDll As New Label()
    Private txtDllPath As New TextBox()
    Private btnSetDll As New Button()

    Private lblResource As New Label()
    Private txtResource As New TextBox()
    Private btnScan As New Button()
    Private lstResources As New ListBox()

    Private lblTimeout As New Label()
    Private nudTimeout As New NumericUpDown()

    Private btnConnect As New Button()
    Private btnDisconnect As New Button()

    Private lblSCPI As New Label()
    Private txtSCPI As New TextBox()
    Private btnSendSCPI As New Button()
    Private lblResp As New Label()
    Private txtResp As New TextBox()

    Private lblChan As New Label()
    Private cboChannel As New ComboBox()
    Private lblFreq As New Label()
    Private txtFreq As New TextBox()
    Private btnMeasure As New Button()
    Private lblPower As New Label()

    Private rtbLog As New RichTextBox()

    ' State
    Private _vi As Integer = 0


    Private Sub FormBoontonSimple_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "Boonton Simple Form"
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.Size = New Size(800, 600)

        InitializeUi()
        WireEvents()
    End Sub

    Private Sub InitializeUi()
        ' Row 1: DLL
        lblDll.Text = "DLL Path:"
        lblDll.Location = New Point(12, 15)
        lblDll.AutoSize = True

        txtDllPath.Location = New Point(80, 12)
        txtDllPath.Width = 560

        btnSetDll.Text = "Set DLL"
        btnSetDll.Location = New Point(650, 10)
        btnSetDll.Size = New Size(100, 26)

        ' Row 2: Resource + Scan
        lblResource.Text = "Resource:"
        lblResource.Location = New Point(12, 50)
        lblResource.AutoSize = True

        txtResource.Location = New Point(80, 47)
        txtResource.Width = 560

        btnScan.Text = "Scan"
        btnScan.Location = New Point(650, 45)
        btnScan.Size = New Size(100, 26)

        lstResources.Location = New Point(80, 78)
        lstResources.Size = New Size(670, 100)

        ' Row 3: Timeout + Connect
        lblTimeout.Text = "Timeout (ms):"
        lblTimeout.Location = New Point(12, 190)
        lblTimeout.AutoSize = True

        nudTimeout.Location = New Point(100, 188)
        nudTimeout.Minimum = 1
        nudTimeout.Maximum = 120000
        nudTimeout.Increment = 100
        nudTimeout.Width = 100

        btnConnect.Text = "Connect"
        btnConnect.Location = New Point(220, 186)
        btnConnect.Size = New Size(90, 26)

        btnDisconnect.Text = "Disconnect"
        btnDisconnect.Location = New Point(320, 186)
        btnDisconnect.Size = New Size(90, 26)

        ' Row 4: SCPI
        lblSCPI.Text = "SCPI:"
        lblSCPI.Location = New Point(12, 225)
        lblSCPI.AutoSize = True

        txtSCPI.Location = New Point(80, 222)
        txtSCPI.Width = 560

        btnSendSCPI.Text = "Send/Read"
        btnSendSCPI.Location = New Point(650, 220)
        btnSendSCPI.Size = New Size(100, 26)

        lblResp.Text = "Resp:"
        lblResp.Location = New Point(12, 255)
        lblResp.AutoSize = True

        txtResp.Location = New Point(80, 252)
        txtResp.Width = 670

        ' Row 5: Measure
        lblChan.Text = "Channel:"
        lblChan.Location = New Point(12, 285)
        lblChan.AutoSize = True

        cboChannel.Location = New Point(80, 282)
        cboChannel.Width = 80

        lblFreq.Text = "Freq:"
        lblFreq.Location = New Point(170, 285)
        lblFreq.AutoSize = True

        txtFreq.Location = New Point(210, 282)
        txtFreq.Width = 160


        btnMeasure.Text = "Measure"
        btnMeasure.Location = New Point(380, 280)
        btnMeasure.Size = New Size(90, 26)

        lblPower.Text = "Power: -"
        lblPower.Location = New Point(480, 285)
        lblPower.AutoSize = True

        ' Row 6: Log
        rtbLog.Location = New Point(12, 315)
        rtbLog.Size = New Size(738, 230)
        rtbLog.ReadOnly = True

        Me.Controls.AddRange(New Control() {
            lblDll, txtDllPath, btnSetDll,
            lblResource, txtResource, btnScan, lstResources,
            lblTimeout, nudTimeout, btnConnect, btnDisconnect,
            lblSCPI, txtSCPI, btnSendSCPI, lblResp, txtResp,
            lblChan, cboChannel, lblFreq, txtFreq, btnMeasure, lblPower,
            rtbLog
        })

        ' Default values
        txtDllPath.Text = "C:\Program Files (x86)\Boonton\Power Analyzer\lib\x64"
        txtResource.Text = "USB0::0x0AAD::0x0054::MY52600236::INSTR" ' ปรับให้ตรงอุปกรณ์จริง
        nudTimeout.Value = 5000D
        cboChannel.Items.AddRange(New Object() {"CH1", "CH2"})
        cboChannel.SelectedIndex = 0

        ' Hook logger to RichTextBox
        BoontonRTP5000.Logger = Sub(m) AppendLog(m)
        BoontonRTP5000.EnableLogging = True
        BoontonRTP5000.LogTimestamp = True
        BoontonRTP5000.LogTag = "Boonton"

        UpdateButtons(False)
    End Sub

    Private Sub WireEvents()
        AddHandler btnSetDll.Click, AddressOf btnSetDll_Click
        AddHandler btnScan.Click, AddressOf btnScan_Click
        AddHandler btnConnect.Click, AddressOf btnConnect_Click
        AddHandler btnDisconnect.Click, AddressOf btnDisconnect_Click
        AddHandler btnSendSCPI.Click, AddressOf btnSendSCPI_Click
        AddHandler btnMeasure.Click, AddressOf btnMeasure_Click
        AddHandler lstResources.SelectedIndexChanged, Sub()
                                                          If lstResources.SelectedItem IsNot Nothing Then
                                                              txtResource.Text = lstResources.SelectedItem.ToString()
                                                          End If
                                                      End Sub
        AddHandler Me.FormClosing, AddressOf FormBoontonSimple_FormClosing
    End Sub

    Private Sub AppendLog(msg As String)
        If rtbLog.InvokeRequired Then
            rtbLog.Invoke(New Action(Of String)(AddressOf AppendLog), msg)
        Else
            rtbLog.AppendText(msg & Environment.NewLine)
            rtbLog.ScrollToCaret()
        End If
    End Sub

    Private Sub UpdateButtons(isConnected As Boolean)
        btnConnect.Enabled = Not isConnected
        btnDisconnect.Enabled = isConnected
        btnSendSCPI.Enabled = isConnected
        btnMeasure.Enabled = isConnected
    End Sub

    ' ==== Event handlers ====

    Private Sub btnSetDll_Click(sender As Object, e As EventArgs)
        Try
            BoontonRTP5000.UseDllFolder(txtDllPath.Text.Trim)
            AppendLog("Set DLL path OK")
        Catch ex As Exception
            AppendLog("Set DLL path FAILED: " & ex.Message)
            MessageBox.Show(ex.Message, "DLL Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnScan_Click(sender As Object, e As EventArgs)
        Try
            lstResources.Items.Clear()
            BoontonRTP5000.UseDllFolder(txtDllPath.Text.Trim)
            Dim buf As New StringBuilder(4096)
            Dim rc = BoontonRTP5000.PwrSnsr_FindResources(",", buf.Capacity, buf)
            BoontonRTP5000.CheckResultCode(rc, "PwrSnsr_FindResources")
            Dim raw = buf.ToString().Trim(ChrW(0))
            AppendLog("Resources(raw) = " & raw)
            If Not String.IsNullOrEmpty(raw) Then
                For Each r In raw.Split(","c)
                    Dim s = r.Trim()
                    If s <> "" Then lstResources.Items.Add(s)
                Next
                If lstResources.Items.Count > 0 Then lstResources.SelectedIndex = 0
            End If
        Catch ex As Exception
            AppendLog("Scan FAILED: " & ex.Message)
            MessageBox.Show(ex.Message, "Scan Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnConnect_Click(sender As Object, e As EventArgs)
        Try
            BoontonRTP5000.UseDllFolder(txtDllPath.Text.Trim)

            If _vi <> 0 Then
                Try : BoontonRTP5000.PwrSnsr_close(_vi) : Catch : End Try
                _vi = 0
            End If

            Dim rc = BoontonRTP5000.PwrSnsr_init(txtResource.Text.Trim, _vi)
            BoontonRTP5000.CheckResultCode(rc, "PwrSnsr_init")

            rc = BoontonRTP5000.PwrSnsr_SetTimeOut(_vi, CInt(nudTimeout.Value))
            BoontonRTP5000.CheckResultCode(rc, "PwrSnsr_SetTimeOut")

            UpdateButtons(True)
            AppendLog($"Connected vi={_vi}")
        Catch ex As Exception
            AppendLog("Connect FAILED: " & ex.Message)
            MessageBox.Show(ex.Message, "Connect Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnDisconnect_Click(sender As Object, e As EventArgs)
        Try
            If _vi <> 0 Then
                Try : BoontonRTP5000.PwrSnsr_close(_vi) : Catch : End Try
                _vi = 0
            End If
            UpdateButtons(False)
            AppendLog("Disconnected")
        Catch ex As Exception
            AppendLog("Disconnect WARNING: " & ex.Message)
        End Try
    End Sub

    Private Sub btnSendSCPI_Click(sender As Object, e As EventArgs)
        Try
            If _vi = 0 Then
                MessageBox.Show("Not connected", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            Dim cmd = txtSCPI.Text.Trim()
            If cmd = "" Then
                MessageBox.Show("Please enter SCPI command", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            Dim rc = BoontonRTP5000.PwrSnsr_SendSCPICommand(_vi, cmd)
            BoontonRTP5000.CheckResultCode(rc, "PwrSnsr_SendSCPICommand")

            If cmd.Contains("?") Then
                Dim resp = BoontonRTP5000.ReadScpiString(_vi, 4096)
                txtResp.Text = resp
                AppendLog("SCPI Resp: " & resp)
            End If
        Catch ex As Exception
            AppendLog("SCPI FAILED: " & ex.Message)
            MessageBox.Show(ex.Message, "SCPI Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnMeasure_Click(sender As Object, e As EventArgs)
        Try
            If _vi = 0 Then
                MessageBox.Show("Not connected", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            ' ตั้งความถี่หากระบุ
            Dim freqText = txtFreq.Text.Trim()
            If freqText <> "" Then
                ' ถ้ามีฟังก์ชัน ParseFrequencyToHz อยู่ใน Module_Variable ใช้อันนั้น
                Dim hz As Single = CSng(If(System.Text.RegularExpressions.Regex.IsMatch(freqText, "^\d+(\.\d+)?\s*(k|m|g)?hz$", RegexOptions.IgnoreCase),
                                            Module_Variable.ParseFrequency(freqText),
                                            Module_Variable.ParseFrequency(freqText)))
                Dim rc = BoontonRTP5000.PwrSnsr_SetFrequency(_vi, cboChannel.Text, hz)
                BoontonRTP5000.CheckResultCode(rc, "PwrSnsr_SetFrequency")
            End If

            Dim cond As Integer = 0
            Dim pwr As Single = 0
            Dim rc2 = BoontonRTP5000.PwrSnsr_MeasurePower(_vi, cboChannel.Text, cond, pwr)
            BoontonRTP5000.CheckResultCode(rc2, "PwrSnsr_MeasurePower")

            lblPower.Text = $"Power: {pwr:F2} dBm"
            AppendLog($"{cboChannel.Text} Power = {pwr:F2} dBm (Cond={cond})")
        Catch ex As Exception
            AppendLog("Measure FAILED: " & ex.Message)
            MessageBox.Show(ex.Message, "Measure Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub FormBoontonSimple_FormClosing(sender As Object, e As FormClosingEventArgs)
        Try
            If _vi <> 0 Then
                Try : BoontonRTP5000.PwrSnsr_close(_vi) : Catch : End Try
                _vi = 0
            End If
        Catch
        End Try
    End Sub

    Private Sub InitializeComponent()
        Me.SuspendLayout()
        '
        'FormBoontonSIMPLE
        '
        Me.ClientSize = New System.Drawing.Size(876, 585)
        Me.Name = "FormBoontonSIMPLE"
        Me.ResumeLayout(False)

    End Sub

    Private Sub FormBoontonSIMPLE_Load_1(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class
