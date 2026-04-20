Imports System.IO.Ports
Imports System.Text
Imports System.Text.RegularExpressions
Imports System.Threading
Imports System.Management
Imports System.IO
Imports System.Windows.Forms.VisualStyles.VisualStyleElement



Public Class Class_WTMK_Comport

    ' ====== Config & Logging ======
    Private _sp As SerialPort
    Private _portName As String
    Private _baudRate As Integer = 115200
    Private _dataBits As Integer = 8
    Private _parity As IO.Ports.Parity = IO.Ports.Parity.None
    Private _stopBits As IO.Ports.StopBits = IO.Ports.StopBits.One
    Private _handshake As Handshake = Handshake.None
    Private _clientExists As Boolean = False
    Private _loggingO As Logger
    Private ReadOnly _freqsR As ClassFreq
    Private ReadOnly _freqsL As ClassFreq
    ' ถ้ายังต้องการ flow เดิมแบบ login/oag
    Private ReadOnly _username As String = "root"
    Private ReadOnly _password As String = "il.es"

    ' ====== State ======
    Private _dataStr As String = ""

    Private _sendbuffer(511) As Byte
    Private _bytecount As Integer
    Private _noReadEcho As Boolean = True
    Private _echoTimout As Integer = 2

    Public bConnected As Boolean = False
    Public Property Prefix_String As String = "WTMK"
    ' ====== CTORs ======
    Public Sub New(portName As String, baudRate As Integer)
        ' Handle port name (support both "5" and "COM5")
        If portName.StartsWith("COM", StringComparison.OrdinalIgnoreCase) Then
            _portName = portName
        Else
            _portName = "COM" & portName
        End If

        _baudRate = baudRate
        _dataBits = 8
        _parity = IO.Ports.Parity.None
        _stopBits = IO.Ports.StopBits.One
    End Sub

    ''' <summary>
    ''' Constructor with port name, baud rate and logger
    ''' </summary>
    Public Sub New(portName As String, baudRate As Integer, loggingO As Logger)
        Me.New(portName, baudRate)
        _loggingO = loggingO
    End Sub

    ''' <summary>
    ''' Constructor with full COM port configuration
    ''' </summary>
    Public Sub New(portName As String, baudRate As Integer, dataBits As Integer,
              parity As String, stopBits As Integer)
        ' Handle port name
        If portName.StartsWith("COM", StringComparison.OrdinalIgnoreCase) Then
            _portName = portName
        Else
            _portName = "COM" & portName
        End If

        _baudRate = baudRate

        ' Set data bits
        If dataBits >= 5 AndAlso dataBits <= 8 Then
            _dataBits = dataBits
        Else
            _dataBits = 8
        End If

        ' Set parity
        Select Case parity.ToUpper()
            Case "N"
                _parity = IO.Ports.Parity.None
            Case "E"
                _parity = IO.Ports.Parity.Even
            Case "O"
                _parity = IO.Ports.Parity.Odd
            Case "M"
                _parity = IO.Ports.Parity.Mark
            Case "S"
                _parity = IO.Ports.Parity.Space
            Case Else
                _parity = IO.Ports.Parity.None
        End Select

        ' Set stop bits
        Select Case stopBits
            Case 1
                _stopBits = IO.Ports.StopBits.One
            Case 2
                _stopBits = IO.Ports.StopBits.Two
            Case Else
                _stopBits = IO.Ports.StopBits.One
        End Select
    End Sub

    ''' <summary>
    ''' Constructor with full config and logger
    ''' </summary>
    Public Sub New(portName As String, baudRate As Integer, dataBits As Integer,
              parity As String, stopBits As Integer, loggingO As Logger)
        Me.New(portName, baudRate, dataBits, parity, stopBits)
        _loggingO = loggingO
    End Sub
    ' ====== Connect / Close ======
    Public Function Connect() As Boolean

        Try
            _sp = New SerialPort(_portName, _baudRate, _parity, _dataBits, _stopBits) With {
                .Handshake = _handshake,
                .Encoding = Encoding.ASCII,
                .ReadTimeout = 500,   ' ms
                .WriteTimeout = 500   ' ms
            }
            _sp.Open()
            LogWrite($"Opening serial {_portName} @ {_baudRate} ...")
            Console.WriteLine($"Opening serial {_portName} @ {_baudRate} ...")
            _clientExists = _sp.IsOpen

            Return _clientExists
        Catch ex As Exception
            LogWrite("ex type:   " & ex.GetType().FullName)
            LogWrite("exception ---> " & ex.Message)
            Console.WriteLine("Problem opening serial port.")
            _clientExists = False
            Return _clientExists
        End Try
    End Function

    Public Sub Close()
        If _clientExists AndAlso _sp IsNot Nothing Then
            Try
                If _sp.IsOpen Then _sp.Close()
                _clientExists = False
                LogWrite($"Close serial {_portName} @ {_baudRate} ...")
            Catch ex As Exception
                LogWrite("ex type:   " & ex.GetType().FullName)
                LogWrite("exception ---> " & ex.Message)
            End Try
        End If
    End Sub

    ' ====== High-level Helpers ======
    Function SearchString(searchStr As String, Optional timeout As Integer = 10) As Boolean
        Dim resStr As String = ReadUntil(searchStr, timeout:=timeout)
        If resStr.Contains(searchStr) Then Return True
        Return False
    End Function

    ' NOTE: คง signature เดิม (As String) เพื่อความเข้ากันได้ แม้จะคืนค่าเป็น True/False
    Function StartLoginEclipse(Optional oagTimeout As Integer = 45) As String
        Dim res As Boolean
        LogWrite("login..")
        VbSleep(500)

        res = SearchString("login")
        If res = False Then
            LogWrite("Error connection!")
            Return False
        End If
        LogWrite(".")
        Write(_username)
        VbSleep(200)
        LogWrite(".")
        Write(_password)
        VbSleep(1500)
        LogWrite(".")
        res = SearchString("#")
        If res = False Then
            LogWrite("Error login!")
            Return False
        End If
        LogWrite(".")
        Write("oag")
        VbSleep(3000)
        LogWrite(".")
        res = SearchString("terminal", timeout:=oagTimeout)
        If res = False Then
            LogWrite("Error oag!")
            Return False
        End If
        LogWrite("OK" & vbNewLine)
        Return res
    End Function

    Function TestHDS() As Boolean
        Dim res As Boolean
        LogWrite("Inint..")
        VbSleep(500)
        Write(vbNewLine)
        VbSleep(200)
        Write("cd ctu")
        VbSleep(200)
        res = SearchString("NCC>")
        If res = False Then
            LogWrite("Error connection!" & vbNewLine)
            Return False
        End If
        LogWrite("OK" & vbNewLine)
        Return res
    End Function

    ' ====== Write / Read ======
    Function Write(text As String) As Boolean
        Try
            If Not _clientExists OrElse _sp Is Nothing OrElse Not _sp.IsOpen Then
                LogWrite("Serial not open.")
                Return False
            End If

            _sendbuffer = Encoding.ASCII.GetBytes(text)
            _sp.Write(_sendbuffer, 0, text.Length)
            LogWrite(text)
            _dataStr = ""

            VbSleep(5 * text.Length)

            Dim timeoutEco = 10 * _echoTimout
            Dim timeoutEcoCnt = 0

            ' Flush echo (หากอุปกรณ์ echo กลับมา)
            Do
                VbSleep(100)
                ReadAvailableToVoid() ' อ่านทิ้งเพื่อล้าง echo ลงใน _dataStr (แต่เราไม่ใช้ค่าที่นี่)
                timeoutEcoCnt += 1
            Loop Until _dataStr.Contains(text) Or _noReadEcho Or timeoutEcoCnt >= timeoutEco

            ' ส่ง CR เหมือนเดิม
            _sp.Write(New Byte() {CByte(13)}, 0, 1)
            VbSleep(10)
        Catch ex As Exception
            LogWrite("ex type:   " & ex.GetType().FullName)
            LogWrite("exception ---> " & ex.Message)
            Return False
        End Try
        Return True
    End Function

    Function WriteSpChars(bytes As Byte()) As Boolean
        Try
            If Not _clientExists OrElse _sp Is Nothing OrElse Not _sp.IsOpen Then
                LogWrite("Serial not open.")
                Return False
            End If
            _sp.Write(bytes, 0, bytes.Length)

            ' Log: แปลงเฉพาะที่พิมพ์ได้ (control char จะมองไม่เห็น)
            LogWrite(Encoding.ASCII.GetString(bytes, 0, bytes.Length))
            VbSleep(100)
            VbSleep(5 * bytes.Length)
        Catch ex As Exception
            LogWrite("ex type:   " & ex.GetType().FullName)
            LogWrite("exception ---> " & ex.Message)
            Return False
        End Try
        Return True
    End Function

    Private Sub ReadAvailableToVoid()
        Try
            If _sp Is Nothing OrElse Not _sp.IsOpen Then Exit Sub
            Dim avail = _sp.BytesToRead
            If avail > 0 Then
                Dim buf(Math.Min(avail, 512) - 1) As Byte
                _bytecount = _sp.Read(buf, 0, buf.Length)
                Dim tmp = Encoding.ASCII.GetString(buf, 0, _bytecount)
                _dataStr = tmp ' เก็บค่าไว้ให้ loop ภายนอกตรวจ
            End If
        Catch
            ' ignore read timeouts
        End Try
    End Sub

    'Function ReadUntil(term As String,
    '                   Optional timeout As Integer = 10,
    '                   Optional termCount As Integer = 1,
    '                   Optional sendCrAfterTimout As Boolean = False,
    '                   Optional searcExact As Boolean = False,
    '                   Optional firstTerm As String = "",
    '                   Optional errorReadback As String = "") As String

    '    Dim tmp As String = ""
    '    Dim res As String = ""
    '    Dim cter As Integer = 0
    '    timeout *= 1000
    '    Dim retryed = False

    '    Try
    '        Do
    '            VbSleep(100)

    '            ' อ่านทั้งหมดที่รออยู่
    '            Dim readSomething As Boolean = False
    '            Do
    '                Dim avail = If(_sp IsNot Nothing AndAlso _sp.IsOpen, _sp.BytesToRead, 0)
    '                If avail <= 0 Then Exit Do

    '                Dim chunk(Math.Min(avail, 512) - 1) As Byte
    '                Dim got = _sp.Read(chunk, 0, chunk.Length)
    '                If got > 0 Then
    '                    tmp = Encoding.ASCII.GetString(chunk, 0, got)

    '                    ' ปรับ CR/LF ให้รูปแบบเดียวกัน
    '                    tmp = Replace(tmp, vbLf, vbCr, 1, -1)
    '                    tmp = Replace(tmp, vbCr & vbCr, vbCr, 1, -1)
    '                    tmp = Replace(tmp, vbCr, vbCrLf, 1, -1)
    '                    tmp = Replace(tmp, vbCrLf & vbCrLf, vbCrLf, 1, -1)

    '                    res &= tmp
    '                    readSomething = True
    '                End If
    '            Loop

    '            If Not readSomething Then cter += 1
    '            VbSleep(10)

    '            If (Not errorReadback = "") AndAlso res.Contains(errorReadback) Then
    '                LogWrite("Error Readback occurred---> " & res)
    '                res = errorReadback
    '                Exit Do

    '            ElseIf (Not firstTerm = "") AndAlso res.Contains(firstTerm) Then
    '                LogWrite("Before cutting---> " & res)
    '                res = res.Substring(res.IndexOf(firstTerm) + firstTerm.Length)
    '                LogWrite("After cutting---> " & res)
    '                firstTerm = ""

    '            ElseIf firstTerm = "" AndAlso ((res.Contains(term) AndAlso searcExact = False) _
    '                    Or (res.Split(vbCrLf).Last().Trim() = term AndAlso searcExact = True)) Then
    '                termCount -= termCount

    '            ElseIf cter > timeout / 110 Then
    '                If sendCrAfterTimout AndAlso Not retryed Then
    '                    _sp.Write(New Byte() {CByte(13)}, 0, 1) ' ส่ง CR กระตุก prompt
    '                    VbSleep(500)
    '                    retryed = True
    '                    LogWrite("TIMEOUT RETRY: timeout occurred sending Cr....")
    '                Else
    '                    LogWrite("timeout res---> " & res)
    '                    res = "Error, timeout!"
    '                    Exit Do
    '                End If
    '            End If
    '        Loop Until termCount < 1

    '    Catch ex As Exception
    '        LogWrite("exception res---> " & res)
    '        LogWrite("ex type:   " & ex.GetType().FullName)
    '        LogWrite("exception ---> " & ex.Message)
    '        res = "Error, exception!"
    '    End Try

    '    Return res
    'End Function

    ' ====== Logging & Properties ======


    Function ReadUntil(term As String,
                   Optional timeout As Integer = 10,
                   Optional termCount As Integer = 1,
                   Optional sendCrAfterTimout As Boolean = False,
                   Optional searcExact As Boolean = False,
                   Optional firstTerm As String = "",
                   Optional errorReadback As String = "") As String

        Dim tmp As String = ""
        Dim res As String = ""
        Dim cter As Integer = 0
        Dim retryed = False

        Dim termFoundCount As Integer = 0
        timeout *= 1000 ' Sec -> ms
        Try
            Do
                VbSleep(100)

                ' Read everything available
                Dim readSomething As Boolean = False
                Do
                    Dim avail = If(_sp IsNot Nothing AndAlso _sp.IsOpen, _sp.BytesToRead, 0)
                    If avail <= 0 Then Exit Do

                    Dim chunk(Math.Min(avail, 512) - 1) As Byte
                    Dim got = _sp.Read(chunk, 0, chunk.Length)
                    If got > 0 Then
                        tmp = Encoding.ASCII.GetString(chunk, 0, got)
                        ' Normalize line endings
                        tmp = tmp.Replace(vbLf, vbCr).Replace(vbCr & vbCr, vbCr).Replace(vbCr, vbCrLf).Replace(vbCrLf & vbCrLf, vbCrLf)

                        res &= tmp
                        readSomething = True
                    End If
                Loop

                If Not readSomething Then cter += 1
                VbSleep(10)

                If Not String.IsNullOrEmpty(errorReadback) AndAlso res.Contains(errorReadback) Then
                    LogWrite("Error Readback occurred---> " & res)
                    Return errorReadback

                ElseIf Not String.IsNullOrEmpty(firstTerm) AndAlso res.Contains(firstTerm) Then
                    LogWrite("Before cutting---> " & res)
                    res = res.Substring(res.IndexOf(firstTerm) + firstTerm.Length)
                    LogWrite("After cutting---> " & res)
                    firstTerm = ""

                Else
                    ' Term match check
                    If searcExact Then
                        If res.Split({vbCrLf}, StringSplitOptions.None).Last().Trim() = term Then
                            termFoundCount += 1
                        End If
                    Else
                        Dim occurrences = res.Split(New String() {term}, StringSplitOptions.None).Length - 1
                        If occurrences > 0 Then
                            termFoundCount += occurrences
                        End If
                    End If
                End If

                If cter > timeout / 110 Then
                    If sendCrAfterTimout AndAlso Not retryed Then
                        _sp.Write(New Byte() {CByte(13)}, 0, 1) ' Send CR
                        VbSleep(500)
                        retryed = True
                        LogWrite("TIMEOUT RETRY: timeout occurred sending Cr....")
                    Else
                        LogWrite("timeout res---> " & res)
                        Return "Error, timeout!"
                    End If
                End If
            Loop Until termFoundCount >= termCount

        Catch ex As Exception
            LogWrite("exception res---> " & res)
            LogWrite("ex type:   " & ex.GetType().FullName)
            LogWrite("exception ---> " & ex.Message)
            Return "Error, exception!"
        End Try

        Return res
    End Function
    Public Sub LogWrite(outStr As String)
        If _loggingO Is Nothing Then
            Console.WriteLine(outStr)
        Else
            _loggingO.AddLine($"{Prefix_String}: " & outStr)

        End If
    End Sub

    Public Property NoReadEcho As Boolean
        Get
            Return _noReadEcho
        End Get
        Set(value As Boolean)
            _noReadEcho = value
        End Set
    End Property

    Public Property EchoTimout As Integer
        Get
            Return _echoTimout
        End Get
        Set(value As Integer)
            _echoTimout = value
        End Set
    End Property

    Public Sub VbSleep(t As Integer)
        Dim interval As Integer = t / 50
        Do
            Application.DoEvents()
            Thread.Sleep(50)
            interval -= 1
        Loop While interval > 0
    End Sub



#Region "WTM4K Functions"

    'Public Function LoginWTM4k_(prompt As String) As Boolean
    '    '_Comport_WTM4k.WriteSpChars({3})
    '    _Comport_WTM4k.Write(vbCr)
    '    Dim retBeforeLogin = _Comport_WTM4k.ReadUntil(">", timeout:=3, termCount:=2, sendCrAfterTimout:=False)
    '    If TrimExtra(retBeforeLogin, _trimChars).Trim().EndsWith(">") Then

    '        ExitLevel("#")
    '    End If
    '    _Comport_WTM4k.Write(vbCr)
    '    Dim ret = _Comport_WTM4k.ReadUntil(prompt, sendCrAfterTimout:=False)
    '    If TrimExtra(ret, _trimChars).Trim().EndsWith(prompt) Then
    '        LogWrite("Login OK")
    '        Return True
    '    End If
    '    ' _Comport_WTM4k.WriteSpChars({3})
    '    _Comport_WTM4k.Write(vbCr)
    '    LogWrite(_Comport_WTM4k.ReadUntil("in:", timeout:=3, sendCrAfterTimout:=False))
    '    _Comport_WTM4k.Write("root")
    '    LogWrite(_Comport_WTM4k.ReadUntil("assword:", timeout:=2, sendCrAfterTimout:=False))
    '    _Comport_WTM4k.Write("root")
    '    LogWrite(_Comport_WTM4k.ReadUntil(prompt, timeout:=3, sendCrAfterTimout:=False))
    '    '_Comport_WTM4k.WriteSpChars({3})
    '    _Comport_WTM4k.Write(vbCr)
    '    ret = _Comport_WTM4k.ReadUntil(prompt, sendCrAfterTimout:=True)
    '    LogWrite("Prompt after login : " & ret)
    '    If TrimExtra(ret, _trimChars).Trim().EndsWith(prompt) Then
    '        LogWrite("Login OK")
    '        Dim ret2 As String = ""
    '        _Comport_WTM4k.Write(vbCr)
    '        Do
    '            ret2 = _Comport_WTM4k.ReadUntil(prompt, timeout:=2, sendCrAfterTimout:=False)
    '            LogWrite("Clearing prompt: " & ret2)
    '        Loop Until Not ret2.Contains(prompt)
    '        Return True
    '    Else
    '        Return False
    '    End If
    'End Function

    Public Function LoginWTM4k_(prompt As String) As Boolean
        Try
            ' ส่ง carriage return เพื่อเรียก prompt เบื้องต้น
            _Comport_WTM4k.Write(vbCr)
            Dim retBeforeLogin = _Comport_WTM4k.ReadUntil(">", timeout:=3, termCount:=2, sendCrAfterTimout:=False)

            If TrimExtra(retBeforeLogin, _trimChars).Trim().EndsWith(">") Then
                ExitLevel("#") ' ถ้าเจอ prompt > สองครั้งให้ exit level
            End If

            ' ส่ง cr และอ่านจนเจอ prompt ที่ต้องการ
            _Comport_WTM4k.Write(vbCr)
            Dim ret = _Comport_WTM4k.ReadUntil(prompt, sendCrAfterTimout:=False)
            If TrimExtra(ret, _trimChars).Trim().EndsWith(prompt) Then
                LogWrite("Login OK")
                Return True ' ถ้าพร้อม prompt อยู่แล้ว ถือว่า login สำเร็จ
            End If

            ' เริ่มส่ง username/password หากยังไม่ได้ prompt
            _Comport_WTM4k.Write(vbCr)
            LogWrite(_Comport_WTM4k.ReadUntil("in:", timeout:=3, sendCrAfterTimout:=False)) ' รอ user prompt
            _Comport_WTM4k.Write("root") ' ส่ง username
            LogWrite(_Comport_WTM4k.ReadUntil("assword:", timeout:=2, sendCrAfterTimout:=False)) ' รอ password prompt
            _Comport_WTM4k.Write("root") ' ส่ง password
            LogWrite(_Comport_WTM4k.ReadUntil(prompt, timeout:=3, sendCrAfterTimout:=False)) ' รอ prompt หลัง login

            ' ส่ง cr และอ่านจนเจอ prompt คาดหวัง
            _Comport_WTM4k.Write(vbCr)
            ret = _Comport_WTM4k.ReadUntil(prompt, sendCrAfterTimout:=True)
            LogWrite("Prompt after login : " & ret)

            If TrimExtra(ret, _trimChars).Trim().EndsWith(prompt) Then
                LogWrite("Login OK")

                ' ลูปเคลียร์ prompt ซ้ำที่อาจตกค้าง
                Dim ret2 As String = ""
                _Comport_WTM4k.Write(vbCr)
                Do
                    ret2 = _Comport_WTM4k.ReadUntil(prompt, timeout:=2, sendCrAfterTimout:=False)
                    LogWrite("Clearing prompt: " & ret2)
                Loop Until Not ret2.Contains(prompt)

                Return True
            Else
                Return False
            End If

        Catch ex As Exception
            LogWrite($"Login Exception: {ex.Message}")
            Return False
        End Try
    End Function


    Function TrimExtra(inString As String, inList As Byte()) As String
        Dim outString As String = inString
        Dim itemByte As Byte() = New Byte() {0}
        For Each item In inList
            itemByte(0) = item
            outString = outString.Replace(Encoding.ASCII.GetString(itemByte), "")
        Next
        Return outString
    End Function

    Public Function DUTModemLocked(Optional rfm As Integer = 1) As Boolean
        For i = 1 To 40
            If ModemStatCheckLocked(ModemStat(">", rfm:=rfm)) Then
                Return True
            End If
            LogWrite("Modem not locked after " & i.ToString() & "s.")
            Thread.Sleep(1500)
        Next
        Return False
    End Function

    Public Function DUTERFMModemLocked(Optional erfm As Integer = 1) As Boolean
        For i = 1 To 40
            If ERFMModemStatCheckLocked(ERFMModemStat(">", erfm:=erfm)) Then
                Return True
            End If
            LogWrite("Modem not locked after " & i.ToString() & "s.")
            Thread.Sleep(1500)
        Next
        Return False
    End Function


    Private Sub Disconnect()
        _Comport_WTM4k.Close()
    End Sub

    Public Function ReadListFromTelnetUntil(term As String, Optional timeout As Integer = 20, Optional termCount As Integer = 1, Optional searcExact As Boolean = False) As String()
        Dim readData = _Comport_WTM4k.ReadUntil(term, timeout, termCount, sendCrAfterTimout:=True, searcExact:=searcExact)
        LogWrite(readData)
        Return readData.Split(vbCrLf)
    End Function

    Public Function GetDataFromList(listString As String(), pattern As String) As String
        Return RemoveHeadDesription(FilterString(listString, pattern), pattern)
    End Function

    Public Function GetDataFromList(listString As String(), index As Integer) As String
        Return listString(index).Trim()
    End Function

    Public Function FilterString(listString As String(), inString As String) As String
        Dim filterStringTmp = listString.Where(Function(x) x.Trim().StartsWith(inString))
        If filterStringTmp.Any() Then
            Return filterStringTmp.Last().Trim()
        End If
        Return CnsNaNString
    End Function

    Public Function RemoveHeadDesription(inString As String, pattern As String)
        Return inString.Replace(pattern, "").Trim()
    End Function

    Public Function FindViaRegex(inStrinArr As String(), inRegEx As String) As String
        Dim joinedString = String.Join(vbCr, inStrinArr)
        Try
            Dim searcRegEx = New Regex(inRegEx)
            Dim match = searcRegEx.Match(joinedString)
            Return match.Groups(1).Value
        Catch ex As Exception
            LogWrite(ex.ToString())
            Return CnsNaNString
        End Try
    End Function

    Public Function FindViaRegex(inStrinArr As String, inRegEx As String) As String
        Try
            Dim match = Regex.Matches(inStrinArr, inRegEx, RegexOptions.Singleline)
            Return match.Item(0).Groups(1).Value
        Catch ex As Exception
            LogWrite(ex.ToString())
            Return CnsNaNString
        End Try
    End Function


    Public Function GetFRUSpm(prompt As String) As String()
        _Comport_WTM4k.Write("fru --read-spm")
        Return ReadListFromTelnetUntil(prompt)
    End Function

    Public Function GetFRURfm(prompt As String) As String()
        _Comport_WTM4k.Write("fru --read-rfm1")
        Return ReadListFromTelnetUntil(prompt)
    End Function


    Public Function GetSerial(dataFru As String()) As String
        Dim ret = GetDataFromList(dataFru, "Product Serial Number :")
        LogWrite("Product Serial Number : " & ret)
        Return ret
    End Function

    Public Function GetPN(dataFru As String()) As String
        Dim ret = GetDataFromList(dataFru, "Product Part/Model Number :")
        LogWrite("Product Part/Model Number : " & ret)
        Return ret
    End Function

    Public Function GetRev(dataFru As String()) As String
        Dim ret = GetDataFromList(dataFru, "Product Version :")
        LogWrite("Product Version : " & ret)
        Return ret
    End Function

    Public Function GetODUSerial(dataFru As String()) As String
        Dim ret = dataFru(18).Trim()
        LogWrite("Product Serial Number : " & ret)
        Return ret
    End Function

    Public Function GetODUPN(dataFru As String()) As String
        Dim ret = dataFru(16).Trim()
        LogWrite("Product Part/Model Number : " & ret)
        Return ret
    End Function

    Public Function GetODURev(dataFru As String()) As String
        Dim ret = dataFru(17).Trim()
        LogWrite("Product Version : " & ret)
        Return ret
    End Function

    Public Function GetBordProductName(dataFru As String()) As String
        Dim ret = GetDataFromList(dataFru, "Board Product Name :")
        LogWrite("Board Product Name : " & ret)
        Return ret
    End Function

    Public Function GetBordBand(dataFru As String()) As String
        Dim ret = GetDataFromList(dataFru, "Frequency Band :")
        LogWrite("Frequency Band :" & ret)
        Return ret
    End Function

    Public Function GetOMTorCPL(dataFru As String()) As Boolean
        Dim retStr = GetDataFromList(dataFru, "OMT or CPL :")
        LogWrite("OMT or CPL : " & retStr)
        If retStr.ToUpper() = "OMT" Then
            Return True
        Else
            Return False
        End If
    End Function

    Public Function GetVersion(prompt As String) As String
        _Comport_WTM4k.Write("cat /etc/version")
        Dim ret = ReadListFromTelnetUntil(prompt)
        LogWrite(ret.ToString())
        If ret.Length > 1 Then
            Return ret(1).Trim()
        Else
            Return CnsNaNString
        End If
    End Function

    Public Function GetTemperature(prompt As String) As String
        _Comport_WTM4k.Write("sensors")
        Dim ret = GetDataFromList(ReadListFromTelnetUntil(prompt), "temp1:").Replace("C", "").Replace("+", "").Trim()
        LogWrite("Parsed temperature:::: " & ret)
        Return ret
    End Function

    Public Function StartRFMDebug(prompt As String, Optional rfm As Integer = 1) As Boolean
        _Comport_WTM4k.Write($"rfm_debug_cli.sh start RFM{rfm}")
        Dim ret = _Comport_WTM4k.ReadUntil(prompt, termCount:=2, sendCrAfterTimout:=True)
        LogWrite(ret)
        If ret.Trim().EndsWith(prompt) Then
            LogWrite("RFM debug started.")
            Return True
        Else
            Return False
        End If
    End Function

    Public Function GoToRFM(prompt As String, Optional rfm As Integer = 1) As Boolean
        If rfm = 1 Then
            _Comport_WTM4k.Write("telnet localhost 20030")
        Else
            _Comport_WTM4k.Write("telnet localhost 20031")
        End If
        Thread.Sleep(300)
        _Comport_WTM4k.Write("")
        Thread.Sleep(300)
        _Comport_WTM4k.Write("")
        Dim ret = _Comport_WTM4k.ReadUntil(prompt, termCount:=2, sendCrAfterTimout:=True, searcExact:=True)
        LogWrite("Prompt RFM telnet: " & ret)
        If TrimExtra(ret, _trimChars).Trim().EndsWith(prompt) Then
            LogWrite("RFM OK")
            Return True
        Else
            LogWrite("RFM PROBLEM!!!")
            Return False
        End If
    End Function

    Public Function GetFRUIFM(prompt As String) As String()
        _Comport_WTM4k.Write("fru-read ifm")
        Return ReadListFromTelnetUntil(prompt, searcExact:=True)
    End Function

    Public Function GetFRURFMRFM(prompt As String) As String()
        _Comport_WTM4k.Write("fru-read rfm")
        Return ReadListFromTelnetUntil(prompt, searcExact:=True)
    End Function

    Public Function GoToModem(prompt As String) As Boolean
        _Comport_WTM4k.NoReadEcho = False
        _Comport_WTM4k.Write("telnet localhost 20023")
        _Comport_WTM4k.Write("")
        Dim ret = _Comport_WTM4k.ReadUntil(prompt, termCount:=2, sendCrAfterTimout:=True)
        LogWrite("Prompt Modem telnet: " & ret)
        If TrimExtra(ret, _trimChars).Trim().EndsWith(prompt) Then
            LogWrite("Modem OK")
            Return True
        Else
            Return False
        End If
    End Function

    Public Function ExitLevel(prompt As String) As Boolean
        _Comport_WTM4k.NoReadEcho = True
        _Comport_WTM4k.WriteSpChars({29})
        _Comport_WTM4k.ReadUntil("exit telnet", sendCrAfterTimout:=True)
        _Comport_WTM4k.Write("e")
        Dim ret = _Comport_WTM4k.ReadUntil(prompt, sendCrAfterTimout:=True)
        If TrimExtra(ret, _trimChars).Trim().EndsWith(prompt) Then
            LogWrite("Exit OK")
            Return True
        Else
            Return False
        End If
    End Function


    Public Function ModemResetHard(prompt As String) As Boolean
        _Comport_WTM4k.Write("modem reset hard")
        Dim ret = _Comport_WTM4k.ReadUntil(prompt, termCount:=2, sendCrAfterTimout:=True)
        LogWrite(ret)
        If TrimExtra(ret, _trimChars).Trim().EndsWith(prompt) Then
            LogWrite("Modem reset hard OK")
            Return True
        Else
            Return False
        End If
    End Function

    Public Function ProfileSet(prompt As String, Optional bw As String = "056", Optional rfm As Integer = 1, Optional prbs As Boolean = True, Optional profileSku As String = "100") As Boolean
        Dim prbsString = ""
        If prbs Then
            prbsString = "prbs"
        End If
        _Comport_WTM4k.Write("profile set " & rfm & " " & profileSku & bw & " " & prbsString)
        Dim ret = _Comport_WTM4k.ReadUntil(prompt, termCount:=2, sendCrAfterTimout:=True)
        LogWrite(ret)


        If TrimExtra(ret, _trimChars).Trim().EndsWith(prompt) Then
            LogWrite("Profile Set")
            Return True
        Else
            Return False
        End If
    End Function

    Public Function ProfileLoad(prompt As String, Optional bw As String = "056", Optional rfm As Integer = 1, Optional prbs As Boolean = True, Optional profileSku As String = "100") As Boolean
        Dim prbsString = ""
        If prbs Then
            prbsString = "prbs"
        End If
        _Comport_WTM4k.Write("profile load " & rfm & " " & profileSku & bw & " " & prbsString)
        Dim ret = _Comport_WTM4k.ReadUntil(prompt, termCount:=2, sendCrAfterTimout:=True)
        LogWrite(ret)
        If ret.Trim().EndsWith(prompt) Then
            LogWrite("Profile Load")
            Return True
        Else
            Return False
        End If
    End Function

    Public Function ModemAcmOff(prompt As String, Optional rfm As Integer = 1) As Boolean
        _Comport_WTM4k.Write("modem acm " & rfm & " off")
        Dim ret = _Comport_WTM4k.ReadUntil(prompt, termCount:=2, sendCrAfterTimout:=True)
        LogWrite(ret)
        If ret.Trim().EndsWith(prompt) Then
            LogWrite("ACM OFF")
            Return True
        Else
            Return False
        End If
    End Function

    Public Function TxMuteOff(prompt As String, Optional rfm As Integer = 1) As Boolean
        _Comport_WTM4k.Write("rfm txmute " & rfm & " off")
        Dim ret = _Comport_WTM4k.ReadUntil(prompt, termCount:=2, sendCrAfterTimout:=True)
        LogWrite(ret)
        If ret.Trim().EndsWith(prompt) Then
            LogWrite("Mute OFF")
            Return True
        Else
            Return False
        End If


    End Function

    Public Function TxMute(prompt As String, state As Boolean, Optional rfm As Integer = 1) As Boolean
        Dim cmd = ""

        Dim sstatus = ""

        LogWrite($"Getting tx mute on status for rfm {rfm}")
        Dim stxmute = _Comport_WTM4k.GetTxMute(">").Trim()

        LogWrite("Rfm 1 txmute is " & stxmute)
        If state = True Then
            sstatus = "ON"
        Else
            sstatus = "OFF"
        End If

        If sstatus.ToUpper = stxmute Then
            LogWrite("Rfm is already muted " & sstatus)
            Return True
        Else
            If state = True Then
                cmd = "rfm txmute " & rfm & " on"

            Else
                cmd = "rfm txmute " & rfm & " off"

            End If
            _Comport_WTM4k.Write(cmd)
            Dim ret = _Comport_WTM4k.ReadUntil(prompt, termCount:=2, sendCrAfterTimout:=True)
            LogWrite(ret)


            If TrimExtra(ret, _trimChars).Trim().EndsWith(prompt) Then
                LogWrite("Rfm 1 txmute is " & sstatus)
                Return True
            Else
                Return False
            End If
        End If

    End Function

    Public Function ModemXPICSet(prompt As String, Optional rfm As Integer = 1) As Boolean
        _Comport_WTM4k.Write("modem xpic-set " & rfm & " on")
        Dim ret = _Comport_WTM4k.ReadUntil(prompt, termCount:=2, sendCrAfterTimout:=True)
        LogWrite(ret)
        If ret.Trim().EndsWith(prompt) Then
            LogWrite("XPIC Set")
            Return True
        Else
            Return False
        End If
    End Function

    Public Function ModemPreamble(prompt As String, Optional rfm As Integer = 1) As Boolean
        _Comport_WTM4k.Write("modem preamble " & rfm & " " & rfm - 1)
        Dim ret = _Comport_WTM4k.ReadUntil(prompt, termCount:=2, sendCrAfterTimout:=True)
        LogWrite(ret)
        If ret.Trim().EndsWith(prompt) Then
            LogWrite("Modem preamble set to " & rfm - 1)
            Return True
        Else
            Return False
        End If
    End Function

    Public Function ModemEthConfig(prompt As String, Optional rfm As Integer = 1) As Boolean
        _Comport_WTM4k.Write("modem eth-config " & rfm)
        Dim ret = _Comport_WTM4k.ReadUntil(prompt, termCount:=2, sendCrAfterTimout:=True)
        LogWrite(ret)
        If ret.Trim().EndsWith(prompt) Then
            LogWrite("Ethernet configured...")
            Return True
        Else
            Return False
        End If
    End Function

    Public Function ModemTxRxStart(prompt As String, Optional rfm As Integer = 1) As Boolean
        _Comport_WTM4k.Write("modem txrxstart " & rfm)
        Dim ret = _Comport_WTM4k.ReadUntil(prompt, termCount:=2, sendCrAfterTimout:=True)
        LogWrite(ret)
        If ret.Trim().EndsWith(prompt) Then
            LogWrite("TxRx operation started...")
            Return True
        Else
            Return False
        End If
    End Function

    Public Function ModemBerCountersOn(prompt As String, Optional rfm As Integer = 1) As Boolean
        _Comport_WTM4k.Write("modem ber-set " & rfm & " enable")
        Dim ret = _Comport_WTM4k.ReadUntil(prompt, termCount:=2, sendCrAfterTimout:=True)
        LogWrite(ret)
        If ret.Trim().EndsWith(prompt) Then
            LogWrite("Modem BER SET.")
            Return True
        Else
            Return False
        End If
    End Function

    Public Function FreqSet(prompt As String, Optional bw As String = "056", Optional rfm As Integer = 1) As Boolean
        'TODO BW
        Dim freqs As ClassFreq
        If rfm = 1 Then
            freqs = _freqsR
        Else
            freqs = _freqsL
        End If
        _Comport_WTM4k.Write("rfm freq-set " & rfm & " 1 " & freqs.GetTxFreq() & " " & freqs.GetRxFreq() & " " & Integer.Parse(bw).ToString() & " MHz")
        Dim ret = _Comport_WTM4k.ReadUntil(prompt, termCount:=2, sendCrAfterTimout:=True)
        LogWrite(ret)
        If ret.Trim().EndsWith(prompt) Then
            LogWrite("Freq set")
            Return True
        Else
            Return False
        End If
    End Function

    Public Function FreqSet_PA(prompt As String, TxFreq As String, RxFreq As String, Optional bw As String = "056", Optional rfm As Integer = 1) As Boolean
        _Comport_WTM4k.Write("rfm freq-set " & rfm & " 1 " & $"{TxFreq} {RxFreq} {Integer.Parse(bw).ToString()} MHz")
        Dim ret = _Comport_WTM4k.ReadUntil(prompt, termCount:=2, sendCrAfterTimout:=True)
        LogWrite(ret)

        If TrimExtra(ret, _trimChars).Trim().EndsWith(prompt) Then
            LogWrite($"Freq set Tx:{TxFreq} Rx:{RxFreq} BW:{Integer.Parse(bw).ToString()} MHz")
            Return True
        Else
            Return False
        End If
    End Function

    Public Function TxPowerSet(prompt As String, power As Double, powerOffset As Double, Optional rfm As Integer = 1) As Boolean
        _Comport_WTM4k.Write("rfm txpower-set " & rfm & " 1 " & (power + powerOffset).ToString("F"))
        Dim ret = _Comport_WTM4k.ReadUntil(prompt, termCount:=2, sendCrAfterTimout:=True)
        LogWrite(ret)

        If TrimExtra(ret, _trimChars).Trim().EndsWith(prompt) Then
            LogWrite($"Power set to {power}")
            Return True
        Else
            Return False
        End If
    End Function

    Public Function SetModulation(prompt As String, Optional modulation As String = "4096QAM", Optional rfm As Integer = 1) As Boolean
        _Comport_WTM4k.Write("modem qam " & rfm & " set " & modulation)
        Dim ret = _Comport_WTM4k.ReadUntil(prompt, termCount:=2, sendCrAfterTimout:=True)
        LogWrite(ret)
        If TrimExtra(ret, _trimChars).Trim().EndsWith(prompt) Then
            LogWrite($"Modulation Set {modulation}")
            Return True
        Else
            Return False
        End If
    End Function

    Public Function GetModulation(prompt As String,
                              Optional modulation As String = "4096QAM",
                              Optional rfm As Integer = 1) As String

        Dim ret As String = ModemStat(prompt, rfm)
        LogWrite(ret)

        Dim m As Match = Regex.Match(ret, "ACM\s+Tx\s+Profile\s*=\s*([A-Za-z0-9]+)")
        If m.Success Then
            Return m.Groups(1).Value.Trim()
        End If

        Return "N/A"
    End Function

    Public Function ModemStat(prompt As String, Optional rfm As Integer = 1) As String
        _Comport_WTM4k.Write("modem stat " & rfm)
        Dim ret = _Comport_WTM4k.ReadUntil(prompt, termCount:=2, sendCrAfterTimout:=True)
        LogWrite(ret)
        Return ret
    End Function

    Public Function ModemBerCountersGet(prompt As String, Optional rfm As Integer = 1) As String
        _Comport_WTM4k.Write("modem ber-get " & rfm)
        Dim ret = _Comport_WTM4k.ReadUntil(prompt, termCount:=2, sendCrAfterTimout:=True)
        LogWrite(ret)
        Return ret
    End Function

    Public Function ModemXPDGet(prompt As String, Optional rfm As Integer = 1) As String
        _Comport_WTM4k.Write("modem xpd-get " & rfm)
        Dim ret = _Comport_WTM4k.ReadUntil(prompt, termCount:=2, sendCrAfterTimout:=True)
        LogWrite(ret)
        Return ret
    End Function


    Public Function ModemStatCheckLocked(inStat As String) As Boolean
        If inStat.Contains("Modem Lock Status LOCKED") Then
            Return True
        Else
            Return False
        End If
    End Function

    Public Function ModemAvgStat(prompt As String, samples As Integer, period As Integer, Optional rfm As Integer = 1) As String()
        _Comport_WTM4k.Write("modem avgstat " & rfm & " " & samples & " " & period)
        Return ReadListFromTelnetUntil(prompt)
    End Function

    Public Function GetMSE(dataModAvgStat As String()) As String
        Dim ret = FindViaRegex(dataModAvgStat, "Normalized Mse AVG \(0\.1dB steps\)\s+=\s+(\S+)")
        LogWrite("Normalized MSE AVG: " & ret)
        Return ret
    End Function

    Public Function GetUBER(dataModAvgStat As String()) As String
        Dim ret = FindViaRegex(dataModAvgStat, "Uncoded BER\s+AVG\s+\(fraction in range\[0,1]\)=\s+(\S+)")
        LogWrite("Uncoded BER AVG: " & ret)
        Return ret
    End Function

    Public Function GetMSEMax(dataModAvgStat As String()) As String
        Dim ret = FindViaRegex(dataModAvgStat, "Normalized Mse MIN \(0\.1dB steps\)\s+=\s+(\S+)")
        'Parsing MSE MIN, which is actually MSE MAX and there is a bug in ETS
        LogWrite("Normalized MSE MAX (MIN in output because of a bug): " & ret)
        Return ret
    End Function

    Public Function GetUBERMax(dataModAvgStat As String()) As String
        Dim ret = FindViaRegex(dataModAvgStat, "Uncoded BER\s+MAX\s+\(fraction in range\[0,1]\)=\s+(\S+)")
        LogWrite("Uncoded BER MAX: " & ret)
        Return ret
    End Function

    Public Function GetStandard(prompt As String, Optional rfm As Integer = 1) As String
        _Comport_WTM4k.Write("profile info " & rfm)
        Dim ret = _Comport_WTM4k.ReadUntil(prompt, termCount:=2, sendCrAfterTimout:=True)
        Dim pattern As String = "Standard\s*=\s*(\S+)"
        Dim idValue As String = FindViaRegex(ret, pattern)

        Return idValue
    End Function


    Public Function GetMaxPower(prompt As String, modulation As String, standard As String, Optional rfm As Integer = 1) As Double
        Dim maxPower As String = CnsNaNString
        _Comport_WTM4k.Write("rfm cap " & rfm)
        Dim index = 1
        If standard = "ANSI" Then
            index = 0
        End If
        Dim ret = ReadListFromTelnetUntil(prompt, termCount:=2)
        Try
            Dim line = ret.First(Function(x) x.Contains(modulation))
            maxPower = line.Split("|")(index).Replace("dBm", "").Trim()
            If maxPower.Contains("/") Then
                maxPower = maxPower.Split("/")(0).Trim()
            End If
        Catch ex As Exception
            LogWrite(ex.ToString())
        End Try
        Return ParseDouble(maxPower)
    End Function

    Public Function GetPower(prompt As String, Optional rfm As Integer = 1) As String
        _Comport_WTM4k.Write("rfm txpower-get " & rfm)
        Dim ret = ReadListFromTelnetUntil(prompt, termCount:=2)
        Return GetDataFromList(ret, "RFM-" & rfm & ": Tx Power (for Carrier1):")
    End Function

    Public Function GetTxMute(prompt As String, Optional rfm As Integer = 1) As String
        _Comport_WTM4k.Write("rfm config-get " & rfm)
        Dim retLines = ReadListFromTelnetUntil(prompt, termCount:=2)
        Dim fullText As String = String.Join(vbCrLf, retLines)

        ' สร้าง pattern เพื่อจับ block ของ Carrier ที่ต้องการ (Carrier1 หรือ Carrier2)
        Dim carrierPattern As String = $"RFM-1: RFM \(for Carrier{rfm}\) config:\s*(.*?)\s*RFM-1:"  ' ใช้ non-greedy match .*? เพื่อจับบล๊อกข้อมูล

        Dim m = Regex.Match(fullText, carrierPattern, RegexOptions.Singleline)
        Dim carrierBlock As String

        If m.Success Then
            carrierBlock = m.Groups(1).Value
        Else
            ' ถ้าเป็น Carrier ตัวสุดท้าย หรือไม่มี RFM-1: ซ้ำหลังบล๊อก
            ' ตัดจาก Carrier เริ่มต้นถึงจบข้อความ
            carrierPattern = $"RFM-1: RFM \(for Carrier{rfm}\) config:(.*)$"
            m = Regex.Match(fullText, carrierPattern, RegexOptions.Singleline)
            If m.Success Then
                carrierBlock = m.Groups(1).Value
            Else
                LogWrite("Carrier block not found")
                Return "NA"
            End If
        End If

        ' จากบล๊อก carrierBlock ใช้ regex จับค่า Tx Mute
        Dim txMutePattern As String = "Tx Mute:\s*(\w+)"
        Dim txMuteMatch = Regex.Match(carrierBlock, txMutePattern)
        If txMuteMatch.Success Then
            Return txMuteMatch.Groups(1).Value
        Else
            Return "NA"
        End If
    End Function

    Public Function GetProfileID(prompt As String, Optional rfm As Integer = 1) As String
        _Comport_WTM4k.Write("profile info " & rfm)
        Dim ret = _Comport_WTM4k.ReadUntil(prompt, termCount:=2, sendCrAfterTimout:=True)
        Dim pattern As String = "ID\s*=\s*(\d+)"
        Dim idValue As String = FindViaRegex(ret, pattern)

        Return idValue
    End Function



    Public Function GetRSL(prompt As String, Optional rfm As Integer = 1) As String
        _Comport_WTM4k.Write("rfm rxrsl " & rfm)
        Dim ret = ReadListFromTelnetUntil(prompt, termCount:=2)
        Return GetDataFromList(ret, "RFM-" & rfm & ": Rsl (for Carrier1):")
    End Function

    Public Function GetRFMTemperature(prompt As String, Optional rfm As Integer = 1) As String
        _Comport_WTM4k.Write("rfmmjk temperature " & rfm)
        Dim ret = ReadListFromTelnetUntil(prompt, termCount:=2)
        Dim retNumb = FindViaRegex(ret, "PA\s+Temperature:\s+(-?\d*\.\d+?)")
        LogWrite("PA Temperature: " & retNumb)
        Return retNumb
    End Function

    Public Function GetFEC(prompt As String, Optional rfm As Integer = 1) As String()
        _Comport_WTM4k.Write("modem fec-counters " & rfm)
        Return ReadListFromTelnetUntil(prompt)
    End Function

    Public Function GetLdpcUncorrected(dataModAvgStat As String()) As Integer
        Dim strGet = FindViaRegex(dataModAvgStat, "Ldpc uncorrected Block Counter\s+=\s+(\S+)")
        LogWrite("Ldpc uncorrected Block Counter: " & strGet)
        Dim ret As Integer = -1
        Try
            ret = Integer.Parse(strGet.Trim())
        Catch ex As Exception
            LogWrite("Ldpc parsing failed, not an Integer. Ex msg: " & ex.ToString())
        End Try
        Return ret
    End Function

    Public Function GetRsUncorrected(dataModAvgStat As String()) As String
        Dim ret = FindViaRegex(dataModAvgStat, "Rs uncorrected Block Counter\s+=\s+(\S+)")
        LogWrite("Rs uncorrected Block Counter: " & ret)
        Return ret
    End Function

    Public Function ERFMModemStat(prompt As String, Optional erfm As Integer = 1) As String
        _Comport_WTM4k.Write("erfm status " & erfm)
        Dim ret = _Comport_WTM4k.ReadUntil(prompt, termCount:=2, sendCrAfterTimout:=True)
        LogWrite(ret)
        Return ret
    End Function

    Public Function ERFMIQImbalance(prompt As String, Optional erfm As Integer = 1) As String
        _Comport_WTM4k.Write("erfm iq-imbalance " & erfm)
        Dim ret = _Comport_WTM4k.ReadUntil(prompt, termCount:=2, sendCrAfterTimout:=True)
        LogWrite(ret)
        Return ret
    End Function

    Public Function GetERFMMaxPower(prompt As String, modulation As String, profile As String, Optional erfm As Integer = 1) As String
        _Comport_WTM4k.Write("erfm cap " & erfm & " detail " & profile)
        Dim ret = _Comport_WTM4k.ReadUntil(prompt, termCount:=2, sendCrAfterTimout:=True)
        LogWrite(ret)
        Dim power = FindViaRegex(ret, modulation &
                                      "\s+\d+\s+-?[0-9]*\.?[0-9]+\s+-\s+-?[0-9]*\.?[0-9]+\s+-?[0-9]*\.?[0-9]+\s+-\s+(-?[0-9]*\.?[0-9]+)")
        LogWrite("ERFM Power to set: " & power)
        Return power
    End Function

    Public Function GetERFM_SNR(dataERFMModemStat As String) As String
        Dim ret = FindViaRegex(dataERFMModemStat, "Local:.+?SNR\s*:\s*(.*?)\s*dB")
        LogWrite("ERFM SNR: " & ret)
        Return ret
    End Function

    Public Function GetERFM_TxPower(dataERFMModemStat As String) As String
        Dim ret = FindViaRegex(dataERFMModemStat, "Local:.+?Tx Power\s*:\s*(.*?)\s*dBm")
        LogWrite("ERFM TxPower: " & ret)
        Return ret
    End Function

    Public Function GetERFM_RSL(dataERFMModemStat As String) As String
        Dim ret = FindViaRegex(dataERFMModemStat, "Local:.+?RSL\s*:\s*(.*?)\s*dB")
        LogWrite("ERFM RSL: " & ret)
        Return ret
    End Function

    Public Function GetERFM_Temperature(dataERFMModemStat As String) As String
        Dim ret = FindViaRegex(dataERFMModemStat, "Local:.+?Rf Temp\s*:\s*(.*?)\s+")
        LogWrite("ERFM Temperature: " & ret)
        Return ret
    End Function

    Public Function ERFMModemStatCheckLocked(inStat As String) As Boolean
        If Regex.IsMatch(inStat, "Local:.+?Modem Lock\s+:\s+LOCKED", RegexOptions.Singleline) Then
            Return True
        Else
            Return False
        End If
    End Function

    Public Function GetERFM_Modulation(dataERFMModemStat As String) As String
        Dim ret = FindViaRegex(dataERFMModemStat, "Local:.+?Mod Tx\s*:\s*(\S*)\s*")
        LogWrite("ERFM Modulation: " & ret)
        Return ret
    End Function

    Public Function ERFMFecCounter(prompt As String, Optional erfm As Integer = 1) As String
        _Comport_WTM4k.Write("erfm fec-counters " & erfm)
        Dim ret = _Comport_WTM4k.ReadUntil(prompt, termCount:=2, sendCrAfterTimout:=True)
        LogWrite(ret)
        Return ret
    End Function

    Public Function GetERFMUncorrectedBlock(dataERFMModemStat As String) As Integer
        Dim ret = FindViaRegex(dataERFMModemStat, "Ldpc uncorrected Block Counter\s+:\s+(.+?)\s+")
        Dim ret_int As Integer = -1000000
        Try
            ret_int = Integer.Parse(ret)
        Catch
            LogWrite("ERFM Uncorrected Block PARSING ERROR!")
        End Try
        LogWrite("ERFM Uncorrected Block: " & ret)
        Return ret_int
    End Function

    Public Function ERFMConfigSet(prompt As String, profile As String, txFreq As String, rxFreq As String, Optional modulation As String = "QAM256", Optional erfm As Integer = 1) As Boolean
        _Comport_WTM4k.Write("erfm config-set " & erfm & " " & profile & " " & modulation & " " & modulation & " " & txFreq & " " & rxFreq & " GHz")
        Dim ret = _Comport_WTM4k.ReadUntil(prompt, termCount:=2, sendCrAfterTimout:=True)
        LogWrite(ret)
        If ret.Trim().EndsWith(prompt) Then
            LogWrite("ERFM Config set")
            Return True
        Else
            Return False
        End If
    End Function

    Public Function ERFMTxPower(prompt As String, power As Double, Optional erfm As Integer = 1, Optional powerOffset As Double = 0) As Boolean
        _Comport_WTM4k.Write("erfm txpower " & erfm & " " & (power + powerOffset).ToString("F") & " " & (power + powerOffset).ToString("F") & " 0 off")
        Dim ret = _Comport_WTM4k.ReadUntil(prompt, termCount:=2, sendCrAfterTimout:=True)
        LogWrite(ret)
        If ret.Trim().EndsWith(prompt) Then
            LogWrite("Power set to " & power)
            Return True
        Else
            Return False
        End If
    End Function

    Public Function ERFMVer(prompt As String, Optional erfm As Integer = 1) As String
        _Comport_WTM4k.Write("erfm ver " & erfm)
        Dim ret = _Comport_WTM4k.ReadUntil(prompt, termCount:=2, sendCrAfterTimout:=True)
        LogWrite(ret)
        Return ret
    End Function

    Public Function ERFMConfigGet(prompt As String, Optional erfm As Integer = 1) As String
        _Comport_WTM4k.Write("erfm config-get " & erfm)
        Dim ret = _Comport_WTM4k.ReadUntil(prompt, termCount:=2, sendCrAfterTimout:=True)
        LogWrite(ret)
        Return ret
    End Function

    Public Function GoToBCM(prompt As String) As Boolean
        _Comport_WTM4k.Write("telnet localhost 2001")
        _Comport_WTM4k.Write("")
        Dim ret = _Comport_WTM4k.ReadUntil(prompt, termCount:=2, sendCrAfterTimout:=True)
        LogWrite("Prompt BCM telnet: " & ret)
        If TrimExtra(ret, _trimChars).Trim().EndsWith(prompt) Then
            LogWrite("BCM OK")
            Return True
        Else
            Return False
        End If
    End Function

    Public Function SetNoknetmgt(prompt As String) As Boolean
        _Comport_WTM4k.Write("noknetmgt")
        Dim ret = _Comport_WTM4k.ReadUntil(prompt, termCount:=2, sendCrAfterTimout:=True)
        If ret.Trim().EndsWith(prompt) Then
            LogWrite("Noknetmgt set")
            Return True
        Else
            Return False
        End If
    End Function

    Public Function DisableAllPorts(prompt As String) As Boolean
        _Comport_WTM4k.Write("port ge0-ge11,xe0,xe1 en=0")
        Dim ret = _Comport_WTM4k.ReadUntil(prompt, termCount:=2, sendCrAfterTimout:=True)
        If ret.Trim().EndsWith(prompt) Then
            LogWrite("All Ports Disabled... " & ret)
            Return True
        Else
            Return False
        End If
    End Function

    Public Function EnablePortGe1(prompt As String) As Boolean
        _Comport_WTM4k.Write("port ge1 en=1")
        Dim ret = _Comport_WTM4k.ReadUntil(prompt, termCount:=2, sendCrAfterTimout:=True)
        If ret.Trim().EndsWith(prompt) Then
            LogWrite("Enable port command finished.... " & ret)
            Return True
        Else
            Return False
        End If
    End Function

    Public Function SetTrafficParameters(prompt As String, Optional trafficBitRate As String = "336000", Optional trafficBurstSize As String = "100") As Boolean
        _Comport_WTM4k.Write("portrate ge1 egress " & trafficBitRate & " " & trafficBurstSize)
        Dim ret = _Comport_WTM4k.ReadUntil(prompt, termCount:=2, sendCrAfterTimout:=True)
        If ret.Trim().EndsWith(prompt) Then
            LogWrite("Traffic parameters set... " & ret)
            Return True
        Else
            Return False
        End If
    End Function

    Public Function ClearTrafficCounters(prompt As String) As Boolean
        _Comport_WTM4k.Write("clear counters all")
        Dim ret = _Comport_WTM4k.ReadUntil(prompt, termCount:=2, sendCrAfterTimout:=True)
        If ret.Trim().EndsWith(prompt) Then
            LogWrite("Traffic counters cleared... " & ret)
            Return True
        Else
            Return False
        End If
    End Function

    Public Function StartTraffic(prompt As String, Optional trafficPacketSize As String = "1514") As Boolean
        _Comport_WTM4k.Write("tms start pbm=ge1 l=" & trafficPacketSize)
        Dim ret = _Comport_WTM4k.ReadUntil(prompt, termCount:=2, sendCrAfterTimout:=True)
        If ret.Trim().EndsWith(prompt) Then
            LogWrite("Traffic started... " & ret)
            Return True
        Else
            Return False
        End If
    End Function

    Public Function StopTraffic(prompt As String) As Boolean
        _Comport_WTM4k.Write("tms stop")
        Dim ret = _Comport_WTM4k.ReadUntil(prompt, termCount:=2, sendCrAfterTimout:=True)
        If ret.Trim().EndsWith(prompt) Then
            LogWrite("Traffic stopped... " & ret)
            Return True
        Else
            Return False
        End If
    End Function



    Public Function GetPortsUp(prompt As String) As Boolean
        _Comport_WTM4k.Write("ps")
        Dim ret = ReadListFromTelnetUntil(prompt, termCount:=2)
        If FindViaRegex(ret, "\s+ge1\(\s+2\)\s+(\S+)").Trim() = "up" Then
            Return True
        Else
            Return False
        End If
    End Function

    Public Function GetBCMShowTemp(prompt As String) As Boolean
        _Comport_WTM4k.Write("show temp")
        Dim ret = _Comport_WTM4k.ReadUntil(prompt, termCount:=2, sendCrAfterTimout:=True)
        LogWrite("BCM Temperatures..." & ret)
        If ret.Trim().EndsWith(prompt) Then
            Return True
        Else
            Return False
        End If
    End Function

    Public Function InitFwSwitchModemRetry()
        LogWrite("############## FW SW MODEM ##############")
        StartRFMDebug("#")
        Thread.Sleep(1000)
        For i = 1 To 3
            If InitFwSwitchModem() Then
                LogWrite("############## END FW SW MODEM ##############")
                Return True
            End If
            Thread.Sleep(1000)
        Next
        LogWrite("There was a problem with FW switching, prescreen will fail!!!!")
        LogWrite("############## END FW SW MODEM ##############")
        Return False
    End Function

    Public Function InitFwSwitchModem() As Boolean
        If GoToRFM(":") Then
            If GetFw2Active(GetFlashInfo(":")) Then
                GetAdminShow(":")
                ExitLevel("#")
                Return True
            Else
                AdminRevert(":")
                ExitLevel("#")
            End If
        End If
        If GoToModem(">") Then
            ModemResetHard(">")
            ExitLevel("#")
        End If
        If GoToRFM(":") Then
            If GetFw2Active(GetFlashInfo(":")) Then
                GetAdminShow(":")
                ExitLevel("#")
                Return True
            Else
                ExitLevel("#")
            End If
        End If
        Return False
    End Function

    Public Function GetFlashInfo(prompt As String) As String
        _Comport_WTM4k.Write("flash info")
        Dim ret = _Comport_WTM4k.ReadUntil(prompt, termCount:=2, sendCrAfterTimout:=True)
        LogWrite(ret)
        Return ret
    End Function

    Public Function GetFw2Active(data As String) As Boolean
        If FindViaRegex(data, "FW 2\s+\S+\s+\S+\s+\S+\s+(\S+)").Trim().ToUpper() = "ACTIVE" Then
            Return True
        Else
            Return False
        End If
    End Function

    Public Function AdminRevert(prompt As String) As String
        _Comport_WTM4k.Write("admin revert")
        Dim ret = _Comport_WTM4k.ReadUntil(prompt, termCount:=2, sendCrAfterTimout:=True)
        LogWrite(ret)
        Return ret
    End Function

    Public Function GetAdminShow(prompt As String) As String
        _Comport_WTM4k.Write("admin show")
        Dim ret = _Comport_WTM4k.ReadUntil(prompt, termCount:=2, sendCrAfterTimout:=True)
        LogWrite(ret)
        Return ret
    End Function

    Public Function CalGanGet(prompt As String) As String
        _Comport_WTM4k.Write("cal GanGet")
        Dim ret = _Comport_WTM4k.ReadUntil(prompt, termCount:=2, sendCrAfterTimout:=True, timeout:=3)
        LogWrite(ret)
        Return ret
    End Function


    Function ParseDouble(inString As String) As Double
        Dim outDouble As Double
        Try
            outDouble = Double.Parse(inString)
        Catch ex As Exception
            outDouble = CnsNaN
        End Try
        Return outDouble
    End Function

    Function ParseDiplexer(inFreq As String) As Integer
        Try
            Return Integer.Parse(inFreq)
        Catch ex As Exception
            Return CnsNaN
        End Try
    End Function

    Function ParseRfmFreq(inFreq As String) As Integer
        Try
            Return Double.Parse(inFreq) * 1000
        Catch ex As Exception
            Return CnsNaN
        End Try
    End Function

    Function ParseTraffic(inStr As String) As Integer
        Try
            Return Integer.Parse(inStr.Replace(",", "").Trim())
        Catch ex As Exception
            Return CnsNaN
        End Try
    End Function
#End Region
End Class
