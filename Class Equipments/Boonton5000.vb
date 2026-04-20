' ======================================================================
' BoontonRTP.vb
' Interop สำหรับ PwrSnsrLib64.dll ของ Boonton RTP Power Sensor
' ครอบคลุมหัวข้อ 1.1–1.20 และโครงสร้างข้อมูล 2.1–2.3
' - CallingConvention = Cdecl
' - Channel เป็น String (เช่น "CH1") ตามที่ผู้ใช้ต้องการ
' - ใช้ชนิด Double/Single ให้ตรงกับ header: double→Double, float→Single
' - เพิ่ม Enums ให้ครบตรงกับ header
' - มีฟังก์ชันช่วย SetDllDirectory เพื่อให้ Loader เห็น DLL path ที่มีช่องว่าง
' ======================================================================

Option Strict On
Option Explicit On
Imports System.Runtime.InteropServices
Imports System.Text
Imports System.IO
Imports RF_TEST.Boonton5000

' ===== Namespace สำหรับ Enums (ตรงตาม header) =====
Namespace Boonton5000

    Public Enum PwrSnsrAcquisitionStatusEnum As Integer
        PwrSnsrAcqInProgress = 0
        PwrSnsrAcqComplete = 1
        PwrSnsrAcqStatusUnknown = -1
    End Enum

    Public Enum PwrSnsrTriggerModeEnum As Integer
        PwrSnsrTriggerModeNormal = 1
        PwrSnsrTriggerModeAuto = 2
        PwrSnsrTriggerModeAutoLevel = 3
        PwrSnsrTriggerModeFreerun = 4
    End Enum

    Public Enum PwrSnsrTriggerSlopeEnum As Integer
        PwrSnsrTriggerSlopeNegative = 0
        PwrSnsrTriggerSlopePositive = 1
    End Enum

    Public Enum PwrSnsrTriggerPositionEnum As Integer
        PwrSnsrTriggerPositionLeft = 0
        PwrSnsrTriggerPositionMiddle = 1
        PwrSnsrTriggerPositionRight = 2
    End Enum

    Public Enum PwrSnsrTriggerSourceEnum As Integer
        PwrSnsrTriggerSourceChannel1 = 0
        PwrSnsrTriggerSourceChannel2 = 1
        PwrSnsrTriggerSourceExternal = 2
        PwrSnsrTriggerSourceChannel3 = 3
        PwrSnsrTriggerSourceChannel4 = 4
        PwrSnsrTriggerSourceChannel5 = 5
        PwrSnsrTriggerSourceChannel6 = 6
        PwrSnsrTriggerSourceChannel7 = 7
        PwrSnsrTriggerSourceChannel8 = 8
        PwrSnsrTriggerSourceChannel9 = 9
        PwrSnsrTriggerSourceChannel10 = 10
        PwrSnsrTriggerSourceChannel11 = 11
        PwrSnsrTriggerSourceChannel12 = 12
        PwrSnsrTriggerSourceChannel13 = 13
        PwrSnsrTriggerSourceChannel14 = 14
        PwrSnsrTriggerSourceChannel15 = 15
        PwrSnsrTriggerSourceChannel16 = 16
        PwrSnsrTriggerSourceIndependent = 17
    End Enum

    Public Enum PwrSnsrUnitsEnum As Integer
        PwrSnsrUnitsdBm = 0
        PwrSnsrUnitswatts = 1
        PwrSnsrUnitsvolts = 2
        PwrSnsrUnitsDBV = 3
        PwrSnsrUnitsDBMV = 4
        PwrSnsrUnitsDBUV = 5
    End Enum

    Public Enum PwrSnsrMarkerNumberEnum As Integer
        PwrSnsrMarkerNumberMarker1 = 1
        PwrSnsrMarkerNumberMarker2 = 2
    End Enum

    Public Enum PwrSnsrBandwidthEnum As Integer
        PwrSnsrBandwidthHigh = 0
        PwrSnsrBandwidthLow = 1
    End Enum

    Public Enum PwrSnsrFilterStateEnum As Integer
        PwrSnsrFilterStateOff = 0
        PwrSnsrFilterStateOn = 1
        PwrSnsrFilterStateAuto = 2
    End Enum

    Public Enum PwrSnsrPulseUnitsEnum As Integer
        PwrSnsrPulseUnitsWatts = 0
        PwrSnsrPulseUnitsVolts = 1
    End Enum

    Public Enum PwrSnsrCondCodeEnum As Integer
        PwrSnsrCondCodeMeasurementStopped = -1
        PwrSnsrCondCodeError = 0
        PwrSnsrCondCodeNormal = 1
        PwrSnsrCondCodeUnderrange = 2
        PwrSnsrCondCodeOverrange = 3
    End Enum

    Public Enum PwrSnsrTriggerStatusEnum As Integer
        PwrSnsrTriggerStatusStopped = 0
        PwrSnsrTriggerStatusPretrig = 1
        PwrSnsrTriggerStatusWaiting = 2
        PwrSnsrTriggerStatusAcquiringNew = 3
        PwrSnsrTriggerStatusAutoTrig = 4
        PwrSnsrTriggerStatusFreerun = 5
        PwrSnsrTriggerStatusTriggered = 6
        PwrSnsrTriggerStatusRunning = 7
    End Enum

    Public Enum PwrSnsrTermActionEnum As Integer
        PwrSnsrTermActionStop = 0
        PwrSnsrTermActionRestart = 1
        PwrSnsrTermActionDecimate = 2
    End Enum

    Public Enum PwrSnsrHoldoffModeEnum As Integer
        PwrSnsrHoldoffModeNormal = 1
        PwrSnsrHoldoffModeGap = 2
    End Enum

    Public Enum PwrSnsrStatGatingEnum As Integer
        PwrSnsrStatGatingFreeRun = 0
        PwrSnsrStatGatingMarkers = 1
    End Enum

    Public Enum PwrSnsrTrigOutModeEnum As Integer
        PwrSnsrTrigOutModeMioOff = 0
        PwrSnsrTrigOutModeMioPullUp = 1
        PwrSnsrTrigOutModeMioTtl0 = 2
        PwrSnsrTrigOutModeMioTbRef = 3
        PwrSnsrTrigOutModeMioSweepHigh = 4
        PwrSnsrTrigOutModeMioSweepLow = 5
        PwrSnsrTrigOutModeMioTrigHigh = 6
        PwrSnsrTrigOutModeMioTrigLow = 7
        PwrSnsrTrigOutModeMioMaster = 8
        PwrSnsrTrigOutModeMioSlave = 9
    End Enum

    Public Enum PwrSnsrMeasBuffGateEnum As Integer
        PwrSnsrMeasBuffGateBurst = 0
        PwrSnsrMeasBuffGateMarker = 1
        PwrSnsrMeasBuffGateExtGate = 2
        PwrSnsrMeasBuffGatePeriodic = 3
        PwrSnsrMeasBuffGateExtTrig = 4
    End Enum

    Public Enum PwrSnsrMeasBuffStartModeEnum As Integer
        PwrSnsrMeasBuffStartModeImmediate = 1
        PwrSnsrMeasBuffStartModeExternalEnable = 2
        PwrSnsrMeasBuffStartModeExternalStart = 3
    End Enum

    Public Enum PwrSnsrMeasBuffStopReasonEnum As Integer
        PwrSnsrMeasBuffStopReasonNone = 0
        PwrSnsrMeasBuffStopReasonCountReached = 1
        PwrSnsrMeasBuffStopReasonTimedOut = 2
        PwrSnsrMeasBuffStopReasonBufferOverran = 3
    End Enum

    <Flags>
    Public Enum PwrSnsrRdgsEnableFlag As Integer
        PwrSnsrSequenceEnable = 1
        PwrSnsrStartTimeEnable = 2
        PwrSnsrDurationEnable = 4
        PwrSnsrMinEnable = 8
        PwrSnsrAvgEnable = 16
        PwrSnsrMaxEnable = 32
    End Enum

    Public Enum PwrSnsrErrorCodesEnum As Integer
        PWR_SNSR_IO_GENERAL = -2147204588
        PWR_SNSR_IO_TIMEOUT = -2147204587
        PWR_SNSR_MODEL_NOT_SUPPORTED = -2147204586
        PWR_SNSR_INV_PARAMETER = -1073807240
        PWR_SNSR_ERROR_INVALID_SESSION_HANDLE = -1074130544
        PWR_SNSR_ERROR_STATUS_NOT_AVAILABLE = -1074134947
        PWR_SNSR_ERROR_RESET_FAILED = -1074134945
        PWR_SNSR_ERROR_RESOURCE_UNKNOWN = -1074134944
        PWR_SNSR_ERROR_ALREADY_INITIALIZED = -1074134943
        PWR_SNSR_ERROR_OUT_OF_MEMORY = -1074134954
        PWR_SNSR_ERROR_OPERATION_PENDING = -1074134953
        PWR_SNSR_ERROR_NULL_POINTER = -1074134952
        PWR_SNSR_ERROR_UNEXPECTED_RESPONSE = -1074134951
        PWR_SNSR_ERROR_NOT_INITIALIZED = -1074135011
        PWR_SNSR_ERROR_CHAN_NOT_AVAIL = -1074135012
        PWR_SNSR_ERROR_FIRMWARE = -2147204589
        PWR_SNSR_LIBUSB_ERROR_IO = -1
        PWR_SNSR_LIBUSB_ERROR_INVALID_PARAM = -2
        PWR_SNSR_LIBUSB_ERROR_ACCESS = -3
        PWR_SNSR_LIBUSB_ERROR_NO_DEVICE = -4
        PWR_SNSR_LIBUSB_ERROR_NOT_FOUND = -5
        PWR_SNSR_LIBUSB_ERROR_BUSY = -6
        PWR_SNSR_LIBUSB_ERROR_TIMEOUT = -7
        PWR_SNSR_LIBUSB_ERROR_OVERFLOW = -8
        PWR_SNSR_LIBUSB_ERROR_PIPE = -9
        PWR_SNSR_LIBUSB_ERROR_INTERRUPTED = -10
        PWR_SNSR_LIBUSB_ERROR_NO_MEM = -11
        PWR_SNSR_LIBUSB_ERROR_NOT_SUPPORTED = -12
        PWR_SNSR_LIBUSB_ERROR_OTHER = -99
    End Enum

    ' --- Simulation enums (ถ้ามีใช้งาน) ---
    Public Enum PwrSnsrSimSignalType As Integer
        PwrSnsrSimSignalPeriodic = 0
        PwrSnsrSimSignalBurst = 1
    End Enum

    Public Enum PwrSnsrSignalUnits As Integer
        PwrSnsrSignalUnitsdBm = 0
        PwrSnsrSignalUnitsWatts = 1
    End Enum

    Public Enum PwrSnsrSimParamWeight As Integer
        PwrSnsrWeightNone = 0
        PwrSnsrWeightLight = 1
        PwrSnsrWeightMedium = 2
        PwrSnsrWeightHeavy = 3
    End Enum

