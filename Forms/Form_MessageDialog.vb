' ════════════════════════════════════════════════════════════
' Form_MessageDialog.vb
' ════════════════════════════════════════════════════════════
Imports MaterialSkin
Imports MaterialSkin.Controls
Imports System.Drawing
Imports System.Windows.Forms

Public Class Form_MessageDialog

    Inherits MaterialSkin.Controls.MaterialForm
    ' ─────────────────────────────────────────────────────────
    ' Properties
    ' ─────────────────────────────────────────────────────────

    Public Property DialogHeader As String
        Get
            Return lbl_header.Text
        End Get
        Set(value As String)

            lbl_header.Text = value   ' ← เพิ่มบรรทัดนี้
        End Set
    End Property

    Public Property DialogMessage As String
        Get
            Return lbl_message.Text
        End Get
        Set(value As String)

            lbl_message.Text = value  ' ← เพิ่มบรรทัดนี้
        End Set
    End Property

    Public Property DialogImage As Image
        Get
            Return pic_image.Image
        End Get
        Set(value As Image)
            If value IsNot Nothing Then
                pic_image.Image = value
                pic_image.Visible = True
            Else
                pic_image.Visible = False
            End If
        End Set
    End Property

    Public Property ShowCancelButton As Boolean
        Get
            Return btn_cancel.Visible
        End Get
        Set(value As Boolean)
            btn_cancel.Visible = value
        End Set
    End Property

    ' ─────────────────────────────────────────────────────────
    ' Constructor
    ' ─────────────────────────────────────────────────────────
    Public Sub New()

        ApplyMaterialSkin()
        InitializeComponent()


    End Sub

    Private Sub ApplyMaterialSkin()
        Dim skinManager = MaterialSkinManager.Instance
        skinManager.AddFormToManage(Me)
    End Sub

    ' ─────────────────────────────────────────────────────────
    ' Button Events
    ' ─────────────────────────────────────────────────────────
    Private Sub btn_ok_Click(sender As Object, e As EventArgs) Handles btn_ok.Click
        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub

    Private Sub btn_cancel_Click(sender As Object, e As EventArgs) Handles btn_cancel.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

    ' ─────────────────────────────────────────────────────────
    ' Static Helper — เรียกใช้ง่ายเหมือน MessageBox
    ' ─────────────────────────────────────────────────────────

    ''' <summary>
    ''' แสดง Dialog พร้อมรูปภาพ
    ''' </summary>
    Public Shared Function Show(header As String,
                                message As String,
                                Optional img As Image = Nothing,
                                Optional showCancel As Boolean = False) As DialogResult
        Using dlg As New Form_MessageDialog()
            dlg.DialogHeader = header
            dlg.DialogMessage = message
            dlg.DialogImage = img
            dlg.ShowCancelButton = showCancel
            Return dlg.ShowDialog()
        End Using
    End Function

    ''' <summary>
    ''' แสดง Dialog พร้อมรูปจาก file path
    ''' </summary>
    Public Shared Function ShowFromFile(header As String,
                                        message As String,
                                        imagePath As String,
                                        Optional showCancel As Boolean = False) As DialogResult
        Dim img As Image = Nothing
        If Not String.IsNullOrEmpty(imagePath) AndAlso IO.File.Exists(imagePath) Then
            img = Image.FromFile(imagePath)
        End If
        Return Show(header, message, img, showCancel)
    End Function









End Class