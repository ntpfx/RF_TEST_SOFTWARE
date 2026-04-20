Imports System.Diagnostics
Public Class Unit_TEST_FORM
    ' ตั้งค่าพอร์ทที่มี Arduino ต่อจริง (ถ้ามี)
    Private Const TEST_COM As String = "COM10"  ' <- แก้ให้ตรงเครื่อง
    Private Const HAS_ARDUINO As Boolean = True  ' ไม่มีบอร์ดให้ทด = False
    Private Sub Button_RunTests_Click(sender As Object, e As EventArgs) Handles Button_RunTests.Click
        RunClass_Arduino_ComportSelfTests()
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

    Private Sub RunClass_Arduino_ComportSelfTests()
        RichTextBox_Debug.Clear()
        LogLine("=== Class_Arduino_Comport Self-Tests ===", Color.Cyan)

        Dim passed As Integer = 0
        Dim failed As Integer = 0

        ' Helper local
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

        ' ---------- Tests ที่ไม่ต้องมีบอร์ด ----------
        run("PortClosed_NoAutoOpen_ShouldFail",
        Function()
            Using ard As New Class_Arduino_Comport(Sub(m) LogLine(m, Color.Gray))
                ard.AutoOpenIfClosed = False
                Dim ok = ard.DigitalWriteSafe(2, True) ' ยังไม่เปิดพอร์ตและไม่ auto-open
                Return (ok = False)
            End Using
        End Function)

        run("AutoOpen_BadPort_ShouldFail",
        Function()
            Using ard As New Class_Arduino_Comport(Sub(m) LogLine(m, Color.Gray))
                ard.AutoOpenIfClosed = True
                ard.AutoOpenPortName = "COM999" ' ไม่น่ามีจริง
                Dim resp As String = ""
                Dim ok = ard.SendCommandVerifiedWithRetry("PING", resp)
                Return (ok = False)
            End Using
        End Function)

        ' ---------- Tests ที่ต้องมีบอร์ดจริงต่ออยู่ ----------
        If HAS_ARDUINO Then

            run("Open_And_Ping_Pong",
            Function()
                Using ard As New Class_Arduino_Comport(Sub(m) LogLine(m, Color.Gray))
                    ard.AutoOpenIfClosed = True
                    ard.AutoOpenPortName = TEST_COM
                    Dim resp As String = ""
                    Dim ok = ard.SendCommandVerifiedWithRetry("PING", resp)
                    Return ok AndAlso (resp = "PONG")
                End Using
            End Function)

            run("UnknownCommand_ShouldReturn_ERROR",
            Function()
                Using ard As New Class_Arduino_Comport(Sub(m) LogLine(m, Color.Gray))
                    ard.Open(TEST_COM)
                    Dim resp As String = ""
                    Dim ok = ard.SendCommandVerifiedWithRetry("FOO", resp) ' Arduino ตอบ ERROR UNKNOWN
                    Return ok AndAlso resp.StartsWith("ERROR", StringComparison.OrdinalIgnoreCase)
                End Using
            End Function)

            run("RelayAllClear_ShouldOK",
            Function()
                Using ard As New Class_Arduino_Comport(Sub(m) LogLine(m, Color.Gray))
                    ard.Open(TEST_COM)
                    Return ard.RelayAllClear()
                End Using
            End Function)

            run("RelayWrite_1_ON_Then_Read_ShouldBe_ON",
            Function()
                Using ard As New Class_Arduino_Comport(Sub(m) LogLine(m, Color.Gray))
                    ard.Open(TEST_COM)
                    ' ON รีเลย์ 1 (สมมติ Pin.h: relayPin[0] = 2)
                    If Not ard.RelayWrite("1", True) Then Return False

                    ' อ่านสถานะรีเลย์ 1
                    Dim result = Class_Arduino.RelayRead($"1")
                    Dim states = result.Dict
                    Dim raw = result.Values
                    If states Is Nothing Then Return False
                    Return states.ContainsKey(1) AndAlso states(1) = True
                End Using
            End Function)

            run("RelayDelay_Enforced",
            Function()
                Using ard As New Class_Arduino_Comport(Sub(m) LogLine(m, Color.Gray))
                    ard.Open(TEST_COM)
                    ard.RelayDelayMs = 120 ' หน่วงที่เรากำหนด
                    Dim sw = Stopwatch.StartNew()
                    If Not ard.RelayWrite("1", False) Then Return False
                    sw.Stop()
                    ' ยอม tolerance เล็กน้อยเผื่อระบบ
                    Return (sw.ElapsedMilliseconds >= 110)
                End Using
            End Function)

            run("GpioWriteDelay_Enforced",
            Function()
                Using ard As New Class_Arduino_Comport(Sub(m) LogLine(m, Color.Gray))
                    ard.Open(TEST_COM)
                    ard.GpioWriteDelayMs = 50
                    Dim sw = Stopwatch.StartNew()
                    Dim ok = ard.DigitalWriteSafe(2, True) ' เขียน GPIO ปกติ
                    sw.Stop()
                    Return ok AndAlso (sw.ElapsedMilliseconds >= 40)
                End Using
            End Function)

            run("GpioReadDelay_Enforced",
            Function()
                Using ard As New Class_Arduino_Comport(Sub(m) LogLine(m, Color.Gray))
                    ard.Open(TEST_COM)
                    ard.GpioReadDelayMs = 30
                    Dim sw = Stopwatch.StartNew()
                    Dim v = ard.DigitalReadSafe(2) ' อ่าน GPIO
                    sw.Stop()
                    Return v.HasValue AndAlso (sw.ElapsedMilliseconds >= 20)
                End Using
            End Function)

            run("Relay_Write_Multi_Then_ReadList",
            Function()
                Using ard As New Class_Arduino_Comport(Sub(m) LogLine(m, Color.Gray))
                    ard.Open(TEST_COM)
                    If Not ard.RelayWrite("1,2,3", True) Then Return False
                    Dim result = Class_Arduino.RelayRead($"1,2,3")
                    Dim st = result.Dict
                    Dim raw = result.Values
                    If st Is Nothing Then Return False
                    Return st.Count = 3 AndAlso st(1) AndAlso st(2) AndAlso st(3)
                End Using
            End Function)

        Else
            LogLine("** Skipped hardware-dependent tests (HAS_ARDUINO=False) **", Color.Yellow)
        End If

        LogLine($"=== DONE: {passed} passed, {failed} failed ===",
            If(failed = 0, Color.Lime, Color.OrangeRed))
    End Sub

    Private Sub Unit_TEST_FORM_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim s As New List(Of String)
        s.Add("A")
        s.Add("B")
        Dim a As String = "[" & String.Join(",", s) & "]"
        MsgBox(a.ToString())
    End Sub
End Class