End Namespace

' ===== คลาส Interop หลัก =====
Public NotInheritable Class BoontonRTP5000
    Private Sub New()
    End Sub

#Region "Logging"

    ' Logger แบบเดียวกับ Class_Arduino_Comport: Action(Of String)
    Public Shared Property Logger As Action(Of String) = Sub(msg) Debug.Print(msg) ' default ไปที่ Debug
    Public Shared Property EnableLogging As Boolean = True
    Public Shared Property LogTimestamp As Boolean = True
    Public Shared Property LogTag As String = "RTP" ' ปรับ prefix ได้

    Public Shared Property devicehandle As Integer = 0 ' ปรับ prefix ได้

    Public Shared Property Prefix_BOONTON As String = "BOONTONXXX"

    Private Shared Function TS() As String
        Return If(LogTimestamp, DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "")
    End Function

    Private Shared Sub Log(msg As String)
        If Not EnableLogging Then Return
        Dim line = $"{Prefix_BOONTON}: {msg}"
        Try
            Logger?.Invoke(line)
        Catch
            ' ป้องกัน logger ภายนอก throw
            Debug.Print(line)
        End Try
    End Sub

    Private Shared Sub LogWarn(msg As String)
        Log("[WARN] " & msg)
    End Sub

    Private Shared Sub LogErr(msg As String)
        Log("[ERR] " & msg)
    End Sub

#End Region

