Imports MaterialSkin

Public Class ATSCalibrationSelectForm
    Inherits MaterialSkin.Controls.MaterialForm

    Private materialSkinManager As MaterialSkinManager
    Public Property SelectedProfile As String = ""

    Public Sub New()
        InitializeComponent()

        ' ตั้งค่า MaterialSkin
        materialSkinManager = MaterialSkinManager.Instance

    End Sub

    Private Sub ATSCalibrationSelectForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        SetupDialog()
    End Sub

    Private Sub SetupDialog()
        Try
            ' เพิ่ม profiles ลงใน ComboBox
            Dim profileString As String = Class_InI.ReadCfgFile("Test Profile Parameter ATS Calibration", "ATS_Calibration_List")

            If Not String.IsNullOrEmpty(profileString) Then
                Dim profileList = profileString.Split(","c).ToList()
                cboProfiles.Items.Clear()
                cboProfiles.Items.AddRange(profileList.ToArray())

                ' ตั้งค่าเริ่มต้น
                If cboProfiles.Items.Count > 0 Then
                    cboProfiles.SelectedIndex = 0
                End If
            Else
                MessageBox.Show("No profiles found in configuration file.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Me.Close()
            End If
        Catch ex As Exception
            MessageBox.Show("Error loading profiles: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Me.Close()
        End Try
    End Sub

    Private Sub btnOK_Click(sender As Object, e As EventArgs) Handles btnOK.Click
        If cboProfiles.SelectedIndex >= 0 Then
            If cboProfiles.SelectedItem.ToString().ToUpper = "ALL" Then
                SelectedProfile = String.Join(",", cboProfiles.Items.Cast(Of String)().Where(Function(p) p.ToUpper() <> "ALL").ToList())
            Else
                SelectedProfile = cboProfiles.SelectedItem.ToString()
            End If

            Me.DialogResult = DialogResult.OK
            Me.Close()
        Else
            MessageBox.Show("Please select a profile.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

    ' Function สำหรับเพิ่ม profiles แบบ dynamic
    Public Sub AddProfile(profileName As String)
        If Not String.IsNullOrEmpty(profileName) Then
            cboProfiles.Items.Add(profileName)
        End If
    End Sub

    ' Function สำหรับโหลด profiles จาก Array หรือ List
    Public Sub LoadProfiles(profiles As List(Of String))
        cboProfiles.Items.Clear()
        If profiles IsNot Nothing AndAlso profiles.Count > 0 Then
            For Each profile As String In profiles
                If Not String.IsNullOrEmpty(profile) Then
                    cboProfiles.Items.Add(profile)
                End If
            Next
            If cboProfiles.Items.Count > 0 Then
                cboProfiles.SelectedIndex = 0
            End If
        End If
    End Sub
End Class
