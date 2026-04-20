Imports System.Diagnostics
Imports System.IO
Imports System.Text

Public Class Unit_TEST_FORM_Boonton

    ' ปรับค่าให้ตรงเครื่อง
    Private Const DLL_PATH As String = "C:\Program Files (x86)\Boonton\Power Analyzer\lib\x64"
    Private RESOURCE As String = "USB0::0x0AAD::0x0054::MY52600236::INSTR"  ' VISA resource จริง
    Private Const HAS_BOONTON As Boolean = True  ' ถ้ายังไม่มีอุปกรณ์ ให้ False เพื่อละเทสฮาร์ดแวร์

    Private Sub Unit_TEST_FORM_Boonton_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' ผูก Logger ของ Boonton ไปที่ RichTextBox
        BoontonRTP5000.Logger = Sub(m) LogLine(m, Color.Gray)
        BoontonRTP5000.EnableLogging = True
        BoontonRTP5000.LogTimestamp = True
        BoontonRTP5000.LogTag = "Boonton"

        MaterialTextBox21.Focus()

        TextBox1.Focus()
    End Sub

    Private Sub Unit_Test_FORM_Boonton_Activated(sender As Object, e As EventArgs) Handles MyBase.Activated

        MaterialTextBox21.Focus()
        If MaterialTextBox21.Focused Then
            MaterialTextBox21.SelectAll()
        End If

    End Sub
    Private Sub Button_RunTests_Click(sender As Object, e As EventArgs) Handles Button_RunTests.Click
        Run_Boonton_SelfTests()
    End Sub

    Private Sub LogLine(msg As String, Optional color As Color = Nothing)
        If color = Nothing Then color = Color.White
        If InvokeRequired Then
            BeginInvoke(Sub() LogLine(msg, color))
            Return
        End If
        Dim start = RichTextBox_Debug.TextLength
        RichTextBox_Debug.AppendText(msg & Environment.NewLine)
        RichTextBox_Debug.Select(start, msg.Length)
        RichTextBox_Debug.SelectionColor = color
        RichTextBox_Debug.Select(RichTextBox_Debug.TextLength, 0)
        RichTextBox_Debug.ScrollToCaret()
    End Sub

    Private Sub Run_Boonton_SelfTests()
        RichTextBox_Debug.Clear()
        LogLine("=== BoontonRTP5000 Self-Tests ===", Color.Cyan)

        Dim passed As Integer = 0
        Dim failed As Integer = 0

        Dim run As Action(Of String, Func(Of Boolean)) =
        Sub(name, fn)
            Try
                Dim ok = fn()
                If ok Then
                    LogLine("PASS - " & name, Color.Lime)
                    passed += 1
                Else
                    LogLine("FAIL - " & name, Color.Red)
                    failed += 1
                End If
            Catch ex As Exception
                LogLine($"ERROR - {name} -> {ex.Message}", Color.OrangeRed)
                failed += 1
            End Try
        End Sub

        ' ---------- Tests ที่ไม่ต้องมีอุปกรณ์ ----------
        run("SetDll_InvalidPath_ShouldThrow",
        Function()
            Try
                BoontonRTP5000.UseDllFolder("Z:\no_such_folder_123")
                Return False
            Catch ex As DirectoryNotFoundException
                Return True
            End Try
        End Function)

        run("SetDll_ValidPath_ShouldOK",
        Function()
            BoontonRTP5000.UseDllFolder(DLL_PATH)
            Return True
        End Function)

        run("CheckResultCode_Return0_ShouldOK",
        Function()
            BoontonRTP5000.CheckResultCode(0, "Dummy_OK")
            Return True
        End Function)

        run("CheckResultCode_NonZero_ShouldThrow_BoontonException",
        Function()
            Try
                BoontonRTP5000.CheckResultCode(9999, "Dummy_ERR")
                Return False
            Catch ex As BoontonException
                Return ex.ErrorCode = 9999
            End Try
        End Function)

        ' ---------- Tests ที่ต้องมีอุปกรณ์จริง ----------
        If HAS_BOONTON Then

            run("FindResources_Smoke",
            Function()
                BoontonRTP5000.UseDllFolder(DLL_PATH)
                Dim sb As New StringBuilder(4096)
                Dim rc = BoontonRTP5000.PwrSnsr_FindResources("|", sb.Capacity, sb)
                ' ไม่บังคับต้อง rc=0 ขึ้นกับสภาพจริง ขอเพียงไม่ล้ม
                Dim s = sb.ToString.Split(",")
                RESOURCE = s(0)
                Return True
            End Function)

            run("Init_SetTimeout_Close",
            Function()
                BoontonRTP5000.UseDllFolder(DLL_PATH)
                Dim vi As Integer = 0
                Try
                    Dim rc = BoontonRTP5000.PwrSnsr_init(RESOURCE, vi)
                    BoontonRTP5000.CheckResultCode(rc, "PwrSnsr_init")
                    rc = BoontonRTP5000.PwrSnsr_SetTimeOut(vi, 3000)
                    BoontonRTP5000.CheckResultCode(rc, "PwrSnsr_SetTimeOut")
                    Return vi <> 0
                Finally
                    If vi <> 0 Then
                        Try : BoontonRTP5000.PwrSnsr_close(vi) : Catch : End Try
                    End If
                End Try
            End Function)

            run("SCPI_IDN_Query",
            Function()
                BoontonRTP5000.UseDllFolder(DLL_PATH)
                Dim vi As Integer = 0
                Try
                    Dim rc = BoontonRTP5000.PwrSnsr_init(RESOURCE, vi)
                    BoontonRTP5000.CheckResultCode(rc, "PwrSnsr_init")
                    rc = BoontonRTP5000.PwrSnsr_SendSCPICommand(vi, "*IDN?")
                    BoontonRTP5000.CheckResultCode(rc, "PwrSnsr_SendSCPICommand")
                    Dim resp = BoontonRTP5000.ReadScpiString(vi, 2048)
                    LogLine("IDN: " & resp, Color.LightGray)
                    Return Not String.IsNullOrWhiteSpace(resp)
                Finally
                    If vi <> 0 Then
                        Try : BoontonRTP5000.PwrSnsr_close(vi) : Catch : End Try
                    End If
                End Try
            End Function)

            run("MeasurePower_2p4GHz_CH1",
            Function()
                BoontonRTP5000.UseDllFolder(DLL_PATH)
                Dim vi As Integer = 0
                Try
                    Dim rc = BoontonRTP5000.PwrSnsr_init(RESOURCE, vi)
                    BoontonRTP5000.CheckResultCode(rc, "PwrSnsr_init")
                    rc = BoontonRTP5000.PwrSnsr_SetTimeOut(vi, 5000)
                    BoontonRTP5000.CheckResultCode(rc, "PwrSnsr_SetTimeOut")
                    ' ตั้งความถี่ 2.4GHz ถ้า DLL รองรับ
                    Dim hz As Single = 2.4F * 1_000_000_000.0F
                    rc = BoontonRTP5000.PwrSnsr_SetFrequency(vi, "CH1", hz)
                    BoontonRTP5000.CheckResultCode(rc, "PwrSnsr_SetFrequency")
                    ' วัด
                    Dim cond As Integer = 0
                    Dim pwr As Single = 0
                    rc = BoontonRTP5000.PwrSnsr_MeasurePower(vi, "CH1", cond, pwr)
                    BoontonRTP5000.CheckResultCode(rc, "PwrSnsr_MeasurePower")
                    LogLine($"Power CH1: {pwr:F2} dBm (Cond={cond})", Color.LightGray)
                    Return True
                Finally
                    If vi <> 0 Then
                        Try : BoontonRTP5000.PwrSnsr_close(vi) : Catch : End Try
                    End If
                End Try
            End Function)

        Else
            LogLine("** Skipped hardware-dependent tests (HAS_BOONTON=False) **", Color.Yellow)
        End If

        LogLine($"=== DONE: {passed} passed, {failed} failed ===", If(failed = 0, Color.Lime, Color.OrangeRed))
    End Sub

End Class