#Region "0. DLL Loader / Constants"
    Public Const DllName As String = "PwrSnsrLib64.dll"
    Private Const DLL_CALLCONV As CallingConvention = CallingConvention.Cdecl

    <DllImport("kernel32.dll", SetLastError:=True, CharSet:=CharSet.Unicode)>
    Private Shared Function SetDllDirectory(lpPathName As String) As Boolean
    End Function

    ''' <summary>ตั้งโฟลเดอร์ของ DLL ให้ Windows Loader มองเห็น</summary>
    Public Shared Sub UseDllFolder(pathToFolder As String)
        If String.IsNullOrWhiteSpace(pathToFolder) OrElse Not Directory.Exists(pathToFolder) Then
            Throw New DirectoryNotFoundException("DLL folder not found: " & pathToFolder)
        Else
            Log($"Setting DLL folder: {pathToFolder} successfully")
        End If
        If Not SetDllDirectory(pathToFolder) Then
            Throw New System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error(), "SetDllDirectory failed.")
        Else
            Log("SetDllDirectory succeeded.")
        End If
    End Sub
#End Region

#Region "0.1 Error Handling Functions"
    ''' <summary>
    ''' ตรวจสอบ return code และ throw exception หาก error
    ''' </summary>
    Public Shared Sub CheckResultCode(returnCode As Integer, functionName As String)
        If returnCode = 0 Then
            Log($"[OK] {functionName}")
            Exit Sub
        End If

        Dim errorMsg As String = GetErrorMessage(returnCode, functionName)
        Log($"[ERR] {functionName} rc={returnCode} -> {errorMsg}")
        Throw New BoontonException(errorMsg, returnCode)
    End Sub

    ''' <summary>
    ''' แปลง error code เป็นข้อความที่อ่านได้
    ''' </summary>
    Public Shared Function GetErrorMessage(errorCode As Integer, functionName As String) As String
        Dim errorName As String = GetErrorCodeName(errorCode)
        Return $"{functionName} failed with error code {errorCode} ({errorName})"
    End Function

    ''' <summary>
    ''' แปลง error code เป็นชื่อ error
    ''' </summary>
    Private Shared Function GetErrorCodeName(errorCode As Integer) As String
        Select Case errorCode
            Case Boonton5000.PwrSnsrErrorCodesEnum.PWR_SNSR_IO_GENERAL
                Return "IO_GENERAL"
            Case Boonton5000.PwrSnsrErrorCodesEnum.PWR_SNSR_IO_TIMEOUT
                Return "IO_TIMEOUT"
            Case Boonton5000.PwrSnsrErrorCodesEnum.PWR_SNSR_MODEL_NOT_SUPPORTED
                Return "MODEL_NOT_SUPPORTED"
            Case Boonton5000.PwrSnsrErrorCodesEnum.PWR_SNSR_INV_PARAMETER
                Return "INVALID_PARAMETER"
            Case Boonton5000.PwrSnsrErrorCodesEnum.PWR_SNSR_ERROR_INVALID_SESSION_HANDLE
                Return "INVALID_SESSION_HANDLE"
            Case Boonton5000.PwrSnsrErrorCodesEnum.PWR_SNSR_ERROR_STATUS_NOT_AVAILABLE
                Return "STATUS_NOT_AVAILABLE"
            Case Boonton5000.PwrSnsrErrorCodesEnum.PWR_SNSR_ERROR_RESET_FAILED
                Return "RESET_FAILED"
            Case Boonton5000.PwrSnsrErrorCodesEnum.PWR_SNSR_ERROR_RESOURCE_UNKNOWN
                Return "RESOURCE_UNKNOWN"
            Case Boonton5000.PwrSnsrErrorCodesEnum.PWR_SNSR_ERROR_ALREADY_INITIALIZED
                Return "ALREADY_INITIALIZED"
            Case Boonton5000.PwrSnsrErrorCodesEnum.PWR_SNSR_ERROR_OUT_OF_MEMORY
                Return "OUT_OF_MEMORY"
            Case Boonton5000.PwrSnsrErrorCodesEnum.PWR_SNSR_ERROR_OPERATION_PENDING
                Return "OPERATION_PENDING"
            Case Boonton5000.PwrSnsrErrorCodesEnum.PWR_SNSR_ERROR_NULL_POINTER
                Return "NULL_POINTER"
            Case Boonton5000.PwrSnsrErrorCodesEnum.PWR_SNSR_ERROR_UNEXPECTED_RESPONSE
                Return "UNEXPECTED_RESPONSE"
            Case Boonton5000.PwrSnsrErrorCodesEnum.PWR_SNSR_ERROR_NOT_INITIALIZED
                Return "NOT_INITIALIZED"
            Case Boonton5000.PwrSnsrErrorCodesEnum.PWR_SNSR_ERROR_CHAN_NOT_AVAIL
                Return "CHANNEL_NOT_AVAILABLE"
            Case Boonton5000.PwrSnsrErrorCodesEnum.PWR_SNSR_ERROR_FIRMWARE
                Return "FIRMWARE_ERROR"
            Case Else
                Return "UNKNOWN_ERROR"
        End Select
    End Function
#End Region

    ' ======================================================================
    ' 1.1 SCPI
    ' ======================================================================
#Region "1.1 SCPI"
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_SendSCPICommand(vi As Integer, command As String) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_ReadSCPI(vi As Integer,
                                            valueBufferSize As Integer,
                                            ByRef valueActualSize As Integer,
                                            <[In](), Out()> value() As Byte,
                                            timeout As Integer) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_SendSCPIToNamedParser(vi As Integer, name As String, command As String) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_ReadSCPIFromNamedParser(vi As Integer,
                                                           name As String,
                                                           valueBufferSize As Integer,
                                                           ByRef valueActualSize As Integer,
                                                           <[In](), Out()> value() As Byte,
                                                           timeout As Integer) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_SendSCPIBytes(vi As Integer, commandBufferSize As Integer, <[In]()> command() As Byte) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_ReadSCPIBytes(vi As Integer, valueBufferSize As Integer, <[In](), Out()> value() As Byte, ByRef valueActualSize As Integer, timeout As Integer) As Integer
    End Function

    ' Helper
    Public Shared Function ReadScpiString(vi As Integer, Optional bufferSize As Integer = 4096, Optional timeoutMs As Integer = -2) As String
        Dim buf(bufferSize - 1) As Byte
        Dim actual As Integer = 0
        Dim rc = PwrSnsr_ReadSCPI(vi, bufferSize, actual, buf, timeoutMs)
        If rc <> 0 Then Throw New InvalidOperationException($"PwrSnsr_ReadSCPI rc={rc}")
        Return Encoding.ASCII.GetString(buf, 0, Math.Max(actual, 0)).TrimEnd(ChrW(0))
    End Function
#End Region

    ' ======================================================================
    ' 1.2 Session Management
    ' ======================================================================
#Region "1.2 Session"
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_FindResources(delimiter As String, valBufferSize As Integer, <Out()> val As StringBuilder) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_init(resourceName As String, ByRef vi As Integer) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_close(vi As Integer) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_reset(vi As Integer) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_self_test(vi As Integer, ByRef testResult As Integer) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_ClearError(vi As Integer) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetError(vi As Integer, ByRef errorCode As Integer, errorDescriptionBufferSize As Integer, <Out()> errorDescription As StringBuilder) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_SetTimeOut(vi As Integer, milliseconds As Integer) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetTimeOut(vi As Integer, ByRef val As Integer) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_SetFetchLatency(vi As Integer, latency As Integer) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetFetchLatency(vi As Integer, ByRef latency As Integer) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetMinimumSupportedFirmware(ByRef versionYYYYMMDD As Integer) As Integer
    End Function
#End Region

    ' ======================================================================
    ' 1.3 Measurements (เฉพาะชุดหลักที่พบบ่อย)
    ' ======================================================================
