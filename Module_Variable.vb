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
Imports System.Net.Mime.MediaTypeNames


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
    Public _mainLogger As Logger

    Public Class_Arduino As Class_Arduino_Comport

    Public Class_System_Source_2612B As New Class_Equipments.Class_System_Source_KEITHLEY_2612B
    Public s2612B_Info = "Class_System_Source_2612B"
    Public Class_Power_Supply_UNIT As New Class_Equipments.Class_Power_Supply_UDP3303C
    Public sUnit_Info = "Class_Power_Supply_UNIT"
    Public Class_Power_Supply_ODP8354 As New Class_Power_Supply_OWON_ODP8354.OWON_ODP8354
    Public sPS_ODP8354 = "Class_Power_Supply_ODP8354"
    Public Class_tools_T As New Class_Tools_TNT.Class_Tools()
    Public PFS4 As Class_PFS.Class_PFS4 = New Class_PFS.Class_PFS4()

    Public xClass_Security As New Class_Security.Class_security()

    Public Const CFGFILE As String = "config.ini" 'Station configuration file name in application directory
    Public gFile_ini_Name As String = Windows.Forms.Application.StartupPath & "\" & "Config\" & CFGFILE
    Public Class_InI As New Class_Ini_File_Process.Class_Ini_File_Process()

    Public iRelay_TimeOut_Limit As Long = 1000
    Public iRelay_Wait_Data_Limit As Long = 300
    Public iRelay_Wait_For_Next_Set As Long = 500

    Public rowNameToIndexMap As New Dictionary(Of String, Integer)
    Public indexToRowNameMap As New Dictionary(Of Integer, String)


    Public Const CnsNaN As Integer = -100000000
    Public Const CnsNaNString As String = "NA"
    Public _trimChars As Byte() = {8}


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

    Public Structure Comport_Config
        Public Com As String
        Public BaudRate As Integer
        Public Databit As Integer
        Public Stopbit As Integer
        Public _Parity As String
    End Structure
    Public WTM_COM As New Comport_Config
    Public Arduino_COM As New Comport_Config
    Public PS_ODP8354_COM As New Comport_Config


    Public Main_Section As String = "Test Profile Parameter"




    ' แมประหว่างบิต/ช่องรีเลย์ ↔ สวิตช์ ↔ ชื่อฝั่ง OFF/ON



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
        Public Property SPara As String  ' S21, S11, etc.
        Public Property FreqGHz As Double  ' Frequency in GHz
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
        Public Const RI As String = "RI" ' Real / Imaginary
        Public Const MA As String = "MA" ' Magnitude / Angle
        Public Const DB As String = "DB" ' LogMag / Degrees
    End Structure

    Public Structure VNA_File_Tap
        Public Const Formatted As String = "Formatted"
        Public Const Corrected As String = "Corrected"
    End Structure

    Public Class BiasConfig
        ' VGG Initial
        Public Property VGG_Initial As Double

        ' Channel A
        Public Property A_VDD_V As Double
        Public Property A_VDD_I As Double
        Public Property A_VDD_Delay As Integer
        Public Property A_VDD_Tolerance As Double
        Public Property A_IDQ_Target As Double
        Public Property A_IDQ_Tolerance As Double
        Public Property A_VGG_Start As Double
        Public Property A_VGG_Stop As Double
        Public Property A_VGG_Current As Double
        Public Property A_VGG_Delay As Integer

        ' Channel B
        Public Property B_VDD_V As Double
        Public Property B_VDD_I As Double
        Public Property B_VDD_Delay As Integer
        Public Property B_VDD_Tolerance As Double
        Public Property B_IDQ_Target As Double
        Public Property B_IDQ_Tolerance As Double
        Public Property B_VGG_Start As Double
        Public Property B_VGG_Stop As Double
        Public Property B_VGG_Current As Double
        Public Property B_VGG_Delay As Integer

        ' Step configuration
        Public Property StepMin As Double = 0.001
        Public Property StepMax As Double = 0.1
        Public Property SettlingTime As Integer = 500
    End Class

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

    Public Function Class_VNA_OPEN(_mainlogger As Logger) As Boolean
        Dim bResult_Sub As Boolean = True
        If (Class_VNA.Connected = True) Then Return True

        Try
            Class_VNA.Set_TimeOut(5000)

            Class_VNA.Connect(sVNA_VISA_hislip)
            If (Class_VNA.Error = True) Then
                _mainlogger.AddLine($"{sVNA_Info} : VNA ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG.Trim())
                bResult_Sub = False
            Else
                Class_VNA_Get_Information(_mainlogger)

            End If
        Catch ex As Exception
            _mainlogger.AddLine($"{sVNA_Info} : VNA ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG.Trim())
            bResult_Sub = False
        End Try

        Return bResult_Sub
    End Function

    Public Function Class_VNA_Get_Information(ByVal _mainlogger As Logger) As Boolean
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

                _mainlogger.AddLine(sVNA_Info)

            Else
                _mainlogger.AddLine($"{sVNA_Info} : VNA " & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG.Trim())
                bResult_Sub = False
            End If

        Catch ex As Exception
            _mainlogger.AddLine($"{sVNA_Info} : VNA " & "ERROR -53100 : " & ex.ToString())
            bResult_Sub = False
        End Try


        Return bResult_Sub
    End Function


    Public Function Class_VNA_Execute(cmd As String, Optional _logging As Logger = Nothing) As Boolean
        Dim bResult As Boolean = True
        If Class_VNA.Connected = False Then Return False

        ' ใช้ _logging ถ้ามี ถ้าไม่มีใช้ _mainlogger
        Dim logger As Logger = If(_logging IsNot Nothing, _logging, _mainLogger)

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


    Public Function Class_VNA_Write(cmd As String,
                                Optional _logging As Logger = Nothing,
                                Optional idelay As Integer = 0,
                                Optional waitOpc As Boolean = False) As Boolean
        Dim bResult As Boolean = True
        If Class_VNA.Connected = False Then Return False

        Dim logger As Logger = If(_logging IsNot Nothing, _logging, _mainLogger)

        Try
            ' ส่ง command
            Class_VNA.WriteLine(cmd)
            logger.AddLine($"{sVNA_Info}: Write : {cmd}")
            If Class_VNA.Error Then
                logger.AddLine($"{sVNA_Info} : Write Error - {Class_VNA.Error_Code} : {Class_VNA.Error_MSG}")
                Return False
            End If

            ' หน่วงเวลาถ้ากำหนด
            If idelay > 0 Then
                Delay_mSec(idelay)
            End If

            ' รอ OPC เฉพาะคำสั่งที่ต้องการ (เช่น GUID:ACQ)
            If waitOpc Then
                Dim opcResult As String = ""
                If Not Class_VNA_Query("*OPC?", opcResult, logger) Then
                    logger.AddLine($"{sVNA_Info} : Query *OPC? failed.")
                    Return False
                End If
                logger.AddLine($"{sVNA_Info} : OPC Result : {opcResult.Trim()}")
                If opcResult.Trim() <> "+1" Then
                    logger.AddLine($"{sVNA_Info} : OPC Result : {opcResult.Trim()}")
                    logger.AddLine($"{sVNA_Info} : OPC not completed.")
                    Return False
                End If
            End If

            ' เช็ค error หลังจาก command เสร็จ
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

        Dim logger As Logger = If(_logging IsNot Nothing, _logging, _mainLogger)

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
        Dim logger As Logger = If(_logging IsNot Nothing, _logging, _mainLogger)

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

        Dim logger As Logger = If(_logging IsNot Nothing, _logging, _mainLogger)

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
                _mainLogger.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
                bResult = False
            End If

        Catch ex As Exception
            _mainLogger.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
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
                _mainLogger.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
                bResult = False
            End If

        Catch ex As Exception
            _mainLogger.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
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
                _mainLogger.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
                bResult = False
            End If

        Catch ex As Exception
            _mainLogger.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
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
                _mainLogger.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
                bResult = False
            End If

        Catch ex As Exception
            _mainLogger.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
            bResult = False
        End Try
        Return bResult
    End Function

    Public Function Class_VNA_Export_Cal_Set(ByRef sFileName As String) As Boolean
        Dim bResult = True
        If (Class_VNA.Connected = False) Then Return False
        Try
            bResult = Class_VNA_Write($"MMEM:STOR '{sFileName}'")
            If (Class_VNA.Error = True) Then
                _mainLogger.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
                bResult = False
            End If

        Catch ex As Exception
            _mainLogger.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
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
                _mainLogger.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
                bResult = False
            End If

        Catch ex As Exception
            _mainLogger.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
            bResult = False
        End Try
        Return bResult
    End Function

    Public Function Class_VNA_Set_Mag_Offset(ByVal MagOffset As String, ByVal index As Integer, ByVal sMeasure_Name As String, Optional sWindow As String = "1") As Boolean
        Dim bResult = True
        If (Class_VNA.Connected = False) Then Return False
        Dim sState = ""

        Try
            bResult = Class_VNA_Write($":CALC{sWindow}:PAR:SEL {sMeasure_Name}")
            bResult = Class_VNA_Write($":CALC:MEAS{index}:OFFS:MAGN {MagOffset.Trim()}")
            If (Class_VNA.Error = True) Then
                _mainLogger.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
                bResult = False
            End If

        Catch ex As Exception
            _mainLogger.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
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
                _mainLogger.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
                bResult = False
            End If

        Catch ex As Exception
            _mainLogger.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
            bResult = False
        End Try
        Return bResult
    End Function

    Public Function Class_VNA_Get_Marker_X(ByVal Mark_Index As String, ByVal sMeasure_Name As String,
                                      ByRef result As String, Optional sWindow As String = "1",
                                      Optional _logging As Logger = Nothing) As Boolean
        If Class_VNA.Connected = False Then Return False
        Dim logger As Logger = If(_logging IsNot Nothing, _logging, _mainLogger)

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
        Dim logger As Logger = If(_logging IsNot Nothing, _logging, _mainLogger)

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
                _mainLogger.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " :  " & Class_VNA.Error_MSG)
                bResult = False
            End If

        Catch ex As Exception
            _mainLogger.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & "" & Class_VNA.Error_MSG)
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
                _mainLogger.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " :  " & Class_VNA.Error_MSG)
                bResult = False
            End If
        Catch ex As Exception
            _mainLogger.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & "" & Class_VNA.Error_MSG)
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
                _mainLogger.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
                bResult = False
            End If
            bResult = Class_VNA_Write($"DISP:WIND{sWindow}:TRAC{iTrace}:FEED '{sMeas_Name}'")
            If (Class_VNA.Error = True) Then
                _mainLogger.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
                bResult = False
            End If
        Catch ex As Exception
            _mainLogger.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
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
                _mainLogger.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
                bResult = False
            End If
            bResult = Class_VNA_Write($"DISP:MEAS{sMeas_index}:FEED {sWindow}")
            If (Class_VNA.Error = True) Then
                _mainLogger.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
                bResult = False
            End If
        Catch ex As Exception
            _mainLogger.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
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
                _mainLogger.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
                bResult = False
            End If

        Catch ex As Exception
            _mainLogger.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
            bResult = False
        End Try
        Return bResult
    End Function

    Public Function Class_VNA_Trigger(ByVal sTrigger As String, Optional sWindow As String = "1", Optional waitOpc As Boolean = False) As Boolean
        Dim bResult = True
        If (Class_VNA.Connected = False) Then Return False
        Try
            bResult = Class_VNA_Write($"SENS{sWindow}:SWE:MODE {sTrigger}",,, waitOpc)
            If (Class_VNA.Error = True) Then
                _mainLogger.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
                bResult = False
            End If

        Catch ex As Exception
            _mainLogger.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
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
                _mainLogger.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
                bResult = False
            End If
        Catch ex As Exception
            _mainLogger.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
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
                _mainLogger.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
                bResult = False
            End If
        Catch ex As Exception
            _mainLogger.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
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
                _mainLogger.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
                bResult = False
            End If
        Catch ex As Exception
            _mainLogger.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
            bResult = False
        End Try
        Return bResult
    End Function

    Public Function Class_VNA_CSET_DELETE_CAL_BY_NAME(cal_name As String) As Boolean
        Dim bResult = True


        If (Class_VNA.Connected = False) Then Return False
        Try
            bResult = Class_VNA_Write($"CSET:DEL ""{cal_name}""")
            If (Class_VNA.Error = True) Then
                _mainLogger.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
                bResult = False
            End If
        Catch ex As Exception
            _mainLogger.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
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
                _mainLogger.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
                bResult = False
            End If
        Catch ex As Exception
            _mainLogger.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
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
                _mainLogger.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
                bResult = False
            Else
            End If
        Catch ex As Exception
            _mainLogger.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
            bResult = False
        End Try
        Return bResult
    End Function

    Public Function Class_VNA_RF_ON_OFF(bEnable As Boolean) As Boolean

        Dim bON As String = "OFF"
        If bEnable Then
            bON = "ON"
        End If
        Dim bResult = True
        If (Class_VNA.Connected = False) Then Return False
        Try
            bResult = Class_VNA_Write($"OUTP {bON}",, True)
            If (Class_VNA.Error = True) Then
                _mainLogger.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
                bResult = False
            Else
            End If
        Catch ex As Exception
            _mainLogger.AddLine($"{sVNA_Info} : VNA " & vbNewLine & "ERROR " & Class_VNA.Error_Code.ToString() & " : " & Class_VNA.Error_MSG)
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
        Dim logger As Logger = If(_logging IsNot Nothing, _logging, _mainLogger)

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
    Public Function Class_System_Source_2612B_System_Source_Open(ByVal _mainlogger As Logger) As Boolean
        Dim bResult_Sub As Boolean = True
        If (Class_System_Source_2612B.Connected = True) Then Return True

        Try

            Class_System_Source_2612B.Connect("GPIB0", Val(Class_System_Source_2612B.GPIB_DeviceName), "INSTR", Class_System_Source_2612B.GPIB_Protocal)

            If (Class_System_Source_2612B.Error = True) Then
                _mainlogger.AddLine($"{s2612B_Info} : System SOURCE 2612B ERROR " & Class_System_Source_2612B.Error_Code.ToString() & " : " & Class_System_Source_2612B.Error_MSG)
                bResult_Sub = False
            Else
                Class_System_Source_2612B__Get_Information(_mainlogger)
                Class_System_Source_2612B.Command_CLS()

            End If
        Catch ex As Exception
            _mainlogger.AddLine($"{s2612B_Info} : System SOURCE 2612B ERROR " & Class_System_Source_2612B.Error_Code.ToString() & " : " & Class_System_Source_2612B.Error_MSG)
            bResult_Sub = False
        End Try

        Class_System_Source_2612B.Command_Set_Local()

        Return bResult_Sub
    End Function

    Public Function Class_System_Source_2612B__Get_Information(ByVal _mainlogger As Logger) As Boolean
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

                _mainlogger.AddLine(s2612B_Info)

            Else
                _mainlogger.AddLine($"{s2612B_Info} : System SOURCE 2612B " & vbNewLine & "ERROR " & Class_System_Source_2612B.Error_Code.ToString() & " : " & Class_System_Source_2612B.Error_MSG)
                bResult_Sub = False
            End If

        Catch ex As Exception
            _mainlogger.AddLine($"{s2612B_Info} : System SOURCE 2612B ERROR -53100 : " & ex.ToString())
            bResult_Sub = False
        End Try

        Return bResult_Sub
    End Function

    Function Set_Source_Supply(ByVal sChannel As String,
                           ByVal dVotlage As Double, ByVal dSetVoltagelimit As Double, ByVal dCurrent As Double, ByVal dSetCurrentLimit As Double,
                           ByVal MeasMode As String, ByVal _mainlogger As Logger) As Boolean
        Dim bResult As Boolean = False

        ' System_Source


        ' Set SMU Voltage Source
        If (Class_System_Source_2612B.Command_Set_SMU_Mode(sChannel, True) = False) Then
            _mainlogger.AddLine($"{s2612B_Info} : Source_Meter 2612B Command_Set_SMU_Mode Error Code =" & Class_System_Source_2612B.Error_Code.ToString() &
                                        ", Error Message = " & Class_System_Source_2612B.Error_MSG)

            Return bResult
        End If

        ' Set SMU Voltage and Current 
        If (Class_System_Source_2612B.Command_Set_Volt_Current_Limit(sChannel, dVotlage, dSetVoltagelimit, dCurrent, dSetCurrentLimit) = False) Then
            _mainlogger.AddLine($"{s2612B_Info} : Source_Meter 2612B Command_Set_Volt_Current_Limit Error Code =" & Class_System_Source_2612B.Error_Code.ToString() &
                                        ", Error Message = " & Class_System_Source_2612B.Error_MSG)

            Return bResult
        End If

        If (Class_System_Source_2612B.Command_Auto_Rang(sChannel, True) = False) Then
            _mainlogger.AddLine($"{s2612B_Info} : Source_Meter 2612B Command_Auto_Rang Error Code =" & Class_System_Source_2612B.Error_Code.ToString() &
                                        ", Error Message = " & Class_System_Source_2612B.Error_MSG)

            Return bResult
        End If

        'Source_Meter_2612B.Command_Display_Show_Limit("A")
        ' Set Display Measurement Current
        If (Class_System_Source_2612B.Command_Display_Measurement(sChannel, "I") = False) Then
            _mainlogger.AddLine($"{s2612B_Info} : Source_Meter 2612B Command_Display_Measurement Error Code =" & Class_System_Source_2612B.Error_Code.ToString() &
                                        ", Error Message = " & Class_System_Source_2612B.Error_MSG)

            Return bResult
        End If

        bResult = True

        Return bResult
    End Function

    Public Function EnableSourceMeter(channel As String, enable As Boolean, _logging As Logger) As Boolean
        Try
            If Not Class_System_Source_2612B.Command_Output_Enable_Disable(channel, enable) Then
                _logging.Info($"Source Meter {channel} output {If(enable, "enable", "disable")} failed: {Class_System_Source_2612B.Error_MSG}")
                Return False
            End If
            Return True
        Catch ex As Exception
            _logging.Error($"EnableSourceMeter_{channel}", ex)
            Return False
        End Try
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

        Dim Logger As Logger = If(_logging IsNot Nothing, _logging, _mainLogger)

        Try
            ' ตรวจสอบว่า channel ถูกต้อง (A หรือ B)
            If channel.ToUpper() <> "A" And channel.ToUpper() <> "B" Then
                Logger.AddLine($"{s2612B_Info}: Invalid channel. Use 'A' or 'B'")
                Return False
            End If

            ' สร้างคำสั่งตามช่องที่เลือก
            Dim cmd As String = $"print(smu{channel.ToLower()}.source.output)"
            Dim sResult As String = ""

            ' ส่งคำสั่ง query
            Logger.AddLine($"{s2612B_Info}: Checking output status for channel {channel.ToUpper()}")
            bResult = Class_System_Source_2612B_Query(cmd, sResult, Logger)

            If bResult Then
                ' แปลงผลลัพธ์เป็น boolean
                sResult = sResult.Trim()

                If sResult = "1" Or sResult.ToUpper() = "1.0" Then
                    isOutputOn = True
                    Logger.AddLine($"{s2612B_Info}: Channel {channel.ToUpper()} output is ON")
                ElseIf sResult = "0" Or sResult.ToUpper() = "0.0" Then
                    isOutputOn = False
                    Logger.AddLine($"{s2612B_Info}: Channel {channel.ToUpper()} output is OFF")
                Else
                    Logger.AddLine($"{s2612B_Info}: Unexpected response: {sResult}")
                    bResult = False
                End If
            End If

        Catch ex As Exception
            Logger.AddLine($"{s2612B_Info}: GetOutputStatus Exception : {ex.Message}")
            bResult = False
        End Try

        Return bResult
    End Function


    Public Function Class_System_Source_2612B_Execute(cmd As String, Optional _logging As Logger = Nothing) As Boolean
        Dim bResult As Boolean = True
        If Class_System_Source_2612B.Connected = False Then Return False

        ' ใช้ _logging ถ้ามี ถ้าไม่มีใช้ _mainlogger
        Dim logger As Logger = If(_logging IsNot Nothing, _logging, _mainLogger)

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

        Dim logger As Logger = If(_logging IsNot Nothing, _logging, _mainLogger)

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

        Dim logger As Logger = If(_logging IsNot Nothing, _logging, _mainLogger)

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

        Dim logger As Logger = If(_logging IsNot Nothing, _logging, _mainLogger)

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

        Dim logger As Logger = If(_logging IsNot Nothing, _logging, _mainLogger)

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

        Dim logger As Logger = If(_logging IsNot Nothing, _logging, _mainLogger)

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

        Dim logger As Logger = If(_logging IsNot Nothing, _logging, _mainLogger)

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

    Public Function Class_Power_Supply_UNIT_Open(ByVal _mainlogger As Logger) As Boolean
        Dim bResult_Sub As Boolean = True
        If (Class_Power_Supply_UNIT.Connected = True) Then Return True

        Try
            Class_Power_Supply_UNIT.Connect(Class_Power_Supply_UNIT.GPIB_DeviceName)

            If (Class_Power_Supply_UNIT.Error = True) Then
                _mainlogger.AddLine($"{sUnit_Info} : Power Supply UNIT " & vbNewLine & "ERROR " & Class_Power_Supply_UNIT.Error_Code.ToString() & " : " & Class_Power_Supply_UNIT.Error_MSG & System.Environment.NewLine)
                bResult_Sub = False
            Else
                Class_Power_Supply_UNIT_Get_Information(_mainlogger)



            End If
        Catch ex As Exception
            _mainlogger.AddLine($"{sUnit_Info} : Power Supply UNIT " & vbNewLine & "ERROR " & Class_Power_Supply_UNIT.Error_Code.ToString() & " : " & Class_Power_Supply_UNIT.Error_MSG & System.Environment.NewLine)
            bResult_Sub = False
        End Try

        Return bResult_Sub
    End Function

    Public Function Class_Power_Supply_UNIT_Get_Information(ByVal _mainlogger As Logger) As Boolean
        Dim bResult_Sub As Boolean = True
        If (Class_Power_Supply_UNIT.Connected = False) Then Return False

        Dim strResultTemp As String = ""
        Try
            If (Class_Power_Supply_UNIT.Connected = True) Then

                sUnit_Info = Class_Power_Supply_UNIT.Command_IDN().Trim()
                strResultTemp = sUnit_Info
                strResultTemp = strResultTemp & "Manufacturer = " & Class_Power_Supply_UNIT.Manufacturer & System.Environment.NewLine
                strResultTemp = strResultTemp & "MODEL  = " & Class_Power_Supply_UNIT.MODEL & System.Environment.NewLine
                strResultTemp = strResultTemp & "SN     = " & Class_Power_Supply_UNIT.SN

                _mainlogger.AddLine($"{sUnit_Info}")

            Else
                _mainlogger.AddLine($"{sUnit_Info} : Power Supply UNIT " & "ERROR " & Class_Power_Supply_UNIT.Error_Code.ToString() & " : " & Class_Power_Supply_UNIT.Error_MSG)
                bResult_Sub = False
            End If

        Catch ex As Exception
            _mainlogger.AddLine($"{sUnit_Info} : Power Supply UNIT " & "ERROR -53100 : " & ex.ToString())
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
    ' ─────────────────────────────────────────────────────────
    ' Core: Parse & Apply
    ' ─────────────────────────────────────────────────────────

    Public Function ParseRelayString(stateStr As String) As List(Of (Index As Integer, Value As Boolean))
        Dim result As New List(Of (Integer, Boolean))
        If String.IsNullOrWhiteSpace(stateStr) Then Return result

        For Each token In stateStr.Split(","c)
            token = token.Trim()
            If String.IsNullOrEmpty(token) Then Continue For

            If token.Contains(":") Then
                ' Format A: RELAY5:ON
                Dim parts = token.Split(":"c)
                Dim idx As Integer
                If Integer.TryParse(parts(0).Replace("RELAY", "").Trim(), idx) Then
                    result.Add((idx, parts(1).Trim().Equals("ON", StringComparison.OrdinalIgnoreCase)))
                End If
            Else
                ' Format B: RELAY3 → ON
                Dim idx As Integer
                If Integer.TryParse(token.Replace("RELAY", "").Trim(), idx) Then
                    result.Add((idx, True))
                End If
            End If
        Next
        Return result
    End Function

    Public Function SetRelayState(stateStr As String,
                               turnOn As Boolean,
                               arduino As Class_Arduino_Comport,
                               logger As Logger) As Boolean
        If String.IsNullOrWhiteSpace(stateStr) Then Return True

        Dim relays = ParseRelayString(stateStr)
        If relays.Count = 0 Then
            logger.Warning($"SetRelayState: No valid relay in '{stateStr}'")
            Return False
        End If

        logger.Info($"SetRelayState [{If(turnOn, "ON", "OFF")}]: {stateStr}")
        For Each r In relays
            logger.Info($"RELAY{r.Index} → {If(turnOn, "ON", "OFF")}")
            If Not arduino.RelayWrite(r.Index, turnOn) Then
                logger.Error($"Failed to set RELAY{r.Index}")
                Return False
            End If
        Next
        Return True
    End Function

    Public Function ApplyRelayState(stateStr As String,
                                    arduino As Class_Arduino_Comport,
                                    logger As Logger) As Boolean
        If String.IsNullOrWhiteSpace(stateStr) Then Return True

        Dim relays = ParseRelayString(stateStr)
        If relays.Count = 0 Then
            logger.Warning($"ApplyRelayState: No valid relay in '{stateStr}'")
            Return False
        End If

        logger.Info($"Applying relay: {stateStr}")
        For Each r In relays
            logger.Info($"RELAY{r.Index} → {If(r.Value, "ON", "OFF")}")
            If Not arduino.RelayWrite(r.Index, r.Value) Then
                logger.Error($"Failed to set RELAY{r.Index}")
                Return False
            End If
        Next
        Return True
    End Function

    Public Function ClearRelayState(stateStr As String,
                                    arduino As Class_Arduino_Comport,
                                    logger As Logger) As Boolean
        If String.IsNullOrWhiteSpace(stateStr) Then Return True

        Dim relays = ParseRelayString(stateStr)
        logger.Info($"Clearing relay: {stateStr}")
        For Each r In relays
            logger.Info($"RELAY{r.Index} → OFF (force clear)")
            If Not arduino.RelayWrite(r.Index, False) Then
                logger.Error($"Failed to clear RELAY{r.Index}")
                Return False
            End If
        Next
        Return True
    End Function

    ' ─────────────────────────────────────────────────────────
    ' Global Section
    ' ─────────────────────────────────────────────────────────



    Public Function Relay_ApplyVNAState(arduino As Class_Arduino_Comport,
                                        logger As Logger) As Boolean
        Return ApplyFromIni(Main_Section, "VNA_STATE_Relay", arduino, logger)
    End Function

    Public Function Relay_ApplyPort2PMState(arduino As Class_Arduino_Comport,
                                            logger As Logger) As Boolean
        Return ApplyFromIni(Main_Section, "PORT2_PM_STATE_Relay", arduino, logger)
    End Function

    Public Function Relay_ApplyCouplerPMState(arduino As Class_Arduino_Comport,
                                              logger As Logger) As Boolean
        Return ApplyFromIni(Main_Section, "COUPLER_PM_STATE_Relay", arduino, logger)
    End Function

    Public Function Relay_ApplyFanOn(arduino As Class_Arduino_Comport,
                                     logger As Logger) As Boolean
        Return ApplyFromIni(Main_Section, "PS_FAN_Relay", arduino, logger)
    End Function

    Public Function Relay_ApplyFanOff(arduino As Class_Arduino_Comport,
                                      logger As Logger) As Boolean
        Dim stateStr = Class_InI.ReadCfgFile(Main_Section, "PS_FAN_Relay")
        Return ClearRelayState(stateStr, arduino, logger)
    End Function

    ' ─────────────────────────────────────────────────────────
    ' Product Section
    ' ─────────────────────────────────────────────────────────

    Public Function Relay_ApplyWTM(partNumber As String,
                                   arduino As Class_Arduino_Comport,
                                   logger As Logger) As Boolean
        Return ApplyFromIni(ProductSection(partNumber), "WTM_Relay", arduino, logger)
    End Function

    Public Function Relay_ApplyWTMPS(partNumber As String,
                                     arduino As Class_Arduino_Comport,
                                     logger As Logger) As Boolean
        Return ApplyFromIni(ProductSection(partNumber), "WTM_PS_Relay", arduino, logger)
    End Function

    Public Function Relay_ClearWTM(partNumber As String,
                                   arduino As Class_Arduino_Comport,
                                   logger As Logger) As Boolean
        Dim stateStr = Class_InI.ReadCfgFile(ProductSection(partNumber), "WTM_Relay")
        Return ClearRelayState(stateStr, arduino, logger)
    End Function

    Public Function Relay_ClearWTMPS(partNumber As String,
                                     arduino As Class_Arduino_Comport,
                                     logger As Logger) As Boolean
        Dim stateStr = Class_InI.ReadCfgFile(ProductSection(partNumber), "WTM_PS_Relay")
        Return ClearRelayState(stateStr, arduino, logger)
    End Function

    ' ─────────────────────────────────────────────────────────
    ' Composite
    ' ─────────────────────────────────────────────────────────

    Public Function Relay_ApplyWTMSetup(partNumber As String,
                                        arduino As Class_Arduino_Comport,
                                        logger As Logger) As Boolean
        logger.Info($"[Relay] WTM Setup: {partNumber}")
        Return Relay_ApplyWTM(partNumber, arduino, logger) AndAlso
               Relay_ApplyWTMPS(partNumber, arduino, logger)
    End Function

    Public Function Relay_ClearWTMSetup(partNumber As String,
                                        arduino As Class_Arduino_Comport,
                                        logger As Logger) As Boolean
        logger.Info($"[Relay] WTM Clear: {partNumber}")
        Return Relay_ClearWTM(partNumber, arduino, logger) AndAlso
               Relay_ClearWTMPS(partNumber, arduino, logger)
    End Function

    Public Function Relay_AllOff(arduino As Class_Arduino_Comport,
                                 logger As Logger) As Boolean
        logger.Info("[Relay] ALL OFF — Safe state")
        Return arduino.RelayAllClear()
    End Function

    Public Sub Relay_LogAllStates(arduino As Class_Arduino_Comport,
                                  logger As Logger)
        Dim result = arduino.RelayReadBinaryAsDict()
        If result Is Nothing Then
            logger.Warning("[Relay] Failed to read relay states")
            Return
        End If

        logger.Info("[Relay] Current state:")
        For Each kv In result.OrderBy(Function(x) x.Key)
            logger.Info($"RELAY{kv.Key} = {If(kv.Value, "ON", "OFF")}")
        Next
    End Sub

    ' ─────────────────────────────────────────────────────────
    ' Private Helpers
    ' ─────────────────────────────────────────────────────────

    Private Function ApplyFromIni(section As String, key As String,
                                  arduino As Class_Arduino_Comport,
                                  logger As Logger) As Boolean
        ' ✅ ใช้ Class_InI.ReadCfgFile แทน ini.Read
        Dim stateStr = Class_InI.ReadCfgFile(section, key)
        If String.IsNullOrWhiteSpace(stateStr) Then
            logger.Warning($"[Relay] Key '{key}' not found in [{section}]")
            Return False
        End If
        Return ApplyRelayState(stateStr, arduino, logger)
    End Function

    Private Function ProductSection(partNumber As String) As String
        Return $"Test Profile Parameter {partNumber}"
    End Function
