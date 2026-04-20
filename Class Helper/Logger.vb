' ========================================
' File: Logger.vb (Enhanced)
' Description: Consolidated logging class (รวม Class_LOG.vb เข้ามา)
' ========================================

Imports System.IO
Imports System.Diagnostics
Imports System.Windows.Forms
Imports System.Threading
Imports System.Reflection
Imports System.Text.RegularExpressions

Public Class Logger

#Region "Enumerations"

    Public Enum LogLevel
        Debug = 0
        Info = 1
        Warning = 2
        [Error] = 3
        Critical = 4
    End Enum

    Public Enum LogTarget
        None = 0
        File = 1
        RichTextBox = 2
        Both = File Or RichTextBox
    End Enum

#End Region

#Region "Fields"

    Private Shared ReadOnly Loggers As New Dictionary(Of String, Logger)(StringComparer.OrdinalIgnoreCase)
    Private Shared ReadOnly _vbSmRegex As New Regex("VB\$StateMachine_\d+_(.+)$", RegexOptions.Compiled)

    Private ReadOnly _loggerName As String
    Private _logFileName As String
    Private _path As String
    Private _target As LogTarget = LogTarget.File
    Private _rtb As RichTextBox
    Private ReadOnly _syncRoot As New Object()
    Private _minimumLevel As LogLevel = LogLevel.Debug

    ' Statistics
    Private _errorCount As Integer = 0
    Private _warningCount As Integer = 0

#End Region

#Region "Constructor"

    Private Sub New(loggerName As String)
        _loggerName = loggerName
    End Sub

#End Region

#Region "Static Factory"

    ''' <summary>
    ''' รับ logger instance (Singleton pattern)
    ''' </summary>
    Public Shared Function GetLogger(loggerName As String) As Logger
        SyncLock Loggers
            If Loggers.ContainsKey(loggerName) Then
                Return Loggers(loggerName)
            Else
                Dim newLogger = New Logger(loggerName)
                Loggers.Add(loggerName, newLogger)
                Return newLogger
            End If
        End SyncLock
    End Function

#End Region

#Region "Initialization"

    ''' <summary>
    ''' กำหนดค่า logger สำหรับการเขียนไฟล์
    ''' </summary>
    Public Sub InitLogger(path As String, logFileName As String, Optional target As LogTarget = LogTarget.File)
        _path = If(path, "")
        _logFileName = If(logFileName, "")
        _target = _target Or target

        If (_target And LogTarget.File) <> 0 Then
            If String.IsNullOrWhiteSpace(_logFileName) Then
                Throw New ArgumentException("logFileName is required for File target.")
            End If
            If String.IsNullOrWhiteSpace(_path) Then
                _path = AppDomain.CurrentDomain.BaseDirectory
            End If
            Directory.CreateDirectory(_path)
        End If
    End Sub

    ''' <summary>
    ''' เชื่อมต่อกับ RichTextBox
    ''' </summary>
    Public Sub UseRichTextBox(rtb As RichTextBox, Optional target As LogTarget = LogTarget.RichTextBox)
        If rtb Is Nothing Then Throw New ArgumentNullException(NameOf(rtb))
        _rtb = rtb
        _target = _target Or target
    End Sub

    ''' <summary>
    ''' กำหนด minimum log level
    ''' </summary>
    Public Sub SetMinimumLevel(level As LogLevel)
        _minimumLevel = level
    End Sub

#End Region

#Region "Target Management"

    Public Sub SetTarget(target As LogTarget)
        _target = target
    End Sub

    Public Sub EnableTargets(targets As LogTarget)
        _target = _target Or targets
    End Sub

    Public Sub DisableTargets(targets As LogTarget)
        _target = _target And Not targets
    End Sub

#End Region