#Region "1.3 Measurements"
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_FetchCWArray(vi As Integer, channel As String, ByRef conCode As PwrSnsrCondCodeEnum, ByRef val As Single) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_FetchCWPower(vi As Integer, channel As String, ByRef condCode As Integer, ByRef val As Single) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_MeasurePower(vi As Integer, channel As String, ByRef condCode As Integer, ByRef val As Single) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_MeasureVoltage(vi As Integer, channel As String, ByRef condCode As Integer, ByRef val As Single) As Integer
    End Function

    ' Array metrics (Power / Time)
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_FetchPowerArray(vi As Integer, channel As String,
                                                   ByRef pulsePeak As Single, ByRef pulsePeakValid As Integer,
                                                   ByRef pulseCycleAvg As Single, ByRef pulseCycleAvgValid As Integer,
                                                   ByRef pulseOnAvg As Single, ByRef pulseOnValid As Integer,
                                                   ByRef ieeeTop As Single, ByRef ieeeTopValid As Integer,
                                                   ByRef ieeeBottom As Single, ByRef ieeeBottomValid As Integer,
                                                   ByRef overshoot As Single, ByRef overshootValid As Integer,
                                                   ByRef droop As Single, ByRef droopValid As Integer) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_FetchTimeArray(vi As Integer, channel As String,
                                                  ByRef frequency As Single, ByRef frequencyValid As Integer,
                                                  ByRef period As Single, ByRef periodValid As Integer,
                                                  ByRef width As Single, ByRef widthValid As Integer,
                                                  ByRef offtime As Single, ByRef offtimeValid As Integer,
                                                  ByRef dutyCycle As Single, ByRef dutyCycleValid As Integer,
                                                  ByRef riseTime As Single, ByRef riseTimeValid As Integer,
                                                  ByRef fallTime As Single, ByRef fallTimeValid As Integer,
                                                  ByRef edgeDelay As Single, ByRef edgeDelayValid As Integer,
                                                  ByRef skew As Single, ByRef skewValid As Integer) As Integer
    End Function



    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_FetchCWArray(vi As Integer, channel As String,
  ByRef PeakAverage As Single, ByRef PeakAverageValid As PwrSnsrCondCodeEnum,
  ByRef PeakMax As Single, ByRef PeakMaxValid As PwrSnsrCondCodeEnum,
  ByRef PeakMin As Single, ByRef PeakMinValid As PwrSnsrCondCodeEnum,
  ByRef PeakToAvgRatio As Single, ByRef PeakToAvgRatioValid As PwrSnsrCondCodeEnum
) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_FetchCWPower(vi As Integer, channel As String,
  ByRef CondCode As PwrSnsrCondCodeEnum, ByRef Val As Single
) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_FetchDutyCycle(vi As Integer, channel As String,
  ByRef IsValid As PwrSnsrCondCodeEnum, ByRef Val As Single
) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_FetchEdgeDelay(vi As Integer, channel As String,
  ByRef IsValid As PwrSnsrCondCodeEnum, ByRef Val As Single
) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_FetchFallTime(vi As Integer, channel As String,
  ByRef IsValid As PwrSnsrCondCodeEnum, ByRef Val As Single
) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_FetchIEEEBottom(vi As Integer, channel As String,
  ByRef IsValid As PwrSnsrCondCodeEnum, ByRef Val As Single
) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_FetchIEEETop(vi As Integer, channel As String,
  ByRef IsValid As PwrSnsrCondCodeEnum, ByRef Val As Single
) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_FetchOfftime(vi As Integer, channel As String,
  ByRef IsValid As PwrSnsrCondCodeEnum, ByRef Val As Single
) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_FetchOvershoot(vi As Integer, channel As String,
  ByRef IsValid As PwrSnsrCondCodeEnum, ByRef Val As Single
) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_FetchPeriod(vi As Integer, channel As String,
  ByRef IsValid As PwrSnsrCondCodeEnum, ByRef Val As Single
) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_FetchPowerArray(vi As Integer, channel As String,
  ByRef PulsePeak As Single, ByRef PulsePeakValid As PwrSnsrCondCodeEnum,
  ByRef PulseCycleAvg As Single, ByRef PulseCycleAvgValid As PwrSnsrCondCodeEnum,
  ByRef PulseOnAvg As Single, ByRef PulseOnValid As PwrSnsrCondCodeEnum,
  ByRef IEEETop As Single, ByRef IEEETopValid As PwrSnsrCondCodeEnum,
  ByRef IEEEBottom As Single, ByRef IEEEBottomValid As PwrSnsrCondCodeEnum,
  ByRef Overshoot As Single, ByRef OvershootValid As PwrSnsrCondCodeEnum,
  ByRef Droop As Single, ByRef DroopValid As PwrSnsrCondCodeEnum
) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_FetchPRF(vi As Integer, channel As String,
  ByRef IsValid As PwrSnsrCondCodeEnum, ByRef Val As Single
) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_FetchPulseCycleAvg(vi As Integer, channel As String,
  ByRef IsValid As PwrSnsrCondCodeEnum, ByRef Val As Single
) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_FetchPulseOnAverage(vi As Integer, channel As String,
  ByRef IsValid As PwrSnsrCondCodeEnum, ByRef Val As Single
) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_FetchPulsePeak(vi As Integer, channel As String,
  ByRef IsValid As PwrSnsrCondCodeEnum, ByRef Val As Single
) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_FetchRiseTime(vi As Integer, channel As String,
  ByRef IsValid As PwrSnsrCondCodeEnum, ByRef Val As Single
) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_FetchTimeArray(vi As Integer, channel As String,
  ByRef Frequency As Single, ByRef FrequencyValid As PwrSnsrCondCodeEnum,
  ByRef Period As Single, ByRef PeriodValid As PwrSnsrCondCodeEnum,
  ByRef Width As Single, ByRef WidthValid As PwrSnsrCondCodeEnum,
  ByRef Offtime As Single, ByRef OfftimeValid As PwrSnsrCondCodeEnum,
  ByRef DutyCycle As Single, ByRef DutyCycleValid As PwrSnsrCondCodeEnum,
  ByRef RiseTime As Single, ByRef RiseTimeValid As PwrSnsrCondCodeEnum,
  ByRef FallTime As Single, ByRef FallTimeValid As PwrSnsrCondCodeEnum,
  ByRef EdgeDelay As Single, ByRef EdgeDelayValid As PwrSnsrCondCodeEnum,
  ByRef Skew As Single, ByRef SkewValid As PwrSnsrCondCodeEnum
) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_FetchWaveform(vi As Integer, channel As String,
  WaveformArrayBufferSize As Integer, WaveformArray() As Single,
  ByRef WaveformArrayActualSize As Integer
) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_FetchWaveformMinMax(vi As Integer, channel As String,
  MinWaveformBufferSize As Integer, MinWaveform() As Single, ByRef MinWaveformActualSize As Integer,
  MaxWaveformBufferSize As Integer, MaxWaveform() As Single, ByRef MaxWaveformActualSize As Integer,
  WaveformArrayBufferSize As Integer, WaveformArray() As Single, ByRef WaveformArrayActualSize As Integer
) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_FetchWidth(vi As Integer, channel As String,
  ByRef IsValid As PwrSnsrCondCodeEnum, ByRef Val As Single
) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_MeasurePower(vi As Integer, channel As String,
  ByRef CondCode As PwrSnsrCondCodeEnum, ByRef Val As Single
) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_MeasureVoltage(vi As Integer, channel As String,
  ByRef CondCode As PwrSnsrCondCodeEnum, ByRef Val As Single
) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_ReadCWArray(vi As Integer, channel As String,
  ByRef PeakAverage As Single, ByRef PeakAverageValid As PwrSnsrCondCodeEnum,
  ByRef PeakMax As Single, ByRef PeakMaxValid As PwrSnsrCondCodeEnum,
  ByRef PeakMin As Single, ByRef PeakMinValid As PwrSnsrCondCodeEnum,
  ByRef PeakToAvgRatio As Single, ByRef PeakToAvgRatioValid As PwrSnsrCondCodeEnum
) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_ReadCWPower(vi As Integer, channel As String,
  ByRef IsValid As PwrSnsrCondCodeEnum, ByRef Val As Single
) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_ReadDutyCycle(vi As Integer, channel As String,
  ByRef CondCode As PwrSnsrCondCodeEnum, ByRef Val As Single
) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_ReadEdgeDelay(vi As Integer, channel As String,
  ByRef CondCode As PwrSnsrCondCodeEnum, ByRef Val As Single
) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_ReadFallTime(vi As Integer, channel As String,
  ByRef CondCode As PwrSnsrCondCodeEnum, ByRef Val As Single
) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_ReadIEEEBottom(vi As Integer, channel As String,
  ByRef CondCode As PwrSnsrCondCodeEnum, ByRef Val As Single
) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_ReadIEEETop(vi As Integer, channel As String,
  ByRef CondCode As PwrSnsrCondCodeEnum, ByRef Val As Single
) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_ReadOfftime(vi As Integer, channel As String,
  ByRef CondCode As PwrSnsrCondCodeEnum, ByRef Val As Single
) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_ReadOvershoot(vi As Integer, channel As String,
  ByRef CondCode As PwrSnsrCondCodeEnum, ByRef Val As Single
) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_ReadPeriod(vi As Integer, channel As String,
  ByRef CondCode As PwrSnsrCondCodeEnum, ByRef Val As Single
) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_ReadPowerArray(vi As Integer, channel As String,
  ByRef PulsePeak As Single, ByRef PulsePeakValid As PwrSnsrCondCodeEnum,
  ByRef PulseCycleAvg As Single, ByRef PulseCycleAvgValid As PwrSnsrCondCodeEnum,
  ByRef PulseOnAvg As Single, ByRef PulseOnValid As PwrSnsrCondCodeEnum,
  ByRef IEEETop As Single, ByRef IEEETopValid As PwrSnsrCondCodeEnum,
  ByRef IEEEBottom As Single, ByRef IEEEBottomValid As PwrSnsrCondCodeEnum,
  ByRef Overshoot As Single, ByRef OvershootValid As PwrSnsrCondCodeEnum,
  ByRef Droop As Single, ByRef DroopValid As PwrSnsrCondCodeEnum
) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_ReadPRF(vi As Integer, channel As String,
  ByRef CondCode As PwrSnsrCondCodeEnum, ByRef Val As Single
) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_ReadPulseCycleAvg(vi As Integer, channel As String,
  ByRef CondCode As PwrSnsrCondCodeEnum, ByRef Val As Single
) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_ReadPulseOnAverage(vi As Integer, channel As String,
  ByRef CondCode As PwrSnsrCondCodeEnum, ByRef Val As Single
) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_ReadPulsePeak(vi As Integer, channel As String,
  ByRef CondCode As PwrSnsrCondCodeEnum, ByRef Val As Single
) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_ReadRiseTime(vi As Integer, channel As String,
  ByRef CondCode As PwrSnsrCondCodeEnum, ByRef Val As Single
) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_ReadTimeArray(vi As Integer, channel As String,
  ByRef Frequency As Single, ByRef FrequencyValid As PwrSnsrCondCodeEnum,
  ByRef Period As Single, ByRef PeriodValid As PwrSnsrCondCodeEnum,
  ByRef Width As Single, ByRef WidthValid As PwrSnsrCondCodeEnum,
  ByRef Offtime As Single, ByRef OfftimeValid As PwrSnsrCondCodeEnum,
  ByRef DutyCycle As Single, ByRef DutyCycleValid As PwrSnsrCondCodeEnum,
  ByRef RiseTime As Single, ByRef RiseTimeValid As PwrSnsrCondCodeEnum,
  ByRef FallTime As Single, ByRef FallTimeValid As PwrSnsrCondCodeEnum,
  ByRef EdgeDelay As Single, ByRef EdgeDelayValid As PwrSnsrCondCodeEnum,
  ByRef Skew As Single, ByRef SkewValid As PwrSnsrCondCodeEnum
) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_ReadWaveform(vi As Integer, channel As String,
  WaveformArrayBufferSize As Integer, WaveformArray() As Single,
  ByRef WaveformArrayActualSize As Integer
) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_ReadWaveformMinMax(vi As Integer, channel As String,
  MinWaveformBufferSize As Integer, MinWaveform() As Single, ByRef MinWaveformActualSize As Integer,
  MaxWaveformBufferSize As Integer, MaxWaveform() As Single, ByRef MaxWaveformActualSize As Integer,
  WaveformArrayBufferSize As Integer, WaveformArray() As Single, ByRef WaveformArrayActualSize As Integer
) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_ReadWidth(vi As Integer, channel As String,
  ByRef CondCode As PwrSnsrCondCodeEnum, ByRef Val As Single
) As Integer
    End Function

