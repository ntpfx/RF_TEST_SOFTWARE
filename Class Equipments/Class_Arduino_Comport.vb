Imports System.IO.Ports
Imports System.Text
Imports System.Threading

Public Class Class_Arduino_Comport
    Implements IDisposable

    Public Enum PinMode
        [In]
        [Out]
    End Enum

    Private ReadOnly _sp As New SerialPort()
    Private ReadOnly _syncObj As New Object()
    Private _disposed As Boolean = False

    Public Property LastEcho As String = ""
    Public Property LastResponse As String = ""
    ' กำหนดจากภายนอกเพื่อดู log
    Public Property Logger As Action(Of String)

    ' === Policy ===
    Public Property AutoOpenIfClosed As Boolean = False
    Public Property AutoOpenPortName As String = ""   ' เช่น "COM5"
    Public Property AutoOpenBaud As Integer = 115200

    Public Property RetryCount As Integer = 2         ' จำนวนครั้ง retry เมื่อส่งคำสั่งล้มเหลว
    Public Property RetryDelayMs As Integer = 200     ' หน่วงเวลาระหว่าง retry
    Public Property RelayCount As Integer = 8
    Public Property RelayDelayMs As Integer = 0

    Public Property GpioWriteDelayMs As Integer = 0   ' DWRITE / DWLIST / (logical) LWRITE / LMWRITE / MWRITE
    Public Property GpioReadDelayMs As Integer = 0   ' DREAD / DREADLIST / (logical) LREAD / LMREAD

    Public Property isOpen As Boolean = False   ' DREAD / DREADLIST / (logical) LREAD / LMREAD

    Public Property Prefix_String As String = "relay-control"
    Public Sub New(Optional logger As Action(Of String) = Nothing)
        Me.Logger = If(logger, Sub(_msg) Debug.Print(_msg))
        With _sp
            .BaudRate = 115200
            .Parity = Parity.None
            .DataBits = 8
            .StopBits = StopBits.One
            .Encoding = Encoding.ASCII
            .NewLine = vbLf ' Arduino ส่ง/รับ \n
            .ReadTimeout = 2000
            .WriteTimeout = 2000
            .DtrEnable = True  ' บางบอร์ดต้องการเพื่อรีเซ็ต
            .RtsEnable = True
        End With
    End Sub

    Public Shared Function ListPorts() As String()
        Return SerialPort.GetPortNames().OrderBy(Function(s) s).ToArray()
    End Function

    ''' <summary>
    ''' Open serial port with full configuration
    ''' </summary>
    ''' <param name="portName">COM port name (e.g., "5" or "COM5")</param>
    ''' <param name="baud">Baud rate (default: 115200)</param>
    ''' <param name="dataBits">Data bits (default: 8)</param>
    ''' <param name="parity">Parity (default: N=None)</param>
    ''' <param name="stopBits">Stop bits (default: 1)</param>
    ''' <returns>True if port opened successfully</returns>
    Public Function Open(portName As String,
                    Optional baud As Integer = 115200,
                    Optional dataBits As Integer = 8,
                    Optional parity As String = "N",
                    Optional stopBits As Integer = 1) As Boolean
        SyncLock _syncObj
            Try
                ' Close if already open
                If _sp.IsOpen Then Close()

                ' Handle port name (support both "5" and "COM5")
                If portName.StartsWith("COM", StringComparison.OrdinalIgnoreCase) Then
                    _sp.PortName = portName
                Else
                    _sp.PortName = "COM" & portName
                End If

                ' Set baud rate
                _sp.BaudRate = baud

                ' Set data bits
                If dataBits >= 5 AndAlso dataBits <= 8 Then
                    _sp.DataBits = dataBits
                Else
                    Logger?.Invoke($"{Prefix_String} : [COM][WARN] Invalid data bits {dataBits}, using default 8")
                    _sp.DataBits = 8
                End If

                ' Set parity
                Select Case parity.ToUpper()
                    Case "N"
                        _sp.Parity = IO.Ports.Parity.None
                    Case "E"
                        _sp.Parity = IO.Ports.Parity.Even
                    Case "O"
                        _sp.Parity = IO.Ports.Parity.Odd
                    Case "M"
                        _sp.Parity = IO.Ports.Parity.Mark
                    Case "S"
                        _sp.Parity = IO.Ports.Parity.Space
                    Case Else
                        Logger?.Invoke($"{Prefix_String} : [COM][WARN] Invalid parity '{parity}', using None")
                        _sp.Parity = IO.Ports.Parity.None
                End Select

                ' Set stop bits
                Select Case stopBits
                    Case 1
                        _sp.StopBits = IO.Ports.StopBits.One
                    Case 2
                        _sp.StopBits = IO.Ports.StopBits.Two
                    Case Else
                        Logger?.Invoke($"{Prefix_String} : [COM][WARN] Invalid stop bits {stopBits}, using 1")
                        _sp.StopBits = IO.Ports.StopBits.One
                End Select

                ' Open port
                _sp.Open()

                ' Log success
                Logger?.Invoke($"{Prefix_String} : [COM] Opened {_sp.PortName} @ {_sp.BaudRate},{_sp.DataBits},{GetParityChar(_sp.Parity)},{GetStopBitsValue(_sp.StopBits)}")

                Thread.Sleep(500)

                ' Read welcome message
                Dim welcome As String = ReadAvailableLineNonBlocking()
                If Not String.IsNullOrEmpty(welcome) Then
                    Logger?.Invoke($"{Prefix_String} : [COM] {welcome.Trim()}")
                End If

                isOpen = True
                Return True

            Catch ex As Exception
                Logger?.Invoke($"{Prefix_String} : [COM][ERR] {ex.Message}")
                isOpen = False
                Return False
            End Try
        End SyncLock
    End Function

    ''' <summary>
    ''' Get parity character from Parity enum
    ''' </summary>
    Private Function GetParityChar(parity As IO.Ports.Parity) As String
        Select Case parity
            Case IO.Ports.Parity.None
                Return "N"
            Case IO.Ports.Parity.Even
                Return "E"
            Case IO.Ports.Parity.Odd
                Return "O"
            Case IO.Ports.Parity.Mark
                Return "M"
            Case IO.Ports.Parity.Space
                Return "S"
            Case Else
                Return "N"
        End Select
    End Function

    ''' <summary>
    ''' Get stop bits value from StopBits enum
    ''' </summary>
    Private Function GetStopBitsValue(stopBits As IO.Ports.StopBits) As Integer
        Select Case stopBits
            Case IO.Ports.StopBits.One
                Return 1
            Case IO.Ports.StopBits.Two
                Return 2
            Case IO.Ports.StopBits.OnePointFive
                Return 1.5
            Case Else
                Return 1
        End Select
    End Function

    Public Sub Close()
        SyncLock _syncObj
            If _sp.IsOpen Then
                Try
                    _sp.Close()
                    Logger?.Invoke($"{Prefix_String} : [COM] Closed") ' <-- แก้ Interpolation
                    isOpen = False
                Catch
                End Try
            End If
        End SyncLock
    End Sub

    Private Function ReadAvailableLineNonBlocking() As String
        If Not _sp.IsOpen Then Return ""
        Dim sb As New StringBuilder()
        Dim sw As Stopwatch = Stopwatch.StartNew()
        While _sp.BytesToRead > 0 AndAlso sw.ElapsedMilliseconds < 100
            Try
                Dim ch = _sp.ReadChar()
                If ch = AscW(vbLf) OrElse ch = AscW(vbCr) Then
                    If sb.Length > 0 Then Exit While
                Else
                    sb.Append(ChrW(ch))
                End If
            Catch
                Exit While
            End Try
        End While
        Return sb.ToString()
    End Function

    Private Function SendCommand(cmd As String, Optional timeoutMs As Integer = 1500) As String
        If Not _sp.IsOpen Then Throw New InvalidOperationException("COM port not open.")
        SyncLock _syncObj
            Logger?.Invoke($"{Prefix_String} : > {cmd}")
            _sp.DiscardInBuffer() ' ล้างก่อนส่ง เพื่อไม่ให้ค้างของเก่า
            _sp.WriteLine(cmd)

            Dim sw = Stopwatch.StartNew()
            Dim line As String = Nothing
            Do
                Try
                    line = _sp.ReadLine() ' รอจนได้ \n หรือ timeout (ตาม ReadTimeout)
                    If line IsNot Nothing Then
                        line = line.Trim()
                        Logger?.Invoke($"{Prefix_String} : < {line}")
                        Exit Do
                    End If
                Catch ex As TimeoutException
                    If sw.ElapsedMilliseconds >= timeoutMs Then
                        Throw New TimeoutException($"{Prefix_String} : Timeout waiting response for '{cmd}'")
                    End If
                    ' ต่อเวลาอ่านรอบสั้นๆ
                End Try
            Loop
            Return line
        End SyncLock
    End Function

    Public Function SendCommandVerified(cmdLine As String,
                                    ByRef respLine As String,
                                    Optional retries As Integer = 2,
                                    Optional timeoutMs As Integer = 2000) As Boolean
        If Not _sp.IsOpen Then Throw New InvalidOperationException("COM port not open.")
        If cmdLine.Contains(vbCr) OrElse cmdLine.Contains(vbLf) Then
            Throw New ArgumentException("cmdLine ต้องไม่มี CR/LF ภายใน")
        End If

        Dim attempt As Integer = 0
        Do
            attempt += 1
            Try
                SyncLock _syncObj
                    LastEcho = ""
                    LastResponse = ""

                    ' ล้างบัฟเฟอร์ขาเข้าเล็กน้อย กันเศษค้าง
                    _sp.DiscardInBuffer()

                    ' เขียนคำสั่งออกไป (ทั้งบรรทัด)
                    Logger?.Invoke($"{Prefix_String} : [Write]: {cmdLine}")
                    _sp.WriteLine(cmdLine)

                    ' รอ ECHO
                    Dim sw As Stopwatch = Stopwatch.StartNew()
                    Dim echo As String = Nothing
                    While sw.ElapsedMilliseconds < timeoutMs
                        Try
                            echo = _sp.ReadLine()
                            If echo IsNot Nothing Then
                                echo = echo.TrimEnd(vbCr(0)).Trim()
                                If echo.Length = 0 Then Continue While

                                Logger?.Invoke($"{Prefix_String} : [Return]: {echo}")
                                If echo.StartsWith("ECHO ", StringComparison.OrdinalIgnoreCase) Then
                                    Dim echoed = echo.Substring(5) ' หลัง "ECHO "
                                    LastEcho = echoed

                                    ' เทียบแบบตรงตัว (case-sensitive) เพื่อเข้มงวด
                                    If String.Equals(echoed, cmdLine, StringComparison.Ordinal) Then
                                        ' อ่านบรรทัดผลลัพธ์จริง
                                        Dim resp = _sp.ReadLine()
                                        If resp Is Nothing Then Throw New TimeoutException("No response after ECHO")
                                        resp = resp.TrimEnd(vbCr(0)).Trim()
                                        Logger?.Invoke($"{Prefix_String} : [Return]: {resp}")
                                        LastResponse = resp
                                        respLine = resp
                                        Return True
                                    Else
                                        Logger?.Invoke($"{Prefix_String} : [WARN] ECHO mismatch. expected='{cmdLine}', got='{echoed}'")
                                        Exit While ' ไป retry
                                    End If
                                Else
                                    ' เจออย่างอื่นก่อน ECHO: ข้าม (อาจเป็น READY/เศษ log)
                                    Logger?.Invoke($"{Prefix_String} : [INFO] skipping non-ECHO line")
                                End If
                            End If
                        Catch ex As TimeoutException
                            Exit While ' ไป retry
                        End Try
                    End While
                End SyncLock

            Catch ex As Exception
                Logger?.Invoke($"{Prefix_String} : [ERR] {ex.Message}")
            End Try
            ' มาถึงตรงนี้คือ fail ในรอบนี้ → ลองใหม่ถ้ายังเหลือ
        Loop While attempt <= retries

        respLine = ""
        Return False
    End Function

    Public Function SendCommandVerifiedWithRetry(cmdLine As String,
                                             ByRef respLine As String) As Boolean
        Dim attempt As Integer = 0

RetryLabel:
        attempt += 1

        ' 1) Auto-open ถ้ายังไม่เปิด และตั้งค่าไว้
        If Not _sp.IsOpen Then
            If AutoOpenIfClosed AndAlso Not String.IsNullOrWhiteSpace(AutoOpenPortName) Then
                Logger?.Invoke($"{Prefix_String} : [COM][AUTOOPEN] {_sp.PortName} -> {AutoOpenPortName}")
                If Not Open(AutoOpenPortName, AutoOpenBaud) Then
                    Logger?.Invoke($"{Prefix_String} : [COM][AUTOOPEN] Failed to open port")
                    ' ไม่เปิดอัตโนมัติได้ → ถือว่ารอบนี้ fail
                    If attempt <= RetryCount Then
                        Thread.Sleep(RetryDelayMs)
                        GoTo RetryLabel
                    Else
                        respLine = ""
                        Return False
                    End If
                End If
            Else
                ' ไม่ให้ auto-open → ไม่ต้อง retry ต่อ ปล่อย fail เลย
                Logger?.Invoke($"{Prefix_String} : [COM] Port closed (auto-open disabled)")
                respLine = ""
                Return False
            End If
        End If

        ' 2) ลองส่งด้วย SendCommandVerified (มีตรวจ echo)
        Try
            Dim ok = SendCommandVerified(cmdLine, respLine, RetryDelayMs)
            If ok Then
                Return True
            Else
                ' echo mismatch / timeout ภายใน → ลอง retry
                If attempt <= RetryCount Then
                    Logger?.Invoke($"{Prefix_String} : [RETRY] attempt {attempt}/{RetryCount}")
                    Thread.Sleep(RetryDelayMs)
                    GoTo RetryLabel
                End If
                Return False
            End If

        Catch ex As TimeoutException
            Logger?.Invoke($"{Prefix_String} : [TIMEOUT] {ex.Message}")
            If attempt <= RetryCount Then
                Thread.Sleep(RetryDelayMs)
                GoTo RetryLabel
            End If
            respLine = ""
            Return False

        Catch ex As IO.IOException
            ' เช่น USB หลุด กลับมา auto-open + retry
            Logger?.Invoke($"{Prefix_String} : [IOEX] {ex.Message}")
            Close() ' ปิดก่อน
            If attempt <= RetryCount Then
                Thread.Sleep(RetryDelayMs)
                GoTo RetryLabel
            End If
            respLine = ""
            Return False

        Catch ex As InvalidOperationException
            ' เช่นพอร์ตยังไม่เปิด และไม่เปิดอัตโนมัติ
            Logger?.Invoke($"{Prefix_String} : [INVALID] {ex.Message}")
            If attempt <= RetryCount Then
                Thread.Sleep(RetryDelayMs)
                GoTo RetryLabel
            End If
            respLine = ""
            Return False
        End Try
    End Function

    Public Function SetPinMode(pin As Integer, mode As PinMode) As Boolean
        Dim resp As String = ""
        Dim md = If(mode = PinMode.In, "IN", "OUT")

        Dim cmd = $"PINMODE {pin} {md}"
        Dim ok = SendCommandVerifiedWithRetry(cmd, resp)
        If ok Then
            Return resp.StartsWith("OK", StringComparison.OrdinalIgnoreCase)
        End If
        Return False
    End Function

    Public Function DigitalWrite(pin As Integer, value As Boolean) As Boolean
        Dim resp = SendCommand($"DWRITE {pin} {(If(value, 1, 0))}")
        Dim ok = resp.StartsWith("OK", StringComparison.OrdinalIgnoreCase)
        DelayIf(GpioWriteDelayMs) ' <—
        Return ok
    End Function

    Public Function DigitalWriteSafe(pin As Integer, value As Boolean) As Boolean
        Dim resp As String = ""
        Dim cmd = $"DWRITE {pin} {(If(value, 1, 0))}"
        Dim ok = SendCommandVerifiedWithRetry(cmd, resp)
        DelayIf(GpioWriteDelayMs) ' <—
        Return ok AndAlso resp.StartsWith("OK", StringComparison.OrdinalIgnoreCase)
    End Function

    Public Function DigitalWrite(pins As String, value As Boolean) As String
        Dim arr = pins.Split(","c).Select(Function(s) s.Trim()).Where(Function(s) s <> "")
        Dim sb As New Text.StringBuilder()
        For Each p In arr
            Dim resp = SendCommand($"DWRITE {Convert.ToInt32(p)} {(If(value, 1, 0))}")
            sb.AppendLine($"PIN {p}: {resp}")
            DelayIf(GpioWriteDelayMs) ' <— หน่วงทุกครั้งที่สั่ง 1 ขา
        Next
        Return sb.ToString()
    End Function

    Public Function RelayWrite(relayIndex As Integer, value As Boolean) As Boolean
        Dim resp As String = ""
        Dim cmd = $"RELAY {relayIndex} {(If(value, 1, 0))}"
        Dim ok = SendCommandVerifiedWithRetry(cmd, resp)
        Return ok AndAlso resp.StartsWith("OK", StringComparison.OrdinalIgnoreCase)
    End Function

    Public Function RelayWrite(relayIndices As String, value As Boolean) As Boolean
        Dim resp As String = ""
        Dim cmd = $"RELAY {relayIndices} {(If(value, 1, 0))}"
        Dim ok = SendCommandVerifiedWithRetry(cmd, resp)
        DelayIf(RelayDelayMs)   ' <-- เพิ่มตรงนี้
        Return ok AndAlso resp.StartsWith("OK", StringComparison.OrdinalIgnoreCase)
    End Function

    Public Function RelayRead(relayIndices As String) As (Dict As Dictionary(Of Integer, Boolean), Values As String)
        Dim resp As String = ""
        Dim cmd = $"RREAD {relayIndices}"
        Dim ok = SendCommandVerifiedWithRetry(cmd, resp)
        If Not ok Then Return (Nothing, Nothing)

        If Not resp.StartsWith("VALUES", StringComparison.OrdinalIgnoreCase) Then
            Logger?.Invoke($"{Prefix_String} : [ERR] Unexpected response: " & resp)
            Return (Nothing, Nothing)
        End If

        ' parse values
        Dim valuesPart As String = resp.Substring("VALUES".Length).Trim() ' "1,0,1"
        Dim vals = valuesPart.Split(","c).Select(Function(s) s.Trim()).ToArray()
        Dim pins = relayIndices.Split(","c).Select(Function(s) s.Trim()).ToArray()

        If vals.Length <> pins.Length Then
            Logger?.Invoke($"{Prefix_String} : [ERR] Length mismatch")
            Return (Nothing, valuesPart)
        End If

        Dim dict As New Dictionary(Of Integer, Boolean)
        For i = 0 To pins.Length - 1
            Dim idx As Integer
            If Integer.TryParse(pins(i), idx) Then
                If vals(i) = "1" Then dict(idx) = True
                If vals(i) = "0" Then dict(idx) = False
            End If
        Next
        Return (dict, valuesPart)
    End Function

    Public Function RelayAllClear() As Boolean
        Dim resp As String = ""
        Dim ok = SendCommandVerifiedWithRetry("RELAY_ALL_CLEAR", resp)
        DelayIf(RelayDelayMs)
        Return ok AndAlso resp.StartsWith("OK", StringComparison.OrdinalIgnoreCase)
    End Function

    Public Function RelayAllSet() As Boolean
        Dim resp As String = ""
        Dim ok = SendCommandVerifiedWithRetry("RELAY_ALL_SET", resp)
        DelayIf(RelayDelayMs)
        Return ok AndAlso resp.StartsWith("OK", StringComparison.OrdinalIgnoreCase)
    End Function

    Public Function DigitalReadListSafe(pinsCsv As String) As Dictionary(Of Integer, Boolean)
        Dim resp As String = ""
        Dim cmd = $"DREADLIST {pinsCsv}"
        Dim ok = SendCommandVerifiedWithRetry(cmd, resp)
        If Not ok Then Return Nothing   ' คืน Nothing ได้ เพราะ Dictionary เป็น class

        ' คาดหวัง "VALUES 1,0,1"
        If Not resp.StartsWith("VALUES", StringComparison.OrdinalIgnoreCase) Then
            Logger?.Invoke($"{Prefix_String} : [ERR] Unexpected response: " & resp)
            Return Nothing
        End If

        Dim valuesPart As String = resp.Substring("VALUES".Length).Trim() ' "1,0,1"
        Dim vals = valuesPart.Split(","c).Select(Function(s) s.Trim()).ToArray()
        Dim pins = pinsCsv.Split(","c).Select(Function(s) s.Trim()).ToArray()

        If vals.Length <> pins.Length Then
            Logger?.Invoke($"{Prefix_String} : [ERR] Length mismatch between pins and values")
            Return Nothing
        End If

        Dim dict As New Dictionary(Of Integer, Boolean)
        For i = 0 To pins.Length - 1
            Dim pin As Integer
            If Not Integer.TryParse(pins(i), pin) Then
                Logger?.Invoke($"{Prefix_String} : [ERR] Bad pin: " & pins(i))
                Return Nothing
            End If
            Dim v As Boolean
            If vals(i) = "1" Then v = True
            If vals(i) = "0" Then v = False
            If vals(i) <> "0" AndAlso vals(i) <> "1" Then
                Logger?.Invoke($"{Prefix_String} : [ERR] Bad value: " & vals(i))
                Return Nothing
            End If
            dict(pin) = v
        Next

        Return dict
    End Function

    Public Function DigitalReadSafe(pin As Integer) As Boolean?
        Dim resp As String = ""
        Dim ok = SendCommandVerifiedWithRetry($"DREAD {pin}", resp)
        If Not ok Then Return Nothing
        DelayIf(GpioReadDelayMs) ' <—
        If resp.StartsWith("VALUE", StringComparison.OrdinalIgnoreCase) Then
            Dim parts = resp.Split(" "c)
            If parts.Length >= 2 Then Return (parts(1).Trim() = "1")
        End If
        Return Nothing
    End Function

    Public Function DigitalReadListSafe_Loop(pinsCsv As String) As Dictionary(Of Integer, Boolean)
        Dim result As New Dictionary(Of Integer, Boolean)
        Dim pins = pinsCsv.Split(","c).Select(Function(s) s.Trim()).
               Where(Function(s) s <> "").
               Select(Function(s) Convert.ToInt32(s)).ToArray()
        If pins.Length = 0 Then Return Nothing

        For Each pin In pins
            Dim v = DigitalReadSafe(pin)
            If v.HasValue Then
                result(pin) = v.Value
            Else
                Return Nothing
            End If
            DelayIf(GpioReadDelayMs) ' <— เว้นระหว่างแต่ละขา
        Next
        Return result
    End Function

    Public Function RelayWriteBinary(bits As String) As Boolean
        If String.IsNullOrWhiteSpace(bits) Then Return False

        Dim cleaned = New String(bits.Where(Function(ch) ch = "0"c OrElse ch = "1"c).ToArray())
        If cleaned.Length = 0 Then
            Logger?.Invoke($"{Prefix_String} : [ERR] RelayWriteBinary invalid bits: '{bits}'")
            Return False
        End If

        ' ปรับความยาวตาม RelayCount
        If RelayCount > 0 Then
            If cleaned.Length < RelayCount Then
                cleaned = cleaned.PadLeft(RelayCount, "0"c)
            ElseIf cleaned.Length > RelayCount Then
                ' ตัดทิ้งจากซ้าย (MSB เกิน)
                cleaned = cleaned.Substring(cleaned.Length - RelayCount)
            End If
        End If

        Dim resp As String = ""
        Dim cmd = $"RELAYBIN {cleaned}"
        Dim ok = SendCommandVerifiedWithRetry(cmd, resp)
        DelayIf(RelayDelayMs)
        Return ok AndAlso resp.StartsWith("OK", StringComparison.OrdinalIgnoreCase)
    End Function

    Public Function RelayReadBinary() As String
        Dim resp As String = ""
        Dim ok = SendCommandVerifiedWithRetry("RREADBIN", resp)
        If Not ok Then Return Nothing

        If Not resp.StartsWith("BIN", StringComparison.OrdinalIgnoreCase) Then
            Logger?.Invoke($"{Prefix_String} : [ERR] Unexpected response: " & resp)
            Return Nothing
        End If

        Dim bits As String = New String(resp.Substring(3).Trim().
                                    Where(Function(ch) ch = "0"c OrElse ch = "1"c).ToArray())
        If RelayCount > 0 Then
            If bits.Length < RelayCount Then
                bits = bits.PadLeft(RelayCount, "0"c)
            ElseIf bits.Length > RelayCount Then
                bits = bits.Substring(bits.Length - RelayCount)
            End If
        End If
        Return bits
    End Function

    Public Function RelayReadBinaryAsDict() As Dictionary(Of Integer, Boolean)
        Dim bits = RelayReadBinary()
        If String.IsNullOrEmpty(bits) Then Return Nothing

        Dim L = bits.Length
        Dim dict As New Dictionary(Of Integer, Boolean)(L)
        For r = 1 To L
            ' bits ขวาสุด = Relay1 → index = L - r
            dict(r) = (bits(L - r) = "1"c)
        Next
        Return dict
    End Function

    Public Function RelayWritePatch(triBits As String) As Boolean
        If String.IsNullOrWhiteSpace(triBits) Then Return False
        ' อนุญาตเฉพาะ 0/1/x/X/_ (ตัวอื่นตัดทิ้ง)
        Dim cleaned = New String(triBits.Where(Function(ch) ch = "0"c OrElse ch = "1"c OrElse ch = "x"c OrElse ch = "X"c OrElse ch = "_"c).ToArray())
        If cleaned.Length = 0 Then
            Logger?.Invoke($"{Prefix_String} : [ERR] RelayWritePatch invalid bits: '{triBits}'")
            Return False
        End If
        Dim resp As String = ""
        Dim cmd = $"RELAYPATCH {cleaned}"
        Dim ok = SendCommandVerifiedWithRetry(cmd, resp)
        DelayIf(RelayDelayMs)
        Return ok AndAlso resp.StartsWith("OK", StringComparison.OrdinalIgnoreCase)
    End Function

    Public Function RelayWriteMasked(maskBits As String, valueBits As String) As Boolean
        If String.IsNullOrWhiteSpace(maskBits) OrElse String.IsNullOrWhiteSpace(valueBits) Then Return False

        Dim mclean = New String(maskBits.Where(Function(ch) ch = "0"c OrElse ch = "1"c OrElse ch = "_"c).ToArray())
        Dim vclean = New String(valueBits.Where(Function(ch) ch = "0"c OrElse ch = "1"c OrElse ch = "_"c).ToArray())
        If mclean.Length = 0 OrElse vclean.Length = 0 Then
            Logger?.Invoke($"{Prefix_String} : [ERR] RelayWriteMasked invalid bits.")
            Return False
        End If

        ' ปรับความยาวให้เท่ากัน (ถ้า RelayCount ถูกตั้งไว้)
        If RelayCount > 0 Then
            If mclean.Length < RelayCount Then mclean = mclean.PadLeft(RelayCount, "0"c) Else mclean = mclean.Substring(mclean.Length - RelayCount)
            If vclean.Length < RelayCount Then vclean = vclean.PadLeft(RelayCount, "0"c) Else vclean = vclean.Substring(vclean.Length - RelayCount)
        End If

        Dim resp As String = ""
        Dim cmd = $"RELAYMASK {mclean} {vclean}"
        Dim ok = SendCommandVerifiedWithRetry(cmd, resp)
        DelayIf(RelayDelayMs)
        Return ok AndAlso resp.StartsWith("OK", StringComparison.OrdinalIgnoreCase)
    End Function

    Public Shared Function DictToBits(dict As Dictionary(Of Integer, Boolean),
                                  Optional relayCount As Integer = 0) As String
        If dict Is Nothing OrElse dict.Count = 0 Then Return ""
        If relayCount <= 0 Then relayCount = dict.Keys.Max()

        Dim sb As New Text.StringBuilder(relayCount)
        For r = relayCount To 1 Step -1 ' ซ้ายสุด = RelayMax
            sb.Append(If(dict.ContainsKey(r) AndAlso dict(r), "1", "0"))
        Next
        Return sb.ToString()
    End Function

    Public Shared Function BitsToDict(bits As String) As Dictionary(Of Integer, Boolean)
        If String.IsNullOrWhiteSpace(bits) Then Return New Dictionary(Of Integer, Boolean)
        Dim cleaned = New String(bits.Where(Function(ch) ch = "0"c OrElse ch = "1"c).ToArray())
        Dim L = cleaned.Length
        Dim dict As New Dictionary(Of Integer, Boolean)(L)
        For r = 1 To L
            dict(r) = (cleaned(L - r) = "1"c)
        Next
        Return dict
    End Function

    Private Sub DelayIf(ms As Integer)
        If ms > 0 Then Threading.Thread.Sleep(ms)
    End Sub





#Region "IDisposable"
    Public Sub Dispose() Implements IDisposable.Dispose
        If _disposed Then Return
        _disposed = True
        Try
            Close()
            _sp.Dispose()
        Catch
        End Try
    End Sub
#End Region
End Class
