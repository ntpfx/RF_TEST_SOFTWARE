Option Explicit On
Imports System.Runtime.CompilerServices
Imports MaterialSkin

Imports System.Text
Imports System.IO

Imports System.Threading
Imports Microsoft.Win32

Imports Class_Tools_TNT
Imports Class_Ini_File_Process
Imports Class_Security
Imports Class_Equipments
Imports Class_Equipment_LAN
Imports Class_SQL_BET
Imports System.Globalization
Imports System.Collections.Concurrent
Imports System.Configuration

Imports System.Text.RegularExpressions


Imports System.Runtime.InteropServices
Imports System.IO.Ports
Imports Microsoft.VisualBasic.Logging
Imports System.Runtime.Remoting
Imports RF_TEST.Boonton5000


Module Module_Variable

#Region "Variable"

    <Extension()>
    Public Function ToColor(value As Integer) As Color
        Dim a As Integer = (value >> 24) And &HFF
        Dim r As Integer = (value >> 16) And &HFF
        Dim g As Integer = (value >> 8) And &HFF
        Dim b As Integer = value And &HFF
        If a = 0 Then a = 255 ' ถ้าไม่มี alpha (RGB) ให้ทำทึบ
        Return Color.FromArgb(a, r, g, b)
    End Function


    <Extension()>
    Public Function ToColor(p As Primary) As Color
        Return CInt(p).ToColor()
    End Function



    Public Class_VNA As New Class_Equipments.Class_VNA_Keithley
    Public _Comport_WTM4k As Class_WTMK_Comport
    Public _loggingO As Logger
    Public Class_Arduino As Class_Arduino_Comport

    Public Class_System_Source_2612B As New Class_Equipments.Class_System_Source_KEITHLEY_2612B
    Public s2612B_Info = "Class_System_Source_2612B"
    Public Class_Power_Supply_UNIT As New Class_Equipments.Class_Power_Supply_UDP3303C
    Public sUnit_Info = "Class_Power_Supply_UNIT"
    Public Class_tools_T As New Class_Tools_TNT.Class_Tools()
    Public PFS4 As Class_PFS.Class_PFS4 = New Class_PFS.Class_PFS4()

    Public Const CFGFILE As String = "config.ini" 'Station configuration file name in application directory
    Public gFile_ini_Name As String = Application.StartupPath & "\" & "Config\" & CFGFILE
    Public Class_InI As New Class_Ini_File_Process.Class_Ini_File_Process()

    Public iRelay_TimeOut_Limit As Long = 1000
    Public iRelay_Wait_Data_Limit As Long = 300
    Public iRelay_Wait_For_Next_Set As Long = 500

    Public rowNameToIndexMap As New Dictionary(Of String, Integer)
    Public indexToRowNameMap As New Dictionary(Of Integer, String)


    Public Const CnsNaN As Integer = -100000000
    Public Const CnsNaNString As String = "NA"
    Public _trimChars As Byte() = {8}
    Public sProduct_Select As String = ""

    Public sStartTime As String
    Public sEndTime As String

    Public sVNA_Path = "C:\Program Files\Keysight\Network Analyzer\835x.exe"
    Public sVNA_VISA = "PXI0::CHASSIS1::SLOT1::FUNC0::INSTR"
    Public sVNA_VISA_hislip = "TCPIP0:: ::hislip0::INSTR"
    Public sComport_Arduino = "COM3"
    Public sVNA_Info = "network-analyzer"

    Public sBoonton_VISA = "USB0::0x0AAD::0x0054::MY52600236::INSTR"
    Public sBoonton_Path = "USB0::0x0AAD::0x0054::MY52600236::INSTR"
    Public iBoonton_vi = 0

    Public sLog_Local_Path = "C:\AVIAT_RF_TEST\Log_File"
    Public sLog_Server_Path = "C:\AVIAT_RF_TEST\Log_File_SERVER"

    Public sREP_Local_Path = "C:\AVIAT_RF_TEST\Report_File"
    Public sREP_Server_Path = "C:\AVIAT_RF_TEST\Report_File_SERVER"

    Public sWTM_PROFILE_ID = "100014"

    Public refModule() As String = {"QPSK",
                                "16QAM",
                              "32QAM",
                              "64QAM",
                              "128QAM",
                              "256QAM",
                              "512QAM",
                              "1024QAM",
                              "2048QAM",
                              "4096QAM"
                               }



    Public Structure VNA_Trigger
        Public Const sSingle As String = "SING"
        Public Const sHOLD As String = "HOLD"
        Public Const sCONTinuous As String = "CONT"
        Public Const sGROups As String = "GRO"

    End Structure

    Public Structure PROFILESET
        Public PROFILE_SKU As String
        Public BANDWITH As String
        Public PRBS As Boolean
        Public PROFILE As String

    End Structure
    Public profile_set_wtm As New PROFILESET



    Public Class TestConfig
        Public MeasurementType As String  ' S21, S11, S22, LS_Gain
        Public Target As Double           ' Target value
        Public Tolerance As Double        ' Tolerance (Low/High range)
        Public Unit As String            ' dB, dBm
        Public sOperator As String        ' >, <, I (InRange)
        Public Frequency As Double       ' GHz (อ่านจาก column Freq)
        Public IsValid As Boolean        ' Parse สำเร็จหรือไม่
    End Class

    Public Model_List() As String

    Public Mode_List() As String

    Public WTM_Com As String

    Public Main_Section As String = "Test Profile Parameter"

    Public Relaymaps As List(Of RelayMap)
    Public Enum RelayState
        iOFF = 0
        iOn = 1
    End Enum

    ' แมประหว่างบิต/ช่องรีเลย์ ↔ สวิตช์ ↔ ชื่อฝั่ง OFF/ON
    Public Class RelayMap
        Public Property BitIndex As Integer   ' 1-based from LSB (ขวาสุด = 1)
        Public Property SwitchName As String  ' เช่น "SW5"
        Public Property OffName As String     ' เช่น "SW5_PORT2"
        Public Property OnName As String      ' เช่น "SW5_COUPLER"
    End Class


    <DllImport("kernel32.dll", SetLastError:=True, CharSet:=CharSet.Unicode)>
    Public Function LoadLibrary(lpFileName As String) As IntPtr
    End Function
#End Region