#End Region

    ' ======================================================================
    ' 1.4 Trigger
    ' ======================================================================
#Region "1.4 Trigger"
    ' === Session-level trigger APIs (ไม่มีพารามิเตอร์ channel) ===
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetTrigDelay(vi As Integer, ByRef delay As Single) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_SetTrigDelay(vi As Integer, delay As Single) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetTrigHoldoff(vi As Integer, ByRef holdoff As Single) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_SetTrigHoldoff(vi As Integer, holdoff As Single) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetTrigHoldoffMode(vi As Integer, ByRef mode As Boonton5000.PwrSnsrHoldoffModeEnum) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_SetTrigHoldoffMode(vi As Integer, mode As Boonton5000.PwrSnsrHoldoffModeEnum) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetTrigLevel(vi As Integer, ByRef level As Single) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_SetTrigLevel(vi As Integer, level As Single) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetTrigMode(vi As Integer, ByRef mode As Boonton5000.PwrSnsrTriggerModeEnum) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_SetTrigMode(vi As Integer, mode As Boonton5000.PwrSnsrTriggerModeEnum) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetTrigPosition(vi As Integer, ByRef pos As Boonton5000.PwrSnsrTriggerPositionEnum) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_SetTrigPosition(vi As Integer, pos As Boonton5000.PwrSnsrTriggerPositionEnum) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetTrigSource(vi As Integer, ByRef src As Boonton5000.PwrSnsrTriggerSourceEnum) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_SetTrigSource(vi As Integer, src As Boonton5000.PwrSnsrTriggerSourceEnum) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetTrigStatus(vi As Integer, ByRef status As Boonton5000.PwrSnsrTriggerStatusEnum) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetTrigVernier(vi As Integer, ByRef vernier As Single) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_SetTrigVernier(vi As Integer, vernier As Single) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetTrigSlope(vi As Integer, ByRef slope As Boonton5000.PwrSnsrTriggerSlopeEnum) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_SetTrigSlope(vi As Integer, slope As Boonton5000.PwrSnsrTriggerSlopeEnum) As Integer
    End Function

    ' === เฉพาะฟังก์ชันที่ต้องมี channel ===
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_SetTrigOutMode(vi As Integer, channel As String, mode As Integer) As Integer
    End Function
    ' (ถ้าต้องการให้ชัดเจน ใช้ enum ก็ได้ แต่ header ระบุเป็น int)
    ' Public Shared Function PwrSnsr_SetTrigOutMode(vi As Integer, channel As String, mode As Boonton5000.PwrSnsrTrigOutModeEnum) As Integer

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetMinimumTrig(vi As Integer, channel As String, ByRef minimumTrig As Single) As Integer
    End Function
