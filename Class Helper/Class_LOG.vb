Imports System.IO

Public Class Class_LOG
    Public logFilePath As String
    Private logWriter As StreamWriter

    Public Sub New(filePath As String)
        logFilePath = filePath
        If logFilePath <> "" Then
            Dim folder = Path.GetDirectoryName(filePath)
            If Not Directory.Exists(folder) Then

                Directory.CreateDirectory(folder)
            End If

            ' เปิดไฟล์ append mode พร้อม AutoFlush
            logWriter = New StreamWriter(logFilePath, append:=True)
            logWriter.AutoFlush = True
        End If

    End Sub

    ' เขียนข้อความลงไฟล์ทันที
    Public Sub WriteLine(text As String)
        If logWriter IsNot Nothing Then
            logWriter.WriteLine(text)
        End If
    End Sub

    ' เขียนข้อความพร้อมเวลานำหน้า
    Public Sub WriteTimestampedLine(text As String)
        Dim timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")
        WriteLine($"[{timestamp}] {text}")
    End Sub

    Public Sub WriteTimestampedLines(multilineText As String)
        For Each line In multilineText.Split({Environment.NewLine}, StringSplitOptions.RemoveEmptyEntries)
            WriteTimestampedLine(line)
        Next
    End Sub

    ' ปิดไฟล์อย่างปลอดภัย
    Public Sub Close()
        If logWriter IsNot Nothing Then
            logWriter.Flush()
            logWriter.Close()
            logWriter.Dispose()
            logWriter = Nothing
        End If
    End Sub

    ' ใช้กรณีเปิด/ปิดเฉพาะจุด (optional)
    Public Sub Reopen()
        If logWriter Is Nothing Then
            logWriter = New StreamWriter(logFilePath, append:=True)
            logWriter.AutoFlush = True
        End If
    End Sub
End Class