#End Region

#Region "BOONTON"
    Public Function ReadStableCWArray(vi As Integer, channel As String, tolerance As Double, measurementCount As Integer, ByRef peakAverageOut As Single, ByRef papr As Double, Optional _mainlogger_Boonton As Logger = Nothing) As Boolean


        Dim stable As Boolean = False
        Dim measurements As New List(Of Single)
        Dim iTimeout As Integer = 1
        peakAverageOut = 0 ' ค่าเริ่มต้น
        papr = 0
        If _mainlogger_Boonton Is Nothing Then
            _mainlogger_Boonton = _mainLogger
        End If

        Try
            Do
                measurements.Clear()
                For i As Integer = 1 To measurementCount
                    _mainlogger_Boonton.AddLine($"Reading CW array for {channel}")

                    Dim peakAverage As Single = 0
                    Dim peakAverageValid As PwrSnsrCondCodeEnum
                    Dim peakMax As Single = 0
                    Dim peakMaxValid As PwrSnsrCondCodeEnum
                    Dim peakMin As Single = 0
                    Dim peakMinValid As PwrSnsrCondCodeEnum
                    Dim peakToAvgRatio As Single = 0
                    Dim peakToAvgRatioValid As PwrSnsrCondCodeEnum

                    Dim ret = BoontonRTP5000.PwrSnsr_SetCapture(vi, channel, 0)

                    BoontonRTP5000.CheckResultCode(ret, "PwrSnsr_SetCapture Off")

                    Delay_mSec(500)

                    ret = BoontonRTP5000.PwrSnsr_SetCapture(vi, channel, 1)

                    BoontonRTP5000.CheckResultCode(ret, "PwrSnsr_SetCapture On")

                    Delay_mSec(500)

                    ret = BoontonRTP5000.PwrSnsr_ReadCWArray(vi, channel,
                    peakAverage, peakAverageValid,
                    peakMax, peakMaxValid,
                    peakMin, peakMinValid,
                    peakToAvgRatio, peakToAvgRatioValid)

                    BoontonRTP5000.CheckResultCode(ret, "PwrSnsr_ReadCWArray")

                    _mainlogger_Boonton.AddLine(
                    $"Read CW array for {channel}: " &
                    $"CWArray(peak_average={peakAverage}, peak_average_valid='{peakAverageValid}', " &
                    $"peak_max={peakMax}, peak_max_valid='{peakMaxValid}', " &
                    $"peak_min={peakMin}, peak_min_valid='{peakMinValid}', " &
                    $"peak_to_avg_ratio={peakToAvgRatio}, peak_to_avg_ratio_valid='{peakToAvgRatioValid}')")

                    measurements.Add(peakAverage)

                    _mainlogger_Boonton.AddLine($"Read current value: {peakAverage}")

                    Dim listStr As String = "[" & String.Join(", ", measurements) & "]"
                    _mainlogger_Boonton.AddLine($"List of computed real power measurement till now: {listStr}")

                    If i < measurementCount Then Threading.Thread.Sleep(1000)
                Next

                Dim maxVal As Single = measurements.Max()
                Dim minVal As Single = measurements.Min()

                _mainlogger_Boonton.AddLine($"Min last measurements: {minVal}, Max last measurements: {maxVal}")

                If measurementCount = 1 Then
                    stable = True
                    _mainlogger_Boonton.AddLine($"Only one measurement requested, consider it stable.")
                    Exit Do
                End If

                If (maxVal - minVal) <= tolerance Then
                    stable = True
                    _mainlogger_Boonton.AddLine($"Measurement stable within tolerance {tolerance}. Values: [{String.Join(", ", measurements)}]")
                Else
                    stable = False
                    _mainlogger_Boonton.AddLine($"Measurement NOT stable within tolerance {tolerance}. Values: [{String.Join(", ", measurements)}]. Reading again...")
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

                _mainlogger_Boonton.AddLine(
                $"Read CW array for {channel}: " &
                $"CWArray(peak_average={peakAverage}, peak_average_valid='{peakAverageValid}', " &
                $"peak_max={peakMax}, peak_max_valid='{peakMaxValid}', " &
                $"peak_min={peakMin}, peak_min_valid='{peakMinValid}', " &
                $"peak_to_avg_ratio={peakToAvgRatio}, peak_to_avg_ratio_valid='{peakToAvgRatioValid}')")

                ' ส่งค่ากลับผ่าน ByRef
                peakAverageOut = peakAverage
                papr = peakToAvgRatio
            End If

            Return stable

        Catch ex As Exception
            _mainlogger_Boonton.AddLine($"Error in ReadStableCWArray: {ex.Message}")
            peakAverageOut = 0
            Return False
        End Try
    End Function

    Public Function ReadStablePAPR(vi As Integer,
                               channel As String,
                               ByRef peakAverageOut As Single,
                               ByRef peakMaxOut As Single,
                               paprTarget As Single,
                               paprTolerance As Single,
                               ByRef paprOut As Single,
                               Optional logger As Logger = Nothing) As Boolean
        peakAverageOut = 0
        peakMaxOut = 0
        paprOut = 0

        If logger Is Nothing Then logger = _mainLogger

        Try
            Dim peakAverage As Single = 0, peakAverageValid As PwrSnsrCondCodeEnum
            Dim peakMax As Single = 0, peakMaxValid As PwrSnsrCondCodeEnum
            Dim peakMin As Single = 0, peakMinValid As PwrSnsrCondCodeEnum
            Dim peakToAvgRatio As Single = 0, peakToAvgRatioValid As PwrSnsrCondCodeEnum

            Delay_mSec(500)

            Dim ret = BoontonRTP5000.PwrSnsr_SetCapture(vi, channel, 0)

            BoontonRTP5000.CheckResultCode(ret, "PwrSnsr_SetCapture")

            Delay_mSec(500)

            ret = BoontonRTP5000.PwrSnsr_SetCapture(vi, channel, 1)

            BoontonRTP5000.CheckResultCode(ret, "PwrSnsr_SetCapture")

            ret = BoontonRTP5000.PwrSnsr_ReadCWArray(vi, channel,
            peakAverage, peakAverageValid,
            peakMax, peakMaxValid,
            peakMin, peakMinValid,
            peakToAvgRatio, peakToAvgRatioValid)
            BoontonRTP5000.CheckResultCode(ret, "PwrSnsr_ReadCWArray")

            logger.AddLine($"Boonton Read: avg={peakAverage:F3} dBm, max={peakMax:F3} dBm, papr={peakToAvgRatio:F3} dB")

            peakAverageOut = peakAverage
            peakMaxOut = peakMax
            paprOut = peakToAvgRatio

            If paprTolerance >= 999 Then
                logger.AddLine("Boonton PAPR: bypassed")
                Return True
            End If

            Dim paprDiff As Single = Math.Abs(peakToAvgRatio - paprTarget)
            logger.AddLine($"Boonton PAPR: measured={peakToAvgRatio:F3} dB, target={paprTarget:F3} dB, tolerance={paprTolerance:F3} dB, diff={paprDiff:F3} dB")

            If paprDiff <= paprTolerance Then
                logger.AddLine("Boonton PAPR: PASS")
                Return True
            Else
                logger.AddLine("Boonton PAPR: FAIL (outside tolerance)")
                Return False
            End If

        Catch ex As Exception
            logger.AddLine($"Boonton ReadStablePAPR Error: {ex.Message}")
            Throw
        End Try
    End Function