#End Region

    ' ======================================================================
    ' 1.5 Acquisition
    ' ======================================================================
#Region "1.5 Acquisition"
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_Abort(vi As Integer) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_Clear(vi As Integer) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_EnableCapturePriority(vi As Integer, enable As Integer) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_FetchExtendedWaveform(vi As Integer, channel As String, waveformArrayBufferSize As Integer, <Out()> waveformArray() As Single, ByRef waveformArrayActualSize As Integer) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetInitiateContinuous(vi As Integer, ByRef isOn As Integer) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_InitiateAquisition(vi As Integer) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_SetInitiateContinuous(vi As Integer, isOn As Integer) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_Status(vi As Integer, ByRef acqStatus As Boonton5000.PwrSnsrAcquisitionStatusEnum) As Integer
    End Function
#End Region

    ' ======================================================================
    ' 1.6 Channel
    ' ======================================================================
#Region "1.6 Channel"
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetAverage(vi As Integer, channel As String, ByRef val As Integer) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_SetAverage(vi As Integer, channel As String, val As Integer) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetBandwidth(vi As Integer, channel As String, ByRef bw As Boonton5000.PwrSnsrBandwidthEnum) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_SetBandwidth(vi As Integer, channel As String, bw As Boonton5000.PwrSnsrBandwidthEnum) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetCalFactor(vi As Integer, channel As String, ByRef val As Single) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_SetCalFactor(vi As Integer, channel As String, val As Single) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True, CharSet:=CharSet.Ansi)>
    Public Shared Function PwrSnsr_GetChannelByIndex(vi As Integer, buffSize As Integer, <Out()> channel As StringBuilder, index As Integer) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetChannelCount(vi As Integer, ByRef count As Integer) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetCurrentTemp(vi As Integer, channel As String, ByRef degC As Double) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetEnabled(vi As Integer, channel As String, ByRef enabled As Integer) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_SetEnabled(vi As Integer, channel As String, enabled As Integer) As Integer
    End Function

    ' Gates / Filters / Freq / Offset / PeakHold / Units / TempComp
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetStartGate(vi As Integer, channel As String, ByRef t As Single) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_SetStartGate(vi As Integer, channel As String, t As Single) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetEndGate(vi As Integer, channel As String, ByRef t As Single) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_SetEndGate(vi As Integer, channel As String, t As Single) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetFilterState(vi As Integer, channel As String, ByRef state As Boonton5000.PwrSnsrFilterStateEnum) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_SetFilterState(vi As Integer, channel As String, state As Boonton5000.PwrSnsrFilterStateEnum) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetFilterTime(vi As Integer, channel As String, ByRef sec As Single) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_SetFilterTime(vi As Integer, channel As String, sec As Single) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetFrequency(vi As Integer, channel As String, ByRef hz As Single) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_SetFrequency(vi As Integer, channel As String, hz As Single) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetOffsetdB(vi As Integer, channel As String, ByRef db As Single) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_SetOffsetdB(vi As Integer, channel As String, db As Single) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetPeakHoldDecay(vi As Integer, channel As String, ByRef val As Single) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_SetPeakHoldDecay(vi As Integer, channel As String, val As Single) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetPeakHoldTracking(vi As Integer, channel As String, ByRef val As Integer) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_SetPeakHoldTracking(vi As Integer, channel As String, val As Integer) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetUnits(vi As Integer, channel As String, ByRef units As Boonton5000.PwrSnsrUnitsEnum) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_SetUnits(vi As Integer, channel As String, units As Boonton5000.PwrSnsrUnitsEnum) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetTempComp(vi As Integer, channel As String, ByRef onOff As Integer) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_SetTempComp(vi As Integer, channel As String, onOff As Integer) As Integer
    End Function

    ' Serial / Model / Firmware
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetSerialNumber(vi As Integer, channel As String, serialNumberBufferSize As Integer, <Out()> serialNumber As StringBuilder) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetModel(vi As Integer, channel As String, modelBufferSize As Integer, <Out()> model As StringBuilder) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetFirmwareVersion(vi As Integer, ByRef yyyymmdd As Integer) As Integer
    End Function
#End Region

    ' ======================================================================
    ' 1.7 Time Base
    ' ======================================================================
#Region "1.7 Time Base"
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetMaxTimebase(vi As Integer, ByRef sec As Single) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetTimebase(vi As Integer, ByRef sec As Single) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetTimespan(vi As Integer, ByRef sec As Single) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_SetTimebase(vi As Integer, sec As Single) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_SetTimespan(vi As Integer, sec As Single) As Integer
    End Function
#End Region

    ' ======================================================================
    ' 1.8 Marker
    ' ======================================================================
#Region "1.8 Marker"
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetMarkerPixelPosition(vi As Integer, markerNumber As Integer, ByRef pixelPos As Integer) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_SetMarkerPixelPosition(vi As Integer, markerNumber As Integer, pixelPos As Integer) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetMarkerTimePosition(vi As Integer, markerNumber As Integer, ByRef t As Single) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_SetMarkerTimePosition(vi As Integer, markerNumber As Integer, t As Single) As Integer
    End Function

    ' Power array at markers (รวมค่า Average/Max/Min, Ratio, Marker1/2, Pk-to-Avg)
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_FetchArrayMarkerPower(vi As Integer, channel As String,
                                                         ByRef avgPower As Single, ByRef avgCC As Integer,
                                                         ByRef maxPower As Single, ByRef maxCC As Integer,
                                                         ByRef minPower As Single, ByRef minCC As Integer,
                                                         ByRef pkToAvg As Single, ByRef pkToAvgCC As Integer,
                                                         ByRef mk1 As Single, ByRef mk1CC As Integer,
                                                         ByRef mk2 As Single, ByRef mk2CC As Integer,
                                                         ByRef mkRatio As Single, ByRef mkRatioCC As Integer) As Integer
    End Function

    ' Individual marker values
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_FetchMarkerAverage(vi As Integer, channel As String, marker As Integer, ByRef isValid As Integer, ByRef val As Single) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_FetchMarkerMax(vi As Integer, channel As String, marker As Integer, ByRef isValid As Integer, ByRef val As Single) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_FetchMarkerMin(vi As Integer, channel As String, marker As Integer, ByRef isValid As Integer, ByRef val As Single) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_FetchMarkerRatio(vi As Integer, channel As String, ByRef isValid As Integer, ByRef val As Single) As Integer
    End Function