#Region "VNA"
    Public Structure VNA_Measurement
        Public Const S11 As String = "S11"
        Public Const S12 As String = "S12"
        Public Const S21 As String = "S21"
        Public Const S22 As String = "S22"
    End Structure

    Public Structure VNA_Window_LAYOUT
        Public Const TILE As String = "TILE"
        Public Const CASCade As String = "CASCade"
        Public Const OVERlay As String = "OVERlay"
        Public Const STACk As String = "STACk"
        Public Const SPLit As String = "SPLit"
        Public Const QUAD As String = "QUAD"
        Public Const MEASure As String = "MEASure"
        Public Const CHANnel As String = "CHANnel"
        Public Const LTOR As String = "LTOR"
    End Structure

    Public Class VNA_MarkerValue
        Public Property Name As String
        Public Property yValue As Double

        Public Property xValue As Double
    End Class

    Public Structure VNA_File_TYPE
        Public Const PRN As String = "PRN Trace"
        Public Const CTI As String = "Citifile Trace"
        Public Const CSV As String = "CSV Trace"
        Public Const MDIF As String = "MDIF Trace"
        Public Const CSV_AHP As String = "CSV AHP"
        Public Const CSV_GCA As String = "CSV GCA"
        Public Const CSV_GCX As String = "CSV GCX"
        Public Const CSV_IMD As String = "CSV IMD"
        Public Const CSV_MIXER As String = "CSV Mixer"
        Public Const NCO_NOISE_CORR As String = "NCO Noise Correlation"
        Public Const S2P_NOISE_PARAM As String = "S2P Noise Parameters"
        Public Const S2PX_MIXER As String = "S2PX Mixer"
        Public Const XPARAM As String = "XParam"
    End Structure

    Public Structure VNA_File_SCOPE
        Public Const sSingle As String = "Single"
        Public Const Displayed As String = "Displayed"
        Public Const Channel As String = "Channel"
        Public Const Auto As String = "Auto"
    End Structure

    Public Structure VNA_File_FORMAT
        Public Const Auto As String = "Auto"
        Public Const Displayed As String = "Displayed"
        Public Const RI As String = "RI"  ' Real / Imaginary
        Public Const MA As String = "MA"  ' Magnitude / Angle
        Public Const DB As String = "DB"  ' LogMag / Degrees
    End Structure

    Public Structure VNA_File_Tap
        Public Const Formatted As String = "Formatted"
        Public Const Corrected As String = "Corrected"
    End Structure

    Public Async Function LaunchVnaAsync(exePath As String,
                                     visaArg As String,
                                     Optional logger As Logger = Nothing) As Task(Of Boolean)

        Try
            If String.IsNullOrWhiteSpace(exePath) OrElse Not IO.File.Exists(exePath) Then
                logger?.AddLine("LaunchVnaAsync: invalid exePath.")
                Return False
            End If

            Dim procName As String = IO.Path.GetFileNameWithoutExtension(exePath)
            Dim args As String = If(String.IsNullOrWhiteSpace(visaArg), "", $"/PXIINSTRUMENTNAME {visaArg}")

            ' A) เช็คก่อน: เปิดอยู่แล้วไหม
            If IsProcessRunning(procName) Then
                logger?.AddLine($"LaunchVnaAsync: '{procName}' already running.")
                Return True
            End If

            ' B) ยังไม่เปิด → สตาร์ท
            logger?.AddLine($"LaunchVnaAsync: starting '{exePath} {args}'")
            Dim psi As New ProcessStartInfo(exePath, args) With {
            .UseShellExecute = False,
            .CreateNoWindow = False,
            .WorkingDirectory = IO.Path.GetDirectoryName(exePath)
        }


            Dim p = Process.Start(psi)

            Delay_Sec(2)

            If IsProcessRunning(procName) Then
                logger?.AddLine($"LaunchVnaAsync: '{procName}' running.")
                Return True
            End If

            Return False

        Catch ex As Exception
            logger?.AddLine($"LaunchVnaAsync: error -> {ex.Message}")
            Return False
        End Try
    End Function

    Private Function IsProcessRunning(nameNoExt As String) As Boolean
        If String.IsNullOrWhiteSpace(nameNoExt) Then Return False
        Try
            ' ชื่อไม่ต้องมี .exe
            Dim procs = Process.GetProcessesByName(nameNoExt)
            Return procs IsNot Nothing AndAlso procs.Length > 0
        Catch
            Return False
        End Try
    End Function


    Public Async Function Initial_VNA(ByVal oLogger As Logger) As Task(Of Boolean)
        Dim bResult_Sub As Boolean = True
        Dim ok = Await LaunchVnaAsync(sVNA_Path, sVNA_VISA, oLogger)

        If ok = False Then
            oLogger.AddLine($"{sVNA_Info} : VNA " & "ERROR -53101 : Cannot launch VNA application.")
            bResult_Sub = False

        Else
            oLogger.AddLine($"{sVNA_Info} : VNA " & "launch VNA application.")
            'For i = 0 To 5

            '    oLogger.AddLine($"{sVNA_Info} : VNA " & "Wait for 5 seconds and retry to launch VNA application. Retry " & (i + 1).ToString() & " of 5.")
            '    If Class_VNA_OPEN() = True Then
            '        bResult_Sub = True
            '        Exit For
            '    Else
            '        bResult_Sub = False
            '    End If
            '    i += 1
            '    Delay_mSec(5000)
            'Next
        End If



        Return bResult_Sub
    End Function

    Public Function Class_VNA_OPEN(_loggingO As Logger) As Boolean
        Dim bResult_Sub As Boolean = True
        If (Class_VNA.Connected = True) Then Return True

        Try


            Class_VNA.Connect(sVNA_VISA_hislip)
            If (Class_VNA.Error = True) Then
                _loggingO.AddLine($"{sVNA_Info} : VNA ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG.Trim())
                bResult_Sub = False
            Else
                Class_VNA_Get_Information(_loggingO)

            End If
        Catch ex As Exception
            _loggingO.AddLine($"{sVNA_Info} : VNA ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG.Trim())
            bResult_Sub = False
        End Try

        Return bResult_Sub
    End Function

    Public Function Class_VNA_Get_Information(ByVal _loggingO As Logger) As Boolean
        Dim bResult_Sub As Boolean = True
        If (Class_VNA.Connected = False) Then Return False

        Dim strResultTemp As String = ""

        Try
            If (Class_VNA.Connected = True) Then
                sVNA_Info = Class_VNA.Command_IDN().Trim()
                strResultTemp = ""
                strResultTemp = strResultTemp & "Manufacturer = " & Class_VNA.Manufacturer & System.Environment.NewLine
                strResultTemp = strResultTemp & "MODEL  = " & Class_VNA.MODEL & System.Environment.NewLine
                strResultTemp = strResultTemp & "SN     = " & Class_VNA.SN

                _loggingO.AddLine(sVNA_Info)

            Else
                _loggingO.AddLine($"{sVNA_Info} : VNA " & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG.Trim())
                bResult_Sub = False
            End If

        Catch ex As Exception
            _loggingO.AddLine($"{sVNA_Info} : VNA " & "ERROR -53100 : " & ex.ToString())
            bResult_Sub = False
        End Try


        Return bResult_Sub
    End Function


    Public Function Class_VNA_Execute(cmd As String, Optional _logging As Logger = Nothing) As Boolean
        Dim bResult As Boolean = True
        If Class_VNA.Connected = False Then Return False

        ' ใช้ _logging ถ้ามี ถ้าไม่มีใช้ _loggingO
        Dim logger As Logger = If(_logging IsNot Nothing, _logging, _loggingO)

        Try
            ' ตรวจสอบว่าเป็น Query (มี ?) หรือ Command
            If cmd.Contains("?") Then
                ' เป็น Query - ใช้ WriteReadLine
                logger.AddLine($"{sVNA_Info}: Query : {cmd}")
                Dim sResult As String = ""
                bResult = Class_VNA_Query(cmd, sResult, logger)

                If bResult Then
                    logger.AddLine($"{sVNA_Info}: Response : {sResult}")
                End If
            Else
                ' เป็น Command - ใช้ Write แล้วเช็ค error
                logger.AddLine($"{sVNA_Info}: Write : {cmd}")
                bResult = Class_VNA_Write(cmd, logger)
            End If

        Catch ex As Exception
            logger.AddLine($"{sVNA_Info} : Exception : {ex.Message}")
            bResult = False
        End Try

        Return bResult
    End Function


    Public Function Class_VNA_Write(cmd As String, Optional _logging As Logger = Nothing) As Boolean
        Dim bResult As Boolean = True
        If Class_VNA.Connected = False Then Return False

        Dim logger As Logger = If(_logging IsNot Nothing, _logging, _loggingO)

        Try
            ' ส่ง command
            Class_VNA.WriteLine(cmd)
            logger.AddLine($"{sVNA_Info}: Write : {cmd}")
            If Class_VNA.Error Then
                logger.AddLine($"{sVNA_Info} : Write Error - {Class_VNA.Error_Code} : {Class_VNA.Error_MSG}")
                Return False
            End If

            ' เช็ค error หลังจากส่ง command
            Dim sErrorResult As String = ""
            If Not Class_VNA_CheckError(sErrorResult, logger) Then
                logger.AddLine($"{sVNA_Info} : Command Error : {sErrorResult}")
                Return False
            End If
            bResult = True

        Catch ex As Exception
            logger.AddLine($"{sVNA_Info} : Write Exception : {ex.Message}")
            bResult = False
        End Try

        Return bResult
    End Function

    Public Function Class_VNA_Query(cmd As String, ByRef sResult As String, Optional _logging As Logger = Nothing) As Boolean
        Dim bResult As Boolean = True
        If Class_VNA.Connected = False Then Return False

        Dim logger As Logger = If(_logging IsNot Nothing, _logging, _loggingO)

        Try
            ' ไม่ log ถ้าเป็น SYST:ERR? (เพื่อไม่ให้ log ซ้ำซ้อน)
            If Not cmd.Contains("SYST:ERR?") Then
                logger.AddLine($"{sVNA_Info}: Query : {cmd}")
            End If

            ' ส่ง query และรับ response
            bResult = Class_VNA.WriteReadLine(cmd, sResult)


            sResult = sResult.Trim()


            If Class_VNA.Error Then
                logger.AddLine($"{sVNA_Info} : Query Error - {Class_VNA.Error_Code} : {Class_VNA.Error_MSG}")
                Return False
            End If

            ' Log response (ถ้าไม่ใช่ SYST:ERR?)
            If Not cmd.Contains("SYST:ERR?") Then
                logger.AddLine($"{sVNA_Info}: Response : {sResult.Trim()}")
            End If

        Catch ex As Exception
            logger.AddLine($"{sVNA_Info} : Query Exception : {ex.Message}")
            bResult = False
        End Try

        Return bResult
    End Function

    Private Function Class_VNA_CheckError(ByRef errorMessage As String, Optional _logging As Logger = Nothing) As Boolean
        Dim logger As Logger = If(_logging IsNot Nothing, _logging, _loggingO)

        Try
            Dim sResult As String = ""

            ' Query error status
            If Not Class_VNA.WriteReadLine("SYST:ERR?", sResult) Then
                errorMessage = "Failed to query error status"
                Return False
            End If

            ' Parse error response: "error_code,error_message"
            Dim sBuf As String() = sResult.Split(","c)

            If sBuf.Length >= 2 Then
                Dim iError As Integer = Convert.ToInt32(sBuf(0).Trim())
                Dim sErrorMsg As String = sBuf(1).Trim().Trim(""""c) ' Remove quotes

                If iError <> 0 Then
                    ' มี error
                    errorMessage = $"Error {iError}: {sErrorMsg}"
                    logger.AddLine($"{sVNA_Info} : VNA Error Detected - {errorMessage}")
                    Return False
                Else
                    ' ไม่มี error
                    errorMessage = "No Error"
                    Return True
                End If
            Else
                errorMessage = "Invalid error response format"
                Return False
            End If

        Catch ex As Exception
            errorMessage = $"Exception checking error: {ex.Message}"
            logger?.AddLine($"{sVNA_Info} : {errorMessage}")
            Return False
        End Try
    End Function

    Public Function Class_VNA_Read(Optional _logging As Logger = Nothing) As Boolean
        Dim bResult As Boolean = True
        If Class_VNA.Connected = False Then Return False

        Dim logger As Logger = If(_logging IsNot Nothing, _logging, _loggingO)

        Try
            bResult = Class_VNA.ReadLine()

            If Class_VNA.Error Then
                logger.AddLine($"{sVNA_Info} : Read Error - {Class_VNA.Error_Code} : {Class_VNA.Error_MSG}")
                bResult = False
            Else
                logger.AddLine($"{sVNA_Info}: Read : {Class_VNA.Data_Rec.Trim()}")
            End If

        Catch ex As Exception
            logger.AddLine($"{sVNA_Info} : Read Exception : {ex.Message}")
            bResult = False
        End Try

        Return bResult
    End Function

    Public Function Class_VNA_Set_Frequency_Start(ByVal dFreq As String) As Boolean
        Dim bResult = True
        If (Class_VNA.Connected = False) Then Return False
        Try
            bResult = Class_VNA_Write(":SENS1:FREQ:START " & dFreq)
            If (Class_VNA.Error = True) Then
                _loggingO.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
                bResult = False
            End If

        Catch ex As Exception
            _loggingO.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
            bResult = False
        End Try
        Return bResult
    End Function

    Public Function Class_VNA_Set_Frequency_Stop(ByVal dFreq As String) As Boolean
        Dim bResult = True
        If (Class_VNA.Connected = False) Then Return False
        Try
            bResult = Class_VNA_Write(":SENS1:FREQ:STOP " & dFreq)
            If (Class_VNA.Error = True) Then
                _loggingO.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
                bResult = False
            End If

        Catch ex As Exception
            _loggingO.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
            bResult = False
        End Try
        Return bResult
    End Function

    Public Function Class_VNA_Set_Frequency_Step(ByVal dFreq As String) As Boolean
        Dim bResult = True
        If (Class_VNA.Connected = False) Then Return False
        Try
            bResult = Class_VNA_Write("SENS:SWE:STEP " & dFreq)
            If (Class_VNA.Error = True) Then
                _loggingO.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
                bResult = False
            End If

        Catch ex As Exception
            _loggingO.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
            bResult = False
        End Try
        Return bResult
    End Function

    Public Function Class_VNA_Export_Data(ByVal Tap As String, ByVal sFileName As String, ByVal sFileType As String, ByVal sScope As String, ByVal sFormat As String, ByVal iSelector As Integer) As Boolean
        Dim bResult = True
        If (Class_VNA.Connected = False) Then Return False
        Try

            bResult = Class_VNA_Write($"MMEM:STORE:DATA:TAP '{Tap}'")
            bResult = Class_VNA_Write($"MMEM:STORE:DATA:EXT '{sFileName}', '{sFileType}', '{sScope}', '{sFormat}', {iSelector}")
            If (Class_VNA.Error = True) Then
                _loggingO.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
                bResult = False
            End If

        Catch ex As Exception
            _loggingO.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
            bResult = False
        End Try
        Return bResult
    End Function

    Public Function Class_VNA_Create_Marker(ByVal Mark_Index As String, ByVal bState As Boolean, ByVal Mark_Freq As String, ByVal sMeasure_Name As String, Optional sWindow As String = "1") As Boolean
        Dim bResult = True
        If (Class_VNA.Connected = False) Then Return False
        Dim sState = ""
        If bState = True Then
            sState = "ON"
        Else
            sState = "OFF"
        End If
        Try
            bResult = Class_VNA_Write($":CALC{sWindow}:PAR:SEL {sMeasure_Name}")
            bResult = Class_VNA_Write($":CALC{sWindow}:MARK{Mark_Index}:STAT {sState}")
            bResult = Class_VNA_Write($":CALC{sWindow}:MARK{Mark_Index}:X {Mark_Freq}")
            If (Class_VNA.Error = True) Then
                _loggingO.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
                bResult = False
            End If

        Catch ex As Exception
            _loggingO.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
            bResult = False
        End Try
        Return bResult
    End Function

    Public Function Class_VNA_Set_Marker_X(ByVal Mark_Index As String, ByVal sFreq As String, Optional sWindow As String = "1") As Boolean
        Dim bResult = True
        If (Class_VNA.Connected = False) Then Return False

        Dim cmd As String = ""

        cmd = $":CALC{sWindow}:MARK{Mark_Index}:X {sFreq}"

        Try
            bResult = Class_VNA_Write(cmd)
            If (Class_VNA.Error = True) Then
                _loggingO.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
                bResult = False
            End If

        Catch ex As Exception
            _loggingO.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
            bResult = False
        End Try
        Return bResult
    End Function

    Public Function Class_VNA_Get_Marker_X(ByVal Mark_Index As String, ByVal sMeasure_Name As String,
                                      ByRef result As String, Optional sWindow As String = "1",
                                      Optional _logging As Logger = Nothing) As Boolean
        If Class_VNA.Connected = False Then Return False
        Dim logger As Logger = If(_logging IsNot Nothing, _logging, _loggingO)

        Try
            If Not Class_VNA_Write($"CALC{sWindow}:PAR:SEL {sMeasure_Name}", logger) Then Return False
            Return Class_VNA_Query($"CALC{sWindow}:MARK{Mark_Index}:X?", result, logger)
        Catch ex As Exception
            logger.AddLine($"{sVNA_Info} : Exception in Get_Marker_X: {ex.Message}")
            Return False
        End Try
    End Function

    Public Function Class_VNA_Get_Marker_Y(ByVal Mark_Index As String, ByVal sMeasure_Name As String,
                                      ByRef result As String, Optional sWindow As String = "1",
                                      Optional _logging As Logger = Nothing) As Boolean
        If Class_VNA.Connected = False Then Return False
        Dim logger As Logger = If(_logging IsNot Nothing, _logging, _loggingO)

        Try
            If Not Class_VNA_Write($"CALC{sWindow}:PAR:SEL {sMeasure_Name}", logger) Then Return False
            Return Class_VNA_Query($"CALC{sWindow}:MARK{Mark_Index}:Y?", result, logger)
        Catch ex As Exception
            logger.AddLine($"{sVNA_Info} : Exception in Get_Marker_Y: {ex.Message}")
            Return False
        End Try
    End Function

    Public Function Class_VNA_Set_Npoint(ByVal dNpoint As Integer, Optional sWindow As String = "1") As Boolean
        Dim bResult = True
        If (Class_VNA.Connected = False) Then Return False
        Try
            bResult = Class_VNA_Write($"SENS{sWindow}:SWE:POIN {dNpoint}")
            If (Class_VNA.Error = True) Then
                _loggingO.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " :  " & Class_VNA.Error_MSG)
                bResult = False
            End If

        Catch ex As Exception
            _loggingO.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & "  " & Class_VNA.Error_MSG)
            bResult = False
        End Try
        Return bResult
    End Function

    Public Function Class_VNA_Arrange_Window(ByVal sType_ARR As String) As Boolean
        Dim bResult = True
        If (Class_VNA.Connected = False) Then Return False
        Try
            bResult = Class_VNA_Write($"DISPARR {sType_ARR}")
            If (Class_VNA.Error = True) Then
                _loggingO.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " :  " & Class_VNA.Error_MSG)
                bResult = False
            End If
        Catch ex As Exception
            _loggingO.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & "  " & Class_VNA.Error_MSG)
            bResult = False
        End Try
        Return bResult
    End Function

    Public Function Class_VNA_Create_Measurement_Name(ByVal sMeas As String, ByVal iTrace As String, ByVal sMeas_Name As String, Optional sWindow As String = "1") As Boolean
        Dim bResult = True
        If (Class_VNA.Connected = False) Then Return False
        Try
            bResult = Class_VNA_Write($"CALC{sWindow}:PAR:EXT '{sMeas_Name}', '{sMeas}'")
            If (Class_VNA.Error = True) Then
                _loggingO.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
                bResult = False
            End If
            bResult = Class_VNA_Write($"DISP:WIND{sWindow}:TRAC{iTrace}:FEED '{sMeas_Name}'")
            If (Class_VNA.Error = True) Then
                _loggingO.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
                bResult = False
            End If
        Catch ex As Exception
            _loggingO.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
            bResult = False
        End Try
        Return bResult
    End Function

    Public Function Class_VNA_Create_Measurement(ByVal sMeas As VNA_Measurement, Optional sWindow As String = "1", Optional sMeas_index As String = "1") As Boolean
        Dim bResult = True
        If (Class_VNA.Connected = False) Then Return False
        Try
            bResult = Class_VNA_Write($"CALC{sWindow}:MEAS{sMeas_index}:DEF '{sMeas}'")
            If (Class_VNA.Error = True) Then
                _loggingO.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
                bResult = False
            End If
            bResult = Class_VNA_Write($"DISP:MEAS{sMeas_index}:FEED {sWindow}")
            If (Class_VNA.Error = True) Then
                _loggingO.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
                bResult = False
            End If
        Catch ex As Exception
            _loggingO.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
            bResult = False
        End Try
        Return bResult
    End Function

    Public Function Class_VNA_Create_Window(Optional sWindow As String = "1", Optional sTate As Boolean = True) As Boolean
        Dim bResult = True
        If (Class_VNA.Connected = False) Then Return False
        Dim sState = ""
        If sTate = True Then
            sState = "ON"
        Else
            sState = "OFF"
        End If
        Try
            bResult = Class_VNA_Write($"DISP:WIND{sWindow}:STAT {sState}")
            If (Class_VNA.Error = True) Then
                _loggingO.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
                bResult = False
            End If

        Catch ex As Exception
            _loggingO.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
            bResult = False
        End Try
        Return bResult
    End Function

    Public Function Class_VNA_Trigger(ByVal sTrigger As String, Optional sWindow As String = "1") As Boolean
        Dim bResult = True
        If (Class_VNA.Connected = False) Then Return False
        Try
            bResult = Class_VNA_Write($"SENS{sWindow}:SWE:MODE {sTrigger}")
            If (Class_VNA.Error = True) Then
                _loggingO.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
                bResult = False
            End If

        Catch ex As Exception
            _loggingO.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
            bResult = False
        End Try
        Return bResult
    End Function

    Public Function Class_VNA_Get_TNUM_MEAS(sMeas As String, Optional sWindow As String = "1") As Boolean
        Dim bResult = True
        If (Class_VNA.Connected = False) Then Return False
        Try

            bResult = Class_VNA_Write($"CALC{sWindow}:Par:Sel {sMeas}")
            bResult = Class_VNA_Write($"CALC{sWindow}:PAR:TNUM?")
            If (Class_VNA.Error = True) Then
                _loggingO.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
                bResult = False
            End If
        Catch ex As Exception
            _loggingO.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
            bResult = False
        End Try
        Return bResult
    End Function

    Public Function Class_VNA_Preset() As Boolean
        Dim bResult = True
        If (Class_VNA.Connected = False) Then Return False
        Try
            bResult = Class_VNA_Write("SYST:FPR")
            If (Class_VNA.Error = True) Then
                _loggingO.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
                bResult = False
            End If
        Catch ex As Exception
            _loggingO.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
            bResult = False
        End Try
        Return bResult
    End Function

    Public Function Class_VNA_CSET_DELETE_ALL() As Boolean
        Dim bResult = True
        If (Class_VNA.Connected = False) Then Return False
        Try
            bResult = Class_VNA_Write("CSET:DALL")
            If (Class_VNA.Error = True) Then
                _loggingO.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
                bResult = False
            End If
        Catch ex As Exception
            _loggingO.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
            bResult = False
        End Try
        Return bResult
    End Function

    Public Function Class_VNA_CSET_LOAD(path As String) As Boolean
        Dim bResult = True
        If (Class_VNA.Connected = False) Then Return False
        Try
            bResult = Class_VNA_Write($"MMEM:LOAD:CORR ""{path}""")
            If (Class_VNA.Error = True) Then
                _loggingO.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
                bResult = False
            End If
        Catch ex As Exception
            _loggingO.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
            bResult = False
        End Try
        Return bResult
    End Function

    Public Function Class_VNA_CSET_CAL_ACTIVE(calnam As String, set_stimulus As Boolean) As Boolean

        Dim iON As Integer = 0
        If set_stimulus Then
            iON = 1
        End If
        Dim bResult = True
        If (Class_VNA.Connected = False) Then Return False
        Try
            bResult = Class_VNA_Write($"SENS:CORR:CSET:ACT ""{calnam}"",{iON}")
            If (Class_VNA.Error = True) Then
                _loggingO.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
                bResult = False
            Else
            End If
        Catch ex As Exception
            _loggingO.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
            bResult = False
        End Try
        Return bResult
    End Function

    Public Function ExtractDataByFreq(filePath As String, targetFreq As Long) As KeyValuePair(Of Long, Double)?
        Dim inDataSection As Boolean = False

        Using sr As New StreamReader(filePath)
            While Not sr.EndOfStream
                Dim line As String = sr.ReadLine().Trim()

                If line = "BEGIN CH1_DATA" Then
                    inDataSection = True
                    sr.ReadLine() ' ข้าม header: "Freq(Hz),S21 Log Mag(dB)"
                    Continue While
                End If

                If line = "END" Then
                    Exit While
                End If

                If inDataSection Then
                    Dim parts() As String = line.Split(","c)
                    If parts.Length = 2 Then
                        Dim freq As Long
                        Dim val As Double
                        If Long.TryParse(parts(0), freq) AndAlso Double.TryParse(parts(1), val) Then
                            If freq = targetFreq Then
                                Return New KeyValuePair(Of Long, Double)(freq, val)
                            End If
                        End If
                    End If
                End If
            End While
        End Using

        Return Nothing
    End Function

#End Region



#Region "Power Supply 2612B"
    Private Function Class_System_Source_2612B_CheckError(ByRef errorMessage As String, Optional _logging As Logger = Nothing) As Boolean
        Dim logger As Logger = If(_logging IsNot Nothing, _logging, _loggingO)

        Try
            Dim sResult As String = ""

            ' Query error status
            If Not Class_System_Source_2612B.WriteReadLine("SYST:ERR?", sResult) Then
                errorMessage = "Failed to query error status"
                Return False
            End If

            ' Parse error response: "error_code,error_message"
            Dim sBuf As String() = sResult.Split(","c)

            If sBuf.Length >= 2 Then
                Dim iError As Integer = Convert.ToInt32(sBuf(0).Trim())
                Dim sErrorMsg As String = sBuf(1).Trim().Trim(""""c) ' Remove quotes

                If iError <> 0 Then
                    ' มี error
                    errorMessage = $"Error {iError}: {sErrorMsg}"
                    logger.AddLine($"{s2612B_Info} : VNA Error Detected - {errorMessage}")
                    Return False
                Else
                    ' ไม่มี error
                    errorMessage = "No Error"
                    Return True
                End If
            Else
                errorMessage = "Invalid error response format"
                Return False
            End If

        Catch ex As Exception
            errorMessage = $"Exception checking error: {ex.Message}"
            logger?.AddLine($"{s2612B_Info} : {errorMessage}")
            Return False
        End Try
    End Function
    Public Function Class_System_Source_2612B_System_Source_Open(ByVal _loggingO As Logger) As Boolean
        Dim bResult_Sub As Boolean = True
        If (Class_System_Source_2612B.Connected = True) Then Return True

        Try
            Class_System_Source_2612B.Connect("GPIB0", Val(Class_System_Source_2612B.GPIB_DeviceName), "INSTR", Class_System_Source_2612B.GPIB_Protocal)

            If (Class_System_Source_2612B.Error = True) Then
                _loggingO.AddLine($"{s2612B_Info} : System SOURCE 2612B ERROR " & Class_System_Source_2612B.Error_Code.ToString() & " : " & Class_System_Source_2612B.Error_MSG)
                bResult_Sub = False
            Else
                Class_System_Source_2612B__Get_Information(_loggingO)
                Class_System_Source_2612B.Command_CLS()

            End If
        Catch ex As Exception
            _loggingO.AddLine($"{s2612B_Info} : System SOURCE 2612B ERROR " & Class_System_Source_2612B.Error_Code.ToString() & " : " & Class_System_Source_2612B.Error_MSG)
            bResult_Sub = False
        End Try

        Class_System_Source_2612B.Command_Set_Local()

        Return bResult_Sub
    End Function

    Public Function Class_System_Source_2612B__Get_Information(ByVal _loggingO As Logger) As Boolean
        Dim bResult_Sub As Boolean = True
        If (Class_System_Source_2612B.Connected = False) Then Return False

        Dim strResultTemp As String = ""
        Try
            If (Class_System_Source_2612B.Connected = True) Then

                s2612B_Info = Class_System_Source_2612B.Command_IDN().Trim()
                strResultTemp = s2612B_Info
                strResultTemp = ""
                strResultTemp = strResultTemp & "Manufacturer = " & Class_System_Source_2612B.Manufacturer & System.Environment.NewLine
                strResultTemp = strResultTemp & "MODEL  = " & Class_System_Source_2612B.MODEL & System.Environment.NewLine
                strResultTemp = strResultTemp & "SN     = " & Class_System_Source_2612B.SN

                _loggingO.AddLine(s2612B_Info)

            Else
                _loggingO.AddLine($"{s2612B_Info} : System SOURCE 2612B " & vbNewLine & "ERROR " & Class_System_Source_2612B.Error_Code.ToString() & " : " & Class_System_Source_2612B.Error_MSG)
                bResult_Sub = False
            End If

        Catch ex As Exception
            _loggingO.AddLine($"{s2612B_Info} : System SOURCE 2612B ERROR -53100 : " & ex.ToString())
            bResult_Sub = False
        End Try

        Return bResult_Sub
    End Function

    Function Set_Source_Supply(ByVal sChannel As String,
                           ByVal dVotlage As Double, ByVal dSetVoltagelimit As Double, ByVal dCurrent As Double, ByVal dSetCurrentLimit As Double,
                           ByVal MeasMode As String, ByVal _loggingO As Logger) As Boolean
        Dim bResult As Boolean = False

        ' System_Source


        ' Set SMU Voltage Source
        If (Class_System_Source_2612B.Command_Set_SMU_Mode(sChannel, True) = False) Then
            _loggingO.AddLine($"{s2612B_Info} : Source_Meter 2612B Command_Set_SMU_Mode Error Code =" & Class_System_Source_2612B.Error_Code.ToString() &
                                        ", Error Message = " & Class_System_Source_2612B.Error_MSG)

            Return bResult
        End If

        ' Set SMU Voltage and Current 
        If (Class_System_Source_2612B.Command_Set_Volt_Current_Limit(sChannel, dVotlage, dSetVoltagelimit, dCurrent, dSetCurrentLimit) = False) Then
            _loggingO.AddLine($"{s2612B_Info} : Source_Meter 2612B Command_Set_Volt_Current_Limit Error Code =" & Class_System_Source_2612B.Error_Code.ToString() &
                                        ", Error Message = " & Class_System_Source_2612B.Error_MSG)

            Return bResult
        End If

        If (Class_System_Source_2612B.Command_Auto_Rang(sChannel, True) = False) Then
            _loggingO.AddLine($"{s2612B_Info} : Source_Meter 2612B Command_Auto_Rang Error Code =" & Class_System_Source_2612B.Error_Code.ToString() &
                                        ", Error Message = " & Class_System_Source_2612B.Error_MSG)

            Return bResult
        End If

        'Source_Meter_2612B.Command_Display_Show_Limit("A")
        ' Set Display Measurement Current
        If (Class_System_Source_2612B.Command_Display_Measurement(sChannel, "I") = False) Then
            _loggingO.AddLine($"{s2612B_Info} : Source_Meter 2612B Command_Display_Measurement Error Code =" & Class_System_Source_2612B.Error_Code.ToString() &
                                        ", Error Message = " & Class_System_Source_2612B.Error_MSG)

            Return bResult
        End If

        bResult = True

        Return bResult
    End Function

    Function Set_Limit_Voltage(ByVal dDataIn As Double)
        Dim dSetVoltagelimit As Double = dDataIn

        If (dSetVoltagelimit > 0) Then
            dSetVoltagelimit = dSetVoltagelimit + 0.15
        Else
            dSetVoltagelimit = dSetVoltagelimit - 0.15
        End If

        Return dSetVoltagelimit
    End Function

    Function Set_Limit_Current(ByVal dDataIn As Double)
        Dim dSetCurrentLimit As Double = dDataIn

        If (dSetCurrentLimit > 0) Then
            dSetCurrentLimit = dSetCurrentLimit * 1.02
        Else
            dSetCurrentLimit = dSetCurrentLimit * 0.98
        End If

        Return dSetCurrentLimit
    End Function

    Public Sub System_Source_Close()

        Class_System_Source_2612B.Command_Output_Enable_Disable("A", False)
        Class_System_Source_2612B.Command_Output_Enable_Disable("B", False)

        Class_System_Source_2612B.Close()
    End Sub

    Public Function Class_System_Source_2612B_GetOutputStatus(channel As String, ByRef isOutputOn As Boolean, Optional _logging As Logger = Nothing) As Boolean
        Dim bResult As Boolean = True
        If Class_System_Source_2612B.Connected = False Then Return False

        Dim Logger As Logger = If(_logging IsNot Nothing, _logging, _loggingO)

        Try
            ' ตรวจสอบว่า channel ถูกต้อง (A หรือ B)
            If channel.ToUpper() <> "A" And channel.ToUpper() <> "B" Then
                logger.AddLine($"{s2612B_Info}: Invalid channel. Use 'A' or 'B'")
                Return False
            End If

            ' สร้างคำสั่งตามช่องที่เลือก
            Dim cmd As String = $"print(smu{channel.ToLower()}.source.output)"
            Dim sResult As String = ""

            ' ส่งคำสั่ง query
            logger.AddLine($"{s2612B_Info}: Checking output status for channel {channel.ToUpper()}")
            bResult = Class_System_Source_2612B_Query(cmd, sResult, logger)

            If bResult Then
                ' แปลงผลลัพธ์เป็น boolean
                sResult = sResult.Trim()

                If sResult = "1" Or sResult.ToUpper() = "1.0" Then
                    isOutputOn = True
                    logger.AddLine($"{s2612B_Info}: Channel {channel.ToUpper()} output is ON")
                ElseIf sResult = "0" Or sResult.ToUpper() = "0.0" Then
                    isOutputOn = False
                    logger.AddLine($"{s2612B_Info}: Channel {channel.ToUpper()} output is OFF")
                Else
                    logger.AddLine($"{s2612B_Info}: Unexpected response: {sResult}")
                    bResult = False
                End If
            End If

        Catch ex As Exception
            logger.AddLine($"{s2612B_Info}: GetOutputStatus Exception : {ex.Message}")
            bResult = False
        End Try

        Return bResult
    End Function


    Public Function Class_System_Source_2612B_Execute(cmd As String, Optional _logging As Logger = Nothing) As Boolean
        Dim bResult As Boolean = True
        If Class_System_Source_2612B.Connected = False Then Return False

        ' ใช้ _logging ถ้ามี ถ้าไม่มีใช้ _loggingO
        Dim logger As Logger = If(_logging IsNot Nothing, _logging, _loggingO)

        Try
            ' ตรวจสอบว่าเป็น Query (มี ?) หรือ Command
            If cmd.Contains("?") Then
                ' เป็น Query - ใช้ WriteReadLine
                logger.AddLine($"{s2612B_Info}: Query : {cmd}")
                Dim sResult As String = ""
                bResult = Class_System_Source_2612B_Query(cmd, sResult, logger)

                If bResult Then
                    logger.AddLine($"{s2612B_Info}: Response : {sResult}")
                End If
            Else
                ' เป็น Command - ใช้ Write แล้วเช็ค error
                logger.AddLine($"{s2612B_Info}: Write : {cmd}")
                bResult = Class_System_Source_2612B_Write(cmd, logger)
            End If

        Catch ex As Exception
            logger.AddLine($"{s2612B_Info} : Exception : {ex.Message}")
            bResult = False
        End Try

        Return bResult
    End Function


    Public Function Class_System_Source_2612B_Write(cmd As String, Optional _logging As Logger = Nothing) As Boolean
        Dim bResult As Boolean = True
        If Class_System_Source_2612B.Connected = False Then Return False

        Dim logger As Logger = If(_logging IsNot Nothing, _logging, _loggingO)

        Try
            ' ส่ง command
            Class_System_Source_2612B.WriteLine(cmd)
            logger.AddLine($"{s2612B_Info}: Write : {cmd}")
            If Class_VNA.Error Then
                logger.AddLine($"{s2612B_Info} : Write Error - {Class_System_Source_2612B.Error_Code} : {Class_System_Source_2612B.Error_MSG}")
                Return False
            End If

            ' เช็ค error หลังจากส่ง command
            Dim sErrorResult As String = ""
            If Not Class_System_Source_2612B_CheckError(sErrorResult, logger) Then
                logger.AddLine($"{s2612B_Info} : Command Error : {sErrorResult}")
                Return False
            End If
            bResult = True

        Catch ex As Exception
            logger.AddLine($"{s2612B_Info} : Write Exception : {ex.Message}")
            bResult = False
        End Try

        Return bResult
    End Function

    Public Function Class_System_Source_2612B_Query(cmd As String, ByRef sResult As String, Optional _logging As Logger = Nothing) As Boolean
        Dim bResult As Boolean = True
        If Class_System_Source_2612B.Connected = False Then Return False

        Dim logger As Logger = If(_logging IsNot Nothing, _logging, _loggingO)

        Try
            ' ไม่ log ถ้าเป็น SYST:ERR? (เพื่อไม่ให้ log ซ้ำซ้อน)
            If Not cmd.Contains("SYST:ERR?") Then
                logger.AddLine($"{s2612B_Info}: Query : {cmd}")
            End If

            ' ส่ง query และรับ response
            bResult = Class_System_Source_2612B.WriteReadLine(cmd, sResult)


            sResult = sResult.Trim()


            If Class_System_Source_2612B.Error Then
                logger.AddLine($"{s2612B_Info} : Query Error - {Class_VNA.Error_Code} : {Class_VNA.Error_MSG}")
                Return False
            End If

            ' Log response (ถ้าไม่ใช่ SYST:ERR?)
            If Not cmd.Contains("SYST:ERR?") Then
                logger.AddLine($"{s2612B_Info}: Response : {sResult.Trim()}")
            End If

        Catch ex As Exception
            logger.AddLine($"{s2612B_Info} : Query Exception : {ex.Message}")
            bResult = False
        End Try

        Return bResult
    End Function

    Public Function Class_System_Source_2612B_GetSourceVoltage(channel As String, ByRef voltage As Double, Optional _logging As Logger = Nothing) As Boolean
        Dim bResult As Boolean = True
        If Class_System_Source_2612B.Connected = False Then Return False

        Dim logger As Logger = If(_logging IsNot Nothing, _logging, _loggingO)

        Try
            ' ตรวจสอบว่า channel ถูกต้อง
            If channel.ToUpper() <> "A" And channel.ToUpper() <> "B" Then
                logger.AddLine($"{s2612B_Info}: Invalid channel. Use 'A' or 'B'")
                Return False
            End If

            ' คำสั่งอ่านค่า voltage ที่ set
            Dim cmd As String = $"print(smu{channel.ToLower()}.source.levelv)"
            Dim sResult As String = ""

            logger.AddLine($"{s2612B_Info}: Getting source voltage for channel {channel.ToUpper()}")
            bResult = Class_System_Source_2612B_Query(cmd, sResult, logger)

            If bResult Then
                sResult = sResult.Trim()

                ' แปลงค่าเป็น Double
                If Double.TryParse(sResult, voltage) Then
                    logger.AddLine($"{s2612B_Info}: Channel {channel.ToUpper()} source voltage = {voltage} V")
                Else
                    logger.AddLine($"{s2612B_Info}: Failed to parse voltage value: {sResult}")
                    bResult = False
                End If
            End If

        Catch ex As Exception
            logger.AddLine($"{s2612B_Info}: GetSourceVoltage Exception : {ex.Message}")
            bResult = False
        End Try

        Return bResult
    End Function

    Public Function Class_System_Source_2612B_GetSourceCurrent(channel As String, ByRef current As Double, Optional _logging As Logger = Nothing) As Boolean
        Dim bResult As Boolean = True
        If Class_System_Source_2612B.Connected = False Then Return False

        Dim logger As Logger = If(_logging IsNot Nothing, _logging, _loggingO)

        Try
            ' ตรวจสอบว่า channel ถูกต้อง
            If channel.ToUpper() <> "A" And channel.ToUpper() <> "B" Then
                logger.AddLine($"{s2612B_Info}: Invalid channel. Use 'A' or 'B'")
                Return False
            End If

            ' คำสั่งอ่านค่า current ที่ set
            Dim cmd As String = $"print(smu{channel.ToLower()}.source.leveli)"
            Dim sResult As String = ""

            logger.AddLine($"{s2612B_Info}: Getting source current for channel {channel.ToUpper()}")
            bResult = Class_System_Source_2612B_Query(cmd, sResult, logger)

            If bResult Then
                sResult = sResult.Trim()

                ' แปลงค่าเป็น Double
                If Double.TryParse(sResult, current) Then
                    logger.AddLine($"{s2612B_Info}: Channel {channel.ToUpper()} source current = {current} A")
                Else
                    logger.AddLine($"{s2612B_Info}: Failed to parse current value: {sResult}")
                    bResult = False
                End If
            End If

        Catch ex As Exception
            logger.AddLine($"{s2612B_Info}: GetSourceCurrent Exception : {ex.Message}")
            bResult = False
        End Try

        Return bResult
    End Function

    Public Function Class_System_Source_2612B_GetVoltageLimit(channel As String, ByRef voltageLimit As Double, Optional _logging As Logger = Nothing) As Boolean
        Dim bResult As Boolean = True
        If Class_System_Source_2612B.Connected = False Then Return False

        Dim logger As Logger = If(_logging IsNot Nothing, _logging, _loggingO)

        Try
            If channel.ToUpper() <> "A" And channel.ToUpper() <> "B" Then
                logger.AddLine($"{s2612B_Info}: Invalid channel. Use 'A' or 'B'")
                Return False
            End If

            Dim cmd As String = $"print(smu{channel.ToLower()}.source.limitv)"
            Dim sResult As String = ""

            bResult = Class_System_Source_2612B_Query(cmd, sResult, logger)

            If bResult Then
                If Double.TryParse(sResult.Trim(), voltageLimit) Then
                    logger.AddLine($"{s2612B_Info}: Channel {channel.ToUpper()} voltage limit = {voltageLimit} V")
                Else
                    bResult = False
                End If
            End If

        Catch ex As Exception
            logger.AddLine($"{s2612B_Info}: GetVoltageLimit Exception : {ex.Message}")
            bResult = False
        End Try

        Return bResult
    End Function

    Public Function Class_System_Source_2612B_GetCurrentLimit(channel As String, ByRef currentLimit As Double, Optional _logging As Logger = Nothing) As Boolean
        Dim bResult As Boolean = True
        If Class_System_Source_2612B.Connected = False Then Return False

        Dim logger As Logger = If(_logging IsNot Nothing, _logging, _loggingO)

        Try
            If channel.ToUpper() <> "A" And channel.ToUpper() <> "B" Then
                logger.AddLine($"{s2612B_Info}: Invalid channel. Use 'A' or 'B'")
                Return False
            End If

            Dim cmd As String = $"print(smu{channel.ToLower()}.source.limiti)"
            Dim sResult As String = ""

            bResult = Class_System_Source_2612B_Query(cmd, sResult, logger)

            If bResult Then
                If Double.TryParse(sResult.Trim(), currentLimit) Then
                    logger.AddLine($"{s2612B_Info}: Channel {channel.ToUpper()} current limit = {currentLimit} A")
                Else
                    bResult = False
                End If
            End If

        Catch ex As Exception
            logger.AddLine($"{s2612B_Info}: GetCurrentLimit Exception : {ex.Message}")
            bResult = False
        End Try

        Return bResult
    End Function
#End Region


#Region "Power Supply UNIT"

    Public Function Class_Power_Supply_UNIT_Open(ByVal _loggingO As Logger) As Boolean
        Dim bResult_Sub As Boolean = True
        If (Class_Power_Supply_UNIT.Connected = True) Then Return True

        Try
            Class_Power_Supply_UNIT.Connect(Class_Power_Supply_UNIT.GPIB_DeviceName)

            If (Class_Power_Supply_UNIT.Error = True) Then
                _loggingO.AddLine($"{sUnit_Info} : Power Supply UNIT " & vbNewLine & "ERROR " & Class_Power_Supply_UNIT.Error_Code.ToString() & " : " & Class_Power_Supply_UNIT.Error_MSG & System.Environment.NewLine)
                bResult_Sub = False
            Else
                Class_Power_Supply_UNIT_Get_Information(_loggingO)



            End If
        Catch ex As Exception
            _loggingO.AddLine($"{sUnit_Info} : Power Supply UNIT " & vbNewLine & "ERROR " & Class_Power_Supply_UNIT.Error_Code.ToString() & " : " & Class_Power_Supply_UNIT.Error_MSG & System.Environment.NewLine)
            bResult_Sub = False
        End Try

        Return bResult_Sub
    End Function

    Public Function Class_Power_Supply_UNIT_Get_Information(ByVal _loggingO As Logger) As Boolean
        Dim bResult_Sub As Boolean = True
        If (Class_Power_Supply_UNIT.Connected = False) Then Return False

        Dim strResultTemp As String = ""
        Try
            If (Class_Power_Supply_UNIT.Connected = True) Then

                sUnit_Info = Class_Power_Supply_UNIT.Command_IDN().Trim()
                strResultTemp = sUnit_Info
                strResultTemp = ""
                strResultTemp = strResultTemp & "Manufacturer = " & Class_Power_Supply_UNIT.Manufacturer & System.Environment.NewLine
                strResultTemp = strResultTemp & "MODEL  = " & Class_Power_Supply_UNIT.MODEL & System.Environment.NewLine
                strResultTemp = strResultTemp & "SN     = " & Class_Power_Supply_UNIT.SN

                _loggingO.AddLine($"{sUnit_Info}")

            Else
                _loggingO.AddLine($"{sUnit_Info} : Power Supply UNIT " & "ERROR " & Class_Power_Supply_UNIT.Error_Code.ToString() & " : " & Class_Power_Supply_UNIT.Error_MSG)
                bResult_Sub = False
            End If

        Catch ex As Exception
            _loggingO.AddLine($"{sUnit_Info} : Power Supply UNIT " & "ERROR -53100 : " & ex.ToString())
            bResult_Sub = False
        End Try


        Return bResult_Sub
    End Function

    Public Sub Class_Power_Supply_UNIT_Close()
        Class_Power_Supply_UNIT.Close()
    End Sub

    Private Function HexToInt(hexValue As String) As Integer
        If hexValue Is Nothing Then Return 0
        hexValue = hexValue.Trim()
        If hexValue.StartsWith("0x", StringComparison.OrdinalIgnoreCase) Then
            hexValue = hexValue.Substring(2)
        End If
        Return Convert.ToInt32(hexValue, 16)
    End Function

    Private Function GetBit(value As Integer, bitIndex As Integer) As Boolean
        Return ((value >> bitIndex) And 1) = 1
    End Function

    '--- ฟังก์ชันหลัก: คืนสตริงสรุปสถานะทั้งหมด ---
    Public Function ParseSystemStatus(hexStatus As String) As String
        Dim v As Integer = HexToInt(hexStatus)

        ' บิตตามสเปค:
        ' 0: CH1 0=CV, 1=CC
        ' 1: CH2 0=CV, 1=CC
        ' 2,3: 01=Independent, 10=Parallel, 11=Serial
        ' 4: Output 0=Off, 1=Enable
        ' 5: OVP   0=Off, 1=Enable
        ' 6: OCP   0=Off, 1=Enable

        Dim ch1Mode As String = If(GetBit(v, 0), "CC", "CV")
        Dim ch2Mode As String = If(GetBit(v, 1), "CC", "CV")

        ' รวมบิต 3:2 เป็นรหัสโหมด (bit3 คือ MSB, bit2 คือ LSB)
        Dim modeCode As Integer = (If(GetBit(v, 3), 2, 0)) Or (If(GetBit(v, 2), 1, 0))
        Dim comboMode As String
        Select Case modeCode
            Case 1 : comboMode = "Independent"
            Case 2 : comboMode = "Parallel"
            Case 3 : comboMode = "Serial"
            Case Else : comboMode = "Unknown/Reserved"
        End Select

        Dim outputEnabled As String = If(GetBit(v, 4), "Enable", "Off")
        Dim ovp As String = If(GetBit(v, 5), "Enable", "Off")
        Dim ocp As String = If(GetBit(v, 6), "Enable", "Off")

        ' สรุปเป็นข้อความพร้อมบอกเลขฐานสอง (เผื่อดีบัก)
        Dim bin16 As String = Convert.ToString(v, 2).PadLeft(16, "0"c)

        Return $"Hex={hexStatus}  Bin={bin16}" & Environment.NewLine &
           $"CH1 Mode = {ch1Mode}" & Environment.NewLine &
           $"CH2 Mode = {ch2Mode}" & Environment.NewLine &
           $"Channel Mode = {comboMode}" & Environment.NewLine &
           $"Output = {outputEnabled}" & Environment.NewLine &
           $"OVP = {ovp}" & Environment.NewLine &
           $"OCP = {ocp}"
    End Function

    Public Function GetSystemStatus(hexStatus As String, item As String) As String
        ' --- แปลง Hex → Integer ---
        If hexStatus.StartsWith("0x", StringComparison.OrdinalIgnoreCase) Then
            hexStatus = hexStatus.Substring(2)
        End If
        Dim value As Integer = Convert.ToInt32(hexStatus, 16)

        ' --- Helper อ่านบิต ---
        Dim GetBit As Func(Of Integer, Boolean) = Function(bitIndex As Integer) ((value >> bitIndex) And 1) = 1

        Select Case item.ToUpper()
            Case "CH1"
                Return If(GetBit(0), "CC", "CV")

            Case "CH2"
                Return If(GetBit(1), "CC", "CV")

            Case "MODE"
                Dim modeCode As Integer = (If(GetBit(3), 2, 0)) Or (If(GetBit(2), 1, 0))
                Select Case modeCode
                    Case 1 : Return "Independent"
                    Case 2 : Return "Parallel"
                    Case 3 : Return "Serial"
                    Case Else : Return "Unknown"
                End Select

            Case "OUTPUT"
                Return If(GetBit(4), "Enable", "Off")

            Case "OVP"
                Return If(GetBit(5), "Enable", "Off")

            Case "OCP"
                Return If(GetBit(6), "Enable", "Off")

            Case Else
                Return "Invalid item"
        End Select
    End Function

#End Region

#Region "RELAY"
    Public Function ParseNumatoBinaryStates(bin As String, Optional expectedWidth As Integer = 8) As RelayState()
        If String.IsNullOrWhiteSpace(bin) Then Throw New ArgumentException("Binary is empty.")
        If bin.IndexOfAny(",") Then
            bin = bin.Replace(",", "") ' ลบ comma ออก
        End If
        Dim cleaned = New String(bin.Trim().Where(Function(ch) ch = "0"c OrElse ch = "1"c).ToArray())
        If expectedWidth > 0 AndAlso cleaned.Length < expectedWidth Then
            ' เติมด้านซ้ายให้ครบความกว้าง (Numato มักส่ง 8 บิต)
            cleaned = cleaned.PadLeft(expectedWidth, "0"c)
        End If
        Dim states As New List(Of RelayState)
        ' นับจากขวาไปซ้าย (LSB → MSB)
        For i = cleaned.Length - 1 To 0 Step -1
            Dim st As RelayState = If(cleaned(i) = "1"c, RelayState.iOn, RelayState.iOFF)
            states.Add(st)
        Next
        Return states.ToArray() ' index 0 = bit1, index 1 = bit2, ...
    End Function

    Public Function ResolveSwitchPositions(states As RelayState(), maps As List(Of RelayMap)) _
    As Dictionary(Of String, (State As RelayState, PositionName As String))
        Dim result As New Dictionary(Of String, (RelayState, String))(StringComparer.OrdinalIgnoreCase)
        For Each m In maps
            If m.BitIndex <= 0 OrElse m.BitIndex > states.Length Then
                Throw New IndexOutOfRangeException($"BitIndex {m.BitIndex} is out of range (states length = {states.Length}).")
            End If
            Dim st = states(m.BitIndex - 1) ' bit1 = index 0
            Dim posName = If(st = RelayState.iOn, m.OnName, m.OffName)
            result(m.SwitchName) = (st, posName)
        Next
        Return result
    End Function
    Public Function FormatHorizontalPositions(positions As Dictionary(Of String, (RelayState, String))) As String
        ' เรียงชื่อสวิตช์ SW1, SW2, ...
        Dim ordered = positions.Keys.
        OrderBy(Function(k)
                    ' ดึงเลขท้าย "SW<number>"
                    Dim n As Integer = 0
                    Dim tail = New String(k.Reverse().TakeWhile(Function(ch) Char.IsDigit(ch)).Reverse().ToArray())
                    If Integer.TryParse(tail, n) Then Return n Else Return Integer.MaxValue
                End Function).
        ToList()

        Dim parts As New List(Of String)
        For Each key In ordered
            Dim v = positions(key)
            parts.Add($"{key}={If(v.Item1 = RelayState.iOn, "ON", "OFF")}({v.Item2})")
        Next
        Return String.Join("   ", parts)
    End Function

    Public Function PlanNumatoCommandsToReachTargets(positions As Dictionary(Of String, (RelayState, String)),
                                                 maps As List(Of RelayMap),
                                                 desiredTargets As Dictionary(Of String, String)) As List(Of String)
        Dim commands As New List(Of String)
        For Each kv In desiredTargets
            Dim sw = kv.Key
            Dim wantName = kv.Value
            If Not positions.ContainsKey(sw) Then Continue For

            Dim current = positions(sw)
            ' หาแมปของสวิตช์นี้
            Dim m = maps.FirstOrDefault(Function(x) x.SwitchName.Equals(sw, StringComparison.OrdinalIgnoreCase))
            If m Is Nothing Then Continue For

            Dim needState As RelayState
            If String.Equals(wantName, m.OnName, StringComparison.OrdinalIgnoreCase) Then
                needState = RelayState.iOn
            ElseIf String.Equals(wantName, m.OffName, StringComparison.OrdinalIgnoreCase) Then
                needState = RelayState.iOFF
            Else
                ' ถ้าชื่อที่ต้องการไม่ตรงทั้ง ON/ OFF ให้ข้าม (หรือจะ Throw ก็ได้)
                Continue For
            End If

            If current.Item1 <> needState Then
                ' ออกคำสั่ง Numato; ช่องคือ BitIndex
                Dim ch = m.BitIndex
                If needState = RelayState.iOn Then
                    commands.Add($"relay on {ch}")
                Else
                    commands.Add($"relay off {ch}")
                End If
            End If
        Next
        Return commands
    End Function

    ' -------- 1) Parse config line -> desired targets --------
    Public Function ParseRelayStateConfig(line As String) As Dictionary(Of String, String)
        ' รองรับทั้งรูปแบบ "VNA_STATE_Relay = SW1:VNA_P1,SW2:VNA_P2"
        Dim s = line

        s = s.Trim()

        Dim dict As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)
        If String.IsNullOrWhiteSpace(s) Then Return dict

        For Each pair In s.Split(","c)
            Dim p = pair.Trim()
            If p = "" Then Continue For
            Dim t = p.Split(":"c)
            If t.Length >= 2 Then
                Dim sw = t(0).Trim()
                Dim target = String.Join(":", t.Skip(1)).Trim() ' กันกรณี target มีโคลอน
                If sw <> "" AndAlso target <> "" Then dict(sw) = target
            End If
        Next
        Return dict
    End Function

    ' -------- 2) Helper: normalize token (ตัด SWn_, ช่องว่าง, _ , - , /) --------
    Private Function NormalizeToken(name As String) As String
        If name Is Nothing Then Return ""
        Dim s = name.Trim()
        ' ตัด prefix "SW<digits>_" เช่น "SW5_COUPLER" -> "COUPLER"
        Dim m = System.Text.RegularExpressions.Regex.Match(s, "^(?i)SW\d+[_\- ](.*)$")
        If m.Success Then s = m.Groups(1).Value
        s = s.ToUpperInvariant()
        ' ลบตัวคั่นทั่วไป
        s = New String(s.Where(Function(ch) Char.IsLetterOrDigit(ch)).ToArray())
        Return s
    End Function

    ' -------- 3) แปลง target เป็นชื่อ canonical (ตรงกับ OnName/OffName ของ RelayMap) --------
    Private Function CanonicalizeTargetForMap(sw As String, rawTarget As String, m As RelayMap,
                                          ByRef needState As RelayState, ByRef canonical As String) As Boolean
        Dim targetN = NormalizeToken(rawTarget)
        Dim onN = NormalizeToken(m.OnName)
        Dim offN = NormalizeToken(m.OffName)

        ' 3.1 ตรงกันเป๊ะ
        If String.Equals(targetN, onN, StringComparison.Ordinal) Then
            needState = RelayState.iOn : canonical = m.OnName : Return True
        End If
        If String.Equals(targetN, offN, StringComparison.Ordinal) Then
            needState = RelayState.iOFF : canonical = m.OffName : Return True
        End If

        ' 3.2 partial match (เช่น "COUPLER" ติดอยู่ใน "SW5_COUPLER", หรือ "VNA_P1" ติดอยู่ใน "SW1_COAX? / VNA_P1")
        If onN.Contains(targetN) OrElse targetN.Contains(onN) Then
            needState = RelayState.iOn : canonical = m.OnName : Return True
        End If
        If offN.Contains(targetN) OrElse targetN.Contains(offN) Then
            needState = RelayState.iOFF : canonical = m.OffName : Return True
        End If

        ' 3.3 ชื่อสั้นยอดฮิต (ทางเลือก): TERM -> TERMINATOR, P1->VNA_P1, P2->VNA_P2
        Select Case targetN
            Case "TERM", "TERMINATOR"
                If onN.Contains("TERMINATOR") Then needState = RelayState.iOn : canonical = m.OnName : Return True
                If offN.Contains("TERMINATOR") Then needState = RelayState.iOFF : canonical = m.OffName : Return True
            Case "COUPLER"
                If onN.Contains("COUPLER") Then needState = RelayState.iOn : canonical = m.OnName : Return True
                If offN.Contains("COUPLER") Then needState = RelayState.iOFF : canonical = m.OffName : Return True
            Case "VNAP1", "P1"
                If onN.Contains("VNAP1") Then needState = RelayState.iOn : canonical = m.OnName : Return True
                If offN.Contains("VNAP1") Then needState = RelayState.iOFF : canonical = m.OffName : Return True
            Case "VNAP2", "P2"
                If onN.Contains("VNAP2") Then needState = RelayState.iOn : canonical = m.OnName : Return True
                If offN.Contains("VNAP2") Then needState = RelayState.iOFF : canonical = m.OffName : Return True
            Case "PM"
                If onN.Contains("PM") Then needState = RelayState.iOn : canonical = m.OnName : Return True
                If offN.Contains("PM") Then needState = RelayState.iOFF : canonical = m.OffName : Return True
            Case "IRU", "GOLDEN", "WTM_GOLDEN"
                If onN.Contains("IRU") OrElse onN.Contains("GOLDEN") Then needState = RelayState.iOn : canonical = m.OnName : Return True
                If offN.Contains("IRU") OrElse offN.Contains("GOLDEN") Then needState = RelayState.iOFF : canonical = m.OffName : Return True
        End Select

        Return False
    End Function

    ' -------- 4) จาก config -> desiredTargets (canonical) --------
    Public Function BuildCanonicalDesiredTargets(configLine As String, maps As IEnumerable(Of RelayMap),
                                            logger As Action(Of String)) As Dictionary(Of String, String)
        Dim raw = ParseRelayStateConfig(configLine)
        Dim out As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)

        For Each kv In raw
            Dim sw = kv.Key
            Dim want = kv.Value
            Dim m = maps.FirstOrDefault(Function(x) x.SwitchName.Equals(sw, StringComparison.OrdinalIgnoreCase))
            If m Is Nothing Then
                logger?.Invoke($"[WARN] Unknown switch '{sw}' in config.")
                Continue For
            End If
            Dim st As RelayState, canon As String = Nothing
            If CanonicalizeTargetForMap(sw, want, m, st, canon) Then
                out(sw) = canon ' เก็บชื่อที่ตรงกับ OffName/OnName ใน map
            Else
                logger?.Invoke($"[WARN] Cannot map '{sw}:{want}' to OFF/ON of map.")
            End If
        Next
        Return out
    End Function

    ' -------- 5) ใช้ canonical targets สร้างคำสั่ง on/off (ของเดิม) --------
    Public Function BuildNumatoCommandsToReachTargets(
    positions As Dictionary(Of String, (State As RelayState, PositionName As String)),
    maps As IEnumerable(Of RelayMap),
    desiredTargetsCanonical As IDictionary(Of String, String)
) As List(Of String)

        Dim commands As New List(Of String)
        For Each kv In desiredTargetsCanonical
            Dim sw = kv.Key
            Dim wantName = kv.Value
            If Not positions.ContainsKey(sw) Then Continue For

            Dim current = positions(sw)
            Dim m = maps.FirstOrDefault(Function(x) x.SwitchName.Equals(sw, StringComparison.OrdinalIgnoreCase))
            If m Is Nothing Then Continue For

            Dim needState As RelayState
            If String.Equals(wantName, m.OnName, StringComparison.OrdinalIgnoreCase) Then
                needState = RelayState.iOn
            ElseIf String.Equals(wantName, m.OffName, StringComparison.OrdinalIgnoreCase) Then
                needState = RelayState.iOFF
            Else
                Continue For
            End If

            If current.State <> needState Then
                Dim ch = m.BitIndex
                commands.Add(If(needState = RelayState.iOn, $"relay on {ch}", $"relay off {ch}"))
            End If
        Next
        Return commands
    End Function

    Public Function BuildRelayIndexBatches(
    positions As Dictionary(Of String, (State As RelayState, PositionName As String)),
    maps As IEnumerable(Of RelayMap),
    desiredTargets As IDictionary(Of String, String)
) As (OnList As String, OffList As String)

        Dim needOn As New HashSet(Of Integer)()
        Dim needOff As New HashSet(Of Integer)()

        For Each kv In desiredTargets
            Dim sw = kv.Key
            Dim wantName = kv.Value
            If Not positions.ContainsKey(sw) Then Continue For

            Dim current = positions(sw)
            Dim m = maps.FirstOrDefault(Function(x) x.SwitchName.Equals(sw, StringComparison.OrdinalIgnoreCase))
            If m Is Nothing Then Continue For

            Dim needState As RelayState
            If String.Equals(wantName, m.OnName, StringComparison.OrdinalIgnoreCase) Then
                needState = RelayState.iOn
            ElseIf String.Equals(wantName, m.OffName, StringComparison.OrdinalIgnoreCase) Then
                needState = RelayState.iOFF
            Else
                ' ชื่อเป้าหมายไม่ตรงกับ Off/On ของ map → ข้าม
                Continue For
            End If

            If current.State <> needState Then
                If needState = RelayState.iOn Then
                    needOn.Add(m.BitIndex)
                Else
                    needOff.Add(m.BitIndex)
                End If
            End If
        Next

        ' เรียงเลขช่องเพื่อความอ่านง่าย/คงที่
        Dim onCsv = String.Join(",", needOn.OrderBy(Function(i) i))
        Dim offCsv = String.Join(",", needOff.OrderBy(Function(i) i))
        Return (onCsv, offCsv)
    End Function

    ' วางแผน + สั่งจริงด้วย Class_Arduino_Comport.RelayWrite("<csv>", True/False)
    Public Function ApplyTargetsWithRelayWrite(
    arduino As Class_Arduino_Comport,
    positions As Dictionary(Of String, (State As RelayState, PositionName As String)),
    maps As IEnumerable(Of RelayMap),
    desiredTargets As IDictionary(Of String, String),
    Optional dryRun As Boolean = False
) As Boolean

        Dim batches = BuildRelayIndexBatches(positions, maps, desiredTargets)
        Dim ok As Boolean = True

        If Not String.IsNullOrWhiteSpace(batches.OnList) Then
            If dryRun Then
                arduino?.Logger?.Invoke($"{arduino.Prefix_String} : DRYRUN -> RelayWrite(""{batches.OnList}"", True)")
            Else
                ok = ok AndAlso arduino.RelayWrite($"{batches.OnList}", True)
                arduino?.Logger?.Invoke($"{arduino.Prefix_String} : RelayWrite(""{batches.OnList}"", True) -> {ok}")
            End If
        End If

        If Not String.IsNullOrWhiteSpace(batches.OffList) Then
            If dryRun Then
                arduino?.Logger?.Invoke($"{arduino.Prefix_String} : DRYRUN -> RelayWrite(""{batches.OffList}"", False)")
            Else
                ok = ok AndAlso arduino.RelayWrite($"{batches.OffList}", False)
                arduino?.Logger?.Invoke($"{arduino.Prefix_String} : RelayWrite(""{batches.OffList}"", False) -> {ok}")
            End If
        End If

        ' ถ้าไม่มีอะไรต้องเปลี่ยนก็ถือว่า success
        If String.IsNullOrWhiteSpace(batches.OnList) AndAlso String.IsNullOrWhiteSpace(batches.OffList) Then
            arduino?.Logger?.Invoke($"{arduino.Prefix_String} : No relay changes needed.")
            Return True
        End If

        Return ok
    End Function

    Public Function Set_RELAY_STATE(state As String, Optional logger As Logger = Nothing) As Boolean

        If logger Is Nothing Then
            logger = _loggingO
        End If

        Dim bits = Class_Arduino.RelayReadBinary()                          ' เช่น "00000101"
        Dim states = ParseNumatoBinaryStates(bits, expectedWidth:=Relaymaps.Max(Function(m) m.BitIndex))

        ' 2) แปลงเป็นตำแหน่งปัจจุบันของสวิตช์
        Dim positions = ResolveSwitchPositions(states, Relaymaps)

        Dim line = FormatHorizontalPositions(positions)
        logger.AddLine($"switch_control: Read switch positions: {line}")
        ' 3) อ่าน config (จาก INI/สตริง) แล้ว canonicalize ให้ตรงกับ RelayMap
        Dim cfg = state
        Dim desiredCanon = BuildCanonicalDesiredTargets(cfg, Relaymaps, Sub(msg) logger.AddLine(msg))

        'Dim okDry = ApplyTargetsWithRelayWrite(Class_Arduino, positions, Relaymaps, desiredCanon, dryRun:=True)

        ' สั่งจริงแบบยิงเป็นชุด
        Dim okReal = ApplyTargetsWithRelayWrite(Class_Arduino, positions, Relaymaps, desiredCanon, dryRun:=False)

        bits = Class_Arduino.RelayReadBinary()
        states = ParseNumatoBinaryStates(bits, expectedWidth:=Relaymaps.Max(Function(m) m.BitIndex))
        positions = ResolveSwitchPositions(states, Relaymaps)
        line = FormatHorizontalPositions(positions)
        logger.AddLine($"switch_control: Read switch positions: {line}")

        Return okReal
    End Function
#End Region

#Region "BOONTON"
    Public Function ReadStableCWArray(vi As Integer, channel As String, tolerance As Double, measurementCount As Integer, ByRef peakAverageOut As Single, Optional _loggingO_Boonton As Logger = Nothing) As Boolean


        Dim stable As Boolean = False
        Dim measurements As New List(Of Single)
        Dim iTimeout As Integer = 1
        peakAverageOut = 0 ' ค่าเริ่มต้น
        If _loggingO_Boonton Is Nothing Then
            _loggingO_Boonton = _loggingO
        End If

        Try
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

                    Dim ret = BoontonRTP5000.PwrSnsr_ReadCWArray(vi, channel,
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

                If measurementCount = 1 Then
                    stable = True
                    _loggingO_Boonton.AddLine($"Only one measurement requested, consider it stable.")
                    Exit Do
                End If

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

                Dim ret = BoontonRTP5000.PwrSnsr_ReadCWArray(vi, channel,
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

                ' ส่งค่ากลับผ่าน ByRef
                peakAverageOut = peakAverage
            End If

            Return stable

        Catch ex As Exception
            _loggingO_Boonton.AddLine($"Error in ReadStableCWArray: {ex.Message}")
            peakAverageOut = 0
            Return False
        End Try
    End Function


#End Region

#Region "Additional Function"
    Public Function GetFrequenciesFromCsv(filePath As String) As List(Of Double)
        Dim frequencies As New List(Of Double)
        Try
            Using sr As New StreamReader(filePath)
                Dim headerLine As String = sr.ReadLine()
                Dim headers As String() = headerLine.Split(","c)
                Dim freqIndex As Integer = Array.IndexOf(headers, "Frequency(Hz)")
                If freqIndex = -1 Then
                    Throw New Exception("Frequency(Hz) column not found.")
                End If

                While Not sr.EndOfStream
                    Dim line As String = sr.ReadLine()
                    Dim fields As String() = line.Split(","c)
                    Dim freqValue As Double
                    If Double.TryParse(fields(freqIndex), freqValue) Then
                        frequencies.Add(freqValue)
                    End If
                End While
            End Using
        Catch ex As Exception
            Throw New Exception("Error getting Frequency from CSV: " & ex.Message)
        End Try
        Return frequencies
    End Function
    Public Function CountCsvRows(filePath As String) As Integer
        Dim totalRows As Integer = 0
        Try
            Using sr As New StreamReader(filePath)
                sr.ReadLine() 'ข้าม header
                While Not sr.EndOfStream
                    sr.ReadLine()
                    totalRows += 1
                End While
            End Using
        Catch ex As Exception
            Throw New Exception("Error counting CSV rows: " & ex.Message)
        End Try
        Return totalRows
    End Function
    Public Function GetCsvDataByFreq(filePath As String, targetFreq As Double) As Dictionary(Of String, String)
        Dim result As New Dictionary(Of String, String)
        Try
            Using sr As New StreamReader(filePath)
                Dim headerLine As String = sr.ReadLine()
                Dim headers As String() = headerLine.Split(","c)
                Dim inputIndex As Integer = Array.IndexOf(headers, "INPUT")
                Dim outputIndex As Integer = Array.IndexOf(headers, "OUTPUT")
                Dim couplerIndex As Integer = Array.IndexOf(headers, "COUPLER")
                Dim adaptor1Index As Integer = Array.IndexOf(headers, "ADAPTOR FEMALE#1")
                Dim adaptor2Index As Integer = Array.IndexOf(headers, "ADAPTOR FEMALE#2")
                Dim freqIndex As Integer = Array.IndexOf(headers, "Frequency(Hz)")

                While Not sr.EndOfStream
                    Dim line As String = sr.ReadLine()
                    Dim fields As String() = line.Split(","c)

                    If fields(freqIndex) = targetFreq.ToString() Then
                        result("INPUT") = fields(inputIndex)
                        result("OUTPUT") = fields(outputIndex)
                        result("COUPLER") = fields(couplerIndex)
                        result("ADAPTOR FEMALE#1") = If(adaptor1Index > -1, fields(adaptor1Index), "")
                        result("ADAPTOR FEMALE#2") = If(adaptor1Index > -1, fields(adaptor2Index), "")
                        Exit While
                    End If
                End While
            End Using
        Catch ex As Exception
            Throw New Exception("Error reading CSV file: " & ex.Message)
        End Try
        Return result
    End Function
    Public Function GetCellString(row As DataGridViewRow, colName As String, Optional unit As String = "hz") As String
        Dim cell = row.Cells(colName)
        If cell Is Nothing OrElse cell.Value Is Nothing Then Return ""
        Return Convert.ToString(cell.Value).Trim()
    End Function

    Public Function ParseTestConfigFromRow(row As DataGridViewRow, Optional unitFreq As String = "hz") As TestConfig
        Try
            Dim config As New TestConfig()

            ' ✅ ดึงค่าจาก DataGridView columns
            Dim description = GetCellString(row, "Description").Trim().ToUpper()
            Dim lowLimit = GetCellString(row, "LowLimit").Trim()
            Dim highLimit = GetCellString(row, "HighLimit").Trim()
            Dim unit = GetCellString(row, "Unit").Trim().ToUpper()
            Dim compareMode = GetCellString(row, "CompareMode").Trim()
            Dim freq = GetCellString(row, "Freq").Trim()
            unitFreq = unitFreq.ToUpper
            ' ✅ Measurement Type = Description (S21, S11, S22, LS_Gain, etc.)


            ' ✅ แยก Measurement Type ถ้ามีวงเล็บ
            ' เช่น "S21(5.9)" -> "S21"
            Dim measurementType As String = description
            If description.Contains("(") Then
                measurementType = description.Substring(0, description.IndexOf("("c)).Trim()
            End If

            config.MeasurementType = measurementType

            ' ✅ Parse Target และ Tolerance
            ' - สำหรับ VNA: LowLimit = Target, HighLimit = Tolerance
            ' - สำหรับ > : Target = LowLimit
            ' - สำหรับ < : Target = HighLimit
            If compareMode = ">" Then
                ' Target = LowLimit, Tolerance = 0 (no upper limit)
                If Not Double.TryParse(lowLimit, config.Target) Then
                    Return Nothing
                End If
                config.Tolerance = 0
            ElseIf compareMode = "<" Then
                ' Target = 0, Tolerance = HighLimit (upper limit)
                config.Target = 0
                If Not Double.TryParse(highLimit, config.Tolerance) Then
                    Return Nothing
                End If
            ElseIf compareMode.ToUpper() = "I" OrElse compareMode.ToUpper() = "INRANGE" Then
                ' InRange: LowLimit to HighLimit
                If Not Double.TryParse(lowLimit, config.Target) Then
                    Return Nothing
                End If
                If Not Double.TryParse(highLimit, config.Tolerance) Then
                    Return Nothing
                End If
            Else
                ' Default
                If Not Double.TryParse(lowLimit, config.Target) Then
                    config.Target = 0
                End If
                If Not Double.TryParse(highLimit, config.Tolerance) Then
                    config.Tolerance = 0
                End If
            End If

            ' ✅ Unit
            config.Unit = unit

            ' ✅ Operator
            config.sOperator = compareMode

            ' ✅ Frequency
            If Not String.IsNullOrWhiteSpace(freq) Then
                Dim sfreq = ParseFrequency(freq, unitFreq)
                If Not Double.TryParse(sfreq, config.Frequency) Then
                    config.Frequency = 0
                End If
            Else
                config.Frequency = 0
            End If

            config.IsValid = True
            Return config

        Catch ex As Exception
            Return Nothing
        End Try
    End Function

    Public Sub Load_Variable()
        Class_InI._FileName = gFile_ini_Name

        PFS4.PFS_Data_Server.sPFS_ini_File_Name = Class_InI._FileName
        PFS4.Set_Default_Value_From_INI()

        PFS4.PFS_Data_Server.sPFS_User_Pass_Disable_PFS = "aviat"

        Model_List = Class_InI.ReadCfgFile("SW Option", "Profile_List").Trim().Split(",")
        Model_List = Model_List.Select(Function(a) a.Trim()).ToArray()

        Mode_List = Class_InI.ReadCfgFile("SW Option", "Mode_List").Trim().Split(",")
        Mode_List = Mode_List.Select(Function(x) If(x.Contains("&"), x.Replace("&", "&&"), x)).ToArray()

        Dim sBuf = ""
        sBuf = Class_InI.ReadCfgFile("Instrument Config", "VNA_Path")
        If sBuf <> "" Then sVNA_Path = sBuf
        sBuf = Class_InI.ReadCfgFile("Instrument Config", "VNA_VISA")
        If sBuf <> "" Then sVNA_VISA = sBuf
        sBuf = Class_InI.ReadCfgFile("Instrument Config", "VNA_VISA_hislip")
        If sBuf <> "" Then sVNA_VISA_hislip = sBuf
        sBuf = Class_InI.ReadCfgFile("Instrument Config", "Boonton_VISA")
        If sBuf <> "" Then sBoonton_VISA = sBuf
        sBuf = Class_InI.ReadCfgFile("Instrument Config", "Boonton_DLL_PATH")
        If sBuf <> "" Then sBoonton_Path = sBuf
        sBuf = Class_InI.ReadCfgFile("Instrument Config", "Comport_Arduino Port")
        If sBuf <> "" Then sComport_Arduino = sBuf
        sBuf = Class_InI.ReadCfgFile("Instrument Config", "System Soruce Address").Trim()
        If (sBuf <> "") Then Class_System_Source_2612B.GPIB_DeviceName = sBuf

        sBuf = Class_InI.ReadCfgFile("Instrument Config", "Power Supply UNIT").Trim()
        If (sBuf <> "") Then Class_Power_Supply_UNIT.GPIB_DeviceName = sBuf
        Class_Power_Supply_UNIT.GPIB_Protocal = "NIVISA"

        sBuf = Class_InI.ReadCfgFile("SW Option", "Log File Local Folder")
        If sBuf <> "" Then sLog_Local_Path = sBuf

        sBuf = Class_InI.ReadCfgFile("SW Option", "Log File Server Folder")
        If sBuf <> "" Then sLog_Server_Path = sBuf

        sBuf = Class_InI.ReadCfgFile("SW Option", "Report File Local Folder")
        If sBuf <> "" Then sREP_Local_Path = sBuf

        sBuf = Class_InI.ReadCfgFile("SW Option", "Report File Server Folder")
        If sBuf <> "" Then sREP_Server_Path = sBuf


        sBuf = Class_InI.ReadCfgFile("SW Option", "Set Relay Time Out").Trim()
        If (sBuf <> "") Then iRelay_TimeOut_Limit = Val(sBuf)

        sBuf = Class_InI.ReadCfgFile("SW Option", "Set Relay Wait Data").Trim()
        If (sBuf <> "") Then iRelay_Wait_Data_Limit = Val(sBuf)

        sBuf = Class_InI.ReadCfgFile("SW Option", "Set Relay Wait Next Set").Trim()
        If (sBuf <> "") Then iRelay_Wait_For_Next_Set = Val(sBuf)

        Dim s = Class_InI.ReadCfgFile(Main_Section, "WTM_PROFILE_ID").Trim().Split(",")

        If s.Length > 0 Then
            profile_set_wtm.PROFILE_SKU = If(s.Length > 0, s(0).Trim(), "100")
            profile_set_wtm.BANDWITH = If(s.Length > 1, s(1).Trim(), "014")
            If s.Length > 2 Then
                s(2) = s(2).Trim().ToUpper()
                If s(2) = "TRUE" Or s(2) = "YES" Then
                    profile_set_wtm.PRBS = True
                Else
                    profile_set_wtm.PRBS = False
                End If
            Else
                profile_set_wtm.PRBS = True
            End If

            profile_set_wtm.PROFILE = profile_set_wtm.PROFILE_SKU & profile_set_wtm.BANDWITH
        End If


        Relaymaps = New List(Of RelayMap) From {
        New RelayMap With {.BitIndex = 1, .SwitchName = "SW1", .OffName = "SW1_WTM", .OnName = "SW2_VNA_P1"},
        New RelayMap With {.BitIndex = 2, .SwitchName = "SW2", .OffName = "SW2_PM", .OnName = "SW2_VNA_P2"},
        New RelayMap With {.BitIndex = 3, .SwitchName = "SW3", .OffName = "SW3_PORT2", .OnName = "SW3_COUPLER"}
    }
    End Sub

    Public Sub Load_Profile(sProduct As String)
        Class_InI._FileName = gFile_ini_Name

        PFS4.PFS_Data_Server.sPFS_ini_File_Name = Class_InI._FileName
        PFS4.Set_Default_Value_From_INI()

        PFS4.PFS_Data_Server.sPFS_User_Pass_Disable_PFS = "aviat"

    End Sub

    Public Function GetComPorts() As String()
        Return SerialPort.GetPortNames()
    End Function

    Public Function ConvertSci(input As String) As Double
        ' ตัด space และเช็คว่ามีค่า
        If String.IsNullOrWhiteSpace(input) Then
            Throw New ArgumentException("Input is empty.")
        End If

        Dim value As Double
        ' ใช้ TryParse รองรับรูปแบบ E-notation
        If Double.TryParse(input.Trim(),
                           Globalization.NumberStyles.Float,
                           Globalization.CultureInfo.InvariantCulture,
                           value) Then
            Return value
        Else
            Throw New FormatException("Invalid scientific notation format: " & input)
        End If
    End Function

    Public Function Date_Time_Now(sFormat) As String


        Return DateTime.Now.ToString(sFormat, Globalization.CultureInfo.InvariantCulture)

    End Function

    ' Delay time mSec
    Public Sub Delay_mSec(ByVal mSec As Integer)
        'Dim lngStart As Integer

        'lngStart = timeGetTime 'get current milli second count
        'Do
        '    System.Windows.Forms.Application.DoEvents() 'keep operating system working
        'Loop Until (System.Math.Abs(timeGetTime - lngStart) > mSec) 'loop until time out

        Dim StartTime As DateTime = DateTime.Now                    ' get current milli second count
        Dim StopTime As DateTime = DateTime.Now                     ' get current milli second count
        Dim span As TimeSpan = StopTime.Subtract(StartTime)

        If (mSec >= 1000) Then
            Delay_Sec(mSec / 1000)
        Else
            Do
                System.Windows.Forms.Application.DoEvents()             ' keep operating system working
                StopTime = DateTime.Now                                 ' get current milli second count
                span = StopTime.Subtract(StartTime)
            Loop While (Convert.ToInt32(span.TotalMilliseconds) < mSec)      'loop until time out
        End If
    End Sub

    ' Delay time Sec
    Public Sub Delay_Sec(ByVal iSec As Integer)
        Dim StartTime As DateTime = DateTime.Now                    ' get current milli second count
        Dim StopTime As DateTime = DateTime.Now                     ' get current milli second count
        Dim span As TimeSpan = StopTime.Subtract(StartTime)
        Do
            System.Windows.Forms.Application.DoEvents()             ' keep operating system working
            StopTime = DateTime.Now                                 ' get current milli second count
            span = StopTime.Subtract(StartTime)
        Loop While (Convert.ToInt32(span.TotalSeconds) < iSec)          'loop until time out
    End Sub



    Public Function ParseFrequency(input As String, Optional outputUnit As String = "HZ") As Double
        If String.IsNullOrWhiteSpace(input) Then
            Throw New ArgumentException("Input is empty.")
        End If

        Dim txt = input.Trim().ToLower()
        outputUnit = outputUnit.ToUpper

        ' เช็คว่ามีหน่วยหรือไม่
        Dim m = System.Text.RegularExpressions.Regex.Match(txt, "([\d\.]+)\s*(hz|khz|mhz|ghz)?", RegexOptions.IgnoreCase)
        If Not m.Success Then
            Throw New FormatException("Invalid frequency format: " & input)
        End If

        Dim value As Double = Double.Parse(m.Groups(1).Value, Globalization.CultureInfo.InvariantCulture)
        Dim unit As String = If(m.Groups(2).Success, m.Groups(2).Value.ToUpper(), "")

        Dim valueInHz As Double

        If unit = "" Then
            ' ถ้าไม่มีหน่วย ให้ตีความตามค่าของ number
            ' กรณีสมมติ: ถ้าน้อยกว่า 1000 ให้นับเป็น GHz
            If value < 1000 Then
                valueInHz = value * 1_000_000_000 ' GHz to Hz
            Else
                ' ถ้ามากกว่าหรือเท่ากับ ให้ถือเป็น Hz โดยตรง (หรือปรับตามต้องการ)
                valueInHz = value
            End If
        Else
            ' มีหน่วย ให้แปลงตามหน่วย
            Select Case unit
                Case "HZ"
                    valueInHz = value
                Case "KHZ"
                    valueInHz = value * 1_000
                Case "MHZ"
                    valueInHz = value * 1_000_000
                Case "GHZ"
                    valueInHz = value * 1_000_000_000
                Case Else
                    Throw New ArgumentException("Unknown unit: " & unit)
            End Select
        End If

        ' แปลงค่า valueInHz เป็น outputUnit ที่ต้องการ (เหมือนเดิม)
        Select Case outputUnit
            Case "HZ"
                Return valueInHz
            Case "KHZ"
                Return valueInHz / 1_000
            Case "MHZ"
                Return valueInHz / 1_000_000
            Case "GHZ"
                Return valueInHz / 1_000_000_000
            Case Else
                Throw New ArgumentException("Unknown output unit: " & outputUnit.ToString())
        End Select
    End Function

    Public Function ParseReal_Marker_Y(input As String) As Double
        If String.IsNullOrWhiteSpace(input) Then
            Throw New ArgumentException("Input is empty.")
        End If

        ' แยกด้วย comma
        Dim parts() As String = input.Trim().Split(","c)

        If parts.Length < 1 Then
            Throw New FormatException("Invalid format: " & input)
        End If

        Dim realVal As Double
        If Double.TryParse(parts(0).Trim(),
                       Globalization.NumberStyles.Float,
                       Globalization.CultureInfo.InvariantCulture,
                       realVal) Then
            Return realVal
        Else
            Throw New FormatException("Cannot parse real part: " & parts(0))
        End If
    End Function


    Public Function ExportVNADataToCSV(freqData As String, sParameterData As Dictionary(Of String, String), productName As String) As Boolean
        Try
            ' สร้างชื่อไฟล์ตามเวลาและชื่อผลิตภัณฑ์
            Dim timestamp As String = DateTime.Now.ToString("yyyyMMdd_HHmmss")
            Dim filename As String = $"VNA_Data_{productName}_{timestamp}.csv"
            Dim fullPath As String = Path.Combine(Application.StartupPath, "Export", filename)

            ' สร้างโฟลเดอร์ Export ถ้ายังไม่มี
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath))

            ' แยกข้อมูล frequency
            Dim freqArray() As String = freqData.Split(","c)

            For i As Integer = 0 To freqArray.Length - 1
                freqArray(i) = Convert.ToDouble(freqArray(i))
            Next
            ' สร้าง header - Freq เป็นตัวแรกเสมอ
            Dim columns As New List(Of String) From {"Frequency(Hz)"}

            ' เพิ่ม S-parameters ที่มีข้อมูล
            Dim sArrays As New Dictionary(Of String, String())
            For Each kvp As KeyValuePair(Of String, String) In sParameterData
                columns.Add(kvp.Key)
                sArrays(kvp.Key) = kvp.Value.Split(","c)

            Next

            Dim sb As New StringBuilder()
            sb.AppendLine(String.Join(",", columns))

            ' สร้างแถวข้อมูล
            For i As Integer = 0 To freqArray.Length - 1
                Dim rowData As New List(Of String) From {freqArray(i).Trim()}

                ' เพิ่มข้อมูล S-parameters
                For Each sParam As String In sParameterData.Keys
                    If i < sArrays(sParam).Length Then
                        rowData.Add(Convert.ToDouble(sArrays(sParam)(i).Trim()))
                    Else
                        rowData.Add("") ' ถ้าข้อมูลไม่พอ
                    End If
                Next

                sb.AppendLine(String.Join(",", rowData))
            Next

            ' เขียนไฟล์
            File.WriteAllText(fullPath, sb.ToString())

            _loggingO.AddLine($"{sVNA_Info}: CSV exported to: {fullPath}")
            _loggingO.AddLine($"{sVNA_Info}: Total data points: {freqArray.Length}")
            _loggingO.AddLine($"{sVNA_Info}: Parameters exported: {String.Join(", ", columns.Skip(1))}")

            Return True

        Catch ex As Exception
            _loggingO.AddLine($"{sVNA_Info}: Export error: {ex.Message}")
            Return False
        End Try
    End Function

    Public Function ExportATSCalToCSV(freqData As String, sParameterData As Dictionary(Of String, String), productName As String, folder_file_path As String) As Boolean
        Try
            'Dim section = Main_Section & " " & sProduct_Select
            'Dim timestamp As String = DateTime.Now.ToString("yyyyMMdd_HHmmss")
            'Dim filename As String = $"ATS_CAL_{type_path}.csv"
            'Dim ats_cal_path_history = Class_InI.ReadCfgFile(section, "ATS_Cal_Path_History")


            'Dim fullPath As String = Path.Combine(ats_cal_path_history, $"ATS_CAL_{timestamp}", filename)

            Dim fullPath = folder_file_path
            ' สร้างโฟลเดอร์ Export ถ้ายังไม่มี
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath))

            ' แยกข้อมูล frequency
            Dim freqArray() As String = freqData.Split(","c)

            For i As Integer = 0 To freqArray.Length - 1
                freqArray(i) = Convert.ToDouble(freqArray(i))
            Next
            ' สร้าง header - Freq เป็นตัวแรกเสมอ
            Dim columns As New List(Of String) From {"Frequency(Hz)"}

            ' เพิ่ม S-parameters ที่มีข้อมูล
            Dim sArrays As New Dictionary(Of String, String())
            For Each kvp As KeyValuePair(Of String, String) In sParameterData
                columns.Add(kvp.Key)
                sArrays(kvp.Key) = kvp.Value.Split(","c)

            Next

            Dim sb As New StringBuilder()
            sb.AppendLine(String.Join(",", columns))

            ' สร้างแถวข้อมูล
            For i As Integer = 0 To freqArray.Length - 1
                Dim rowData As New List(Of String) From {freqArray(i).Trim()}

                ' เพิ่มข้อมูล S-parameters
                For Each sParam As String In sParameterData.Keys
                    If i < sArrays(sParam).Length Then
                        rowData.Add(Math.Round(Convert.ToDouble(sArrays(sParam)(i).Trim()), 4))
                    Else
                        rowData.Add("") ' ถ้าข้อมูลไม่พอ
                    End If
                Next

                sb.AppendLine(String.Join(",", rowData))
            Next

            ' เขียนไฟล์
            File.WriteAllText(fullPath, sb.ToString())

            _loggingO.AddLine($"{sVNA_Info}: CSV exported to: {fullPath}")
            _loggingO.AddLine($"{sVNA_Info}: Total data points: {freqArray.Length}")
            _loggingO.AddLine($"{sVNA_Info}: Parameters exported: {String.Join(", ", columns.Skip(1))}")

            Return True

        Catch ex As Exception
            _loggingO.AddLine($"{sVNA_Info}: Export error: {ex.Message}")
            Return False
        End Try
    End Function


    Public Function ExtractSetVDD(configString As String,
                                        ByRef voltage As Double,
                                        ByRef current As Double,
                                        ByRef duration As Integer) As Boolean
        Try
            voltage = 0
            current = 0
            duration = 0

            If String.IsNullOrWhiteSpace(configString) Then Return False

            ' Remove comments และ clean
            Dim cleanString = configString.Split(";"c)(0).Trim()
            Dim parts = cleanString.Split(","c)

            If parts.Length >= 3 Then
                ' Parse voltage: "28Vdc" → 28
                voltage = ParseNumericValue(parts(0).Trim())

                ' Parse current: "300mA" → 300
                current = ParseNumericValue(parts(1).Trim())

                ' Parse duration: "500mSec" → 500
                duration = CInt(ParseNumericValue(parts(2).Trim()))

                Return True
            End If

            Return False

        Catch
            Return False
        End Try
    End Function


    Public Function ExtractLimit(configString As String,
                                       ByRef name As String,
                                       ByRef target As Double,
                                       ByRef tolerance As Double,
                                       ByRef unit As String) As Boolean
        Try
            name = ""
            target = 0
            tolerance = 0
            unit = ""

            If String.IsNullOrWhiteSpace(configString) Then Return False

            ' Remove comments และ clean
            Dim cleanString = configString.Split(";"c)(0).Trim()
            Dim parts = cleanString.Split(","c)

            If parts.Length >= 4 Then
                name = parts(0).Trim()
                Double.TryParse(parts(1).Trim(), target)
                Double.TryParse(parts(2).Trim(), tolerance)
                unit = parts(3).Trim()

                Return True
            End If

            Return False

        Catch
            Return False
        End Try
    End Function

    Public Function ExtractLargeGain(configString As String,
                                       ByRef target As String,
                                       ByRef tolerance As Double
                                       ) As Boolean
        Try

            target = 0
            tolerance = 0


            If String.IsNullOrWhiteSpace(configString) Then Return False

            ' Remove comments และ clean
            Dim cleanString = configString.Split(";"c)(0).Trim()
            Dim parts = cleanString.Split(","c)

            If parts.Length >= 2 Then

                Double.TryParse(parts(0).Trim(), target)
                Double.TryParse(parts(1).Trim(), tolerance)


                Return True
            End If

            Return False

        Catch
            Return False
        End Try
    End Function


    Public Function ExtractSetVGG(configString As String,
                                        ByRef voltage1 As Double,
                                        ByRef voltage2 As Double,
                                        ByRef current As Double,
                                        ByRef duration As Integer) As Boolean
        Try
            voltage1 = 0
            voltage2 = 0
            current = 0
            duration = 0

            If String.IsNullOrWhiteSpace(configString) Then Return False

            ' Remove comments และ clean
            Dim cleanString = configString.Split(";"c)(0).Trim()
            Dim parts = cleanString.Split(","c)

            If parts.Length >= 4 Then
                ' Parse voltages: "-3.4Vdc" → -3.4
                voltage1 = ParseNumericValue(parts(0).Trim())
                voltage2 = ParseNumericValue(parts(1).Trim())

                ' Parse current: "1.0mA" → 1.0
                current = ParseNumericValue(parts(2).Trim())

                ' Parse duration: "500mSec" → 500
                duration = CInt(ParseNumericValue(parts(3).Trim()))

                Return True
            End If

            Return False

        Catch
            Return False
        End Try
    End Function

    Private Function ParseNumericValue(input As String) As Double
        Try
            Dim cleanInput = input.Trim()
            Dim numericPart As String = ""

            ' Extract only numeric characters (including decimal and negative)
            For Each ch In cleanInput
                If Char.IsDigit(ch) OrElse ch = "."c OrElse ch = "-"c OrElse ch = "+"c Then
                    numericPart &= ch
                Else
                    Exit For
                End If
            Next

            Dim result As Double
            If Double.TryParse(numericPart, result) Then
                Return result
            End If

            Return 0
        Catch
            Return 0
        End Try
    End Function

    Public Function AdjustVGGWithDelayTimeout(channel As String, targetIDQMin As Double, targetIDQMax As Double,
                                              startVGG As Double, stopVGG As Double, currentLimit As Double,
                                              minStep As Double, maxStep As Double, timeoutSeconds As Integer,
                                              settlingDelayMs As Integer, measurementDelayMs As Integer,
                                              ByRef finalVGG As Double, ByRef finalIDQ As Double) As Boolean

        ' Parameters:
        ' channel - "A" or "B" for VGG channel
        ' targetIDQMin/Max - Target IDQ range in mA
        ' startVGG/stopVGG - VGG voltage range
        ' currentLimit - Current limit for VGG source
        ' minStep/maxStep - Step size range (0.0001V to 0.01V)
        ' timeoutSeconds - Maximum time allowed for adjustment
        ' settlingDelayMs - Delay after setting VGG (for circuit settling)
        ' measurementDelayMs - Delay before measurement (for stable reading)
        ' finalVGG/finalIDQ - Output values when function completes

        Dim success As Boolean = False
        Dim startTime As DateTime = DateTime.Now
        Dim currentVGG As Double = startVGG
        Dim currentIDQ As Double = 0
        Dim iterationCount As Integer = 0
        Dim maxIterations As Integer = 1000 ' Safety limit

        Try
            _loggingO.AddLine($"Starting VGG adjustment for Channel {channel}")
            _loggingO.AddLine($"Target IDQ: {targetIDQMin:F3}-{targetIDQMax:F3}mA, Timeout: {timeoutSeconds}s")
            _loggingO.AddLine($"VGG Range: {startVGG:F4}V to {stopVGG:F4}V")
            _loggingO.AddLine($"Delays: Settling={settlingDelayMs}ms, Measurement={measurementDelayMs}ms")

            Do While Not success AndAlso currentVGG <= stopVGG AndAlso iterationCount < maxIterations
                ' Check timeout
                Dim elapsedTime As TimeSpan = DateTime.Now - startTime
                If elapsedTime.TotalSeconds >= timeoutSeconds Then
                    _loggingO.AddLine($"VGG adjustment TIMEOUT after {elapsedTime.TotalSeconds:F1}s")
                    Exit Do
                End If

                ' Check abort condition
                'If Abort Then
                '    _loggingO.AddLine("VGG adjustment ABORTED by user")
                '    Exit Do
                'End If

                iterationCount += 1
                _loggingO.AddLine($"Iteration {iterationCount}: Setting VGG to {currentVGG:F4}V")

                ' Set VGG voltage
                If Not Set_Source_Supply(channel, currentVGG, Set_Limit_Voltage(currentVGG),
                                       currentLimit, Set_Limit_Current(currentLimit), "I", _loggingO) Then
                    _loggingO.AddLine($"Failed to set VGG {currentVGG:F4}V on channel {channel}")
                    Exit Do
                End If

                ' Settling delay - wait for circuit to stabilize after voltage change
                If settlingDelayMs > 0 Then
                    _loggingO.AddLine($"Waiting {settlingDelayMs}ms for circuit settling...")
                    Delay_mSec(settlingDelayMs)
                End If

                ' Measurement delay - additional wait before taking measurement
                If measurementDelayMs > 0 Then
                    _loggingO.AddLine($"Additional {measurementDelayMs}ms delay before measurement...")
                    Delay_mSec(measurementDelayMs)
                End If

                ' Read current IDQ from power supply
                Dim channelStr As String = If(channel = "A", "CH1", "CH2")
                currentIDQ = Class_Power_Supply_UNIT.Command_Read_Current(channelStr)

                If Class_Power_Supply_UNIT.Error Then
                    _loggingO.AddLine($"Failed to read IDQ from {channelStr}: {Class_Power_Supply_UNIT.Error_MSG}")
                    Exit Do
                End If

                ' Convert to mA
                currentIDQ = currentIDQ * 1000

                _loggingO.AddLine($"Measured: VGG={currentVGG:F4}V, IDQ={currentIDQ:F3}mA")

                ' Check if target is reached
                If currentIDQ >= targetIDQMin AndAlso currentIDQ <= targetIDQMax Then
                    success = True
                    _loggingO.AddLine($"★ TARGET REACHED! VGG={currentVGG:F4}V, IDQ={currentIDQ:F3}mA ★")
                    Exit Do
                End If

                ' Check if IDQ exceeded upper limit significantly
                If currentIDQ > (targetIDQMax * 1.2) Then
                    _loggingO.AddLine($"⚠ IDQ exceeded safe limit: {currentIDQ:F3}mA > {targetIDQMax * 1.2:F3}mA")
                    Exit Do
                End If

                ' Calculate next step size using adaptive algorithm
                Dim stepSize As Double = GetOptimalVGGStep(currentIDQ, targetIDQMin, targetIDQMax, minStep, maxStep)

                ' Determine step direction and calculate next VGG
                Dim nextVGG As Double = currentVGG
                If currentIDQ < targetIDQMin Then
                    ' Need to increase IDQ - increase VGG
                    nextVGG = currentVGG + stepSize
                    _loggingO.AddLine($"IDQ too low, increasing VGG by {stepSize:F4}V")
                ElseIf currentIDQ > targetIDQMax Then
                    ' Need to decrease IDQ - decrease VGG
                    nextVGG = currentVGG - stepSize
                    _loggingO.AddLine($"IDQ too high, decreasing VGG by {stepSize:F4}V")
                End If

                ' Boundary check
                If nextVGG > stopVGG Then
                    _loggingO.AddLine($"Next VGG ({nextVGG:F4}V) would exceed stop limit ({stopVGG:F4}V)")
                    nextVGG = stopVGG
                ElseIf nextVGG < startVGG Then
                    _loggingO.AddLine($"Next VGG ({nextVGG:F4}V) would be below start limit ({startVGG:F4}V)")
                    nextVGG = startVGG
                End If

                currentVGG = nextVGG

                ' Check if we reached voltage boundary without success
                If (currentVGG = stopVGG OrElse currentVGG = startVGG) AndAlso Not success Then
                    _loggingO.AddLine("Reached voltage boundary, target may not be achievable")
                    Exit Do
                End If

            Loop

            ' Set final values
            finalVGG = currentVGG
            finalIDQ = currentIDQ

            ' Log final results
            Dim totalTime As Double = (DateTime.Now - startTime).TotalSeconds
            _loggingO.AddLine($"==========================================")
            _loggingO.AddLine($"VGG Adjustment Summary:")
            _loggingO.AddLine($"Channel: {channel}")
            _loggingO.AddLine($"Duration: {totalTime:F1}s")
            _loggingO.AddLine($"Iterations: {iterationCount}")
            _loggingO.AddLine($"Final VGG: {finalVGG:F4}V")
            _loggingO.AddLine($"Final IDQ: {finalIDQ:F3}mA")
            _loggingO.AddLine($"Success: {success}")
            _loggingO.AddLine($"==========================================")

            Return success

        Catch ex As Exception
            _loggingO.AddLine($"VGG Adjustment Error: {ex.Message}")
            finalVGG = currentVGG
            finalIDQ = currentIDQ
            Return False
        End Try
    End Function
    Public Function AdjustVGGWithSettling(channel As String, targetIDQ As String, tolerance As Double,
                                        vggStart As Double, vggStop As Double, current As Double,
                                        stepMin As Double, stepMax As Double,
                                        totalTimeout As Integer, stepDelay As Integer, maxIterations As Integer,
                                        settlingTime As Integer,
                                        ByRef finalVGG As Double, ByRef finalIDQ As Double) As Boolean

        Dim targetValue As Double = Convert.ToDouble(targetIDQ)
        Dim maxValue As Double = targetValue + tolerance
        Dim minValue As Double = targetValue - tolerance

        Dim currentVGG As Double = vggStart
        Dim stepSize As Double = stepMax
        Dim iteration As Integer = 0
        Dim startTime As DateTime = DateTime.Now

        _loggingO.AddLine($"[CH{channel}] Target IDQ: {targetValue:F3}mA (Range: {minValue:F3} - {maxValue:F3}mA)")
        _loggingO.AddLine($"[CH{channel}] VGG Range: {vggStart}V to {vggStop}V, Step: {stepMin}V - {stepMax}V")

        While iteration < maxIterations
            ' Check timeout
            If (DateTime.Now - startTime).TotalSeconds > totalTimeout Then
                _loggingO.AddLine($"[CH{channel}] Timeout after {iteration} iterations")
                Return False
            End If

            iteration += 1

            ' Set VGG
            If Not Set_Source_Supply(channel, currentVGG, Set_Limit_Voltage(currentVGG),
                                current, Set_Limit_Current(current), "I", _loggingO) Then
                _loggingO.AddLine($"[CH{channel}] Failed to set VGG = {currentVGG:F4}V")
                Return False
            End If

            ' **CRITICAL: Wait for step delay PLUS settling time**
            Delay_mSec(stepDelay)
            _loggingO.AddLine($"[CH{channel}] Iteration {iteration}: VGG = {currentVGG:F4}V, waiting {settlingTime}ms for settling...")
            Delay_mSec(settlingTime)

            ' **NEW: Multiple measurements to detect overshoot**
            Dim measurements As New List(Of Double)
            Dim numSamples As Integer = 5
            Dim sampleInterval As Integer = 50 ' 50ms between samples

            For i As Integer = 0 To numSamples - 1
                Dim measuredIDQ As Double

                ' Read current IDQ from power supply
                Dim channelStr As String = If(channel = "A", "CH1", "CH2")
                measuredIDQ = Class_Power_Supply_UNIT.Command_Read_Current(channelStr)
                If Class_Power_Supply_UNIT.Error = False Then
                    measurements.Add(measuredIDQ * 1000) ' Convert to mA
                    If i < numSamples - 1 Then Delay_mSec(sampleInterval)
                Else
                    _loggingO.AddLine($"[CH{channel}] Failed to read IDQ sample {i + 1}")
                    Return False
                End If

            Next

            ' Calculate average and peak
            Dim avgIDQ As Double = measurements.Average()
            Dim peakIDQ As Double = measurements.Max()
            Dim minIDQ As Double = measurements.Min()
            Dim overshoot As Double = peakIDQ - avgIDQ

            _loggingO.AddLine($"[CH{channel}] IDQ Avg: {avgIDQ:F3}mA, Peak: {peakIDQ:F3}mA, Min: {minIDQ:F3}mA, Overshoot: {overshoot:F3}mA")

            ' **IMPROVED: Check if BOTH average AND peak are within limits**
            If avgIDQ >= minValue And avgIDQ <= maxValue And peakIDQ <= maxValue And minIDQ >= minValue Then
                finalVGG = currentVGG
                finalIDQ = avgIDQ
                _loggingO.AddLine($"[CH{channel}] *** SUCCESS *** VGG = {finalVGG:F4}V, IDQ = {finalIDQ:F3}mA (stable within range)")
                Return True
            End If

            ' **IMPROVED: Adjust step size based on error and overshoot**
            Dim ierror As Double = targetValue - avgIDQ
            Dim absError As Double = Math.Abs(ierror)

            ' If overshoot is significant, use smaller steps
            If overshoot > (tolerance * 0.5) Then
                stepSize = stepMin
                _loggingO.AddLine($"[CH{channel}] Overshoot detected ({overshoot:F3}mA > {tolerance * 0.5:F3}mA), using minimum step size")
            ElseIf absError > tolerance * 2 Then
                stepSize = stepMax
            ElseIf absError > tolerance Then
                stepSize = (stepMax + stepMin) / 2
            Else
                stepSize = stepMin
            End If

            ' Calculate next VGG (negative feedback: higher VGG = higher IDQ)
            Dim nextVGG As Double = currentVGG + (Math.Sign(ierror) * stepSize)

            ' Clamp to range
            If nextVGG < vggStart Then nextVGG = vggStart
            If nextVGG > vggStop Then nextVGG = vggStop

            _loggingO.AddLine($"[CH{channel}] Error: {ierror:F3}mA, Next VGG: {nextVGG:F4}V (step: {stepSize:F4}V)")

            ' Check if we're stuck at limits
            If (currentVGG = vggStart And ierror > 0) Or (currentVGG = vggStop And ierror < 0) Then
                _loggingO.AddLine($"[CH{channel}] Cannot reach target - VGG at limit")
                Return False
            End If

            currentVGG = nextVGG
        End While

        _loggingO.AddLine($"[CH{channel}] Max iterations ({maxIterations}) reached without convergence")
        Return False

    End Function
    Public Function ExtractVGGStepConfig(configString As String, ByRef minStep As Double, ByRef maxStep As Double) As Boolean
        ' Expected format: "0.0001-0.01" or "0.0001,0.01"
        Try
            Dim parts As String()

            ' Try different delimiters
            If configString.Contains("-") Then
                parts = configString.Split("-"c)
            ElseIf configString.Contains(",") Then
                parts = configString.Split(","c)
            ElseIf configString.Contains(";") Then
                parts = configString.Split(";"c)
            Else
                ' Single value - use as max, set min to 1/100th
                If Double.TryParse(configString.Trim(), maxStep) Then
                    minStep = maxStep / 100
                    Return True
                Else
                    Return False
                End If
            End If

            If parts.Length >= 2 Then
                ' Parse min and max values
                If Double.TryParse(parts(0).Trim(), minStep) AndAlso Double.TryParse(parts(1).Trim(), maxStep) Then
                    ' Ensure min <= max
                    If minStep > maxStep Then
                        Dim temp As Double = minStep
                        minStep = maxStep
                        maxStep = temp
                    End If
                    Return True
                End If
            End If

            Return False

        Catch ex As Exception
            _loggingO.AddLine($"Error parsing VGG step config: {ex.Message}")
            Return False
        End Try
    End Function


    'Public Function AdjustVGGAdaptiveStep(channel As String,
    '                                   targetIDQ As Double,
    '                                   minIDQ As Double,
    '                                   maxIDQ As Double,
    '                                   vggStart As Double,
    '                                   vggStop As Double,
    '                                   current As Double,
    '                                   stepMin As Double,
    '                                   stepMax As Double,
    '                                   totalTimeoutS As Integer,
    '                                   settlingDelay As Integer,
    '                                   ByRef finalVGG As Double,
    '                                   ByRef finalIDQ As Double,
    '                                     Optional logger As Logger = Nothing) As Boolean

    '    Dim currentVGG As Double = vggStart
    '    Dim iteration As Integer = 0
    '    Dim startTime As DateTime = DateTime.Now
    '    Dim totalTimeout As Integer = totalTimeoutS * 1000 ' ms
    '    Dim consecutiveInRange As Integer = 0
    '    Dim requiredVerifications As Integer = 5
    '    Dim finalReadings(4) As Double ' ประกาศตัวแปร finalReadings ที่นี่
    '    Dim finalPeak As Double = 0
    '    Dim channelStr As String = If(channel = "A", "CH1", "CH2") ' ประกาศ channelStr ที่นี่
    '    Dim channelStr_inv = If(Not channel = "A", "CH1", "CH2")
    '    'Dim channelStr_2612B = If(channel = "A", "A", "B")
    '    Dim channelStr_2612B_inv = If(Not channel = "A", "A", "B")
    '    Dim reading As Double ' ประกาศ reading ที่นี่
    '    Dim reading_inv As Double ' ประกาศ reading_inv ที่นี่
    '    Dim CurrentVGG_inv As Double
    '    If logger Is Nothing Then
    '        logger = _loggingO
    '    End If
    '    Try
    '        logger.AddLine($"[CH{channel}] Starting Adaptive Step VGG adjustment")
    '        logger.AddLine($"[CH{channel}] Target IDQ: {targetIDQ:F3}mA (Range: {minIDQ:F3} - {maxIDQ:F3}mA)")
    '        logger.AddLine($"[CH{channel}] Step Range: {stepMin}V - {stepMax}V")
    '        logger.AddLine($"[CH{channel}] Settling time: {settlingDelay}ms")
    '        logger.AddLine($"[CH{channel}] Timeout: {totalTimeoutS}s")

    '        ' Set initial VGG
    '        If Not Set_Source_Supply(channel, currentVGG, Set_Limit_Voltage(currentVGG),
    '                            current, Set_Limit_Current(current), "I", logger) Then
    '            logger.AddLine($"[CH{channel}] Failed to set initial VGG")
    '            Return False
    '        End If

    '        Delay_mSec(settlingDelay * 2)

    '        While (DateTime.Now - startTime).TotalMilliseconds < totalTimeout

    '            iteration += 1

    '            ' ตรวจสอบ CC mode ก่อนอ่าน current
    '            Dim status = Class_Power_Supply_UNIT.Command_Read_System_Status
    '            Dim check_CC_CH1 As String = GetSystemStatus(status, "CH1")
    '            Dim check_CC_CH2 As String = GetSystemStatus(status, "CH2")

    '            If Class_Power_Supply_UNIT.Error Then
    '                logger.AddLine($"[CH{channel}] Failed to read system status: {Class_Power_Supply_UNIT.Error_MSG}")
    '                Return False
    '            Else
    '                Dim channelStatus As String = If(channel = "A", check_CC_CH1, check_CC_CH2)
    '                If channelStatus.Contains("CC") Then
    '                    logger.AddLine($"[CH{channel}] ⚠ WARNING: Power Supply in CC mode! Status: {channelStatus}")
    '                    Return False
    '                End If
    '                If iteration Mod 10 = 0 Then
    '                    logger.AddLine($"[CH{channel}] PS Status: CH1={check_CC_CH1}, CH2={check_CC_CH2}")
    '                End If
    '            End If

    '            reading = Class_Power_Supply_UNIT.Command_Read_Current(channelStr)
    '            reading_inv = Class_Power_Supply_UNIT.Command_Read_Current(channelStr_inv)

    '            Class_System_Source_2612B.Command_Get_Voltage_Current(channel, 1)
    '            currentVGG = Class_System_Source_2612B.Convert_Value(Class_System_Source_2612B.sVoltage_Result)
    '            Class_System_Source_2612B.Command_Get_Voltage_Current(channelStr_2612B_inv, 1)
    '            CurrentVGG_inv = Class_System_Source_2612B.Convert_Value(Class_System_Source_2612B.sVoltage_Result)
    '            If Class_Power_Supply_UNIT.Error = True Then
    '                logger.AddLine($"[CH{channel}] Failed to read current: {Class_Power_Supply_UNIT.Error_MSG}")
    '                Return False
    '            End If

    '            Dim measuredIDQ As Double = Math.Abs(reading * 1000) ' Convert to mA
    '            Dim measuredIDQ_inv As Double = Math.Abs(reading_inv * 1000) ' Convert to mA
    '            Dim errorAbs As Double = Math.Abs(targetIDQ - measuredIDQ)
    '            Dim errorPercent As Double = errorAbs / targetIDQ * 100

    '            logger.AddLine($"[CH{channel}] Iter {iteration}: VGG={currentVGG:F4}V, IDQ={measuredIDQ:F3}mA, VGGINV={CurrentVGG_inv}V, IDQINV={measuredIDQ_inv}mA, Error={errorPercent:F1}%, Status=CH1:{check_CC_CH1},CH2:{check_CC_CH2}")

    '            If measuredIDQ >= minIDQ And measuredIDQ <= maxIDQ Then
    '                consecutiveInRange += 1
    '                logger.AddLine($"[CH{channel}] ✓ In range! Consecutive: {consecutiveInRange}/{requiredVerifications}")

    '                If consecutiveInRange >= requiredVerifications Then
    '                    logger.AddLine($"[CH{channel}] Performing final verification (5 readings)...")

    '                    ' เพิ่มการตรวจสอบ CC mode ก่อน final verification
    '                    status = Class_Power_Supply_UNIT.Command_Read_System_Status
    '                    check_CC_CH1 = GetSystemStatus(status, "CH1")
    '                    check_CC_CH2 = GetSystemStatus(status, "CH2")
    '                    If Not Class_Power_Supply_UNIT.Error Then
    '                        Dim finalChannelStatus As String = If(channel = "A", check_CC_CH1, check_CC_CH2)
    '                        logger.AddLine($"[CH{channel}] Final PS Status: {finalChannelStatus}")
    '                        If finalChannelStatus.Contains("CC") Then
    '                            logger.AddLine($"[CH{channel}] ⚠ WARNING: Still in CC mode during final verification")
    '                        End If
    '                    End If

    '                    Dim allInRange As Boolean = True
    '                    For i As Integer = 0 To 4
    '                        reading = Class_Power_Supply_UNIT.Command_Read_Current(channelStr)
    '                        If Class_Power_Supply_UNIT.Error = False Then
    '                            finalReadings(i) = Math.Abs(reading * 1000)
    '                            logger.AddLine($"[CH{channel}]   Reading {i + 1}: {finalReadings(i):F3}mA")
    '                            If finalReadings(i) < minIDQ Or finalReadings(i) > maxIDQ Then
    '                                allInRange = False
    '                                logger.AddLine($"[CH{channel}]   ✗ Reading {i + 1} out of range!")
    '                            End If
    '                        Else
    '                            logger.AddLine($"[CH{channel}] Failed to read current in verification")
    '                            Return False
    '                        End If
    '                        If i < 4 Then Delay_mSec(200)
    '                    Next

    '                    If allInRange Then
    '                        finalIDQ = finalReadings.Average()
    '                        finalVGG = currentVGG

    '                        logger.AddLine($"[CH{channel}] ✓✓✓ SUCCESS! All 5 readings in range")
    '                        logger.AddLine($"[CH{channel}] Final: VGG={finalVGG:F4}V, IDQ_avg={finalIDQ:F3}mA")
    '                        logger.AddLine($"[CH{channel}] Range: {finalReadings.Min():F3} - {finalReadings.Max():F3}mA")
    '                        logger.AddLine($"[CH{channel}] Total iterations: {iteration}, Time: {(DateTime.Now - startTime).TotalSeconds:F1}s")
    '                        Return True
    '                    Else
    '                        logger.AddLine($"[CH{channel}] ✗ Not all readings in range, continue adjustment...")
    '                        consecutiveInRange = 0
    '                    End If
    '                End If

    '                Delay_mSec(settlingDelay)
    '                Continue While

    '            Else
    '                consecutiveInRange = 0

    '                Dim vggStep As Double
    '                Dim stepDirection As Integer

    '                If measuredIDQ > maxIDQ Then
    '                    vggStep = stepMin
    '                    stepDirection = -1
    '                    logger.AddLine($"[CH{channel}] IDQ > max, using minimum step to reduce")
    '                ElseIf errorPercent >= 100 Then
    '                    vggStep = stepMax
    '                    stepDirection = If(measuredIDQ < targetIDQ, 1, -1)
    '                    logger.AddLine($"[CH{channel}] Error=100%, using maximum step")
    '                ElseIf errorPercent >= 90 Then
    '                    vggStep = stepMax * 0.8
    '                    stepDirection = If(measuredIDQ < targetIDQ, 1, -1)
    '                    logger.AddLine($"[CH{channel}] Error≥90%, using 80% of max step")
    '                ElseIf errorPercent >= 70 Then
    '                    vggStep = stepMax * 0.6
    '                    stepDirection = If(measuredIDQ < targetIDQ, 1, -1)
    '                    logger.AddLine($"[CH{channel}] Error≥50%, using 60% of max step")
    '                ElseIf errorPercent >= 50 Then
    '                    vggStep = stepMax * 0.5
    '                    stepDirection = If(measuredIDQ < targetIDQ, 1, -1)
    '                    logger.AddLine($"[CH{channel}] Error≥50%, using 50% of max step")
    '                ElseIf errorPercent >= 30 Then
    '                    vggStep = stepMax * 0.3
    '                    stepDirection = If(measuredIDQ < targetIDQ, 1, -1)
    '                    logger.AddLine($"[CH{channel}] Error≥30%, using 30% of max step")
    '                ElseIf errorPercent >= 10 Then
    '                    vggStep = stepMin * 3
    '                    stepDirection = If(measuredIDQ < targetIDQ, 1, -1)

    '                ElseIf errorPercent >= 5 Then
    '                    vggStep = stepMin * 2
    '                    stepDirection = If(measuredIDQ < targetIDQ, 1, -1)

    '                Else
    '                    vggStep = stepMin * 1
    '                    stepDirection = If(measuredIDQ < targetIDQ, 1, -1)
    '                End If

    '                Dim newVGG As Double = currentVGG + (vggStep * stepDirection)

    '                Dim vggMin As Double = Math.Min(vggStart, vggStop)
    '                Dim vggMax As Double = Math.Max(vggStart, vggStop)

    '                If newVGG < vggMin Then
    '                    newVGG = vggMin
    '                    logger.AddLine($"[CH{channel}] VGG limited to lower bound {vggMin}V")
    '                ElseIf newVGG > vggMax Then
    '                    newVGG = vggMax
    '                    logger.AddLine($"[CH{channel}] VGG limited to upper bound {vggMax}V")
    '                    If measuredIDQ < minIDQ * 0.1 Then
    '                        logger.AddLine($"[CH{channel}] ERROR: Cannot reach target - possible hardware issue")
    '                        Return False
    '                    End If
    '                End If

    '                logger.AddLine($"[CH{channel}] Step={vggStep:F4}V, Direction={If(stepDirection > 0, "+\", "-\")}, Next VGG={newVGG:F4}V")
    '                currentVGG = newVGG

    '                If Not Set_Source_Supply(channel, currentVGG, Set_Limit_Voltage(currentVGG),
    '                                    current, Set_Limit_Current(current), "I", logger) Then
    '                    logger.AddLine($"[CH{channel}] Failed to set VGG")
    '                    Return False
    '                End If

    '                Dim actualSettling As Integer = settlingDelay
    '                If measuredIDQ > maxIDQ Then
    '                    actualSettling = CInt(settlingDelay * 2)
    '                ElseIf errorPercent < 10 Then
    '                    actualSettling = CInt(settlingDelay * 1.5)
    '                ElseIf vggStep >= stepMax * 0.5 Then
    '                    actualSettling = CInt(settlingDelay * 1.5)
    '                End If

    '                Delay_mSec(actualSettling)
    '            End If

    '            If iteration > 300 Then
    '                logger.AddLine($"[CH{channel}] Max iterations exceeded")
    '                Return False
    '            End If

    '            Dim remainingTime As Double = totalTimeout - (DateTime.Now - startTime).TotalMilliseconds
    '            If remainingTime < 5000 Then
    '                logger.AddLine($"[CH{channel}] ⚠ Timeout approaching ({remainingTime / 1000:F1}s remaining)")
    '            End If

    '        End While

    '        logger.AddLine($"[CH{channel}] Timeout after {(DateTime.Now - startTime).TotalSeconds:F1}s")

    '        logger.AddLine($"[CH{channel}] Performing final check...")
    '        Dim finalStatus = Class_Power_Supply_UNIT.Command_Read_System_Status
    '        Dim final_CC_CH1 As String = GetSystemStatus(finalStatus, "CH1")
    '        Dim final_CC_CH2 As String = GetSystemStatus(finalStatus, "CH2")

    '        If Not Class_Power_Supply_UNIT.Error Then
    '            logger.AddLine($"[CH{channel}] Final PS Status: CH1={final_CC_CH1}, CH2={final_CC_CH2}")
    '        End If

    '        finalPeak = 0
    '        For i As Integer = 0 To 4
    '            reading = Class_Power_Supply_UNIT.Command_Read_Current(channelStr)
    '            If Class_Power_Supply_UNIT.Error = False Then
    '                finalReadings(i) = Math.Abs(reading * 1000)
    '                If finalReadings(i) > finalPeak Then finalPeak = finalReadings(i)
    '            End If
    '            If i < 4 Then Delay_mSec(150)
    '        Next

    '        Dim finalIDQ_check As Double = finalReadings.Average()

    '        logger.AddLine($"[CH{channel}] Final check: IDQ_avg={finalIDQ_check:F3}mA")

    '        Dim allFinalInRange As Boolean = True
    '        For Each r In finalReadings
    '            If r < minIDQ Or r > maxIDQ Then
    '                allFinalInRange = False
    '                Exit For
    '            End If
    '        Next

    '        If allFinalInRange Then
    '            finalVGG = currentVGG
    '            finalIDQ = finalIDQ_check

    '            logger.AddLine($"[CH{channel}] ✓✓ TIMEOUT but all 5 readings in range!")
    '            logger.AddLine($"[CH{channel}] Final: VGG={finalVGG:F4}V, IDQ={finalIDQ:F3}mA")
    '            logger.AddLine($"[CH{channel}] Total iterations: {iteration}, Time: {(DateTime.Now - startTime).TotalSeconds:F1}s")
    '            Return True
    '        Else
    '            logger.AddLine($"[CH{channel}] ✗ Timeout and not all readings in range")
    '            logger.AddLine($"[CH{channel}] Target: {minIDQ:F1}-{maxIDQ:F1}mA, Got: {finalIDQ_check:F1}mA")
    '            Return False
    '        End If

    '    Catch ex As Exception
    '        logger.AddLine($"[CH{channel}] Exception: {ex.Message}")
    '        logger.AddLine($"[CH{channel}] Stack trace: {ex.StackTrace}")
    '        Return False
    '        End Try

    'End Function

    Public Function AdjustVGGAdaptiveStep(channel As String,
                                   targetIDQ As Double,
                                   minIDQ As Double,
                                   maxIDQ As Double,
                                   vggStart As Double,
                                   vggStop As Double,
                                   current As Double,
                                   stepMin As Double,
                                   stepMax As Double,
                                   totalTimeoutS As Integer,
                                   settlingDelay As Integer,
                                   ByRef finalVGG As Double,
                                   ByRef finalIDQ As Double,
                                     Optional logger As Logger = Nothing) As Boolean

        Dim currentVGG As Double = vggStart
        Dim iteration As Integer = 0
        Dim startTime As DateTime = DateTime.Now
        Dim totalTimeout As Integer = totalTimeoutS * 1000 ' ms
        Dim matchTargetCount As Integer = 0
        Dim requiredTargetVerifications As Integer = 5
        Dim finalReadings(4) As Double
        Dim finalPeak As Double = 0
        Dim channelStr As String = If(channel = "A", "CH1", "CH2")
        Dim channelStr_inv = If(Not channel = "A", "CH1", "CH2")
        Dim channelStr_2612B_inv = If(Not channel = "A", "A", "B")
        Dim reading As Double
        Dim reading_inv As Double
        Dim CurrentVGG_inv As Double
        Dim tolerancePercent As Double = 0 ' ใกล้ targetIDQ ใน % ที่ยอมรับได้

        If logger Is Nothing Then
            logger = _loggingO
        End If
        Try
            logger.AddLine($"[CH{channel}] Starting Adaptive Step VGG adjustment")
            logger.AddLine($"[CH{channel}] Target IDQ: {targetIDQ:F3}mA (Range: {minIDQ:F3} - {maxIDQ:F3}mA)")
            logger.AddLine($"[CH{channel}] Step Range: {stepMin}V - {stepMax}V")
            logger.AddLine($"[CH{channel}] Settling time: {settlingDelay}ms")
            logger.AddLine($"[CH{channel}] Timeout: {totalTimeoutS}s")

            If Not Set_Source_Supply(channel, currentVGG, Set_Limit_Voltage(currentVGG),
                            current, Set_Limit_Current(current), "I", logger) Then
                logger.AddLine($"[CH{channel}] Failed to set initial VGG")
                Return False
            End If

            Delay_mSec(settlingDelay * 2)

            While (DateTime.Now - startTime).TotalMilliseconds < totalTimeout

                iteration += 1

                Dim status = Class_Power_Supply_UNIT.Command_Read_System_Status
                Dim check_CC_CH1 As String = GetSystemStatus(status, "CH1")
                Dim check_CC_CH2 As String = GetSystemStatus(status, "CH2")

                If Class_Power_Supply_UNIT.Error Then
                    logger.AddLine($"[CH{channel}] Failed to read system status: {Class_Power_Supply_UNIT.Error_MSG}")
                    Return False
                Else
                    Dim channelStatus As String = If(channel = "A", check_CC_CH1, check_CC_CH2)
                    If channelStatus.Contains("CC") Then
                        logger.AddLine($"[CH{channel}] ⚠ WARNING: Power Supply in CC mode! Status: {channelStatus}")
                        Return False
                    End If
                    If iteration Mod 10 = 0 Then
                        logger.AddLine($"[CH{channel}] PS Status: CH1={check_CC_CH1}, CH2={check_CC_CH2}")
                    End If
                End If

                reading = Class_Power_Supply_UNIT.Command_Read_Current(channelStr)
                reading_inv = Class_Power_Supply_UNIT.Command_Read_Current(channelStr_inv)

                Class_System_Source_2612B.Command_Get_Voltage_Current(channel, 1)
                currentVGG = Class_System_Source_2612B.Convert_Value(Class_System_Source_2612B.sVoltage_Result)
                Class_System_Source_2612B.Command_Get_Voltage_Current(channelStr_2612B_inv, 1)
                CurrentVGG_inv = Class_System_Source_2612B.Convert_Value(Class_System_Source_2612B.sVoltage_Result)
                If Class_Power_Supply_UNIT.Error = True Then
                    logger.AddLine($"[CH{channel}] Failed to read current: {Class_Power_Supply_UNIT.Error_MSG}")
                    Return False
                End If

                Dim measuredIDQ As Double = Math.Abs(reading * 1000)
                Dim measuredIDQ_inv As Double = Math.Abs(reading_inv * 1000)
                Dim errorAbs As Double = Math.Abs(targetIDQ - measuredIDQ)
                Dim errorPercent As Double = errorAbs / targetIDQ * 100

                logger.AddLine($"[CH{channel}] Iter {iteration}: VGG={currentVGG:F4}V, IDQ={measuredIDQ:F3}mA, VGGINV={CurrentVGG_inv}V, IDQINV={measuredIDQ_inv}mA, Error={errorPercent:F1}%, Status=CH1:{check_CC_CH1},CH2:{check_CC_CH2}")

                ' เช็คเฉพาะ errorPercent ว่าอยู่ใน tolerance หรือไม่
                If errorPercent <= tolerancePercent Then
                    matchTargetCount += 1
                    logger.AddLine($"[CH{channel}] ✓ Near target! Consecutive: {matchTargetCount}/{requiredTargetVerifications}")

                    If matchTargetCount >= requiredTargetVerifications Then
                        logger.AddLine($"[CH{channel}] Performing final verification (5 readings near target)...")

                        status = Class_Power_Supply_UNIT.Command_Read_System_Status
                        check_CC_CH1 = GetSystemStatus(status, "CH1")
                        check_CC_CH2 = GetSystemStatus(status, "CH2")
                        If Not Class_Power_Supply_UNIT.Error Then
                            Dim finalChannelStatus As String = If(channel = "A", check_CC_CH1, check_CC_CH2)
                            logger.AddLine($"[CH{channel}] Final PS Status: {finalChannelStatus}")
                            If finalChannelStatus.Contains("CC") Then
                                logger.AddLine($"[CH{channel}] ⚠ WARNING: Still in CC mode during final verification")
                            End If
                        End If

                        Dim allCloseToTarget As Boolean = True
                        For i As Integer = 0 To 4
                            reading = Class_Power_Supply_UNIT.Command_Read_Current(channelStr)
                            If Class_Power_Supply_UNIT.Error = False Then
                                finalReadings(i) = Math.Abs(reading * 1000)
                                logger.AddLine($"[CH{channel}]   Reading {i + 1}: {finalReadings(i):F3}mA")
                                Dim verifyErrorPercent As Double = Math.Abs(targetIDQ - finalReadings(i)) / targetIDQ * 100
                                If verifyErrorPercent > tolerancePercent Then
                                    allCloseToTarget = False
                                    logger.AddLine($"[CH{channel}]   ✗ Reading {i + 1} not close enough to target!")
                                End If
                            Else
                                logger.AddLine($"[CH{channel}] Failed to read current in verification")
                                Return False
                            End If
                            If i < 4 Then Delay_mSec(200)
                        Next

                        If allCloseToTarget Then
                            finalIDQ = finalReadings.Average()
                            finalVGG = currentVGG

                            logger.AddLine($"[CH{channel}] ✓✓✓ SUCCESS! All 5 readings near target")
                            logger.AddLine($"[CH{channel}] Final: VGG={finalVGG:F4}V, IDQ_avg={finalIDQ:F3}mA")
                            logger.AddLine($"[CH{channel}] Range: {finalReadings.Min():F3} - {finalReadings.Max():F3}mA")
                            logger.AddLine($"[CH{channel}] Total iterations: {iteration}, Time: {(DateTime.Now - startTime).TotalSeconds:F1}s")
                            Return True
                        Else
                            logger.AddLine($"[CH{channel}] ✗ Not all readings near target, continue adjustment...")
                            matchTargetCount = 0
                        End If
                    End If

                    Delay_mSec(settlingDelay)
                    Continue While
                Else
                    matchTargetCount = 0

                    Dim vggStep As Double
                    Dim stepDirection As Integer

                    If measuredIDQ > maxIDQ Then
                        vggStep = stepMin
                        stepDirection = -1
                        logger.AddLine($"[CH{channel}] IDQ > max, using minimum step to reduce")
                    ElseIf errorPercent >= 100 Then
                        vggStep = stepMax
                        stepDirection = If(measuredIDQ < targetIDQ, 1, -1)
                        logger.AddLine($"[CH{channel}] Error=100%, using maximum step")
                    ElseIf errorPercent >= 90 Then
                        vggStep = stepMax * 0.8
                        stepDirection = If(measuredIDQ < targetIDQ, 1, -1)
                        logger.AddLine($"[CH{channel}] Error≥90%, using 80% of max step")
                    ElseIf errorPercent >= 70 Then
                        vggStep = stepMax * 0.6
                        stepDirection = If(measuredIDQ < targetIDQ, 1, -1)
                        logger.AddLine($"[CH{channel}] Error≥70%, using 60% of max step")
                    ElseIf errorPercent >= 50 Then
                        vggStep = stepMax * 0.5
                        stepDirection = If(measuredIDQ < targetIDQ, 1, -1)
                        logger.AddLine($"[CH{channel}] Error≥50%, using 50% of max step")
                    ElseIf errorPercent >= 30 Then
                        vggStep = stepMax * 0.3
                        stepDirection = If(measuredIDQ < targetIDQ, 1, -1)
                        logger.AddLine($"[CH{channel}] Error≥30%, using 30% of max step")
                    ElseIf errorPercent >= 10 Then
                        vggStep = stepMin * 3
                        stepDirection = If(measuredIDQ < targetIDQ, 1, -1)
                    ElseIf errorPercent >= 5 Then
                        vggStep = stepMin * 2
                        stepDirection = If(measuredIDQ < targetIDQ, 1, -1)
                    Else
                        vggStep = stepMin * 1
                        stepDirection = If(measuredIDQ < targetIDQ, 1, -1)
                    End If

                    Dim newVGG As Double = currentVGG + (vggStep * stepDirection)
                    Dim vggMin As Double = Math.Min(vggStart, vggStop)
                    Dim vggMax As Double = Math.Max(vggStart, vggStop)

                    If newVGG < vggMin Then
                        newVGG = vggMin
                        logger.AddLine($"[CH{channel}] VGG limited to lower bound {vggMin}V")
                    ElseIf newVGG > vggMax Then
                        newVGG = vggMax
                        logger.AddLine($"[CH{channel}] VGG limited to upper bound {vggMax}V")
                        If measuredIDQ < minIDQ * 0.1 Then
                            logger.AddLine($"[CH{channel}] ERROR: Cannot reach target - possible hardware issue")
                            Return False
                        End If
                    End If

                    logger.AddLine($"[CH{channel}] Step={vggStep:F4}V, Direction={If(stepDirection > 0, "+", "-")}, Next VGG={newVGG:F4}V")
                    currentVGG = newVGG

                    If Not Set_Source_Supply(channel, currentVGG, Set_Limit_Voltage(currentVGG),
                                    current, Set_Limit_Current(current), "I", logger) Then
                        logger.AddLine($"[CH{channel}] Failed to set VGG")
                        Return False
                    End If

                    Dim actualSettling As Integer = settlingDelay
                    If measuredIDQ > maxIDQ Then
                        actualSettling = CInt(settlingDelay * 2)
                    ElseIf errorPercent < 10 Then
                        actualSettling = CInt(settlingDelay * 1.5)
                    ElseIf vggStep >= stepMax * 0.5 Then
                        actualSettling = CInt(settlingDelay * 1.5)
                    End If

                    Delay_mSec(actualSettling)
                End If

                If iteration > 300 Then
                    logger.AddLine($"[CH{channel}] Max iterations exceeded")
                    Return False
                End If

                Dim remainingTime As Double = totalTimeout - (DateTime.Now - startTime).TotalMilliseconds
                If remainingTime < 5000 Then
                    logger.AddLine($"[CH{channel}] ⚠ Timeout approaching ({remainingTime / 1000:F1}s remaining)")
                End If

            End While

            logger.AddLine($"[CH{channel}] Timeout after {(DateTime.Now - startTime).TotalSeconds:F1}s")
            logger.AddLine($"[CH{channel}] Performing final check...")

            finalPeak = 0
            For i As Integer = 0 To 4
                reading = Class_Power_Supply_UNIT.Command_Read_Current(channelStr)
                If Class_Power_Supply_UNIT.Error = False Then
                    finalReadings(i) = Math.Abs(reading * 1000)
                    If finalReadings(i) > finalPeak Then finalPeak = finalReadings(i)
                End If
                If i < 4 Then Delay_mSec(150)
            Next

            Dim finalIDQ_check As Double = finalReadings.Average()
            logger.AddLine($"[CH{channel}] Final check: IDQ_avg={finalIDQ_check:F3}mA")

            Dim allFinalInRange As Boolean = True
            For Each r In finalReadings
                If r < minIDQ Or r > maxIDQ Then
                    allFinalInRange = False
                    Exit For
                End If
            Next

            If allFinalInRange Then
                finalVGG = currentVGG
                finalIDQ = finalIDQ_check
                logger.AddLine($"[CH{channel}] ✓✓ TIMEOUT but all 5 readings in range!")
                logger.AddLine($"[CH{channel}] Final: VGG={finalVGG:F4}V, IDQ={finalIDQ:F3}mA")
                logger.AddLine($"[CH{channel}] Total iterations: {iteration}, Time: {(DateTime.Now - startTime).TotalSeconds:F1}s")
                Return True
            Else
                logger.AddLine($"[CH{channel}] ✗ Timeout and not all readings in range")
                logger.AddLine($"[CH{channel}] Target: {minIDQ:F1}-{maxIDQ:F1}mA, Got: {finalIDQ_check:F1}mA")
                Return False
            End If

        Catch ex As Exception
            logger.AddLine($"[CH{channel}] Exception: {ex.Message}")
            logger.AddLine($"[CH{channel}] Stack trace: {ex.StackTrace}")
            Return False
        End Try

    End Function


    Public Function CalculateVGGStep(currentIDQ As Double, targetIDQ As Double, minStep As Double, maxStep As Double) As Double
        ' Parameters:
        ' currentIDQ - Current measured IDQ in mA
        ' targetIDQ - Target IDQ in mA  
        ' minStep - Fine resolution step (0.0001V)
        ' maxStep - Coarse resolution step (0.01V)

        Dim stepSize As Double
        Dim progressPercent As Double

        ' Calculate progress percentage toward target
        If targetIDQ > 0 Then
            progressPercent = (currentIDQ / targetIDQ) * 100
        Else
            progressPercent = 0
        End If

        ' Determine step size based on progress
        If progressPercent < 20 Then
            ' Less than 20% of target - use coarse step for fast approach
            stepSize = maxStep
            _loggingO.AddLine($"IDQ Progress: {progressPercent:F1}% - Using COARSE step: {stepSize}V")
        Else
            ' 20% or more of target - use fine step for precision
            stepSize = minStep
            _loggingO.AddLine($"IDQ Progress: {progressPercent:F1}% - Using FINE step: {stepSize}V")
        End If

        Return stepSize
    End Function


    Public Function GetOptimalVGGStep(currentIDQ As Double, targetIDQMin As Double, targetIDQMax As Double,
                                      minStep As Double, maxStep As Double) As Double

        Dim optimalStep As Double
        Dim targetMid As Double = (targetIDQMin + targetIDQMax) / 2

        ' Calculate distance from target center
        Dim distanceFromTarget As Double = Math.Abs(currentIDQ - targetMid)

        Select Case True
            Case currentIDQ < (targetIDQMin * 0.1) ' Very far from target (< 10% of min target)
                optimalStep = maxStep
                _loggingO.AddLine($"IDQ {currentIDQ:F4}mA - FAR from target, using MAX step: {optimalStep}V")

            Case currentIDQ < (targetIDQMin * 0.5) ' Moderately far (< 50% of min target)
                optimalStep = maxStep * 0.5
                _loggingO.AddLine($"IDQ {currentIDQ:F4}mA - MEDIUM distance, using MID step: {optimalStep}V")

            Case currentIDQ >= targetIDQMin AndAlso currentIDQ <= targetIDQMax ' Within target range
                optimalStep = minStep
                _loggingO.AddLine($"IDQ {currentIDQ:F4}mA - IN TARGET RANGE, using MIN step: {optimalStep}V")

            Case currentIDQ > targetIDQMax ' Exceeded target
                optimalStep = minStep * 0.5 ' Even finer control when overshooting
                _loggingO.AddLine($"IDQ {currentIDQ:F4}mA - EXCEEDED target, using ULTRA-FINE step: {optimalStep}V")

            Case Else ' Close to target range
                optimalStep = minStep
                _loggingO.AddLine($"IDQ {currentIDQ:F4}mA - CLOSE to target, using FINE step: {optimalStep}V")
        End Select

        ' Ensure step is within bounds
        If optimalStep < minStep Then optimalStep = minStep
        If optimalStep > maxStep Then optimalStep = maxStep

        Return optimalStep
    End Function

    Public Function NextSetpointSnap1Step(current As Decimal, stepV As Decimal, target As Decimal) As Decimal

        If (stepV = 0D) Then Return current
        Dim movingToward As Boolean =
        (stepV < 0D AndAlso current > target) OrElse
        (stepV > 0D AndAlso current < target)
        If Not movingToward Then Return current

        If Math.Abs(target - current) <= Math.Abs(stepV) Then
            Return target
        End If


        Dim nxt As Decimal = current + stepV
        If stepV < 0D AndAlso nxt < target Then nxt = target
        If stepV > 0D AndAlso nxt > target Then nxt = target
        Return nxt
    End Function

    Public Function Set_Normal_State_VGG(targetV As Double, stepV As Double, delay As String, CHA_I_Limit As Double, CHA_V_Limit As Double, CHB_I_Limit As Double, CHB_V_Limit As Double, logger As Logger) As Boolean

        'Set to -4VGG
        stepV = -0.05
        targetV = -4.0
        Dim sCurrent_V_A As String = ""
        Dim sCurrent_I_A As String = ""

        Dim sCurrent_V_B As String = ""
        Dim sCurrent_I_B As String = ""
        Dim bResult As Boolean = False
        Dim iterationCount As Integer = 0
        Dim maxIterations As Integer = 200 ' Safety limit
        Dim startTime As DateTime = DateTime.Now

        logger.AddLine("==============================================")
        logger.AddLine("SET VGG TO NORMAL STATE -4V - START")
        logger.AddLine("==============================================")
        logger.AddLine($"Target Voltage: {targetV}V")
        logger.AddLine($"Step Size: {stepV}V")
        logger.AddLine($"Delay: {delay}ms")
        logger.AddLine($"CHA Limits: V={CHA_V_Limit}V, I={CHA_I_Limit}mA")
        logger.AddLine($"CHB Limits: V={CHB_V_Limit}V, I={CHB_I_Limit}mA")
        logger.AddLine("Starting voltage adjustment...")

        Try
            logger.AddLine($"{s2612B_Info} : Checking output status (PRE-CONDITION CHECK)...")

            Dim isOutputA_On As Boolean = False
            Dim isOutputB_On As Boolean = False

            If Not Class_System_Source_2612B_GetOutputStatus("A", isOutputA_On, logger) Then
                Throw New ApplicationException("Failed to check Channel A output status")
            End If

            If Not Class_System_Source_2612B_GetOutputStatus("B", isOutputB_On, logger) Then
                Throw New ApplicationException("Failed to check Channel B output status")
            End If

            ' ถ้า output ไม่เปิด = ห้ามทำงาน (เพื่อป้องกัน GaN PA)
            If Not isOutputA_On Then
                Throw New ApplicationException("ABORTED: Channel A output is OFF! Cannot proceed - Risk of damaging GaN PA. Please turn ON output manually with proper ramp-up sequence first.")
            End If

            If Not isOutputB_On Then
                Throw New ApplicationException("ABORTED: Channel B output is OFF! Cannot proceed - Risk of damaging GaN PA. Please turn ON output manually with proper ramp-up sequence first.")
            End If


            Do
                iterationCount += 1
                logger.AddLine($"--- Iteration {iterationCount} ---")

                'Delay Time for Output Stable
                logger.AddLine($"Applying delay: {delay}ms")
                Delay_mSec(delay)

                ' Measurement Current
                logger.AddLine("Reading Channel A voltage and current...")
                Class_System_Source_2612B.Command_Get_Voltage_Current("A", 1) ' Capture Current
                sCurrent_V_A = Class_System_Source_2612B.sVoltage_Result
                sCurrent_I_A = Class_System_Source_2612B.sCurrent_Result

                If Class_System_Source_2612B.Error Then
                    Throw New ApplicationException($"ERROR reading Channel A: {Class_System_Source_2612B.Error_MSG}")
                End If
                logger.AddLine($"Channel A - Current: V={sCurrent_V_A}V, I={sCurrent_I_A}mA")

                logger.AddLine("Reading Channel B voltage and current...")
                Class_System_Source_2612B.Command_Get_Voltage_Current("B", 1) ' Capture Current
                sCurrent_V_B = Class_System_Source_2612B.sVoltage_Result
                sCurrent_I_B = Class_System_Source_2612B.sCurrent_Result

                If Class_System_Source_2612B.Error Then
                    Throw New ApplicationException($"ERROR reading Channel B: {Class_System_Source_2612B.Error_MSG}")
                End If
                logger.AddLine($"Channel B - Current: V={sCurrent_V_B}V, I={sCurrent_I_B}mA")

                ' Calculate next voltages
                Dim nextV As Decimal = NextSetpointSnap1Step(sCurrent_V_A, stepV, targetV)
                Dim nextV_B As Decimal = NextSetpointSnap1Step(sCurrent_V_B, stepV, targetV)

                logger.AddLine($"Calculated next voltages: CHA={nextV}V, CHB={nextV_B}V")

                ' Prevent overshoot
                If nextV < targetV Then
                    nextV = targetV
                    logger.AddLine($"Channel A voltage limited to target: {targetV}V")
                End If
                If nextV_B < targetV Then
                    nextV_B = targetV
                    logger.AddLine($"Channel B voltage limited to target: {targetV}V")
                End If

                ' Set Channel A voltage
                logger.AddLine($"Setting Channel A voltage to {nextV}V...")
                If Not Set_Source_Supply("A", nextV, CHA_V_Limit, CHA_I_Limit, CHA_I_Limit, "I", logger) Then
                    Throw New ApplicationException("FAILED to set Channel A voltage")
                End If
                logger.AddLine($"SUCCESS: Channel A set to {nextV}V")

                ' Set Channel B voltage  
                logger.AddLine($"Setting Channel B voltage to {nextV_B}V...")
                If Not Set_Source_Supply("B", nextV_B, CHB_V_Limit, CHB_I_Limit, CHB_I_Limit, "I", logger) Then
                    Throw New ApplicationException("FAILED to set Channel B voltage")
                End If
                logger.AddLine($"SUCCESS: Channel B set to {nextV_B}V")

                ' Update current voltages
                sCurrent_V_A = nextV
                sCurrent_V_B = nextV_B

                ' Check if target reached
                If sCurrent_V_A = targetV And sCurrent_V_B = targetV Then
                    logger.AddLine("★ TARGET VOLTAGES REACHED ★")
                    logger.AddLine($"Final Channel A: {nextV}V")
                    logger.AddLine($"Final Channel B: {nextV_B}V")

                    ' Final voltage setting confirmation
                    logger.AddLine("Performing final voltage confirmation...")
                    If Not Set_Source_Supply("A", nextV, CHA_V_Limit, CHA_I_Limit, CHA_I_Limit, "I", logger) Then
                        Throw New ApplicationException("FAILED final Channel A voltage setting")
                    End If

                    If Not Set_Source_Supply("B", nextV_B, CHB_V_Limit, CHB_I_Limit, CHB_I_Limit, "I", logger) Then
                        Throw New ApplicationException("FAILED final Channel B voltage setting")
                    End If

                    logger.AddLine("Final voltage confirmation completed successfully")
                    bResult = True
                    Exit Do
                Else
                    logger.AddLine($"Target not reached yet - CHA: {sCurrent_V_A}V/{targetV}V, CHB: {sCurrent_V_B}V/{targetV}V")
                End If

                ' Safety check for maximum iterations
                If iterationCount >= maxIterations Then
                    Throw New ApplicationException($"Maximum iterations ({maxIterations}) reached - voltage adjustment timeout")
                End If

            Loop Until (bResult = True)


            logger.AddLine($"{sUnit_Info} : Turn Off PS UNIT Delay 5 Sec")
            If Not Class_Power_Supply_UNIT.Command_Output_Enable_Disable(False) Then
                Throw New ApplicationException($"{sUnit_Info} : {Class_Power_Supply_UNIT.Error_MSG}")
            End If

            Delay_mSec(5000)


            logger.AddLine($"{s2612B_Info} : Turn Off 2612B")

            If (Class_System_Source_2612B.Command_Output_Enable_Disable("A", False) = False) Then
                Throw New ApplicationException("Source_Meter 2612B Output Enable " & " Error Code =" & Class_System_Source_2612B.Error_Code.ToString() &
                                            ", Error Message = " & Class_System_Source_2612B.Error_MSG)
            End If


            If (Class_System_Source_2612B.Command_Output_Enable_Disable("B", False) = False) Then
                Throw New ApplicationException("Source_Meter 2612B Output Enable " & " Error Code =" & Class_System_Source_2612B.Error_Code.ToString() &
                                            ", Error Message = " & Class_System_Source_2612B.Error_MSG)
            End If
            ' Calculate total time
            Dim totalTime As Double = (DateTime.Now - startTime).TotalSeconds

            logger.AddLine("==============================================")
            logger.AddLine("SET VGG TO NORMAL STATE -4V - COMPLETED")
            logger.AddLine("==============================================")
            logger.AddLine($"Total Time: {totalTime:F1} seconds")
            logger.AddLine($"Total Iterations: {iterationCount}")
            logger.AddLine($"Final Result: SUCCESS")
            logger.AddLine($"Final Channel A Voltage: {sCurrent_V_A}V")
            logger.AddLine($"Final Channel B Voltage: {sCurrent_V_B}V")
            logger.AddLine("==============================================")

            Return True

        Catch ex As Exception
            logger.AddLine($"Set_Normal_State_VGG Error: {ex.Message}")
            logger.AddLine("==============================================")
            logger.AddLine("SET VGG TO NORMAL STATE -4V - ERROR END")
            logger.AddLine("==============================================")
            Throw ' Re-throw to parent function
        End Try

    End Function

    Public Function GetLatestWorkingLogPaths(folderPath As String, searchPattern As String, Optional nameFilters As List(Of String) = Nothing) As List(Of String)
        Try
            If Not IO.Directory.Exists(folderPath) Then Return New List(Of String)

            Dim allFiles = IO.Directory.GetFiles(folderPath, "*" & searchPattern, SearchOption.TopDirectoryOnly)

            ' กรองชื่อไฟล์ด้วยคำค้น (เช่น REP, PRE, etc.)
            Dim filteredFiles As String()
            If nameFilters IsNot Nothing AndAlso nameFilters.Count > 0 Then
                filteredFiles = allFiles.
    Where(Function(f) nameFilters.All(Function(keyword) Path.GetFileName(f).Contains(keyword))).
    ToArray()
            Else
                filteredFiles = allFiles
            End If

            If filteredFiles.Length = 0 Then Return New List(Of String)

            ' ตรวจสอบเวลาล่าสุด
            Dim fileTimes = filteredFiles.
            Select(Function(f) New With {.Path = f, .Time = IO.File.GetLastWriteTime(f)}).
            OrderByDescending(Function(f) f.Time).
            ToList()

            Dim maxTime = fileTimes.First().Time

            ' หาไฟล์ที่เวลาใกล้เคียงกัน (±1 วินาที)
            Dim latestFiles = fileTimes.
            Where(Function(f) Math.Abs((f.Time - maxTime).TotalMilliseconds) < 1000).
            Select(Function(f) f.Path).
            ToList()

            Return latestFiles

        Catch ex As Exception
            MsgBox("Error finding latest log files: " & ex.Message)
            Return New List(Of String)
        End Try
    End Function

    Public Function IsCalibrationExpired(filePath As String, periodConfig As String) As Boolean
        Try
            ' ตรวจสอบว่าไฟล์มีอยู่จริงหรือไม่
            If Not File.Exists(filePath) Then
                Return True ' ถ้าไม่มีไฟล์ ให้ถือว่าเกินเวลา (ต้องทำใหม่)
            End If

            ' อ่านเวลาของไฟล์
            Dim fileInfo As New FileInfo(filePath)
            Dim fileLastModified As DateTime = fileInfo.LastWriteTime

            ' แปลง config string เป็น TimeSpan
            Dim periodTimeSpan As TimeSpan = ParsePeriodConfig(periodConfig)

            ' คำนวณเวลาที่จะหมดอายุ
            Dim expirationDate As DateTime = fileLastModified.Add(periodTimeSpan)

            ' เปรียบเทียบกับเวลาปัจจุบัน
            Dim now As DateTime = DateTime.Now

            ' ถ้าเวลาปัจจุบัน มากกว่า หรือ เท่ากับ เวลาหมดอายุ = เกินเวลาแล้ว
            Return DateTime.Compare(now, expirationDate) >= 0

        Catch ex As Exception
            ' ถ้า error ให้ถือว่าเกินเวลา (เพื่อความปลอดภัย)
            Console.WriteLine("Error checking calibration: " & ex.Message)
            Return True
        End Try
    End Function

    Private Function ParsePeriodConfig(config As String) As TimeSpan
        Try
            ' ลบช่องว่างและ comment ออก
            Dim cleanConfig As String = config

            ' แยก number และ unit
            Dim number As String = ""
            Dim unit As String = ""

            For Each c As Char In cleanConfig
                If Char.IsDigit(c) Then
                    number &= c
                Else
                    unit &= c
                End If
            Next

            If String.IsNullOrEmpty(number) Then
                Throw New ArgumentException("Invalid period format: no number found")
            End If

            Dim value As Integer = Integer.Parse(number)

            ' แปลงตาม unit
            Select Case unit.Trim()
                Case "D" ' Days
                    Return TimeSpan.FromDays(value)

                Case "M" ' Months (ประมาณ 30 วัน)
                    Return TimeSpan.FromDays(value * 30)

                Case "HR", "H" ' Hours
                    Return TimeSpan.FromHours(value)

                Case "Min", "m" ' Hours
                    Return TimeSpan.FromMinutes(value)

                Case Else
                    Throw New ArgumentException("Unknown time unit: " & unit)
            End Select

        Catch ex As Exception
            ' ถ้า parse ไม่ได้ ให้ใช้ค่า default 1 วัน
            Console.WriteLine("Error parsing period config: " & ex.Message)
            Return TimeSpan.FromDays(1)
        End Try
    End Function
#End Region

End Module