#Region "Core Logging Methods"

    ''' <summary>
    ''' บันทึก log ด้วย level ที่กำหนด
    ''' </summary>
    Public Sub Log(level As LogLevel, message As String, Optional ex As Exception = Nothing)
        ' ตรวจสอบ minimum level
        If level < _minimumLevel Then Return

        ' นับ statistics
        Select Case level
            Case LogLevel.Error, LogLevel.Critical
                Interlocked.Increment(_errorCount)
            Case LogLevel.Warning
                Interlocked.Increment(_warningCount)
        End Select

        ' Format message
        Dim levelStr As String = $"[{level.ToString().ToUpper()}]"
        Dim time As String = Date_Time_Now()
        Dim line As String = $"{_loggerName}: {time}: {levelStr} {message}"

        ' Add exception info
        If ex IsNot Nothing Then
            line &= $"{Environment.NewLine}    Exception: {ex.GetType().Name} - {ex.Message}"
        End If

        ' Write to targets
        If (_target And LogTarget.File) <> 0 Then
            WriteToFile(line)
            If ex IsNot Nothing Then
                WriteToFile($"    Stack Trace: {ex.StackTrace}")
            End If
        End If

        If (_target And LogTarget.RichTextBox) <> 0 Then
            WriteToRichTextBox(line, level)
        End If

        Console.WriteLine($"{time}: {levelStr} {message}")
    End Sub

    ''' <summary>
    ''' Log แบบเดิม (backward compatibility)
    ''' </summary>
    Public Sub AddLine(info As String,
                      Optional includeClassName As Boolean = True,
                      Optional maxMessageLen As Integer = 500,
                      Optional maxWhoLen As Integer = 80,
                      Optional targetOverride As System.Nullable(Of LogTarget) = Nothing)

        Dim time = Date_Time_Now()
        Dim line = $"{_loggerName}: {time}: {info}"

        Dim effTarget As LogTarget = If(targetOverride.HasValue, targetOverride.Value, _target)

        If (effTarget And LogTarget.File) <> 0 Then
            WriteToFile(line)
        End If

        If (effTarget And LogTarget.RichTextBox) <> 0 Then
            WriteToRichTextBox(line, LogLevel.Info)
        End If

        Console.WriteLine($"{time}: {info}")
    End Sub

    Public Sub AddLineFileOnly(info As String, Optional includeClassName As Boolean = True)
        AddLine(info, includeClassName, targetOverride:=LogTarget.File)
    End Sub

    Public Sub AddLineRtbOnly(info As String, Optional includeClassName As Boolean = True)
        AddLine(info, includeClassName, targetOverride:=LogTarget.RichTextBox)
    End Sub

#End Region

#Region "Convenience Methods"

    Public Sub Debug(message As String)
        Log(LogLevel.Debug, message)
    End Sub

    Public Sub Info(message As String)
        Log(LogLevel.Info, message)
    End Sub

    Public Sub Warning(message As String)
        Log(LogLevel.Warning, message)
    End Sub

    Public Sub [Error](message As String, Optional ex As Exception = Nothing)
        Log(LogLevel.Error, message, ex)
    End Sub

    Public Sub Critical(message As String, Optional ex As Exception = Nothing)
        Log(LogLevel.Critical, message, ex)
    End Sub

    ''' <summary>
    ''' บันทึกหลายบรรทัดพร้อม timestamp (จาก Class_LOG.vb)
    ''' </summary>
    Public Sub WriteTimestampedLines(multilineText As String)
        For Each line In multilineText.Split({Environment.NewLine}, StringSplitOptions.RemoveEmptyEntries)
            AddLine(line)
        Next
    End Sub

#End Region

#Region "File Operations"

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
            ' Suppress file errors
        End Try
    End Sub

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
            ' Suppress rename errors
        End Try
    End Sub

    Public Sub Copy(copyPath As String)
        If (_target And LogTarget.File) = 0 Then Exit Sub

        Try
            Directory.CreateDirectory(copyPath)
            File.Copy(Path.Combine(_path, _logFileName),
                     Path.Combine(copyPath, _logFileName),
                     overwrite:=True)
        Catch
            ' Suppress copy errors
        End Try
    End Sub

#End Region

#Region "RichTextBox Operations"

    Private Sub WriteToRichTextBox(line As String, level As LogLevel)
        If _rtb Is Nothing OrElse _rtb.IsDisposed Then Exit Sub

        Try
            If _rtb.InvokeRequired Then
                _rtb.BeginInvoke(New Action(Sub() AppendLineToRtb(line, level)))
            Else
                AppendLineToRtb(line, level)
            End If
        Catch
            ' Suppress RTB errors
        End Try
    End Sub

    Private Sub AppendLineToRtb(line As String, level As LogLevel)
        _rtb.SuspendLayout()

        ' Color coding based on log level
        Dim color As Color = Color.Black
        Select Case level
            Case LogLevel.Error, LogLevel.Critical
                color = Color.Red
            Case LogLevel.Warning
                color = Color.Orange
            Case LogLevel.Debug
                color = Color.Gray
        End Select

        Dim startIndex As Integer = _rtb.TextLength
        _rtb.AppendText(line & Environment.NewLine)

        ' Apply color
        _rtb.SelectionStart = startIndex
        _rtb.SelectionLength = line.Length
        _rtb.SelectionColor = color

        ' Scroll to end
        _rtb.SelectionStart = _rtb.TextLength
        _rtb.ScrollToCaret()

        _rtb.ResumeLayout()
    End Sub

#End Region

#Region "Properties"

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

    Public ReadOnly Property ErrorCount As Integer
        Get
            Return _errorCount
        End Get
    End Property

    Public ReadOnly Property WarningCount As Integer
        Get
            Return _warningCount
        End Get
    End Property

#End Region

#Region "Utilities"

    Public Function Date_Time_Now() As String
        Return DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss.fff", Globalization.CultureInfo.InvariantCulture)
    End Function

    ''' <summary>
    ''' Reset statistics counters
    ''' </summary>
    Public Sub ResetCounters()
        _errorCount = 0
        _warningCount = 0
    End Sub

#End Region

End Class
