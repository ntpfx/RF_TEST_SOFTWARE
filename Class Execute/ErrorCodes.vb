' ========================================
' File: ErrorCodes.vb - Simplified
' ========================================

Public Module ErrorCodes

    ' E001 - Equipment Error (อุปกรณ์มีปัญหา)
    Public Const EQUIPMENT_ERROR As String = "E001"

    ' E002 - Communication Error (ส่ง/รับคำสั่งไม่ได้)
    Public Const COMMUNICATION_ERROR As String = "E002"

    ' E003 - Measurement Error (วัดค่าไม่ได้)
    Public Const MEASUREMENT_ERROR As String = "E003"

    ' E004 - Calibration Error (Calibration หมดอายุหรือไม่ถูกต้อง)
    Public Const CALIBRATION_ERROR As String = "E004"

    ' E005 - Test Aborted (User หยุด test)
    Public Const TEST_ABORTED As String = "E005"

    Public Const BIAS_SETUP_ERROR As String = "E006"

    Public Const INVALID_CONFIG As String = "E007"

    ' E999 - Unknown Error (ไม่ทราบสาเหตุ)
    Public Const UNKNOWN_ERROR As String = "E999"



    ''' <summary>
    ''' Get error code description
    ''' </summary>
    Public Function GetErrorDescription(errorCode As String) As String
        Select Case errorCode
            Case EQUIPMENT_ERROR
                Return "Equipment Error"
            Case COMMUNICATION_ERROR
                Return "Equipment Communication Error"
            Case MEASUREMENT_ERROR
                Return "Measurement Error"
            Case CALIBRATION_ERROR
                Return "Calibration Error"
            Case TEST_ABORTED
                Return "Test Aborted"
            Case BIAS_SETUP_ERROR
                Return "Bias Setup Error"
            Case INVALID_CONFIG
                Return "Invalid Configuration"

            Case UNKNOWN_ERROR
                Return "Unknown Error"
            Case Else
                Return "Undefined Error"
        End Select
    End Function

    ''' <summary>
    ''' Get full error message with code
    ''' </summary>
    Public Function FormatError(errorCode As String, detailMessage As String) As String
        Return String.Format("{0}: {1} - {2}",
            errorCode,
            GetErrorDescription(errorCode),
            detailMessage)
    End Function

End Module
