'Imports System.IO
'Public Class Class_Report_AVIAT
'    Public logFilePath As String
'    Private isHeaderWritten As Boolean = False

'    Public Sub New(filePath As String)
'        logFilePath = filePath

'        If logFilePath <> "" Then
'            Dim folderPath = Path.GetDirectoryName(filePath)
'            If Not Directory.Exists(folderPath) Then
'                Directory.CreateDirectory(folderPath)
'            End If
'        End If

'        ' เริ่มใหม่ทุกครั้ง (หรือเอาออกถ้าอยากเขียนต่อ)
'        'If File.Exists(logFilePath) Then File.Delete(logFilePath)
'    End Sub

'    Public Sub SetHeader(Optional serialODU As String = "", Optional slot As String = "", Optional station As String = "", Optional startTime As String = "",
'                     Optional endTime As String = "", Optional result As String = "", Optional username As String = "", Optional model As String = "", Optional modelRev As String = "", Optional testTime As String = "",
'                     Optional testSWRev As String = "", Optional ppdRev As String = "", Optional mfgLocID As String = "", Optional dev1 As String = "", Optional dev2 As String = "", Optional dev3 As String = "", Optional sampling As String = "", Optional sTypeTest As String = "DC", Optional Pre_A_VP As String = "", Optional Pre_B_VP As String = "")

'        Dim header As New List(Of String)
'        If isHeaderWritten Then Exit Sub

'        If sTypeTest = "DC" Then
'            header = New List(Of String) From {
'            "[START_LOG]",
'            String.Join(vbTab, {"SerialNumber:", serialODU}),
'            String.Join(vbTab, {"Slot:", slot}),
'            String.Join(vbTab, {"Station:", station}),
'            String.Join(vbTab, {"Start Time:", startTime}),
'            String.Join(vbTab, {"EndTime:", endTime}),
'            String.Join(vbTab, {"Result:", result}),
'            String.Join(vbTab, {"UserName:", username}),
'            String.Join(vbTab, {"Model:", model}),
'            String.Join(vbTab, {"Model Rev:", modelRev}),
'            String.Join(vbTab, {"TestTime:", testTime}),
'            String.Join(vbTab, {"Test SoftwareRev:", testSWRev}),
'            String.Join(vbTab, {"PPD Revision:", testSWRev}),
'            String.Join(vbTab, {"MfgLocID:", mfgLocID}),
'            String.Join(vbTab, {"Derivation1:", dev1}),
'            String.Join(vbTab, {"Derivation2:", dev2}),
'            String.Join(vbTab, {"Derivation3:", dev3}),
'            String.Join(vbTab, {"Pre A_VP:", Pre_A_VP}),
'            String.Join(vbTab, {"Pre B_VP:", Pre_B_VP}),
'            New String("="c, 125),
'            "[START_TEST_LIST]",
'            String.Join(vbTab, {"TestName", "HighLimit", "LowLimit", "Reading", "Result", "Unit"})
'        }
'        Else
'            header = New List(Of String) From {
'            "[START_LOG]",
'            String.Join(vbTab, {"SerialNumber:", serialODU}),
'            String.Join(vbTab, {"Slot:", slot}),
'            String.Join(vbTab, {"Station:", station}),
'            String.Join(vbTab, {"Start Time:", startTime}),
'            String.Join(vbTab, {"EndTime:", endTime}),
'            String.Join(vbTab, {"Result:", result}),
'            String.Join(vbTab, {"UserName:", username}),
'            String.Join(vbTab, {"Model:", model}),
'            String.Join(vbTab, {"Model Rev:", modelRev}),
'            String.Join(vbTab, {"TestTime:", testTime}),
'            String.Join(vbTab, {"Test SoftwareRev:", testSWRev}),
'            String.Join(vbTab, {"PPD Revision:", testSWRev}),
'            String.Join(vbTab, {"MfgLocID:", mfgLocID}),
'            String.Join(vbTab, {"Derivation1:", dev1}),
'            String.Join(vbTab, {"Derivation2:", dev2}),
'            String.Join(vbTab, {"Derivation3:", dev3}),
'            String.Join(vbTab, {"Sampling:", sampling}),
'            New String("="c, 125),
'            "[START_TEST_LIST]",
'            String.Join(vbTab, {"Time", "TestName", "HighLimit", "LowLimit", "Reading", "Result", "Unit"})
'        }
'        End If

