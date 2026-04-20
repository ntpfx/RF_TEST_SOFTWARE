' ========================================
' ProfileLoader.vb - Simple version
' ========================================

Imports System.Windows.Forms

Public Class ProfileLoader
    Private _iniReader As Object
    Private _logger As Logger

    Public Sub New(iniReader As Object, logger As Logger)
        _iniReader = iniReader
        _logger = logger
    End Sub

    Public Function LoadProfile(productName As String, dgv As DataGridView) As Boolean
        Try
            _logger.Info("========================================")
            _logger.Info("Loading profile: " & productName)
            _logger.Info("========================================")

            dgv.Rows.Clear()

            Dim mainSection As String = $"{Main_Section} " & productName
            Dim stepCount As Integer = 0

            Dim sbuf = _iniReader.ReadCfgFile(mainSection, "WTM_COM")
            ParseComportConfig(sbuf, WTM_COM)
            For i As Integer = 0 To 999
                Dim stepKey As String = "T" & i.ToString("000")
                Dim stepData As String = _iniReader.ReadCfgFile(mainSection, stepKey)

                If String.IsNullOrWhiteSpace(stepData) Then Continue For

                Dim parts() As String = stepData.Split(","c)
                If parts.Length < 5 Then Continue For

                Dim row As Integer = dgv.Rows.Add()
                dgv.Rows(row).Cells(0).Value = stepKey.Trim()
                dgv.Rows(row).Cells(1).Value = parts(0).Trim()
                dgv.Rows(row).Cells(2).Value = parts(1).Trim()
                dgv.Rows(row).Cells(3).Value = parts(2).Trim()
                dgv.Rows(row).Cells(4).Value = parts(3).Trim()
                dgv.Rows(row).Cells(5).Value = parts(4).Trim()
                dgv.Rows(row).Cells(6).Value = ""
                dgv.Rows(row).Cells(7).Value = ""
                dgv.Rows(row).Cells(8).Value = ""
                If parts.Length > 5 Then
                    dgv.Rows(row).Cells(9).Value = parts(5).Trim()
                End If

                stepCount += 1
            Next

            _logger.Info(String.Format("Profile loaded: {0} steps", stepCount))
            Return stepCount > 0

        Catch ex As Exception
            _logger.Error("LoadProfile error: " & ex.Message)
            Return False
        End Try
    End Function
End Class