#End Region

    ' ======================================================================
    ' 1.9 Display
    ' ======================================================================
#Region "1.9 Display"
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetVerticalCenter(vi As Integer, channel As String, ByRef val As Single) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_SetVerticalCenter(vi As Integer, channel As String, val As Single) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetVerticalScale(vi As Integer, channel As String, ByRef val As Single) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_SetVerticalScale(vi As Integer, channel As String, val As Single) As Integer
    End Function
#End Region

    ' ======================================================================
    ' 1.10 Statistical Mode (ครบ 29 ฟังก์ชัน)
    ' ======================================================================
#Region "1.10 Statistical Mode"
    ' CCDF: Power@Percent, Percent@Power
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_FetchCCDFPower(vi As Integer, channel As String, Percent As Double, ByRef cond As Boonton5000.PwrSnsrCondCodeEnum, ByRef val As Double) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_FetchCCDFPercent(vi As Integer, channel As String, Power As Double, ByRef cond As Boonton5000.PwrSnsrCondCodeEnum, ByRef val As Double) As Integer
    End Function

    ' CCDF Trace
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_FetchCCDFTrace(vi As Integer, channel As String, TraceBufferSize As Integer, <[In], Out> Trace() As Single, ByRef TraceActualSize As Integer) As Integer
    End Function

    ' Cursor readbacks (Percent/Power) ณ ตำแหน่งปัจจุบัน
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_FetchCursorPercent(vi As Integer, channel As String, ByRef cond As Boonton5000.PwrSnsrCondCodeEnum, ByRef val As Double) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_FetchCursorPower(vi As Integer, channel As String, ByRef cond As Boonton5000.PwrSnsrCondCodeEnum, ByRef val As Double) As Integer
    End Function

    ' Summary array (ค่ารวมสำคัญของโหมดสถิติ)
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_FetchStatMeasurementArray(vi As Integer, channel As String,
        ByRef Pavg As Double, ByRef PavgCond As Boonton5000.PwrSnsrCondCodeEnum,
        ByRef Ppeak As Double, ByRef PpeakCond As Boonton5000.PwrSnsrCondCodeEnum,
        ByRef Pmin As Double, ByRef PminCond As Boonton5000.PwrSnsrCondCodeEnum,
        ByRef PkToAvgRatio As Double, ByRef PkToAvgRatioCond As Boonton5000.PwrSnsrCondCodeEnum,
        ByRef CursorPwr As Double, ByRef CursorPwrCond As Boonton5000.PwrSnsrCondCodeEnum,
        ByRef CursorPct As Double, ByRef CursorPctCond As Boonton5000.PwrSnsrCondCodeEnum,
        ByRef SampleCount As Double, ByRef SampleCountCond As Boonton5000.PwrSnsrCondCodeEnum,
        ByRef SecondsRun As Double, ByRef SecondsRunCond As Boonton5000.PwrSnsrCondCodeEnum) As Integer
    End Function

    ' Capture & Gating
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetCapture(vi As Integer, channel As String, ByRef isOn As Integer) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_SetCapture(vi As Integer, channel As String, isOn As Integer) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetGating(vi As Integer, channel As String, ByRef gating As Boonton5000.PwrSnsrStatGatingEnum) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_SetGating(vi As Integer, channel As String, gating As Boonton5000.PwrSnsrStatGatingEnum) As Integer
    End Function

    ' Horizontal (dBr) scale/offset
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetHorizontalOffset(vi As Integer, channel As String, ByRef val As Double) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_SetHorizontalOffset(vi As Integer, channel As String, val As Double) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetHorizontalScale(vi As Integer, channel As String, ByRef val As Double) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_SetHorizontalScale(vi As Integer, channel As String, val As Double) As Integer
    End Function

    ' Cursor positions
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetPercentPosition(vi As Integer, channel As String, ByRef percentPos As Double) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_SetPercentPosition(vi As Integer, channel As String, percentPos As Double) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetPowerPosition(vi As Integer, channel As String, ByRef powerPos As Double) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_SetPowerPosition(vi As Integer, channel As String, powerPos As Double) As Integer
    End Function

    ' Termination (action / count / time)
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetTermAction(vi As Integer, channel As String, ByRef action As Boonton5000.PwrSnsrTermActionEnum) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_SetTermAction(vi As Integer, channel As String, action As Boonton5000.PwrSnsrTermActionEnum) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetTermCount(vi As Integer, channel As String, ByRef count As Double) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_SetTermCount(vi As Integer, channel As String, count As Double) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetTermTime(vi As Integer, channel As String, ByRef seconds As Integer) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_SetTermTime(vi As Integer, channel As String, seconds As Integer) As Integer
    End Function

    ' CCDF Trace count
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetCCDFTraceCount(vi As Integer, channel As String, ByRef count As Integer) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_SetCCDFTraceCount(vi As Integer, channel As String, count As Integer) As Integer
    End Function

    ' Reset สถิติ
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_StatModeReset(vi As Integer, channel As String) As Integer
    End Function

    ' สถานะการ acquire / diagnostics
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetAcqStatusArray(vi As Integer, channel As String,
        ByRef SweepLength As Integer, ByRef SampleRate As Double, ByRef SweepRate As Double,
        ByRef SweepTime As Double, ByRef StartTime As Double, ByRef StatusWord As Integer) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetDiagStatusArray(vi As Integer, channel As String,
        ByRef DetectorTemp As Single, ByRef CpuTemp As Single, ByRef MioVoltage As Single,
        ByRef VccInt10 As Single, ByRef VccAux18 As Single, ByRef Vcc50 As Single,
        ByRef Vcc25 As Single, ByRef Vcc33 As Single) As Integer
    End Function
#End Region

    ' ======================================================================
    ' 1.11 Sensor Info
    ' ======================================================================
#Region "1.11 Sensor Info"
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetAttenuation(vi As Integer, ByRef db As Single) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True, CharSet:=CharSet.Ansi)>
    Public Shared Function PwrSnsr_GetFactoryCalDate(vi As Integer, bufferSize As Integer, <Out()> buf As StringBuilder) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetImpedance(vi As Integer, ByRef ohms As Single) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True, CharSet:=CharSet.Ansi)>
    Public Shared Function PwrSnsr_GetManufactureDate(vi As Integer, bufferSize As Integer, <Out()> buf As StringBuilder) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetMaxFreqHighBandwidth(vi As Integer, ByRef hz As Single) As Integer
    End Function
#End Region

    ' ======================================================================
    ' 1.12 User Calibration
    ' ======================================================================
#Region "1.12 User Calibration"
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_ClearUserCal(vi As Integer) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_SaveUserCal(vi As Integer) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_Zero(vi As Integer) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_ZeroQuery(vi As Integer, ByRef done As Integer) As Integer
    End Function

    ' External skew
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetExternalSkew(vi As Integer, ByRef s As Single) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_SetExternalSkew(vi As Integer, s As Single) As Integer
    End Function
#End Region

    ' ======================================================================
    ' 1.13 Trace
    ' ======================================================================