'        File.AppendAllLines(logFilePath, header)
'        isHeaderWritten = True
'    End Sub


'    Public Sub UpdateHeaderField(fieldName As String, newValue As String)
'        If Not File.Exists(logFilePath) Then Exit Sub

'        Dim lines = File.ReadAllLines(logFilePath).ToList()
'        Dim index = lines.FindIndex(Function(l) l.TrimStart().StartsWith($"{fieldName}:"))

'        If index >= 0 Then
'            lines(index) = String.Join(vbTab, {fieldName & ":", newValue})
'            File.WriteAllLines(logFilePath, lines)
'        End If
'    End Sub

'    Public Sub AddTest(Optional testTime As String = "", Optional ByVal testName As String = "", Optional ByVal highLimit As Double = 0, Optional ByVal lowLimit As Double = 0,
'                   Optional ByVal reading As String = "", Optional ByVal result As String = "", Optional ByVal unit As String = "", Optional ByVal sTest_Type As String = "")

'        ' ลบ [END_TEST_LIST] และ [END_LOG] ถ้ามีอยู่ก่อน
'        RemoveEndLogIfExists()

'        ' เขียน test ใหม่ โดยใช้ tab คั่นแต่ละคอลัมน์
'        Dim line As String
'        If sTest_Type = "DC" Then
'            line = testName & vbTab &
'              highLimit.ToString() & vbTab &
'              lowLimit.ToString() & vbTab &
'              reading & vbTab &
'              result & vbTab & unit
'        Else
'            line = testTime & vbTab &
'              testName & vbTab &
'              highLimit.ToString() & vbTab &
'              lowLimit.ToString() & vbTab &
'              reading & vbTab &
'              result & vbTab &
'              unit
'        End If


'        File.AppendAllText(logFilePath, line & Environment.NewLine)

'        ' เขียน END ใหม่
'        AppendEndLog()
'    End Sub

'    Private Sub RemoveEndLogIfExists()
'        If Not File.Exists(logFilePath) Then Exit Sub

'        Dim lines = File.ReadAllLines(logFilePath).ToList()

'        Dim endStart = lines.FindIndex(Function(l) l.Trim() = "[END_TEST_LIST]")
'        If endStart >= 2 Then
'            lines.RemoveRange(endStart - 1, lines.Count - endStart + 1) ' ลบ 1 บรรทัดก่อน + [END_*]
'            File.WriteAllLines(logFilePath, lines)
'        End If
'    End Sub

'    Private Sub AppendEndLog()
'        Dim footer = New List(Of String) From {
'            New String("="c, 73),
'            "[END_TEST_LIST]",
'            New String("="c, 73),
'            "[END_LOG]"
'        }
'        File.AppendAllLines(logFilePath, footer)
'    End Sub

'    Public Sub RenameLogFile(newStatusChar As Char)
'        If Not File.Exists(logFilePath) Then Exit Sub

'        Dim currentDir = Path.GetDirectoryName(logFilePath)
'        Dim oldName = Path.GetFileNameWithoutExtension(logFilePath)
'        Dim extension = Path.GetExtension(logFilePath)

'        ' ค้นหาตำแหน่ง "_W", "_P", หรือ "_F"
'        Dim index = oldName.LastIndexOf("_W")
'        If index < 0 Then index = oldName.LastIndexOf("_P")
'        If index < 0 Then index = oldName.LastIndexOf("_F")

'        If index >= 0 Then
'            ' เปลี่ยนเป็นตัวใหม่ (P หรือ F)
'            Dim newName = oldName.Substring(0, index + 1) & newStatusChar & extension
'            Dim newFullPath = Path.Combine(currentDir, newName)

'            ' เปลี่ยนชื่อไฟล์
'            File.Move(logFilePath, newFullPath)