#End Region

#Region "Class_Power_Supply_ODP8354"
    Public Function Class_Power_Supply_ODP8354_Open(ByVal _mainlogger As Logger) As Boolean
        Dim bResult_Sub As Boolean = True
        If (Class_Power_Supply_ODP8354.Connected = True) Then Return True

        Class_Power_Supply_ODP8354.Data_Variables.Comport_ID = PS_ODP8354_COM.Com

        Try
            If Not Class_Power_Supply_ODP8354.MSComm_Open_Comm() Then
                _mainlogger.AddLine($"{sPS_ODP8354} :" & vbNewLine & "ERROR " & Class_Power_Supply_UNIT.Error_Code.ToString() & " : " & Class_Power_Supply_ODP8354.Data_Variables.Error_MSG)
                Throw New Exception("Cannot open COM port for Power Supply ODP8354.")
            Else
                If Not Class_Power_Supply_ODP8354_Get_Information(_mainlogger) Then
                    Throw New Exception("Cannot get information from Power Supply ODP8354.")
                End If
            End If
        Catch ex As Exception
            _mainlogger.AddLine($"{sPS_ODP8354} :" & vbNewLine & "ERROR " & Class_Power_Supply_ODP8354.Data_Variables.Error_Code.ToString() & " : " & Class_Power_Supply_ODP8354.Data_Variables.Error_MSG)
            bResult_Sub = False
        End Try

        Return bResult_Sub
    End Function

    Public Function Class_Power_Supply_ODP8354_APPLY(ByVal sCH As String, ByVal sVolt As String, ByVal sCurrent As String, ByVal _logging As Logger) As Boolean
        Dim bResult = True
        Dim logger As Logger = If(_logging IsNot Nothing, _logging, _mainLogger)
        If (Class_Power_Supply_ODP8354.Connected = False) Then Return False
        If Not sCH.Contains("CH") Then
            sCH = "CH" & sCH
        End If

        Try
            bResult = Class_Power_Supply_ODP8354_Execute($":APPLy {sCH},{sVolt},{sCurrent}", logger)
            If (Class_Power_Supply_ODP8354.Data_Variables.Error = True) Then
                logger.AddLine($"{sPS_ODP8354} :" & "ERROR " & Class_Power_Supply_ODP8354.Data_Variables.Error_Code.ToString() & " : " & Class_Power_Supply_ODP8354.Data_Variables.Error_MSG)
                bResult = False
            End If

        Catch ex As Exception
            logger.AddLine($"{sPS_ODP8354} :" & "ERROR " & Class_Power_Supply_ODP8354.Data_Variables.Error_Code.ToString() & " : " & Class_Power_Supply_ODP8354.Data_Variables.Error_MSG)
            bResult = False
        End Try
        Return bResult
    End Function

    Public Function Class_Power_Supply_ODP8354_Protection(ByVal sCH As String, ByVal sVolt As String, ByVal sCurrent As String, ByVal _logging As Logger) As Boolean
        Dim bResult = True
        Dim logger As Logger = If(_logging IsNot Nothing, _logging, _mainLogger)
        If (Class_Power_Supply_ODP8354.Connected = False) Then Return False
        If sCH.Contains("CH") Then
            sCH = sCH.Replace("CH", "")
        End If
        Dim bCmdOk As Boolean
        Try
            bCmdOk = Class_Power_Supply_ODP8354_Execute($"SOURce{sCH}:VOLTage:PROTection {sVolt}", logger)
            If (Class_Power_Supply_ODP8354.Data_Variables.Error = True) Then
                logger.AddLine($"{sPS_ODP8354} :" & "ERROR " & Class_Power_Supply_ODP8354.Data_Variables.Error_Code.ToString() & " : " & Class_Power_Supply_ODP8354.Data_Variables.Error_MSG)
                bResult = False
            End If

            bCmdOk = Class_Power_Supply_ODP8354_Execute($"SOURce{sCH}:CURRent:PROTection {sCurrent}", logger)
            If (Class_Power_Supply_ODP8354.Data_Variables.Error = True) Then
                logger.AddLine($"{sPS_ODP8354} :" & "ERROR " & Class_Power_Supply_ODP8354.Data_Variables.Error_Code.ToString() & " : " & Class_Power_Supply_ODP8354.Data_Variables.Error_MSG)
                bResult = False
            End If

        Catch ex As Exception
            logger.AddLine($"{sPS_ODP8354} :" & "ERROR " & Class_Power_Supply_ODP8354.Data_Variables.Error_Code.ToString() & " : " & Class_Power_Supply_ODP8354.Data_Variables.Error_MSG)
            bResult = False
        End Try
        Return bResult
    End Function

    Public Function Class_Power_Supply_ODP8354_Set_Output(ByVal sCH As String, ByVal bOn As Boolean, ByVal _logging As Logger) As Boolean
        Dim bResult = True
        Dim logger As Logger = If(_logging IsNot Nothing, _logging, _mainLogger)
        Dim sOn = ""
        If (Class_Power_Supply_ODP8354.Connected = False) Then Return False
        If bOn Then
            sOn = "1"
        Else
            sOn = "0"
        End If

        If sCH.Contains("CH") Then
            sCH = sCH.Replace("CH", "")
        End If

        Try
            bResult = Class_Power_Supply_ODP8354_Execute($"SOURce{sCH}:CHANnel:OUTPut {sOn}", logger)
            If (Class_Power_Supply_ODP8354.Data_Variables.Error = True) Then
                logger.AddLine($"{sPS_ODP8354} :" & "ERROR " & Class_Power_Supply_ODP8354.Data_Variables.Error_Code.ToString() & " : " & Class_Power_Supply_ODP8354.Data_Variables.Error_MSG)
                bResult = False
            End If

        Catch ex As Exception
            logger.AddLine($"{sPS_ODP8354} :" & "ERROR " & Class_Power_Supply_ODP8354.Data_Variables.Error_Code.ToString() & " : " & Class_Power_Supply_ODP8354.Data_Variables.Error_MSG)
            bResult = False
        End Try
        Return bResult
    End Function

    Public Function Class_Power_Supply_ODP8354_Set_Output_ALL(ByVal bOn As Boolean, ByVal _logging As Logger) As Boolean
        Dim bResult = True
        Dim logger As Logger = If(_logging IsNot Nothing, _logging, _mainLogger)
        Dim sOn = ""
        If (Class_Power_Supply_ODP8354.Connected = False) Then Return False
        If bOn Then
            sOn = "1"
        Else
            sOn = "0"
        End If


        Try
            bResult = Class_Power_Supply_ODP8354_Execute($"OUTPut {sOn}", logger)
            If (Class_Power_Supply_ODP8354.Data_Variables.Error = True) Then
                logger.AddLine($"{sPS_ODP8354} :" & "ERROR " & Class_Power_Supply_ODP8354.Data_Variables.Error_Code.ToString() & " : " & Class_Power_Supply_ODP8354.Data_Variables.Error_MSG)
                bResult = False
            End If

        Catch ex As Exception
            logger.AddLine($"{sPS_ODP8354} :" & "ERROR " & Class_Power_Supply_ODP8354.Data_Variables.Error_Code.ToString() & " : " & Class_Power_Supply_ODP8354.Data_Variables.Error_MSG)
            bResult = False
        End Try
        Return bResult
    End Function

    Public Function Class_Power_Supply_ODP8354_Measure_Channel_Volt(ByVal sCH As String, ByRef sVoltage As String, ByVal _logging As Logger) As Boolean
        Dim bResult = True
        Dim logger As Logger = If(_logging IsNot Nothing, _logging, _mainLogger)

        If (Class_Power_Supply_ODP8354.Connected = False) Then Return False


        If sCH.Contains("CH") Then
            sCH = sCH.Replace("CH", "")
        End If

        Try
            logger.Info($"{sPS_ODP8354} : Measuring Voltage on Channel {sCH}...")
            sVoltage = Class_Power_Supply_ODP8354.Command_Meas_Voltage_CH(sCH).Trim()
            If (Class_Power_Supply_ODP8354.Data_Variables.Error = True) Then
                logger.AddLine($"{sPS_ODP8354} :" & "ERROR " & Class_Power_Supply_ODP8354.Data_Variables.Error_Code.ToString() & " : " & Class_Power_Supply_ODP8354.Data_Variables.Error_MSG)
                bResult = False
            End If

        Catch ex As Exception
            logger.Error($"{sPS_ODP8354} :" & "ERROR " & Class_Power_Supply_ODP8354.Data_Variables.Error_Code.ToString() & " : " & Class_Power_Supply_ODP8354.Data_Variables.Error_MSG)
            bResult = False
        End Try
        Return bResult
    End Function

    Public Function Class_Power_Supply_ODP8354_Measure_Channel_Current(ByVal sCH As String, ByRef sCurrent As String, ByVal _logging As Logger) As Boolean
        Dim bResult = True
        Dim logger As Logger = If(_logging IsNot Nothing, _logging, _mainLogger)

        If (Class_Power_Supply_ODP8354.Connected = False) Then Return False

        Try
            logger.Info($"{sPS_ODP8354} : Measuring Current on Channel {sCH}...")
            sCurrent = Class_Power_Supply_ODP8354.Command_Meas_Voltage_CH(sCH).Trim()
            If (Class_Power_Supply_ODP8354.Data_Variables.Error = True) Then
                logger.AddLine($"{sPS_ODP8354} :" & "ERROR " & Class_Power_Supply_ODP8354.Data_Variables.Error_Code.ToString() & " : " & Class_Power_Supply_ODP8354.Data_Variables.Error_MSG)
                bResult = False
            End If

        Catch ex As Exception
            logger.Error($"{sPS_ODP8354} :" & "ERROR " & Class_Power_Supply_ODP8354.Data_Variables.Error_Code.ToString() & " : " & Class_Power_Supply_ODP8354.Data_Variables.Error_MSG)
            bResult = False
        End Try
        Return bResult
    End Function

    Public Function Class_Power_Supply_ODP8354_Measure_Channel_Volt_All(
                                                                        ByRef sVoltage_CH1 As String,
                                                                         ByRef sVoltage_CH2 As String,
                                                                         ByRef sVoltage_CH3 As String,
                                                                         ByRef sVoltage_CH4 As String,
                                                                        ByVal _logging As Logger) As Boolean


        Dim bResult = True
        Dim logger As Logger = If(_logging IsNot Nothing, _logging, _mainLogger)

        If (Class_Power_Supply_ODP8354.Connected = False) Then Return False




        Try
            logger.Info($"{sPS_ODP8354} : Measuring Voltage on All Channel ...")
            Dim sbuf = Class_Power_Supply_ODP8354.Command_Meas_Voltage_ALL().Trim()
            Dim sArray() As String = sbuf.Split(","c)
            sVoltage_CH1 = sArray(0)
            sVoltage_CH2 = sArray(1)
            sVoltage_CH3 = sArray(2)
            sVoltage_CH4 = sArray(3)


            If (Class_Power_Supply_ODP8354.Data_Variables.Error = True) Then
                logger.AddLine($"{sPS_ODP8354} :" & "ERROR " & Class_Power_Supply_ODP8354.Data_Variables.Error_Code.ToString() & " : " & Class_Power_Supply_ODP8354.Data_Variables.Error_MSG)
                bResult = False
            End If

        Catch ex As Exception
            logger.Error($"{sPS_ODP8354} :" & "ERROR " & Class_Power_Supply_ODP8354.Data_Variables.Error_Code.ToString() & " : " & Class_Power_Supply_ODP8354.Data_Variables.Error_MSG)
            bResult = False
        End Try
        Return bResult
    End Function

    Public Function Class_Power_Supply_ODP8354_Measure_Channel_Current_All(
                                                                        ByRef sCurrent_CH1 As String,
                                                                         ByRef sCurrent_CH2 As String,
                                                                         ByRef sCurrent_CH3 As String,
                                                                         ByRef sCurrent_CH4 As String,
                                                                        ByVal _logging As Logger) As Boolean


        Dim bResult = True
        Dim logger As Logger = If(_logging IsNot Nothing, _logging, _mainLogger)

        If (Class_Power_Supply_ODP8354.Connected = False) Then Return False

        Try
            logger.Info($"{sPS_ODP8354} : Measuring Current on All Channel ...")
            Dim sbuf = Class_Power_Supply_ODP8354.Command_Meas_Current_ALL().Trim()
            Dim sArray() As String = sbuf.Split(","c)
            sCurrent_CH1 = sArray(0)
            sCurrent_CH2 = sArray(1)
            sCurrent_CH3 = sArray(2)
            sCurrent_CH4 = sArray(3)


            If (Class_Power_Supply_ODP8354.Data_Variables.Error = True) Then
                logger.AddLine($"{sPS_ODP8354} :" & "ERROR " & Class_Power_Supply_ODP8354.Data_Variables.Error_Code.ToString() & " : " & Class_Power_Supply_ODP8354.Data_Variables.Error_MSG)
                bResult = False
            End If

        Catch ex As Exception
            logger.Error($"{sPS_ODP8354} :" & "ERROR " & Class_Power_Supply_ODP8354.Data_Variables.Error_Code.ToString() & " : " & Class_Power_Supply_ODP8354.Data_Variables.Error_MSG)
            bResult = False
        End Try
        Return bResult
    End Function

    Public Function Class_Power_Supply_ODP8354_Get_Information(ByVal _mainlogger As Logger) As Boolean
        Dim bResult_Sub As Boolean = True
        If (Class_Power_Supply_ODP8354.Connected = False) Then Return False

        Dim strResultTemp As String = ""
        Try
            If (Class_Power_Supply_ODP8354.Connected = True) Then

                sPS_ODP8354 = Class_Power_Supply_ODP8354.Command_IDN().Trim()
                strResultTemp = sPS_ODP8354
                strResultTemp = strResultTemp & "Manufacturer = " & Class_Power_Supply_ODP8354.Data_Variables.Manufacturer & System.Environment.NewLine
                strResultTemp = strResultTemp & "MODEL  = " & Class_Power_Supply_ODP8354.Data_Variables.MODEL & System.Environment.NewLine
                strResultTemp = strResultTemp & "SN     = " & Class_Power_Supply_ODP8354.Data_Variables.SN

                _mainlogger.AddLine($"{sPS_ODP8354}")

            Else
                _mainlogger.AddLine($"{sPS_ODP8354} :" & "ERROR " & Class_Power_Supply_ODP8354.Data_Variables.Error_Code.ToString() & " : " & Class_Power_Supply_ODP8354.Data_Variables.Error_MSG)
                bResult_Sub = False
            End If

        Catch ex As Exception
            _mainlogger.AddLine($"{sPS_ODP8354} :" & "ERROR -53100 : " & ex.ToString())
            bResult_Sub = False
        End Try


        Return bResult_Sub
    End Function

    Public Sub Class_Power_Supply_ODP8354_Close()
        Class_Power_Supply_ODP8354.MSComm_Close_Comm()
    End Sub

    Public Function Class_Power_Supply_ODP8354_Execute(cmd As String, Optional _logging As Logger = Nothing) As Boolean
        Dim bResult As Boolean = True
        If Class_Power_Supply_ODP8354.Connected = False Then Return False

        ' ใช้ _logging ถ้ามี ถ้าไม่มีใช้ _mainlogger
        Dim logger As Logger = If(_logging IsNot Nothing, _logging, _mainLogger)

        Try
            ' ตรวจสอบว่าเป็น Query (มี ?) หรือ Command
            If cmd.Contains("?") Then
                ' เป็น Query - ใช้ WriteReadLine

                Dim sResult As String = ""
                bResult = Class_Power_Supply_ODP8354_Query(cmd, sResult, logger)

                'If bResult Then
                '    logger.AddLine($"{sPS_ODP8354}: Response : {sResult}")
                'End If
            Else
                ' เป็น Command - ใช้ Write แล้วเช็ค error
                'logger.AddLine($"{sPS_ODP8354}: Write : {cmd}")
                bResult = Class_Power_Supply_ODP8354_Write(cmd, logger)
            End If

        Catch ex As Exception
            logger.AddLine($"{sPS_ODP8354} : Exception : {ex.Message}")
            bResult = False
        End Try

        Return bResult
    End Function


    Public Function Class_Power_Supply_ODP8354_Write(cmd As String, Optional _logging As Logger = Nothing) As Boolean
        Dim bResult As Boolean = True
        If Class_Power_Supply_ODP8354.Connected = False Then Return False

        Dim logger As Logger = If(_logging IsNot Nothing, _logging, _mainLogger)
        cmd = cmd & vbNewLine
        Try
            ' ส่ง command
            Class_Power_Supply_ODP8354.MSComm_Write_Comm(cmd)
            logger.AddLine($"{sPS_ODP8354}: Write : {cmd}")
            If Class_Power_Supply_ODP8354.Data_Variables.Error Then
                logger.AddLine($"{sPS_ODP8354} : Write Error - {Class_VNA.Error_Code} : {Class_VNA.Error_MSG}")
                Return False
            End If

            ' เช็ค error หลังจากส่ง command
            Dim sErrorResult As String = ""
            If Not Class_Power_Supply_ODP8354_CheckError(sErrorResult, logger) Then
                logger.AddLine($"{sPS_ODP8354} : Command Error : {sErrorResult}")
                Return False
            End If
            bResult = True

        Catch ex As Exception
            logger.AddLine($"{sPS_ODP8354} : Write Exception : {ex.Message}")
            bResult = False
        End Try

        Return bResult
    End Function

    Public Function Class_Power_Supply_ODP8354_Query(cmd As String, ByRef sResult As String, Optional _logging As Logger = Nothing) As Boolean
        Dim bResult As Boolean = True
        If Class_Power_Supply_ODP8354.Connected = False Then Return False

        Dim logger As Logger = If(_logging IsNot Nothing, _logging, _mainLogger)
        cmd = cmd & vbNewLine
        Try
            ' ไม่ log ถ้าเป็น SYST:ERR? (เพื่อไม่ให้ log ซ้ำซ้อน)
            If Not cmd.Contains("SYST:ERR?") Then
                logger.AddLine($"{sPS_ODP8354}: Query : {cmd}")
            End If

            ' ส่ง query และรับ response
            bResult = Class_Power_Supply_ODP8354.MSComm_Write_and_Read(cmd, sResult)


            sResult = sResult.Trim()


            If Class_Power_Supply_ODP8354.Data_Variables.Error Then
                logger.AddLine($"{sPS_ODP8354} : Query Error - {Class_Power_Supply_ODP8354.Data_Variables.Error_Code} : {Class_Power_Supply_ODP8354.Data_Variables.Error_MSG}")
                Return False
            End If

            ' Log response (ถ้าไม่ใช่ SYST:ERR?)
            If Not cmd.Contains("SYST:ERR?") Then
                logger.AddLine($"{sPS_ODP8354}: Response : {sResult.Trim()}")
            End If

        Catch ex As Exception
            logger.AddLine($"{sPS_ODP8354} : Query Exception : {ex.Message}")
            bResult = False
        End Try

        Return bResult
    End Function

    Private Function Class_Power_Supply_ODP8354_CheckError(ByRef errorMessage As String,
                                                       Optional _logging As Logger = Nothing) As Boolean
        Dim logger As Logger = If(_logging IsNot Nothing, _logging, _mainLogger)

        Try
            Dim sResult As String = ""

            ' Query error status
            If Not Class_Power_Supply_ODP8354.MSComm_Write_and_Read("SYST:ERR?" & vbNewLine, sResult) Then
                errorMessage = "Failed to query error status"
                logger?.AddLine($"{sPS_ODP8354} : Failed to query SYST:ERR?")
                Return False
            End If

            ' Clean up response
            sResult = sResult.Trim()

            ' Remove "**ERROR:" or "**" or "ERROR:" prefix
            For Each prefix In {"**ERROR:", "**", "ERROR:", "ERR:"}
                If sResult.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) Then
                    sResult = sResult.Substring(prefix.Length).Trim()
                    Exit For
                End If
            Next

            'logger?.AddLine($"{sPS_ODP8354} : Response: '{sResult}'")

            ' Find first comma
            Dim commaIndex = sResult.IndexOf(","c)
            If commaIndex < 0 Then
                errorMessage = $"Invalid format: '{sResult}'"
                logger?.AddLine($"{sPS_ODP8354} : {errorMessage}")
                Return False
            End If

            ' Parse error code and message
            Dim codeStr = sResult.Substring(0, commaIndex).Trim()
            Dim msgStr = sResult.Substring(commaIndex + 1).Trim()

            ' Parse error code
            Dim errorCode As Integer
            If Not Integer.TryParse(codeStr, errorCode) Then
                errorMessage = $"Invalid code: '{codeStr}'"
                logger?.AddLine($"{sPS_ODP8354} : {errorMessage}")
                Return False
            End If

            ' Clean up message (remove quotes)
            Dim errorMsg = msgStr.Trim(""""c, "'"c, " "c).Trim()

            ' Check error
            If errorCode <> 0 Then
                ' มี error
                errorMessage = $"Error {errorCode}: {errorMsg}"
                logger?.AddLine($"{sPS_ODP8354} : ❌ {errorMessage}")
                Return False
            Else
                ' ไม่มี error
                errorMessage = errorMsg
                Return True
            End If

        Catch ex As Exception
            errorMessage = $"Exception: {ex.Message}"
            logger?.AddLine($"{sPS_ODP8354} : ❌ {errorMessage}")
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
                Dim freqIndex As Integer = Array.IndexOf(headers, "Freq(Hz)")
                If freqIndex = -1 Then
                    Throw New Exception("Freq(Hz) column not found.")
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
                Dim freqIndex As Integer = Array.IndexOf(headers, "Freq(Hz)")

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
        sBuf = Class_InI.ReadCfgFile("Instrument Config", "Comport_Arduino_Port")
        If sBuf <> "" Then ParseComportConfig(sBuf, Arduino_COM)

        sBuf = Class_InI.ReadCfgFile("Instrument Config", "Power_Supply_ODP8354")
        If sBuf <> "" Then ParseComportConfig(sBuf, PS_ODP8354_COM)
        sBuf = Class_InI.ReadCfgFile("Instrument Config", "System_Source_Address").Trim()
        If (sBuf <> "") Then Class_System_Source_2612B.GPIB_DeviceName = sBuf

        sBuf = Class_InI.ReadCfgFile("Instrument Config", "Power_Supply_UNIT").Trim()
        If (sBuf <> "") Then Class_Power_Supply_UNIT.GPIB_DeviceName = sBuf
        Class_Power_Supply_UNIT.GPIB_Protocal = "NIVISA"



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
            Dim columns As New List(Of String) From {"Freq(Hz)"}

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

            _mainLogger.AddLine($"{sVNA_Info}: CSV exported to: {fullPath}")
            _mainLogger.AddLine($"{sVNA_Info}: Total data points: {freqArray.Length}")
            _mainLogger.AddLine($"{sVNA_Info}: Parameters exported: {String.Join(", ", columns.Skip(1))}")

            Return True

        Catch ex As Exception
            _mainLogger.AddLine($"{sVNA_Info}: Export error: {ex.Message}")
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
            _mainLogger.AddLine($"Error parsing VGG step config: {ex.Message}")
            Return False
        End Try
    End Function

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
                           currentLimitA As Double,            ' ✅ เพิ่ม (หน่วย A เช่น config.A_VDD_I)
                           ByRef finalVGG As Double,
                           ByRef finalIDQ As Double,
                           ByRef failReason As String,
                           Optional logger As Logger = Nothing) As Boolean

        Dim currentVGG As Double = vggStart
        Dim iteration As Integer = 0
        Dim startTime As DateTime = DateTime.Now
        Dim totalTimeout As Integer = totalTimeoutS * 1000 ' แปลงเป็น ms
        failReason = ""

        Dim channelStr As String = If(channel = "A", "CH1", "CH2")

        If logger Is Nothing Then logger = _mainLogger

        Try
            logger.AddLine($"[CH{channel}] Starting FAST Adaptive Step VGG adjustment")
            logger.AddLine($"[CH{channel}] Target IDQ: {targetIDQ:F3}mA | Safe Zone: [{minIDQ:F3} - {maxIDQ:F3}mA]")

            ' 1. Set Initial VGG (ตั้งค่าเริ่มต้น)
            If Not Set_Source_Supply(channel, currentVGG, Set_Limit_Voltage(currentVGG),
                                 current, Set_Limit_Current(current), "I", logger) Then
                logger.AddLine($"[CH{channel}] Failed to set initial VGG")
                Return False
            End If
            Delay_mSec(settlingDelay)

            ' 2. Main Adjustment Loop (ตัด I/O ที่ไม่จำเป็นออกทั้งหมดเพื่อลดเวลาเหลือ < 200ms ต่อลูป)
            While (DateTime.Now - startTime).TotalMilliseconds < totalTimeout
                iteration += 1

                'Dim status = Class_Power_Supply_UNIT.Command_Read_System_Status
                'Dim check_CC_CH1 As String = GetSystemStatus(status, "CH1")
                'Dim check_CC_CH2 As String = GetSystemStatus(status, "CH2")

                'If Class_Power_Supply_UNIT.Error Then
                '    _mainlogger.AddLine($"[CH{channel}] Failed to read system status: {Class_Power_Supply_UNIT.Error_MSG}")
                '    Return False
                'Else
                '    Dim channelStatus As String = If(channel = "A", check_CC_CH1, check_CC_CH2)
                '    If channelStatus.Contains("CC") Then
                '        failReason = $"Power Supply entered CC mode (Status: {channelStatus})"
                '        logger.AddLine($"[CH{channel}] ✗ FAIL: {failReason}")
                '        Return False
                '    End If
                '    If iteration Mod 10 = 0 Then
                '        _mainlogger.AddLine($"[CH{channel}] PS Status: CH1={check_CC_CH1}, CH2={check_CC_CH2}")
                '    End If
                'End If

                ' ==========================================================
                ' ขั้นตอนที่ 1: อ่านแค่กระแสของช่องเป้าหมาย (ใช้เวลา ~100ms)
                ' ==========================================================
                Dim reading As Double = Class_Power_Supply_UNIT.Command_Read_Current(channelStr)

                If Class_Power_Supply_UNIT.Error Then
                    failReason = $"Failed to read current: {Class_Power_Supply_UNIT.Error_MSG}"
                    logger.AddLine($"[CH{channel}] ✗ FAIL: {failReason}")
                    Return False
                End If

                Dim measuredIDQ As Double = Math.Abs(reading * 1000)
                Dim errorPercent As Double = (Math.Abs(targetIDQ - measuredIDQ) / targetIDQ) * 100
                Dim currentLimitMA As Double = currentLimitA

                ' ✅ เช็ค CC จากค่ากระแสที่อ่านได้แทน Command_Read_System_Status
                If measuredIDQ >= currentLimitMA Then
                    failReason = $"Over current detected: IDQ={measuredIDQ:F3}mA >= Limit={currentLimitMA:F1}mA — possible CC mode"
                    logger.AddLine($"[CH{channel}] ✗ FAIL: {failReason}")
                    Return False
                End If

                ' ใช้ค่า currentVGG ที่เราเก็บไว้ในตัวแปร ไม่ต้องเสียเวลาสั่งอ่านกลับมาจากเครื่อง
                logger.AddLine($"[CH{channel}] Iter {iteration}: SetVGG={currentVGG:F4}V, IDQ={measuredIDQ:F3}mA (Error {errorPercent:F1}%)")

                ' ==========================================================
                ' ขั้นตอนที่ 2: SAFE ZONE CHECK (เข้าเป้าแล้วหลุด Loop ทันที)
                ' ==========================================================
                If measuredIDQ >= minIDQ AndAlso measuredIDQ <= maxIDQ Then
                    finalVGG = currentVGG
                    finalIDQ = measuredIDQ
                    logger.AddLine($"[CH{channel}] ✓✓ SUCCESS! Hit Safe Zone ({minIDQ:F1} - {maxIDQ:F1}mA)")
                    logger.AddLine($"[CH{channel}] Final: VGG={finalVGG:F4}V, IDQ={finalIDQ:F3}mA | Iterations: {iteration} | Time: {(DateTime.Now - startTime).TotalSeconds:F1}s")
                    Return True
                End If

                ' ==========================================================
                ' ขั้นตอนที่ 3: Adaptive Step Calculation (คำนวณก้าวถัดไป)
                ' ==========================================================
                Dim vggStep As Double
                Dim stepDirection As Integer = If(measuredIDQ < targetIDQ, 1, -1)

                If measuredIDQ > maxIDQ Then
                    vggStep = stepMin ' Overshoot ถอยกลับด้วย Step ต่ำสุด
                    stepDirection = -1
                ElseIf errorPercent >= 50 Then
                    vggStep = stepMax ' ห่างเป้าเกิน 30% เร่งเต็มสปีด (เช่น 0.05V)
                ElseIf errorPercent >= 30 Then
                    vggStep = stepMax * 0.8 ' ห่างเป้าเกิน 30% เร่งเต็มสปีด (เช่น 0.05V)
                ElseIf errorPercent >= 10 Then
                    vggStep = stepMin ' เริ่มใกล้เป้าหมาย ลดสปีดลงครึ่งนึง (เช่น 0.025V)
                Else
                    vggStep = stepMin ' ใกล้เป้าหมายมาก แตะเบรกใช้ Step ต่ำสุด (เช่น 0.01V) ไต่เข้า Safe Zone
                End If

                Dim newVGG As Double = currentVGG + (vggStep * stepDirection)
                Dim vggMin As Double = Math.Min(vggStart, vggStop)
                Dim vggMax As Double = Math.Max(vggStart, vggStop)

                ' ป้องกันการสั่งจ่ายไฟเกิน Limit
                If newVGG < vggMin Then
                    newVGG = vggMin
                ElseIf newVGG > vggMax Then
                    newVGG = vggMax
                    If measuredIDQ < minIDQ * 0.1 Then
                        failReason = $"Max VGG reached ({currentVGG:F4}V) but IDQ too low ({measuredIDQ:F3}mA) — possible hardware fault"
                        logger.AddLine($"[CH{channel}] ✗ FAIL: {failReason}")
                        Return False
                    End If
                End If

                currentVGG = newVGG

                ' ==========================================================
                ' ขั้นตอนที่ 4: สั่งจ่ายแรงดัน VGG ค่าใหม่ (ใช้เวลา ~100ms)
                ' ==========================================================
                If Not Set_Source_Supply(channel, currentVGG, Set_Limit_Voltage(currentVGG),
                                     current, Set_Limit_Current(current), "I", logger) Then
                    logger.AddLine($"[CH{channel}] Failed to set VGG")
                    Return False
                End If

                ' หน่วงเวลาเล็กน้อยเพื่อให้กระแสไฟฟ้านิ่งก่อนวนลูปไปอ่านใหม่
                Delay_mSec(settlingDelay)
            End While

            ' Timeout Handler
            logger.AddLine($"[CH{channel}] ✗ TIMEOUT: Failed to reach Safe Zone within {totalTimeoutS}s")
            Return False

        Catch ex As Exception
            logger.AddLine($"[CH{channel}] Exception: {ex.Message}")
            logger.AddLine($"[CH{channel}] Stack trace: {ex.StackTrace}")
            Return False
        End Try
    End Function

    'Public Function AdjustVGGAdaptiveStep(channel As String,
    '                               targetIDQ As Double,
    '                               minIDQ As Double,
    '                               maxIDQ As Double,
    '                               vggStart As Double,
    '                               vggStop As Double,
    '                               current As Double,
    '                               stepMin As Double,
    '                               stepMax As Double,
    '                               totalTimeoutS As Integer,
    '                               settlingDelay As Integer,
    '                               ByRef finalVGG As Double,
    '                               ByRef finalIDQ As Double,
    '                                 Optional logger As Logger = Nothing) As Boolean

    '    Dim currentVGG As Double = vggStart
    '    Dim iteration As Integer = 0
    '    Dim startTime As DateTime = DateTime.Now
    '    Dim totalTimeout As Integer = totalTimeoutS * 1000 ' ms
    '    Dim matchTargetCount As Integer = 0
    '    Dim requiredTargetVerifications As Integer = 5
    '    Dim finalReadings(4) As Double
    '    Dim finalPeak As Double = 0
    '    Dim channelStr As String = If(channel = "A", "CH1", "CH2")
    '    Dim channelStr_inv = If(Not channel = "A", "CH1", "CH2")
    '    Dim channelStr_2612B_inv = If(Not channel = "A", "A", "B")
    '    Dim reading As Double
    '    Dim reading_inv As Double
    '    Dim CurrentVGG_inv As Double
    '    Dim tolerancePercent As Double = 0 ' ใกล้ targetIDQ ใน % ที่ยอมรับได้

    '    If logger Is Nothing Then
    '        logger = _mainlogger
    '    End If
    '    Try
    '        logger.AddLine($"[CH{channel}] Starting Adaptive Step VGG adjustment")
    '        logger.AddLine($"[CH{channel}] Target IDQ: {targetIDQ:F3}mA (Range: {minIDQ:F3} - {maxIDQ:F3}mA)")
    '        logger.AddLine($"[CH{channel}] Step Range: {stepMin}V - {stepMax}V")
    '        logger.AddLine($"[CH{channel}] Settling time: {settlingDelay}ms")
    '        logger.AddLine($"[CH{channel}] Timeout: {totalTimeoutS}s")

    '        If Not Set_Source_Supply(channel, currentVGG, Set_Limit_Voltage(currentVGG),
    '                        current, Set_Limit_Current(current), "I", logger) Then
    '            logger.AddLine($"[CH{channel}] Failed to set initial VGG")
    '            Return False
    '        End If

    '        Delay_mSec(settlingDelay)

    '        While (DateTime.Now - startTime).TotalMilliseconds < totalTimeout

    '            iteration += 1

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

    '            Dim measuredIDQ As Double = Math.Abs(reading * 1000)
    '            Dim measuredIDQ_inv As Double = Math.Abs(reading_inv * 1000)
    '            Dim errorAbs As Double = Math.Abs(targetIDQ - measuredIDQ)
    '            Dim errorPercent As Double = errorAbs / targetIDQ * 100

    '            logger.AddLine($"[CH{channel}] Iter {iteration}: VGG={currentVGG:F4}V, IDQ={measuredIDQ:F3}mA, VGGINV={CurrentVGG_inv}V, IDQINV={measuredIDQ_inv}mA, Error={errorPercent:F1}%, Status=CH1:{check_CC_CH1},CH2:{check_CC_CH2}")

    '            ' เช็คเฉพาะ errorPercent ว่าอยู่ใน tolerance หรือไม่
    '            If errorPercent <= tolerancePercent Then
    '                matchTargetCount += 1
    '                logger.AddLine($"[CH{channel}] ✓ Near target! Consecutive: {matchTargetCount}/{requiredTargetVerifications}")

    '                If matchTargetCount >= requiredTargetVerifications Then
    '                    logger.AddLine($"[CH{channel}] Performing final verification (5 readings near target)...")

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

    '                    Dim allCloseToTarget As Boolean = True
    '                    For i As Integer = 0 To 4
    '                        reading = Class_Power_Supply_UNIT.Command_Read_Current(channelStr)
    '                        If Class_Power_Supply_UNIT.Error = False Then
    '                            finalReadings(i) = Math.Abs(reading * 1000)
    '                            logger.AddLine($"[CH{channel}]   Reading {i + 1}: {finalReadings(i):F3}mA")
    '                            Dim verifyErrorPercent As Double = Math.Abs(targetIDQ - finalReadings(i)) / targetIDQ * 100
    '                            If verifyErrorPercent > tolerancePercent Then
    '                                allCloseToTarget = False
    '                                logger.AddLine($"[CH{channel}] Reading {i + 1} not close enough to target!")
    '                            End If
    '                        Else
    '                            logger.AddLine($"[CH{channel}] Failed to read current in verification")
    '                            Return False
    '                        End If
    '                        If i < 4 Then Delay_mSec(10)
    '                    Next

    '                    If allCloseToTarget Then
    '                        finalIDQ = finalReadings.Average()
    '                        finalVGG = currentVGG

    '                        logger.AddLine($"[CH{channel}] ✓✓✓ SUCCESS! All 5 readings near target")
    '                        logger.AddLine($"[CH{channel}] Final: VGG={finalVGG:F4}V, IDQ_avg={finalIDQ:F3}mA")
    '                        logger.AddLine($"[CH{channel}] Range: {finalReadings.Min():F3} - {finalReadings.Max():F3}mA")
    '                        logger.AddLine($"[CH{channel}] Total iterations: {iteration}, Time: {(DateTime.Now - startTime).TotalSeconds:F1}s")
    '                        Return True
    '                    Else
    '                        logger.AddLine($"[CH{channel}] ✗ Not all readings near target, continue adjustment...")
    '                        matchTargetCount = 0
    '                    End If
    '                End If

    '                Delay_mSec(settlingDelay)
    '                Continue While
    '            Else
    '                matchTargetCount = 0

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
    '                    logger.AddLine($"[CH{channel}] Error≥70%, using 60% of max step")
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

    '                logger.AddLine($"[CH{channel}] Step={vggStep:F4}V, Direction={If(stepDirection > 0, "+", "-")}, Next VGG={newVGG:F4}V")
    '                currentVGG = newVGG

    '                If Not Set_Source_Supply(channel, currentVGG, Set_Limit_Voltage(currentVGG),
    '                                current, Set_Limit_Current(current), "I", logger) Then
    '                    logger.AddLine($"[CH{channel}] Failed to set VGG")
    '                    Return False
    '                End If

    '                'Dim actualSettling As Integer = settlingDelay
    '                'If measuredIDQ > maxIDQ Then
    '                '    actualSettling = CInt(settlingDelay * 2)
    '                'ElseIf errorPercent < 10 Then
    '                '    actualSettling = CInt(settlingDelay * 1.5)
    '                'ElseIf vggStep >= stepMax * 0.5 Then
    '                '    actualSettling = CInt(settlingDelay * 1.5)
    '                'End If

    '                Delay_mSec(settlingDelay)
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

    '        finalPeak = 0
    '        For i As Integer = 0 To 4
    '            reading = Class_Power_Supply_UNIT.Command_Read_Current(channelStr)
    '            If Class_Power_Supply_UNIT.Error = False Then
    '                finalReadings(i) = Math.Abs(reading * 1000)
    '                If finalReadings(i) > finalPeak Then finalPeak = finalReadings(i)
    '            End If
    '            If i < 4 Then Delay_mSec(settlingDelay)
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
    '    End Try

    'End Function

    Public Function AdjustVGGAdaptiveStep_ODP8354(channel As String,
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
                                   config As BiasConfig,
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
        Dim channelStr_VGG = If(Not channel = "A", "CH3", "CH4")
        Dim channelStr_VGG_inv = If(Not channel = "A", "CH3", "CH4")
        Dim reading As Double
        Dim reading_inv As Double
        Dim CurrentVGG_inv As Double
        Dim tolerancePercent As Double = 0 ' ใกล้ targetIDQ ใน % ที่ยอมรับได้

        If logger Is Nothing Then
            logger = _mainLogger
        End If
        Try
            logger.AddLine($"[CH{channel}] Starting Adaptive Step VGG adjustment")
            logger.AddLine($"[CH{channel}] Target IDQ: {targetIDQ:F3}mA (Range: {minIDQ:F3} - {maxIDQ:F3}mA)")
            logger.AddLine($"[CH{channel}] Step Range: {stepMin}V - {stepMax}V")
            logger.AddLine($"[CH{channel}] Settling time: {settlingDelay}ms")
            logger.AddLine($"[CH{channel}] Timeout: {totalTimeoutS}s")

            'If Not Set_Source_Supply(channel, currentVGG, Set_Limit_Voltage(currentVGG),
            '                current, Set_Limit_Current(current), "I", logger) Then
            '    logger.AddLine($"[CH{channel}] Failed to set initial VGG")
            '    Return False
            'End If

            If Not Class_Power_Supply_ODP8354_APPLY(channelStr_VGG, currentVGG, current, logger) Then
                logger.AddLine($"{sPS_ODP8354}: [{channelStr_VGG}] Failed to set initial VGG")
                Return False
            End If

            Delay_mSec(settlingDelay * 2)

            While (DateTime.Now - startTime).TotalMilliseconds < totalTimeout

                iteration += 1

                logger.Info($"Checking status power supply...")
                Dim iCheck_V_CC_IDQ1 As String = ""
                Dim iCheck_V_CC_IDQ2 As String = ""
                Dim iCheck_I_CC_IDQ1 As String = ""
                Dim iCheck_I_CC_IDQ2 As String = ""
                If Not Class_Power_Supply_ODP8354_Measure_Channel_Volt(channelStr, iCheck_V_CC_IDQ1, logger) Then
                    logger.AddLine($"{sPS_ODP8354}: [{channelStr}] Failed to read voltage")
                    Return False
                End If

                If Not Class_Power_Supply_ODP8354_Measure_Channel_Volt(channelStr_inv, iCheck_V_CC_IDQ2, logger) Then
                    logger.AddLine($"{sPS_ODP8354}: [{channelStr_inv}] Failed to read voltage")
                    Return False
                End If

                If Not Class_Power_Supply_ODP8354_Measure_Channel_Current(channelStr, iCheck_I_CC_IDQ1, logger) Then
                    logger.AddLine($"{sPS_ODP8354}: [{channelStr}] Failed to read current")
                    Return False
                End If

                If Not Class_Power_Supply_ODP8354_Measure_Channel_Current(channelStr_inv, iCheck_I_CC_IDQ2, logger) Then
                    logger.AddLine($"{sPS_ODP8354}: [{channelStr_inv}] Failed to read current")
                    Return False
                End If

                If Convert.ToDouble(iCheck_V_CC_IDQ1) < (config.A_VDD_V - (config.A_VDD_V * 0.9)) Or Convert.ToDouble(iCheck_V_CC_IDQ2) < (config.B_VDD_V - (config.B_VDD_V * 0.9)) Then
                    logger.Warning($"⚠ WARNING: Voltage drop detected! VDD1={iCheck_V_CC_IDQ1}V, VDD2={iCheck_V_CC_IDQ2}V")
                    Return False
                End If


                If iteration Mod 10 = 0 Then
                    logger.AddLine($"PS Status: VDD1={iCheck_V_CC_IDQ1}V, VDD2={iCheck_V_CC_IDQ2}V")
                End If


                'reading = Class_Power_Supply_UNIT.Command_Read_Current(channelStr)
                'reading_inv = Class_Power_Supply_UNIT.Command_Read_Current(channelStr_inv)

                reading = iCheck_I_CC_IDQ1
                reading_inv = iCheck_I_CC_IDQ2


                currentVGG = 0.0
                CurrentVGG_inv = 0.0
                If Not Class_Power_Supply_ODP8354_Measure_Channel_Volt(channelStr, currentVGG, logger) Then
                    logger.AddLine($"{sPS_ODP8354}: [{channelStr}] Failed to read voltage")
                    Return False
                End If

                If Not Class_Power_Supply_ODP8354_Measure_Channel_Volt(channelStr_inv, CurrentVGG_inv, logger) Then
                    logger.AddLine($"{sPS_ODP8354}: [{channelStr_inv}] Failed to read voltage")
                    Return False
                End If



                Dim measuredIDQ As Double = Math.Abs(reading * 1000)
                Dim measuredIDQ_inv As Double = Math.Abs(reading_inv * 1000)
                Dim errorAbs As Double = Math.Abs(targetIDQ - measuredIDQ)
                Dim errorPercent As Double = errorAbs / targetIDQ * 100

                logger.AddLine($"[CH{channel}] Iter {iteration}: VGG={currentVGG:F4}V, IDQ={measuredIDQ:F3}mA, VGGINV={CurrentVGG_inv}V, IDQINV={measuredIDQ_inv}mA, Error={errorPercent:F1}%, Status=CH1:{iCheck_V_CC_IDQ1},CH2:{iCheck_V_CC_IDQ2}")

                ' เช็คเฉพาะ errorPercent ว่าอยู่ใน tolerance หรือไม่
                If errorPercent <= tolerancePercent Then
                    matchTargetCount += 1
                    logger.AddLine($"[CH{channel}] ✓ Near target! Consecutive: {matchTargetCount}/{requiredTargetVerifications}")

                    If matchTargetCount >= requiredTargetVerifications Then
                        logger.AddLine($"[CH{channel}] Performing final verification (5 readings near target)...")

                        logger.Info($"Checking status power supply...")
                        iCheck_V_CC_IDQ1 = ""
                        iCheck_V_CC_IDQ2 = ""
                        iCheck_I_CC_IDQ1 = ""
                        iCheck_I_CC_IDQ2 = ""
                        If Not Class_Power_Supply_ODP8354_Measure_Channel_Volt(channelStr, iCheck_V_CC_IDQ1, logger) Then
                            logger.AddLine($"{sPS_ODP8354}: [{channelStr}] Failed to read voltage")
                            Return False
                        End If

                        If Not Class_Power_Supply_ODP8354_Measure_Channel_Volt(channelStr_inv, iCheck_V_CC_IDQ2, logger) Then
                            logger.AddLine($"{sPS_ODP8354}: [{channelStr_inv}] Failed to read voltage")
                            Return False
                        End If

                        If Not Class_Power_Supply_ODP8354_Measure_Channel_Current(channelStr, iCheck_I_CC_IDQ1, logger) Then
                            logger.AddLine($"{sPS_ODP8354}: [{channelStr}] Failed to read current")
                            Return False
                        End If

                        If Not Class_Power_Supply_ODP8354_Measure_Channel_Current(channelStr_inv, iCheck_I_CC_IDQ2, logger) Then
                            logger.AddLine($"{sPS_ODP8354}: [{channelStr_inv}] Failed to read current")
                            Return False
                        End If

                        If Convert.ToDouble(iCheck_V_CC_IDQ1) < (config.A_VDD_V - (config.A_VDD_V * 0.9)) Or Convert.ToDouble(iCheck_V_CC_IDQ2) < (config.B_VDD_V - (config.B_VDD_V * 0.9)) Then
                            logger.Warning($"⚠ WARNING: Voltage drop detected! VDD1={iCheck_V_CC_IDQ1}V, VDD2={iCheck_V_CC_IDQ2}V")
                            Return False
                        End If


                        Dim allCloseToTarget As Boolean = True
                        For i As Integer = 0 To 4
                            reading = 0


                            If Not Class_Power_Supply_ODP8354_Measure_Channel_Volt(channelStr, iCheck_V_CC_IDQ1, logger) Then
                                logger.AddLine($"{sPS_ODP8354}: [{channelStr}] Failed to read voltage")
                                Return False
                            End If

                            reading = iCheck_V_CC_IDQ1

                            finalReadings(i) = Math.Abs(reading * 1000)
                            logger.AddLine($"[CH{channel}]   Reading {i + 1}: {finalReadings(i):F3}mA")
                            Dim verifyErrorPercent As Double = Math.Abs(targetIDQ - finalReadings(i)) / targetIDQ * 100
                            If verifyErrorPercent > tolerancePercent Then
                                allCloseToTarget = False
                                logger.AddLine($"[CH{channelStr}] Reading {i + 1} not close enough to target!")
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

                    'If Not Set_Source_Supply(channel, currentVGG, Set_Limit_Voltage(currentVGG),
                    '                current, Set_Limit_Current(current), "I", logger) Then
                    '    logger.AddLine($"[CH{channel}] Failed to set VGG")
                    '    Return Falses
                    'End If

                    If Not Class_Power_Supply_ODP8354_APPLY(channelStr_VGG, currentVGG, current, logger) Then
                        logger.AddLine($"{sPS_ODP8354}: [{channelStr_VGG}] Failed to set VGG")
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

                If Not Class_Power_Supply_ODP8354_Measure_Channel_Volt(channelStr, reading, logger) Then
                    logger.AddLine($"{sPS_ODP8354}: [{channelStr}] Failed to read voltage")
                    Return False
                End If
                finalReadings(i) = Math.Abs(reading * 1000)
                If finalReadings(i) > finalPeak Then finalPeak = finalReadings(i)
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

    'Public Function Set_Normal_State_VGG(targetV As Double, stepV As Double, delay As String, CHA_I_Limit As Double, CHA_V_Limit As Double, CHB_I_Limit As Double, CHB_V_Limit As Double, logger As Logger) As Boolean

    '    'Set to -4VGG
    '    stepV = -0.05
    '    targetV = -4.0
    '    Dim sCurrent_V_A As String = ""
    '    Dim sCurrent_I_A As String = ""

    '    Dim sCurrent_V_B As String = ""
    '    Dim sCurrent_I_B As String = ""
    '    Dim bResult As Boolean = False
    '    Dim iterationCount As Integer = 0
    '    Dim maxIterations As Integer = 200 ' Safety limit
    '    Dim startTime As DateTime = DateTime.Now

    '    logger.AddLine("==============================================")
    '    logger.AddLine("SET VGG TO NORMAL STATE -4V - START")
    '    logger.AddLine("==============================================")
    '    logger.AddLine($"Target Voltage: {targetV}V")
    '    logger.AddLine($"Step Size: {stepV}V")
    '    logger.AddLine($"Delay: {delay}ms")
    '    logger.AddLine($"CHA Limits: V={CHA_V_Limit}V, I={CHA_I_Limit}mA")
    '    logger.AddLine($"CHB Limits: V={CHB_V_Limit}V, I={CHB_I_Limit}mA")
    '    logger.AddLine("Starting voltage adjustment...")

    '    Try
    '        logger.AddLine($"{s2612B_Info} : Checking output status (PRE-CONDITION CHECK)...")

    '        Dim isOutputA_On As Boolean = False
    '        Dim isOutputB_On As Boolean = False

    '        If Not Class_System_Source_2612B_GetOutputStatus("A", isOutputA_On, logger) Then
    '            Throw New ApplicationException("Failed to check Channel A output status")
    '        End If

    '        If Not Class_System_Source_2612B_GetOutputStatus("B", isOutputB_On, logger) Then
    '            Throw New ApplicationException("Failed to check Channel B output status")
    '        End If

    '        ' ถ้า output ไม่เปิด = ห้ามทำงาน (เพื่อป้องกัน GaN PA)
    '        If Not isOutputA_On Then
    '            Throw New ApplicationException("ABORTED: Channel A output is OFF! Cannot proceed - Risk of damaging GaN PA. Please turn ON output manually with proper ramp-up sequence first.")
    '        End If

    '        If Not isOutputB_On Then
    '            Throw New ApplicationException("ABORTED: Channel B output is OFF! Cannot proceed - Risk of damaging GaN PA. Please turn ON output manually with proper ramp-up sequence first.")
    '        End If


    '        Do
    '            iterationCount += 1
    '            logger.AddLine($"--- Iteration {iterationCount} ---")

    '            'Delay Time for Output Stable
    '            logger.AddLine($"Applying delay: {delay}ms")
    '            Delay_mSec(delay)

    '            ' Measurement Current
    '            logger.AddLine("Reading Channel A voltage and current...")
    '            Class_System_Source_2612B.Command_Get_Voltage_Current("A", 1) ' Capture Current
    '            sCurrent_V_A = Class_System_Source_2612B.sVoltage_Result
    '            sCurrent_I_A = Class_System_Source_2612B.sCurrent_Result

    '            If Class_System_Source_2612B.Error Then
    '                Throw New ApplicationException($"ERROR reading Channel A: {Class_System_Source_2612B.Error_MSG}")
    '            End If
    '            logger.AddLine($"Channel A - Current: V={sCurrent_V_A}V, I={sCurrent_I_A}mA")

    '            logger.AddLine("Reading Channel B voltage and current...")
    '            Class_System_Source_2612B.Command_Get_Voltage_Current("B", 1) ' Capture Current
    '            sCurrent_V_B = Class_System_Source_2612B.sVoltage_Result
    '            sCurrent_I_B = Class_System_Source_2612B.sCurrent_Result

    '            If Class_System_Source_2612B.Error Then
    '                Throw New ApplicationException($"ERROR reading Channel B: {Class_System_Source_2612B.Error_MSG}")
    '            End If
    '            logger.AddLine($"Channel B - Current: V={sCurrent_V_B}V, I={sCurrent_I_B}mA")

    '            ' Calculate next voltages
    '            Dim nextV As Decimal = NextSetpointSnap1Step(sCurrent_V_A, stepV, targetV)
    '            Dim nextV_B As Decimal = NextSetpointSnap1Step(sCurrent_V_B, stepV, targetV)

    '            logger.AddLine($"Calculated next voltages: CHA={nextV}V, CHB={nextV_B}V")

    '            ' Prevent overshoot
    '            If nextV < targetV Then
    '                nextV = targetV
    '                logger.AddLine($"Channel A voltage limited to target: {targetV}V")
    '            End If
    '            If nextV_B < targetV Then
    '                nextV_B = targetV
    '                logger.AddLine($"Channel B voltage limited to target: {targetV}V")
    '            End If

    '            ' Set Channel A voltage
    '            logger.AddLine($"Setting Channel A voltage to {nextV}V...")
    '            If Not Set_Source_Supply("A", nextV, CHA_V_Limit, CHA_I_Limit, CHA_I_Limit, "I", logger) Then
    '                Throw New ApplicationException("FAILED to set Channel A voltage")
    '            End If
    '            logger.AddLine($"SUCCESS: Channel A set to {nextV}V")

    '            ' Set Channel B voltage  
    '            logger.AddLine($"Setting Channel B voltage to {nextV_B}V...")
    '            If Not Set_Source_Supply("B", nextV_B, CHB_V_Limit, CHB_I_Limit, CHB_I_Limit, "I", logger) Then
    '                Throw New ApplicationException("FAILED to set Channel B voltage")
    '            End If
    '            logger.AddLine($"SUCCESS: Channel B set to {nextV_B}V")

    '            ' Update current voltages
    '            sCurrent_V_A = nextV
    '            sCurrent_V_B = nextV_B

    '            ' Check if target reached
    '            If sCurrent_V_A = targetV And sCurrent_V_B = targetV Then
    '                logger.AddLine("★ TARGET VOLTAGES REACHED ★")
    '                logger.AddLine($"Final Channel A: {nextV}V")
    '                logger.AddLine($"Final Channel B: {nextV_B}V")

    '                ' Final voltage setting confirmation
    '                logger.AddLine("Performing final voltage confirmation...")
    '                If Not Set_Source_Supply("A", nextV, CHA_V_Limit, CHA_I_Limit, CHA_I_Limit, "I", logger) Then
    '                    Throw New ApplicationException("FAILED final Channel A voltage setting")
    '                End If

    '                If Not Set_Source_Supply("B", nextV_B, CHB_V_Limit, CHB_I_Limit, CHB_I_Limit, "I", logger) Then
    '                    Throw New ApplicationException("FAILED final Channel B voltage setting")
    '                End If

    '                logger.AddLine("Final voltage confirmation completed successfully")
    '                bResult = True
    '                Exit Do
    '            Else
    '                logger.AddLine($"Target not reached yet - CHA: {sCurrent_V_A}V/{targetV}V, CHB: {sCurrent_V_B}V/{targetV}V")
    '            End If

    '            ' Safety check for maximum iterations
    '            If iterationCount >= maxIterations Then
    '                Throw New ApplicationException($"Maximum iterations ({maxIterations}) reached - voltage adjustment timeout")
    '            End If

    '        Loop Until (bResult = True)


    '        logger.AddLine($"{sUnit_Info} : Turn Off PS UNIT Delay 5 Sec")
    '        If Not Class_Power_Supply_UNIT.Command_Output_Enable_Disable(False) Then
    '            Throw New ApplicationException($"{sUnit_Info} : {Class_Power_Supply_UNIT.Error_MSG}")
    '        End If

    '        Delay_mSec(5000)


    '        logger.AddLine($"{s2612B_Info} : Turn Off 2612B")

    '        If (Class_System_Source_2612B.Command_Output_Enable_Disable("A", False) = False) Then
    '            Throw New ApplicationException("Source_Meter 2612B Output Enable " & " Error Code =" & Class_System_Source_2612B.Error_Code.ToString() &
    '                                        ", Error Message = " & Class_System_Source_2612B.Error_MSG)
    '        End If


    '        If (Class_System_Source_2612B.Command_Output_Enable_Disable("B", False) = False) Then
    '            Throw New ApplicationException("Source_Meter 2612B Output Enable " & " Error Code =" & Class_System_Source_2612B.Error_Code.ToString() &
    '                                        ", Error Message = " & Class_System_Source_2612B.Error_MSG)
    '        End If
    '        ' Calculate total time
    '        Dim totalTime As Double = (DateTime.Now - startTime).TotalSeconds

    '        logger.AddLine("==============================================")
    '        logger.AddLine("SET VGG TO NORMAL STATE -4V - COMPLETED")
    '        logger.AddLine("==============================================")
    '        logger.AddLine($"Total Time: {totalTime:F1} seconds")
    '        logger.AddLine($"Total Iterations: {iterationCount}")
    '        logger.AddLine($"Final Result: SUCCESS")
    '        logger.AddLine($"Final Channel A Voltage: {sCurrent_V_A}V")
    '        logger.AddLine($"Final Channel B Voltage: {sCurrent_V_B}V")
    '        logger.AddLine("==============================================")

    '        Return True

    '    Catch ex As Exception
    '        logger.AddLine($"Set_Normal_State_VGG Error: {ex.Message}")
    '        logger.AddLine("==============================================")
    '        logger.AddLine("SET VGG TO NORMAL STATE -4V - ERROR END")
    '        logger.AddLine("==============================================")
    '        Throw ' Re-throw to parent function
    '    End Try

    'End Function

    Public Function Set_Normal_State_VGG(targetV As Double, stepV As Double, delayMs As Integer, CHA_I_Limit As Double, CHA_V_Limit As Double, CHB_I_Limit As Double, CHB_V_Limit As Double, logger As Logger) As Boolean

        stepV = -0.05
        targetV = -4.0
        Dim sCurrent_V_A As String = ""
        Dim sCurrent_I_A As String = ""
        Dim sCurrent_V_B As String = ""
        Dim sCurrent_I_B As String = ""
        Dim bResult As Boolean = False
        Dim iterationCount As Integer = 0
        Dim maxIterations As Integer = 200
        Dim startTime As DateTime = DateTime.Now

        logger.AddLine("==============================================")
        logger.AddLine("SET VGG TO NORMAL STATE -4V - START")
        logger.AddLine("==============================================")
        logger.AddLine($"Target Voltage: {targetV}V")
        logger.AddLine($"Step Size: {stepV}V")
        logger.AddLine($"Delay: {delayMs} ms")
        logger.AddLine($"CHA Limits: V={CHA_V_Limit}V, I={CHA_I_Limit}mA")
        logger.AddLine($"CHB Limits: V={CHB_V_Limit}V, I={CHB_I_Limit}mA")
        logger.AddLine("Starting voltage adjustment...")

        Try
            logger.AddLine($"{s2612B_Info} : Checking output status (PRE-CONDITION CHECK)...")

            Dim isOutputA_On As Boolean = False
            Dim isOutputB_On As Boolean = False

            'If Not Class_System_Source_2612B_GetOutputStatus("A", isOutputA_On, logger) Then
            '    Throw New ApplicationException("Failed to check Channel A output status")
            'End If

            'If Not Class_System_Source_2612B_GetOutputStatus("B", isOutputB_On, logger) Then
            '    Throw New ApplicationException("Failed to check Channel B output status")
            'End If

            'If Not isOutputA_On Then
            '    Throw New ApplicationException("E001: ABORTED: Channel A output is OFF! Cannot proceed - Risk of damaging GaN PA. Please turn ON output manually with proper ramp-up sequence first.")
            'End If
            'If Not isOutputB_On Then
            '    Throw New ApplicationException("E001: ABORTED: Channel B output is OFF! Cannot proceed - Risk of damaging GaN PA. Please turn ON output manually with proper ramp-up sequence first.")
            'End If

            'Dos
            '    iterationCount += 1
            '    logger.AddLine($"--- Iteration {iterationCount} ---")
            '    logger.AddLine($"Applying delay: {delayMs} ms")
            '    Delay_mSec(delayMs)

            '    logger.AddLine("Reading Channel A voltage and current...")
            '    Class_System_Source_2612B.Command_Get_Voltage_Current("A", 1)
            '    sCurrent_V_A = Class_System_Source_2612B.sVoltage_Result
            '    sCurrent_I_A = Class_System_Source_2612B.sCurrent_Result
            '    If Class_System_Source_2612B.Error Then
            '        Throw New ApplicationException($"ERROR reading Channel A: {Class_System_Source_2612B.Error_MSG}")
            '    End If

            '    logger.AddLine($"Channel A - Current: V={sCurrent_V_A}V, I={sCurrent_I_A}mA")

            '    logger.AddLine("Reading Channel B voltage and current...")
            '    Class_System_Source_2612B.Command_Get_Voltage_Current("B", 1)
            '    sCurrent_V_B = Class_System_Source_2612B.sVoltage_Result
            '    sCurrent_I_B = Class_System_Source_2612B.sCurrent_Result
            '    If Class_System_Source_2612B.Error Then
            '        Throw New ApplicationException($"ERROR reading Channel B: {Class_System_Source_2612B.Error_MSG}")
            '    End If
            '    logger.AddLine($"Channel B - Current: V={sCurrent_V_B}V, I={sCurrent_I_B}mA")

            '    Dim nextV As Decimal = NextSetpointSnap1Step(sCurrent_V_A, stepV, targetV)
            '    Dim nextV_B As Decimal = NextSetpointSnap1Step(sCurrent_V_B, stepV, targetV)
            '    logger.AddLine($"Calculated next voltages: CHA={nextV}V, CHB={nextV_B}V")

            '    If nextV < targetV Then nextV = targetV : logger.AddLine($"Channel A voltage limited to target: {targetV}V")
            '    If nextV_B < targetV Then nextV_B = targetV : logger.AddLine($"Channel B voltage limited to target: {targetV}V")

            '    logger.AddLine($"Setting Channel A voltage to {nextV}V...")
            '    If Not Set_Source_Supply("A", nextV, CHA_V_Limit, CHA_I_Limit, CHA_I_Limit, "I", logger) Then
            '        Throw New ApplicationException("FAILED to set Channel A voltage")
            '    End If
            '    logger.AddLine($"SUCCESS: Channel A set to {nextV}V")

            '    logger.AddLine($"Setting Channel B voltage to {nextV_B}V...")
            '    If Not Set_Source_Supply("B", nextV_B, CHB_V_Limit, CHB_I_Limit, CHB_I_Limit, "I", logger) Then
            '        Throw New ApplicationException("FAILED to set Channel B voltage")
            '    End If
            '    logger.AddLine($"SUCCESS: Channel B set to {nextV_B}V")

            '    sCurrent_V_A = nextV
            '    sCurrent_V_B = nextV_B

            '    If sCurrent_V_A = targetV AndAlso sCurrent_V_B = targetV Then
            '        logger.AddLine("★ TARGET VOLTAGES REACHED ★")
            '        logger.AddLine($"Final Channel A: {nextV}V")
            '        logger.AddLine($"Final Channel B: {nextV_B}V")
            '        logger.AddLine("Performing final voltage confirmation...")
            '        If Not Set_Source_Supply("A", nextV, CHA_V_Limit, CHA_I_Limit, CHA_I_Limit, "I", logger) Then
            '            Throw New ApplicationException("FAILED final Channel A voltage setting")
            '        End If
            '        If Not Set_Source_Supply("B", nextV_B, CHB_V_Limit, CHB_I_Limit, CHB_I_Limit, "I", logger) Then
            '            Throw New ApplicationException("FAILED final Channel B voltage setting")
            '        End If
            '        logger.AddLine("Final voltage confirmation completed successfully")
            '        bResult = True
            '        Exit Do
            '    Else
            '        logger.AddLine($"Target not reached yet - CHA: {sCurrent_V_A}V/{targetV}V, CHB: {sCurrent_V_B}V/{targetV}V")
            '    End If

            '    If iterationCount >= maxIterations Then
            '        Throw New ApplicationException($"Maximum iterations ({maxIterations}) reached - voltage adjustment timeout")
            '    End If
            'Loop Until (bResult = True)

            If Not Set_Source_Supply("A", targetV, CHA_V_Limit, CHA_I_Limit, CHA_I_Limit, "I", logger) Then
                Throw New ApplicationException("FAILED to set Channel A voltage")
            End If


            If Not Set_Source_Supply("B", targetV, CHA_V_Limit, CHA_I_Limit, CHA_I_Limit, "I", logger) Then
                Throw New ApplicationException("FAILED to set Channel B voltage")
            End If

            logger.AddLine($"{sUnit_Info} : Turn Off PS UNIT Delay 500 mSec")
            If Not Class_Power_Supply_UNIT.Command_Output_Enable_Disable(False) Then
                Throw New ApplicationException($"{sUnit_Info} : {Class_Power_Supply_UNIT.Error_MSG}")
            End If
            Delay_mSec(500)
            logger.AddLine($"{s2612B_Info} : Turn Off 2612B")
            If (Class_System_Source_2612B.Command_Output_Enable_Disable("A", False) = False) Then
                Throw New ApplicationException("Source_Meter 2612B Output Disable A - " & Class_System_Source_2612B.Error_MSG)
            End If
            If (Class_System_Source_2612B.Command_Output_Enable_Disable("B", False) = False) Then
                Throw New ApplicationException("Source_Meter 2612B Output Disable B - " & Class_System_Source_2612B.Error_MSG)
            End If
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
            Throw ' propagate error; Test Engine จะจับและขึ้น ABORT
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

    Public Function EvaluateResult(
    measured As Object,
    low As String,
    high As String,
    unit As String,
    compareOp As String,
    Optional logger As Logger = Nothing) As (Pass As Boolean, sStatus As String, Message As String)

        ' Normalize fields
        Dim cmp = If(String.IsNullOrWhiteSpace(compareOp), "InRange", compareOp.Trim().ToUpper())
        Dim isNumeric As Boolean = False
        Dim mValue As Double = 0

        ' Check if measured is numeric
        If measured IsNot Nothing AndAlso Double.TryParse(measured.ToString(), mValue) Then
            isNumeric = True
        End If

        If Not isNumeric Then
            ' ===============================
            ' String (P/F/ERROR) Comparison
            ' ===============================
            Dim mStr As String = measured?.ToString()?.Trim()?.ToUpper()
            Dim lowStr As String = low?.Trim()?.ToUpper()
            Dim highStr As String = high?.Trim()?.ToUpper()

            Select Case cmp
                Case "INRANGE", "EQ", "=="  ' EQ: ต้องเท่ากับค่า ref (เช่น "P")
                    If mStr = highStr OrElse mStr = lowStr Then
                        Return (True, mStr, $"{mStr} == {highStr}/{lowStr}")
                    Else
                        Return (False, mStr, $"{mStr} /= {highStr}/{lowStr}")
                    End If

                Case "NEQ", "NE", "!="      ' NE: ต้องไม่เท่ากับค่า ref
                    If mStr = highStr OrElse mStr = lowStr Then
                        Return (False, mStr, $"{mStr} == {highStr}/{lowStr}")
                    Else
                        Return (True, mStr, $"{mStr} /= {highStr}/{lowStr}")
                    End If

                Case Else
                    If logger IsNot Nothing Then logger.Warning($"Unknown string compare: {cmp}; defaulting to EQ")
                    If mStr = highStr OrElse mStr = lowStr Then
                        Return (True, mStr, $"String compare: match")
                    Else
                        Return (False, mStr, $"String compare: mismatch")
                    End If
            End Select

        Else
            ' ==================
            ' Numeric Comparison
            ' ==================
            Dim lowVal, highVal As Double
            Double.TryParse(low, lowVal)
            Double.TryParse(high, highVal)

            Select Case cmp
                Case "GE", ">="    ' Greater or Equal
                    Return (mValue >= lowVal, mValue.ToString(), $"[{mValue}] >= {lowVal}")

                Case "LE", "<="   ' Less or Equal
                    Return (mValue <= highVal, mValue.ToString(), $"[{mValue}] <= {highVal}")

                Case "GT", ">"    ' Greater Than
                    Return (mValue > lowVal, mValue.ToString(), $"[{mValue}] > {lowVal}")

                Case "LT", "<"  ' Less Than
                    Return (mValue < highVal, mValue.ToString(), $"[{mValue}] < {highVal}")

                Case "EQ", "=="
                    Return (Math.Abs(mValue - lowVal) < 0.01, mValue.ToString(), $"[{mValue}] == {lowVal}")

                Case "NE", "NEQ", "!="
                    Return (Math.Abs(mValue - lowVal) >= 0.01, mValue.ToString(), $"[{mValue}] != {lowVal}")

                Case "INRANGE", "RANGE"
                    Return (mValue >= lowVal AndAlso mValue <= highVal, mValue.ToString(), $"InRange: {lowVal} <= [{mValue}] <= {highVal}")

                Case "OUTRANGE"
                    Return (mValue < lowVal OrElse mValue > highVal, mValue.ToString(), $"OutRange: [{mValue}] < {lowVal} or > {highVal}")

                Case Else
                    If logger IsNot Nothing Then logger.Warning($"Unknown compare: {cmp}; defaulting to InRange")
                    Return (mValue >= lowVal AndAlso mValue <= highVal, mValue.ToString(), $"InRange: {lowVal} <= [{mValue}] <= {highVal}")
            End Select
        End If
    End Function


    Public Function PowerDownBias(sVGG As String, sCurrent As String, logger As Logger) As Boolean
        Try
            logger.Info($"Set All VGG to {sVGG} V,delay 3 seconds...")
            If Not Set_Source_Supply("A", sVGG, sVGG, sCurrent, sCurrent, "I", logger) Then
                Throw New Exception("Failed to set VGG Channel A")
            End If

            If Not Set_Source_Supply("B", sVGG, sVGG, sCurrent, sCurrent, "I", logger) Then
                Throw New Exception("Failed to set VGG Channel B")
            End If
            Delay_mSec(3000)



            logger.Info("Turning off PS1, delay 5 seconds...")
            If Not Class_Power_Supply_UNIT.Command_Output_Enable_Disable(False) Then
                Throw New Exception(Class_Power_Supply_UNIT.Error_MSG)

            End If
            Delay_mSec(5000)

            logger.Info("Turning off PS2, delay 1 second...")
            EnableSourceMeter("A", False, logger)
            EnableSourceMeter("B", False, logger)

        Catch ex As Exception
            logger.Error("PowerDownSequence", ex)
        End Try




    End Function

#Region "File and Folder Operations"
    Public Function CopyFolder(sourcePath As String, destinationPath As String,
                            Optional overwrite As Boolean = True,
                            Optional logger As Logger = Nothing) As Boolean
        Try
            ' Validate source
            If String.IsNullOrEmpty(sourcePath) Then
                If logger IsNot Nothing Then logger.Error("Source path is null or empty")
                Return False
            End If

            If Not Directory.Exists(sourcePath) Then
                If logger IsNot Nothing Then logger.Error($"Source folder does not exist: {sourcePath}")
                Return False
            End If

            ' Validate destination
            If String.IsNullOrEmpty(destinationPath) Then
                If logger IsNot Nothing Then logger.Error("Destination path is null or empty")
                Return False
            End If

            If logger IsNot Nothing Then logger.Info($"Copying folder: {sourcePath} → {destinationPath}")

            ' Create destination directory
            If Not Directory.Exists(destinationPath) Then
                Directory.CreateDirectory(destinationPath)
                If logger IsNot Nothing Then logger.Info($"Created destination folder: {destinationPath}")
            End If

            ' Copy all files
            Dim fileCount As Integer = 0
            Dim files = Directory.GetFiles(sourcePath)

            For Each sourceFile In files
                Dim fileName = Path.GetFileName(sourceFile)
                Dim destFile = Path.Combine(destinationPath, fileName)

                Try
                    File.Copy(sourceFile, destFile, overwrite)
                    fileCount += 1

                    If logger IsNot Nothing Then
                        logger.Info($"✓ Copied: {fileName}")
                    End If

                Catch ex As Exception
                    If logger IsNot Nothing Then
                        logger.Warning($"❌ Failed to copy {fileName}: {ex.Message}")
                    End If
                End Try
            Next

            ' Copy all subdirectories recursively
            Dim dirCount As Integer = 0
            Dim directories = Directory.GetDirectories(sourcePath)

            For Each sourceDir In directories
                Dim dirName = Path.GetFileName(sourceDir)
                Dim destDir = Path.Combine(destinationPath, dirName)

                If CopyFolder(sourceDir, destDir, overwrite, logger) Then
                    dirCount += 1
                End If
            Next

            If logger IsNot Nothing Then
                logger.Info($"✓ Copy completed: {fileCount} files, {dirCount} directories")
            End If

            Return True

        Catch ex As Exception
            If logger IsNot Nothing Then
                logger.Error($"Copy folder error: {ex.Message}")
                logger.Error($"Stack trace: {ex.StackTrace}")
            End If
            Return False
        End Try
    End Function


    Public Function SyncFolderToServer(localPath As String, serverPath As String,
                                       Optional logger As Logger = Nothing) As Boolean
        Try
            ' Validate
            If String.IsNullOrEmpty(localPath) OrElse Not Directory.Exists(localPath) Then
                If logger IsNot Nothing Then logger.Error($"Local folder not found: {localPath}")
                Return False
            End If

            If String.IsNullOrEmpty(serverPath) Then
                If logger IsNot Nothing Then logger.Error("Server path is null or empty")
                Return False
            End If

            If logger IsNot Nothing Then logger.Info($"Syncing folder: {localPath} → {serverPath}")

            ' Create server directory if not exists
            If Not Directory.Exists(serverPath) Then
                Directory.CreateDirectory(serverPath)
                If logger IsNot Nothing Then logger.Info($"Created server folder: {serverPath}")
            End If

            ' Sync files
            Dim syncCount As Integer = 0
            Dim skipCount As Integer = 0
            Dim files = Directory.GetFiles(localPath)

            For Each localFile In files
                Dim fileName = Path.GetFileName(localFile)
                Dim serverFile = Path.Combine(serverPath, fileName)

                Try
                    Dim needCopy As Boolean = False

                    If Not File.Exists(serverFile) Then
                        ' Server file doesn't exist
                        needCopy = True
                    Else
                        ' Check if local file is newer
                        Dim localTime = File.GetLastWriteTime(localFile)
                        Dim serverTime = File.GetLastWriteTime(serverFile)

                        If localTime > serverTime Then
                            needCopy = True
                        End If
                    End If

                    If needCopy Then
                        File.Copy(localFile, serverFile, True)
                        syncCount += 1
                        If logger IsNot Nothing Then logger.Info($"✓ Synced: {fileName}")
                    Else
                        skipCount += 1
                        If logger IsNot Nothing Then logger.Info($"→ Skipped (up-to-date): {fileName}")
                    End If

                Catch ex As Exception
                    If logger IsNot Nothing Then logger.Warning($"❌ Failed to sync {fileName}: {ex.Message}")
                End Try
            Next

            ' Sync subdirectories
            Dim directories = Directory.GetDirectories(localPath)
            For Each localDir In directories
                Dim dirName = Path.GetFileName(localDir)
                Dim serverDir = Path.Combine(serverPath, dirName)
                SyncFolderToServer(localDir, serverDir, logger)
            Next

            If logger IsNot Nothing Then
                logger.Info($"✓ Sync completed: {syncCount} synced, {skipCount} skipped")
            End If

            Return True

        Catch ex As Exception
            If logger IsNot Nothing Then
                logger.Error($"Sync folder error: {ex.Message}")
            End If
            Return False
        End Try
    End Function


    Public Function IsNetworkPathAccessible(networkPath As String,
                                           Optional logger As Logger = Nothing) As Boolean
        Try
            If String.IsNullOrEmpty(networkPath) Then
                Return False
            End If

            ' Check if it's a network path
            If Not networkPath.StartsWith("\\") Then
                ' Local path
                Return Directory.Exists(networkPath)
            End If

            ' Try to access network path
            If Directory.Exists(networkPath) Then
                If logger IsNot Nothing Then logger.Info($"Network path accessible: {networkPath}")
                Return True
            Else
                If logger IsNot Nothing Then logger.Warning($"Network path not accessible: {networkPath}")
                Return False
            End If

        Catch ex As Exception
            If logger IsNot Nothing Then
                logger.Warning($"Network path check failed: {networkPath} - {ex.Message}")
            End If
            Return False
        End Try
    End Function


    Public Function CopyFolderWithRetry(sourcePath As String, destinationPath As String,
                                       Optional maxRetries As Integer = 3,
                                       Optional retryDelay As Integer = 2000,
                                       Optional logger As Logger = Nothing) As Boolean
        Dim attempt As Integer = 0

        While attempt < maxRetries
            attempt += 1

            If logger IsNot Nothing Then
                If attempt > 1 Then
                    logger.Info($"Retry attempt {attempt}/{maxRetries}...")
                End If
            End If

            If CopyFolder(sourcePath, destinationPath, True, logger) Then
                Return True
            End If

            If attempt < maxRetries Then
                If logger IsNot Nothing Then
                    logger.Info($"Waiting {retryDelay}ms before retry...")
                End If
                Threading.Thread.Sleep(retryDelay)
            End If
        End While

        If logger IsNot Nothing Then
            logger.Error($"Failed to copy folder after {maxRetries} attempts")
        End If

        Return False
    End Function


    Public Function GetFolderSize(folderPath As String) As Long
        Try
            If Not Directory.Exists(folderPath) Then
                Return 0
            End If

            Dim size As Long = 0

            ' Add file sizes
            For Each file In Directory.GetFiles(folderPath, "*", SearchOption.AllDirectories)
                Try
                    Dim fi As New FileInfo(file)
                    size += fi.Length
                Catch
                    ' Skip files that can't be accessed
                End Try
            Next

            Return size

        Catch ex As Exception
            Return 0
        End Try
    End Function


    Public Function FormatFileSize(bytes As Long) As String
        Try
            Const KB As Long = 1024
            Const MB As Long = KB * 1024
            Const GB As Long = MB * 1024

            If bytes >= GB Then
                Return $"{bytes / GB:F2} GB"
            ElseIf bytes >= MB Then
                Return $"{bytes / MB:F2} MB"
            ElseIf bytes >= KB Then
                Return $"{bytes / KB:F2} KB"
            Else
                Return $"{bytes} bytes"
            End If

        Catch ex As Exception
            Return "N/A"
        End Try
    End Function
#End Region


#Region "Parse Config COmport"
    ''' <summary>
    ''' Parse COM port configuration string
    ''' Format: "COMx,baudrate,databit,parity,stopbit"
    ''' Example: "3,115200,8,N,1" or "COM3,115200,8,N,1"
    ''' </summary>
    ''' <param name="configString">Config string from INI file</param>
    ''' <param name="config">Output Comport_Config structure</param>
    ''' <returns>True if parse successful, False otherwise</returns>
    Public Function ParseComportConfig(configString As String, ByRef config As Comport_Config) As Boolean
        Try
            ' Validate input
            If String.IsNullOrEmpty(configString) Then
                Return False
            End If

            ' Split by comma
            Dim parts = configString.Split(","c).Select(Function(p) p.Trim()).ToArray()

            ' Validate parts count
            If parts.Length <> 5 Then
                Return False
            End If

            ' Parse COM port (handle both "3" and "COM3" format)
            Dim comPort = parts(0).ToUpper()
            If Not comPort.StartsWith("COM") Then
                comPort = "COM" & comPort
            End If
            config.Com = comPort

            ' Parse Baud Rate
            Dim baudRate As Integer
            If Not Integer.TryParse(parts(1), baudRate) Then
                Return False
            End If
            config.BaudRate = baudRate

            ' Parse Data Bits
            Dim dataBit As Integer
            If Not Integer.TryParse(parts(2), dataBit) Then
                Return False
            End If
            If dataBit < 5 OrElse dataBit > 8 Then
                Return False ' Data bits must be 5-8
            End If
            config.Databit = dataBit

            ' Parse Parity (N=None, E=Even, O=Odd, M=Mark, S=Space)
            Dim parity = parts(3).ToUpper()
            If Not "NEOMS".Contains(parity) Then
                Return False
            End If
            config._Parity = parity

            ' Parse Stop Bits
            Dim stopBit As Integer
            If Not Integer.TryParse(parts(4), stopBit) Then
                Return False
            End If
            If stopBit < 1 OrElse stopBit > 2 Then
                Return False ' Stop bits must be 1 or 2
            End If
            config.Stopbit = stopBit

            Return True

        Catch ex As Exception
            Return False
        End Try
    End Function

    ''' <summary>
    ''' Parse COM port configuration with logging
    ''' </summary>
    Public Function ParseComportConfig(configString As String, ByRef config As Comport_Config,
                                  Optional logger As Logger = Nothing) As Boolean
        Try
            Dim success = ParseComportConfig(configString, config)

            If success Then
                If logger IsNot Nothing Then
                    logger.Info($"✓ COM Port Config parsed successfully:")
                    logger.Info($"Port: {config.Com}")
                    logger.Info($"Baud Rate: {config.BaudRate}")
                    logger.Info($"Data Bits: {config.Databit}")
                    logger.Info($"Parity: {GetParityFullName(config._Parity)}")
                    logger.Info($"Stop Bits: {config.Stopbit}")
                End If
            Else
                If logger IsNot Nothing Then
                    logger.Error($"❌ Failed to parse COM port config: {configString}")
                    logger.Error("Expected format: 'COMx,baudrate,databit,parity,stopbit'")
                    logger.Error("Example: '3,115200,8,N,1' or 'COM3,115200,8,N,1'")
                End If
            End If

            Return success

        Catch ex As Exception
            If logger IsNot Nothing Then
                logger.Error($"Parse COM port config error: {ex.Message}")
            End If
            Return False
        End Try
    End Function

    ''' <summary>
    ''' Get full parity name
    ''' </summary>
    Private Function GetParityFullName(parityChar As String) As String
        Select Case parityChar.ToUpper()
            Case "N"
                Return "None"
            Case "E"
                Return "Even"
            Case "O"
                Return "Odd"
            Case "M"
                Return "Mark"
            Case "S"
                Return "Space"
            Case Else
                Return "Unknown"
        End Select
    End Function

    ''' <summary>
    ''' Convert config to string (for display/log)
    ''' </summary>
    Public Function ComportConfigToString(config As Comport_Config) As String
        Return $"{config.Com},{config.BaudRate},{config.Databit},{config._Parity},{config.Stopbit}"
    End Function

    ''' <summary>
    ''' Validate COM port configuration
    ''' </summary>
    Public Function ValidateComportConfig(config As Comport_Config, Optional logger As Logger = Nothing) As Boolean
        Try
            Dim isValid As Boolean = True

            ' Validate COM port
            If String.IsNullOrEmpty(config.Com) OrElse Not config.Com.StartsWith("COM") Then
                If logger IsNot Nothing Then logger.Error("❌ Invalid COM port")
                isValid = False
            End If

            ' Validate Baud Rate (common rates)
            Dim validBaudRates = {300, 600, 1200, 2400, 4800, 9600, 14400, 19200, 38400, 57600, 115200, 230400, 460800, 921600}
            If Not validBaudRates.Contains(config.BaudRate) Then
                If logger IsNot Nothing Then logger.Warning($"⚠️ Uncommon baud rate: {config.BaudRate}")
            End If

            ' Validate Data Bits
            If config.Databit < 5 OrElse config.Databit > 8 Then
                If logger IsNot Nothing Then logger.Error($"❌ Invalid data bits: {config.Databit} (must be 5-8)")
                isValid = False
            End If

            ' Validate Parity
            If Not "NEOMS".Contains(config._Parity.ToUpper()) Then
                If logger IsNot Nothing Then logger.Error($"❌ Invalid parity: {config._Parity} (must be N/E/O/M/S)")
                isValid = False
            End If

            ' Validate Stop Bits
            If config.Stopbit < 1 OrElse config.Stopbit > 2 Then
                If logger IsNot Nothing Then logger.Error($"❌ Invalid stop bits: {config.Stopbit} (must be 1 or 2)")
                isValid = False
            End If

            Return isValid

        Catch ex As Exception
            If logger IsNot Nothing Then logger.Error($"Validation error: {ex.Message}")
            Return False
        End Try
    End Function
#End Region

#End Region





End Module
