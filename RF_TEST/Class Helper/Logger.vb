Imports System.IO
Imports System.Diagnostics
Imports System.Windows.Forms
Imports System.Threading
Imports System.Reflection

Imports System.Text.RegularExpressions

Public Class Logger

    <Flags()>
    Public Enum LogTarget
        None = 0
        File = 1
        RichTextBox = 2
        Both = File Or RichTextBox
    End Enum

    Private Shared ReadOnly Loggers As New Dictionary(Of String, Logger)(StringComparer.OrdinalIgnoreCase)
    Private Shared ReadOnly _vbSmRegex As New Regex("VB\$StateMachine_\d+_(.+)$", RegexOptions.Compiled)
    Private ReadOnly _loggerName As String
    Private _logFileName As String
    Private _path As String
    Private _target As LogTarget = LogTarget.File
    Private _rtb As RichTextBox
    Private ReadOnly _syncRoot As New Object()

    Private Sub New(loggerName As String)
        _loggerName = loggerName
    End Sub

    ' -------- Static factory --------
    Public Shared Function GetLogger(loggerName As String) As Logger
        If Loggers.ContainsKey(loggerName) Then
            Return Loggers(loggerName)
        Else
            Dim newLogger = New Logger(loggerName)
            Loggers.Add(loggerName, newLogger)
            Return newLogger
        End If
    End Function

    ' -------- Init for File target --------
    ' -------- Init for File target --------
    Public Sub InitLogger(path As String, logFileName As String, Optional target As LogTarget = LogTarget.File)
        _path = If(path, "")
        _logFileName = If(logFileName, "")
        ' เปลี่ยนจากกำหนดทับ เป็นรวมเป้าหมาย (เขียนได้ทั้ง 2 แบบ)
        _target = _target Or target

        If (_target And LogTarget.File) <> 0 Then
            If String.IsNullOrWhiteSpace(_logFileName) Then Throw New ArgumentException("logFileName is required for File target.")
            If String.IsNullOrWhiteSpace(_path) Then _path = AppDomain.CurrentDomain.BaseDirectory
            Directory.CreateDirectory(_path)
        End If
    End Sub

    ' -------- Init / attach RichTextBox --------
    Public Sub UseRichTextBox(rtb As RichTextBox, Optional target As LogTarget = LogTarget.RichTextBox)
        If rtb Is Nothing Then Throw New ArgumentNullException(NameOf(rtb))
        _rtb = rtb
        ' เปลี่ยนจากกำหนดทับ เป็นรวมเป้าหมาย
        _target = _target Or target
    End Sub

    ' -------- Change target on the fly (คงอันเดิมไว้) --------
    Public Sub SetTarget(target As LogTarget)
        _target = target
    End Sub

    ' -------- เปิด/ปิดเป้าหมายแบบเพิ่ม-ลดทีละธง --------
    Public Sub EnableTargets(targets As LogTarget)
        _target = _target Or targets
    End Sub

    Public Sub DisableTargets(targets As LogTarget)
        _target = _target And Not targets
    End Sub
    ' -------- Rename file (when File target is enabled) --------
    Public Sub RenameLogger(newLogFileName As String)
        If (_target And LogTarget.File) = 0 Then Exit Sub
        Try
            Dim oldFull = Path.Combine(_path, _logFileName)
            Dim newFull = Path.Combine(_path, newLogFileName)
            If File.Exists(oldFull) Then
                My.Computer.FileSystem.RenameFile(oldFull, newLogFileName)
            End If
            _logFileName = newLogFileName
        Catch ex As Exception
            ' คุณจะเลือก log error นี้กลับเข้า rtb/file ก็ได้
        End Try
    End Sub

    ' -------- Core logging --------
    'Public Sub AddLine(info As String)

    '    Dim stackTrace As New StackFrame(1)
    '    Dim methodInfo As MethodBase = stackTrace.GetMethod()
    '    Dim className As String = methodInfo.DeclaringType.FullName
    '    Dim functionName = stackTrace.GetMethod().Name

    '    Dim time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
    '    '  Dim line = $"{_loggerName}-{className}-{functionName}-{time}: {info}" & vbNewLine
    '    Dim line = $"{_loggerName}-{functionName}-{time}: {info}" & vbNewLine
    '    If (_target And LogTarget.File) <> 0 Then
    '        WriteToFile(line)
    '    End If

    '    If (_target And LogTarget.RichTextBox) <> 0 Then
    '        WriteToRichTextBox(line)
    '    End If

    '    ' Console duplicate (ตามของเดิม)
    '    Console.WriteLine($"{time}: {info}")
    'End Sub

    Public Sub AddLineFileOnly(info As String, Optional includeClassName As Boolean = True)
        AddLine(info, includeClassName, targetOverride:=LogTarget.File)
    End Sub

    Public Sub AddLineRtbOnly(info As String, Optional includeClassName As Boolean = True)
        AddLine(info, includeClassName, targetOverride:=LogTarget.RichTextBox)
    End Sub

    Public Sub AddLine(info As String,
                   Optional includeClassName As Boolean = True,
                   Optional maxMessageLen As Integer = 500,
                   Optional maxWhoLen As Integer = 80,
                   Optional targetOverride As System.Nullable(Of LogTarget) = Nothing)

        '--- หา caller (ตัด state machine name ให้)
        Dim sf As New StackFrame(1) ' 1 = method ที่เรียก AddLine
        Dim m As MethodBase = sf.GetMethod()

        Dim decl = m?.DeclaringType
        Dim className As String = If(decl IsNot Nothing, decl.Name, "(NoType)")
        Dim functionName As String = m?.Name

        ' จัดการกรณี async/iterator ของ VB: Class = *VB$StateMachine_###_Original*, Method = MoveNext
        If decl IsNot Nothing AndAlso functionName = "MoveNext" AndAlso className.Contains("VB$StateMachine_") Then
            Dim mc = _vbSmRegex.Match(className)
            If mc.Success Then functionName = mc.Groups(1).Value
            ' outer type = คลาสจริง
            If decl.DeclaringType IsNot Nothing Then className = decl.DeclaringType.Name
        End If

        ' สร้าง who (ตัดให้สั้นถ้าจำเป็น)
        Dim who As String = If(includeClassName, $"{className}.{functionName}", functionName)


        ' ตัดความยาว message ถ้ายาวเกิน
        Dim safeInfo As String = info


        Dim time = Date_Time_Now()

        'Dim line = $"{_loggerName}-{who}-{time}: {safeInfo}"
        Dim line = $"{_loggerName}: {time}: {safeInfo}"


        ' ถ้ามี override ให้ใช้ override ไม่งั้นใช้ _target ปัจจุบัน
        Dim effTarget As LogTarget = If(targetOverride.HasValue, targetOverride.Value, _target)

        If (effTarget And LogTarget.File) <> 0 Then
            WriteToFile(line)
        End If

        If (effTarget And LogTarget.RichTextBox) <> 0 Then
            WriteToRichTextBox(line)
        End If

        Console.WriteLine($"{time}: {safeInfo}")
    End Sub


    Private Sub WriteToFile(line As String)
        Try
            SyncLock _syncRoot
                If String.IsNullOrWhiteSpace(_path) Then _path = AppDomain.CurrentDomain.BaseDirectory
                Directory.CreateDirectory(_path)
                Dim fullPath = Path.Combine(_path, _logFileName)
                Using logFile = New FileStream(fullPath, FileMode.Append, FileAccess.Write, FileShare.ReadWrite)
                    Using sw = New StreamWriter(logFile)
                        sw.WriteLine(line)
                    End Using
                End Using
            End SyncLock
        Catch
            ' กลืน error เงียบ ๆ หรือจะโยนต่อ/แจ้งเตือนก็ได้ตามต้องการ
        End Try
    End Sub

    Private Sub WriteToRichTextBox(line As String)
        If _rtb Is Nothing OrElse _rtb.IsDisposed Then Exit Sub
        Try
            If _rtb.InvokeRequired Then
                _rtb.BeginInvoke(New Action(Sub() AppendLineToRtb(line)))
            Else
                AppendLineToRtb(line)
            End If
        Catch
            ' กลืน error
        End Try
    End Sub

    Private Sub AppendLineToRtb(line As String)
        ' ป้องกันกระตุก: suspend/resume layout
        _rtb.SuspendLayout()
        _rtb.AppendText(line & Environment.NewLine)
        ' เลื่อน caret ไปท้ายสุด
        _rtb.SelectionStart = _rtb.TextLength
        _rtb.ScrollToCaret()
        _rtb.ResumeLayout()
    End Sub

    ' -------- Utilities --------
    Public Sub Copy(copyPath As String)
        If (_target And LogTarget.File) = 0 Then Exit Sub
        Try
            Directory.CreateDirectory(copyPath)
            File.Copy(Path.Combine(_path, _logFileName), Path.Combine(copyPath, _logFileName), overwrite:=True)
        Catch
        End Try
    End Sub

    Public ReadOnly Property LogFileName As String
        Get
            Return _logFileName
        End Get
    End Property

    Public ReadOnly Property Target As LogTarget
        Get
            Return _target
        End Get
    End Property

    Public Function Date_Time_Now() As String


        Return DateTime.Now.ToString("yyyy/MM-/dd HH:mm:ss", Globalization.CultureInfo.InvariantCulture)

    End Function
End Class