'            ' อัปเดต path ภายในคลาส
'            logFilePath = newFullPath
'        End If
'    End Sub

'    Public Function GetHeader(key As String) As String
'        If Not File.Exists(logFilePath) Then Return ""

'        Dim lines = File.ReadLines(logFilePath)

'        For Each line In lines
'            If line.Contains("[START_TEST_LIST]") Then Exit For ' จบส่วน Header
'            If line.StartsWith(key & ":", StringComparison.OrdinalIgnoreCase) Then
'                ' แยกด้วย vbTab
'                Dim parts = line.Split(New String() {vbTab}, StringSplitOptions.None)
'                If parts.Length >= 2 Then
'                    Return parts(1).Trim()
'                Else
'                    ' ถ้าไฟล์ยังเป็น format เดิม ใช้แบบเดิม
'                    Return line.Substring(line.IndexOf(":") + 1).Trim()
'                End If
'            End If
'        Next

'        Return ""
'    End Function

'    Public Function GetLastTestRound() As Integer
'        If Not File.Exists(logFilePath) Then Return 0

'        Dim roundCount As Integer = 0
'        Dim inTestList As Boolean = False
'        Dim expectedCols As Integer = 0
'        Dim headerDetected As Boolean = False

'        For Each rawLine In File.ReadLines(logFilePath)
'            Dim line = rawLine.Trim()

'            If line = "[START_TEST_LIST]" Then
'                inTestList = True
'                headerDetected = False
'                expectedCols = 0
'                Continue For
'            End If

'            If line = "[END_TEST_LIST]" Then
'                Exit For
'            End If

'            If Not inTestList Then Continue For
'            If line = "" OrElse line.StartsWith("[") Then Continue For
'            If line.StartsWith(New String("="c, 3)) Then Continue For ' กันบรรทัดเส้นคั่น

'            ' บรรทัดแรกหลัง START_TEST_LIST คือ header ของคอลัมน์
'            If Not headerDetected Then
'                headerDetected = True
'                ' ถ้ามี "Time" ในหัวคอลัมน์ แสดงว่าเป็น 7 คอลัมน์
'                expectedCols = If(line.IndexOf(vbTab & "Time" & vbTab, StringComparison.OrdinalIgnoreCase) >= 0 OrElse
'                              line.StartsWith("Time" & vbTab, StringComparison.OrdinalIgnoreCase), 7, 6)
'                Continue For
'            End If

'            ' นับเฉพาะบรรทัดข้อมูลที่มีจำนวนคอลัมน์ถึงเกณฑ์
'            Dim parts = line.Split(New String() {vbTab}, StringSplitOptions.None)
'            If parts.Length >= expectedCols Then
'                ' กันกรณีพาดหัวหลงมาอีกครั้ง
'                If Not parts(0).Equals("TestName", StringComparison.OrdinalIgnoreCase) AndAlso
'               Not parts(0).Equals("Time", StringComparison.OrdinalIgnoreCase) Then
'                    roundCount += 1
'                End If
'            End If
'        Next

'        Return roundCount
'    End Function


'End Class


Imports System.IO
Imports System.Globalization
Imports System.Text