#Region "1.13 Trace"
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_FetchDistal(vi As Integer, channel As String, ByRef isValid As Integer, ByRef val As Single) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_FetchMesial(vi As Integer, channel As String, ByRef isValid As Integer, ByRef val As Single) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_FetchProximal(vi As Integer, channel As String, ByRef isValid As Integer, ByRef val As Single) As Integer
    End Function

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetChanTraceCount(vi As Integer, channel As String, ByRef cnt As Integer) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetSweepTime(vi As Integer, channel As String, ByRef sec As Single) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetTimePerPoint(vi As Integer, channel As String, ByRef sec As Single) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetTraceStartTime(vi As Integer, channel As String, ByRef sec As Single) As Integer
    End Function
#End Region

    ' ======================================================================
    ' 1.14 Multiple Pulse
    ' ======================================================================
#Region "1.14 Multiple Pulse"
    <StructLayout(LayoutKind.Sequential, Pack:=4)>
    Public Structure PulseInfo
        Public FallDistal As Single
        Public FallProximal As Single
        Public FallTime As Single
        Public Min As Single
        Public Peak As Single
        Public Position As Single
        Public PulseAvg As Single
        Public RiseDistal As Single
        Public RiseProximal As Single
        Public RiseTime As Single
        Public Width As Single
    End Structure

    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, CharSet:=CharSet.Ansi, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_FetchAllMultiPulse(vi As Integer, channel As String, pulseInfosSize As Integer, <Out()> pulseInfos() As PulseInfo, ByRef pulseInfosActualSize As Integer) As Integer
    End Function
#End Region

    ' ======================================================================
    ' 1.15 Memory Channels
    ' ======================================================================
#Region "1.15 Memory Channels"
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True, CharSet:=CharSet.Ansi)>
    Public Shared Function PwrSnsr_GetMemChanArchive(vi As Integer, bufferSize As Integer, <Out()> buf As StringBuilder) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True, CharSet:=CharSet.Ansi)>
    Public Shared Function PwrSnsr_LoadMemChanFromArchive(vi As Integer, archiveName As String) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True, CharSet:=CharSet.Ansi)>
    Public Shared Function PwrSnsr_SaveToMemoryChannel(vi As Integer, channel As String, memChanName As String) As Integer
    End Function
#End Region

    ' ======================================================================
    ' 1.16 Modulated Measurements
    ' ======================================================================
#Region "1.16 Modulated Measurements"
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetIsAvailable(vi As Integer, ByRef isAvail As Integer) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetIsRunning(vi As Integer, ByRef isRunning As Integer) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetReadingPeriod(vi As Integer, ByRef sec As Single) As Integer
    End Function
#End Region

    ' ======================================================================
    ' 1.17 Measurement Buffer (ชุดหลัก)
    ' ======================================================================
#Region "1.17 Measurement Buffer"
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_AcquireMeasurements(vi As Integer, count As Integer) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_ClearBuffer(vi As Integer) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetBufferedMeasurementsAvailable(vi As Integer, ByRef count As Integer) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetContinuousCapture(vi As Integer, ByRef isOn As Integer) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetDuration(vi As Integer, ByRef sec As Single) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetPeriod(vi As Integer, ByRef sec As Single) As Integer
    End Function
#End Region

    ' ======================================================================
    ' 1.18 Sensor RawIO
    ' ======================================================================
#Region "1.18 Sensor RawIO"
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_ReadByteArray(vi As Integer, bufferSize As Integer, <Out()> data() As Byte, ByRef actual As Integer) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_ReadControl(vi As Integer, ByRef val As Integer) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_Write(vi As Integer, bufferSize As Integer, <[In]()> data() As Byte) As Integer
    End Function
#End Region

    ' ======================================================================
    ' 1.19 License
    ' ======================================================================
#Region "1.19 License"
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True, CharSet:=CharSet.Ansi)>
    Public Shared Function PwrSnsr_GetDongleSerialNumber(vi As Integer, bufferSize As Integer, <Out()> buf As StringBuilder) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True, CharSet:=CharSet.Ansi)>
    Public Shared Function PwrSnsr_GetExpirationDate(vi As Integer, bufferSize As Integer, <Out()> buf As StringBuilder) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_IsLicenseDongleConnected(vi As Integer, ByRef connected As Integer) As Integer
    End Function
#End Region

    ' ======================================================================
    ' 1.20 Sensor Simulation
    ' ======================================================================
#Region "1.20 Sensor Simulation"
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_OpenSimMeter(vi As Integer) As Integer
    End Function

    ' Getters
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetSimSignalAmplitude(vi As Integer, ByRef val As Single) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetSimSignalPRF(vi As Integer, ByRef val As Single) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetSimSignalDuty(vi As Integer, ByRef val As Single) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetSimSignalModulation(vi As Integer, ByRef modType As Integer) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_GetSimSignalType(vi As Integer, ByRef sigType As Boonton5000.PwrSnsrSimSignalType) As Integer
    End Function

    ' Setters
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_SetSimSignalAmplitude(vi As Integer, val As Single) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_SetSimSignalPRF(vi As Integer, val As Single) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_SetSimSignalDuty(vi As Integer, val As Single) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_SetSimSignalModulation(vi As Integer, modType As Integer) As Integer
    End Function
    <DllImport(DllName, CallingConvention:=DLL_CALLCONV, ExactSpelling:=True)>
    Public Shared Function PwrSnsr_SetSimSignalType(vi As Integer, sigType As Boonton5000.PwrSnsrSimSignalType) As Integer
    End Function
#End Region

    ' ======================================================================
    ' 2.x Data Structures
    ' ======================================================================
#Region "2.1–2.3 Data Structures"
    ' หมายเหตุ: PulseInfo ถูกประกาศไว้แล้วใน Region 1.14 เพื่อใช้กับ Multiple Pulse
    ' หาก header ของคุณมีโครงสร้างเพิ่มเติม (เช่น readings/packets) สามารถเพิ่มต่อที่นี่ได้
#End Region


End Class

<Serializable>
Public Class BoontonException
    Inherits Exception

    Public ReadOnly Property ErrorCode As Integer

    Public Sub New(message As String, errorCode As Integer)
        MyBase.New(message)
        Me.ErrorCode = errorCode
        ' ถ้าต้องการ ฝังรหัสเป็น HResult ให้ด้วย (ระวังค่าติดลบ/ช่วง HRESULT)
        Me.HResult = errorCode
    End Sub

    ' รองรับ serialization (ถ้าจำเป็น)
    Protected Sub New(info As Runtime.Serialization.SerializationInfo,
                      context As Runtime.Serialization.StreamingContext)
        MyBase.New(info, context)
        Me.ErrorCode = info.GetInt32(NameOf(ErrorCode))
    End Sub

    Public Overrides Sub GetObjectData(info As Runtime.Serialization.SerializationInfo,
                                       context As Runtime.Serialization.StreamingContext)
        MyBase.GetObjectData(info, context)
        info.AddValue(NameOf(ErrorCode), ErrorCode)
    End Sub
End Class