Public Class Class_Report_AVIAT
    Public Enum TestType
        DC
        NonDC
        RFTEST
    End Enum

    Public logFilePath As String
    Private isHeaderWritten As Boolean = False
    Private ReadOnly SyncRoot As New Object()

    ' Markers & constants
    Private Const START_LOG As String = "[START_LOG]"
    Private Const END_LOG As String = "[END_LOG]"
    Private Const START_LIST As String = "[START_TEST_LIST]"
    Private Const END_LIST As String = "[END_TEST_LIST]"
    Private Shared ReadOnly SEP As String = vbTab

    Public Sub New(filePath As String)
        logFilePath = filePath
        If logFilePath <> "" Then
            Dim folderPath = Path.GetDirectoryName(filePath)
            If Not Directory.Exists(folderPath) Then
                Directory.CreateDirectory(folderPath)
            End If
        End If
    End Sub

    ' ---------------- Header ----------------

    Private Function BuildMetaLines(meta As Dictionary(Of String, String)) As IEnumerable(Of String)
        ' ทุกคู่คีย์/ค่า → "Key:"<TAB>"Value"
        Return meta.Select(Function(kv) String.Join(SEP, {kv.Key & ":", kv.Value}))
    End Function

    Private Function BuildColumnHeader(t As TestType) As String
        If t = TestType.DC Or TestType.RFTEST Then
            Return String.Join(SEP, {"TestName", "HighLimit", "LowLimit", "Reading", "Result", "Unit"})
        Else
            Return String.Join(SEP, {"Time", "TestName", "HighLimit", "LowLimit", "Reading", "Result", "Unit"})
        End If
    End Function

    Public Sub SetHeader(
        Optional serialODU As String = "", Optional slot As String = "", Optional station As String = "", Optional startTime As String = "",
        Optional endTime As String = "", Optional result As String = "", Optional username As String = "", Optional model As String = "",
        Optional modelRev As String = "", Optional testTime As String = "", Optional testTypeProduction As String = "", Optional testSWRev As String = "", Optional ppdRev As String = "",
        Optional mfgLocID As String = "", Optional dev1 As String = "", Optional dev2 As String = "", Optional dev3 As String = "",
        Optional sampling As String = "", Optional sTypeTest As String = "DC", Optional Pre_A_VP As String = "", Optional Pre_B_VP As String = "")
        Dim t As TestType
        If String.Equals(sTypeTest, "DC", StringComparison.OrdinalIgnoreCase) Then
            t = TestType.DC
        ElseIf sTypeTest.Equals("RFTEST", StringComparison.OrdinalIgnoreCase) Then
            t = TestType.RFTEST
        Else
            t = TestType.NonDC

        End If


        If isHeaderWritten Then Exit Sub

        Dim meta As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase) From {
            {"SerialNumber", serialODU},
            {"Slot", slot},
            {"Station", station},
            {"Start Time", startTime},
            {"End Time", endTime},
            {"Result", result},
            {"UserName", username},
            {"Model", model},
            {"Model Rev", modelRev},
            {"Test Time", testTime},
            {"Test Type", testTypeProduction},
            {"Test SoftwareRev", testSWRev},
            {"PPD Revision", ppdRev},                            ' << ใช้ ppdRev ให้ถูกตัวแปร
            {"MfgLocID", mfgLocID},
            {"Derivation1", dev1},
            {"Derivation2", dev2},
            {"Derivation3", dev3}
        }
        If t = TestType.DC Then
            meta("Pre A_VP") = Pre_A_VP
            meta("Pre B_VP") = Pre_B_VP

        ElseIf t = TestType.NonDC Then
            meta("Sampling") = sampling

        End If

        Dim sb As New StringBuilder()
        sb.AppendLine(START_LOG)
        For Each ln In BuildMetaLines(meta)
            sb.AppendLine(ln)
        Next
        sb.AppendLine(New String("="c, 125))
        sb.AppendLine(START_LIST)
        sb.AppendLine(BuildColumnHeader(t))

        SyncLock SyncRoot
            File.AppendAllText(logFilePath, sb.ToString(), Encoding.UTF8)
            isHeaderWritten = True
        End SyncLock
    End Sub

    Public Sub UpdateHeaderField(fieldName As String, newValue As String)
        If Not File.Exists(logFilePath) Then Exit Sub
        SyncLock SyncRoot
            Dim lines = File.ReadAllLines(logFilePath, Encoding.UTF8).ToList()

            ' header อยู่ก่อน START_TEST_LIST
            Dim endHdr = lines.FindIndex(Function(l) l.Trim() = START_LIST)
            If endHdr = -1 Then endHdr = lines.Count

            Dim idx = -1
            For i = 0 To endHdr - 1
                Dim ln = lines(i)
                ' เทียบคอลัมน์แรกให้ตรง "Field:" (รองรับแท็บ/ช่องว่าง)
                Dim colon = ln.IndexOf(":", StringComparison.Ordinal)
                If colon > 0 Then
                    Dim key = ln.Substring(0, colon).TrimEnd()
                    If key.Equals(fieldName, StringComparison.OrdinalIgnoreCase) Then
                        idx = i : Exit For
                    End If
                End If
            Next

            If idx >= 0 Then
                lines(idx) = String.Join(SEP, {fieldName & ":", newValue})
                File.WriteAllLines(logFilePath, lines, Encoding.UTF8)
            End If
        End SyncLock
    End Sub

    ' --------------- Tests -----------------

    Public Sub AddTest(Optional testTime As String = "", Optional testName As String = "", Optional highLimit As String = "", Optional lowLimit As String = "",
                       Optional reading As String = "", Optional result As String = "", Optional unit As String = "", Optional sTest_Type As String = "DC")

        Dim t As TestType
        If String.Equals(sTest_Type, "DC", StringComparison.OrdinalIgnoreCase) Then
            t = TestType.DC
        ElseIf sTest_Type.Equals("RFTEST", StringComparison.OrdinalIgnoreCase) Then
            t = TestType.RFTEST
        Else
            t = TestType.NonDC

        End If
        SyncLock SyncRoot
            RemoveEndLogIfExists_NoLock()

            Dim hi = highLimit
            Dim lo = lowLimit

            Dim line As String =
                If(t = TestType.DC Or t = TestType.RFTEST,
                   String.Join(SEP, {testName, hi, lo, reading, result, unit}),
                   String.Join(SEP, {testTime, testName, hi, lo, reading, result, unit}))

            File.AppendAllText(logFilePath, line & Environment.NewLine, Encoding.UTF8)
            AppendEndLog_NoLock()
        End SyncLock
    End Sub

    Private Sub RemoveEndLogIfExists_NoLock()
        If Not File.Exists(logFilePath) Then Exit Sub
        Dim lines = File.ReadAllLines(logFilePath, Encoding.UTF8).ToList()

        Dim endIdx = lines.FindIndex(Function(l) l.Trim() = END_LIST)
        If endIdx >= 0 Then
            ' ลบตั้งแต่เส้นคั่นก่อน END_LIST ถ้ามี ไม่งั้นลบตั้งแต่ END_LIST เองถึงท้ายไฟล์
            Dim cutIdx As Integer = Math.Max(0, endIdx - 1)
            While cutIdx > 0 AndAlso lines(cutIdx).StartsWith("=", StringComparison.Ordinal)
                cutIdx -= 1
            End While
            ' ขยับไปบรรทัดหลัง START_TEST_LIST header และข้อมูลยังคงอยู่
            lines.RemoveRange(cutIdx + 1, lines.Count - (cutIdx + 1))
            File.WriteAllLines(logFilePath, lines, Encoding.UTF8)
        End If
    End Sub

    Private Sub AppendEndLog_NoLock()
        Dim footer = String.Join(Environment.NewLine, {
            New String("="c, 73),
            END_LIST,
            New String("="c, 73),
            END_LOG
        }) & Environment.NewLine

        File.AppendAllText(logFilePath, footer, Encoding.UTF8)
    End Sub

    ' --------------- Reading ----------------

    Public Function GetHeader(key As String) As String
        If Not File.Exists(logFilePath) Then Return ""
        For Each line In File.ReadLines(logFilePath, Encoding.UTF8)
            If line.Trim() = START_LIST Then Exit For
            Dim colon = line.IndexOf(":", StringComparison.Ordinal)
            If colon > 0 Then
                Dim k = line.Substring(0, colon).TrimEnd()
                If k.Equals(key, StringComparison.OrdinalIgnoreCase) Then
                    ' รองรับทั้งแท็บ/เว้นวรรคเดิม
                    Dim rest = line.Substring(colon + 1)
                    Dim parts = rest.Split(New String() {SEP}, StringSplitOptions.None)
                    Return If(parts.Length >= 2, parts(1).Trim(), rest.Trim())
                End If
            End If
        Next
        Return ""
    End Function

    Public Function GetLastTestRound() As Integer
        If Not File.Exists(logFilePath) Then Return 0

        Dim inList As Boolean = False
        Dim count As Integer = 0
        Dim isHeaderRead As Boolean = False
        Dim expectedCols As Integer = 0

        For Each raw In File.ReadLines(logFilePath, Encoding.UTF8)
            Dim line = raw.Trim()
            If line = START_LIST Then
                inList = True : isHeaderRead = False : expectedCols = 0 : Continue For
            End If
            If line = END_LIST Then Exit For
            If Not inList Then Continue For
            If line = "" OrElse line.StartsWith("[") OrElse line.StartsWith("=", StringComparison.Ordinal) Then Continue For

            If Not isHeaderRead Then
                Dim hdr = line.Split(New String() {SEP}, StringSplitOptions.None).Select(Function(s) s.Trim()).ToArray()
                ' ตรวจชุดหัวคอลัมน์แทน Heuristic
                Dim dcHeader = New String() {"TestName", "HighLimit", "LowLimit", "Reading", "Result", "Unit"}
                Dim nonHeader = New String() {"Time", "TestName", "HighLimit", "LowLimit", "Reading", "Result", "Unit"}
                If hdr.SequenceEqual(dcHeader, StringComparer.OrdinalIgnoreCase) Then
                    expectedCols = 6
                ElseIf hdr.SequenceEqual(nonHeader, StringComparer.OrdinalIgnoreCase) Then
                    expectedCols = 7
                Else
                    ' ถ้าไม่ตรงเป๊ะ ให้ใช้จำนวนคอลัมน์เท่าที่เห็น
                    expectedCols = Math.Max(6, hdr.Length)
                End If
                isHeaderRead = True
                Continue For
            End If

            Dim parts = line.Split(New String() {SEP}, StringSplitOptions.None)
            If parts.Length >= expectedCols Then count += 1
        Next

        Return count
    End Function

    ' --------------- Utility ---------------

    Public Sub RenameLogFile(newStatusChar As Char)
        If Not File.Exists(logFilePath) Then Exit Sub
        SyncLock SyncRoot
            Dim currentDir = Path.GetDirectoryName(logFilePath)
            Dim oldName = Path.GetFileNameWithoutExtension(logFilePath)
            Dim extension = Path.GetExtension(logFilePath)

            Dim idx = Math.Max(oldName.LastIndexOf("_W", StringComparison.OrdinalIgnoreCase),
                               Math.Max(oldName.LastIndexOf("_P", StringComparison.OrdinalIgnoreCase),
                                        oldName.LastIndexOf("_F", StringComparison.OrdinalIgnoreCase)))

            If idx >= 0 AndAlso idx + 1 < oldName.Length Then
                Dim newName = oldName.Substring(0, idx + 1) & Char.ToUpperInvariant(newStatusChar) & extension
                Dim newFullPath = Path.Combine(currentDir, newName)
                File.Move(logFilePath, newFullPath)
                ' อัปเดต path
                ' (ถ้าอยากปลอดภัย ควรจับ IOException เผื่อไฟล์ซ้ำชื่อ)
                ' Update internal path
                Dim f = newFullPath ' noop
                logFilePath = newFullPath
            End If
        End SyncLock
    End Sub

    Public Function BackupLogFile(Optional backupFolder As String = "") As Boolean
        If Not File.Exists(logFilePath) Then
            Return False
        End If

        Try
            SyncLock SyncRoot
                ' ถ้าไม่ระบุ backup folder ให้สร้าง subfolder "Backup" ในโฟลเดอร์เดียวกัน
                If String.IsNullOrEmpty(backupFolder) Then
                    Dim currentFolder = Path.GetDirectoryName(logFilePath)
                    backupFolder = Path.Combine(currentFolder, "Backup")
                End If

                ' สร้างโฟลเดอร์ backup
                If Not Directory.Exists(backupFolder) Then
                    Directory.CreateDirectory(backupFolder)
                End If

                ' สร้างชื่อไฟล์ backup พร้อม timestamp
                Dim originalFileName = Path.GetFileNameWithoutExtension(logFilePath)
                Dim extension = Path.GetExtension(logFilePath)
                Dim timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss")
                Dim backupFileName = $"{originalFileName}_BAK_{timestamp}{extension}"
                Dim backupPath = Path.Combine(backupFolder, backupFileName)

                ' Copy file
                File.Copy(logFilePath, backupPath, False)
                Return True
            End SyncLock
        Catch ex As Exception
            Debug.WriteLine($"Backup file failed: {ex.Message}")
            Return False
        End Try
    End Function

    Public Function CopyLogFile(destinationPath As String, ByRef copiedFilePath As String, Optional overwrite As Boolean = False) As Boolean
        copiedFilePath = ""

        If Not File.Exists(logFilePath) Then
            Return False
        End If

        Try
            SyncLock SyncRoot
                ' สร้าง folder ปลายทางถ้ายังไม่มี
                Dim destFolder = Path.GetDirectoryName(destinationPath)
                If Not String.IsNullOrEmpty(destFolder) AndAlso Not Directory.Exists(destFolder) Then
                    Directory.CreateDirectory(destFolder)
                End If

                ' Copy file
                File.Copy(logFilePath, destinationPath, overwrite)
                copiedFilePath = destinationPath
                Return True
            End SyncLock
        Catch ex As Exception
            Debug.WriteLine($"Copy file failed: {ex.Message}")
            Return False
        End Try
    End Function

    Public Function CopyLogFileWithTimestamp(destinationFolder As String, Optional overwrite As Boolean = False) As Boolean
        If Not File.Exists(logFilePath) Then
            Return False
        End If

        Try
            SyncLock SyncRoot
                ' สร้างโฟลเดอร์ถ้ายังไม่มี
                If Not Directory.Exists(destinationFolder) Then
                    Directory.CreateDirectory(destinationFolder)
                End If

                ' สร้างชื่อไฟล์ใหม่พร้อม timestamp
                Dim originalFileName = Path.GetFileNameWithoutExtension(logFilePath)
                Dim extension = Path.GetExtension(logFilePath)
                Dim timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss")
                Dim newFileName = $"{originalFileName}_{timestamp}{extension}"
                Dim destPath = Path.Combine(destinationFolder, newFileName)

                ' Copy file
                File.Copy(logFilePath, destPath, overwrite)
                Return True
            End SyncLock
        Catch ex As Exception
            Debug.WriteLine($"Copy file with timestamp failed: {ex.Message}")
            Return False
        End Try
    End Function

    Public Function CopyLogFileWithNewName(destinationFolder As String, newFileName As String, Optional overwrite As Boolean = False) As Boolean
        If Not File.Exists(logFilePath) Then
            Return False
        End If

        Try
            SyncLock SyncRoot
                ' สร้างโฟลเดอร์ถ้ายังไม่มี
                If Not Directory.Exists(destinationFolder) Then
                    Directory.CreateDirectory(destinationFolder)
                End If

                ' เพิ่ม extension ถ้าไม่มี
                If Not newFileName.Contains(".") Then
                    Dim currentExt = Path.GetExtension(logFilePath)
                    newFileName &= currentExt
                End If

                Dim destPath = Path.Combine(destinationFolder, newFileName)

                ' Copy file
                File.Copy(logFilePath, destPath, overwrite)
                Return True
            End SyncLock
        Catch ex As Exception
            Debug.WriteLine($"Copy file with new name failed: {ex.Message}")
            Return False
        End Try
    End Function

    Public Function CopyLogFileToFolder(destinationFolder As String, Optional overwrite As Boolean = False) As Boolean
        If Not File.Exists(logFilePath) Then
            Return False
        End If

        Try
            SyncLock SyncRoot
                ' สร้างโฟลเดอร์ถ้ายังไม่มี
                If Not Directory.Exists(destinationFolder) Then
                    Directory.CreateDirectory(destinationFolder)
                End If

                ' ใช้ชื่อไฟล์เดิม
                Dim fileName = Path.GetFileName(logFilePath)
                Dim destPath = Path.Combine(destinationFolder, fileName)

                ' Copy file
                File.Copy(logFilePath, destPath, overwrite)
                Return True
            End SyncLock
        Catch ex As Exception
            Debug.WriteLine($"Copy file to folder failed: {ex.Message}")
            Return False
        End Try
    End Function

End Class
