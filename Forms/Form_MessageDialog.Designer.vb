<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form_MessageDialog
    Inherits MaterialSkin.Controls.MaterialForm

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.lbl_header = New MaterialSkin.Controls.MaterialLabel()
        Me.lbl_message = New MaterialSkin.Controls.MaterialLabel()
        Me.pic_image = New System.Windows.Forms.PictureBox()
        Me.pnl_button = New System.Windows.Forms.Panel()
        Me.btn_cancel = New MaterialSkin.Controls.MaterialButton()
        Me.btn_ok = New MaterialSkin.Controls.MaterialButton()
        Me.Panel1.SuspendLayout()
        Me.TableLayoutPanel1.SuspendLayout()
        CType(Me.pic_image, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnl_button.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.TableLayoutPanel1)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(3, 64)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1028, 595)
        Me.Panel1.TabIndex = 0
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.ColumnCount = 1
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.TableLayoutPanel1.Controls.Add(Me.lbl_header, 0, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.lbl_message, 0, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.pic_image, 0, 2)
        Me.TableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(0, 0)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 3
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.81967!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 49.18033!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 472.0!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(1028, 595)
        Me.TableLayoutPanel1.TabIndex = 0
        '
        'lbl_header
        '
        Me.lbl_header.CustomBackColor = System.Drawing.Color.Empty
        Me.lbl_header.CustomTextColor = Nothing
        Me.lbl_header.Depth = 0
        Me.lbl_header.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lbl_header.Font = New System.Drawing.Font("Roboto", 34.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel)
        Me.lbl_header.FontType = MaterialSkin.MaterialSkinManager.fontType.H4
        Me.lbl_header.Location = New System.Drawing.Point(3, 0)
        Me.lbl_header.MouseState = MaterialSkin.MouseState.HOVER
        Me.lbl_header.Name = "lbl_header"
        Me.lbl_header.Size = New System.Drawing.Size(1022, 62)
        Me.lbl_header.TabIndex = 2
        Me.lbl_header.Text = "MaterialLabel2"
        Me.lbl_header.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lbl_header.UseCustomBackColor = False
        '
        'lbl_message
        '
        Me.lbl_message.CustomBackColor = System.Drawing.Color.Empty
        Me.lbl_message.CustomTextColor = Nothing
        Me.lbl_message.Depth = 0
        Me.lbl_message.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lbl_message.Font = New System.Drawing.Font("Roboto", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel)
        Me.lbl_message.FontType = MaterialSkin.MaterialSkinManager.fontType.H5
        Me.lbl_message.Location = New System.Drawing.Point(3, 62)
        Me.lbl_message.MouseState = MaterialSkin.MouseState.HOVER
        Me.lbl_message.Name = "lbl_message"
        Me.lbl_message.Size = New System.Drawing.Size(1022, 60)
        Me.lbl_message.TabIndex = 1
        Me.lbl_message.Text = "MaterialLabel1"
        Me.lbl_message.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lbl_message.UseCustomBackColor = False
        '
        'pic_image
        '
        Me.pic_image.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pic_image.Location = New System.Drawing.Point(3, 125)
        Me.pic_image.Name = "pic_image"
        Me.pic_image.Size = New System.Drawing.Size(1022, 467)
        Me.pic_image.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pic_image.TabIndex = 3
        Me.pic_image.TabStop = False
        '
        'pnl_button
        '
        Me.pnl_button.Controls.Add(Me.btn_cancel)
        Me.pnl_button.Controls.Add(Me.btn_ok)
        Me.pnl_button.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnl_button.Location = New System.Drawing.Point(3, 659)
        Me.pnl_button.Name = "pnl_button"
        Me.pnl_button.Size = New System.Drawing.Size(1028, 92)
        Me.pnl_button.TabIndex = 1
        '
        'btn_cancel
        '
        Me.btn_cancel.AutoSize = False
        Me.btn_cancel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.btn_cancel.CustomBackColor = System.Drawing.Color.Red
        Me.btn_cancel.CustomFocusColor = Nothing
        Me.btn_cancel.CustomHoverColor = Nothing
        Me.btn_cancel.CustomOutlineColor = Nothing
        Me.btn_cancel.CustomTextColor = Nothing
        Me.btn_cancel.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.[Default]
        Me.btn_cancel.Depth = 0
        Me.btn_cancel.HighEmphasis = True
        Me.btn_cancel.Icon = Nothing
        Me.btn_cancel.Location = New System.Drawing.Point(494, 6)
        Me.btn_cancel.Margin = New System.Windows.Forms.Padding(4, 6, 4, 6)
        Me.btn_cancel.MouseState = MaterialSkin.MouseState.HOVER
        Me.btn_cancel.Name = "btn_cancel"
        Me.btn_cancel.NoAccentTextColor = System.Drawing.Color.Empty
        Me.btn_cancel.Size = New System.Drawing.Size(115, 80)
        Me.btn_cancel.TabIndex = 1
        Me.btn_cancel.Text = "CANCEL"
        Me.btn_cancel.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained
        Me.btn_cancel.UseAccentColor = False
        Me.btn_cancel.UseCustomColors = True
        Me.btn_cancel.UseVisualStyleBackColor = True
        '
        'btn_ok
        '
        Me.btn_ok.AutoSize = False
        Me.btn_ok.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.btn_ok.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btn_ok.CustomBackColor = System.Drawing.Color.Green
        Me.btn_ok.CustomFocusColor = Nothing
        Me.btn_ok.CustomHoverColor = Nothing
        Me.btn_ok.CustomOutlineColor = Nothing
        Me.btn_ok.CustomTextColor = Nothing
        Me.btn_ok.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.[Default]
        Me.btn_ok.Depth = 0
        Me.btn_ok.HighEmphasis = True
        Me.btn_ok.Icon = Nothing
        Me.btn_ok.Location = New System.Drawing.Point(371, 6)
        Me.btn_ok.Margin = New System.Windows.Forms.Padding(4, 6, 4, 6)
        Me.btn_ok.MouseState = MaterialSkin.MouseState.HOVER
        Me.btn_ok.Name = "btn_ok"
        Me.btn_ok.NoAccentTextColor = System.Drawing.Color.Empty
        Me.btn_ok.Size = New System.Drawing.Size(115, 80)
        Me.btn_ok.TabIndex = 0
        Me.btn_ok.Text = "OK"
        Me.btn_ok.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained
        Me.btn_ok.UseAccentColor = False
        Me.btn_ok.UseCustomColors = True
        Me.btn_ok.UseVisualStyleBackColor = False
        '
        'Form_MessageDialog
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1034, 754)
        Me.Controls.Add(Me.pnl_button)
        Me.Controls.Add(Me.Panel1)
        Me.Name = "Form_MessageDialog"
        Me.Text = "Form_MessageDialog"
        Me.Panel1.ResumeLayout(False)
        Me.TableLayoutPanel1.ResumeLayout(False)
        CType(Me.pic_image, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnl_button.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents pnl_button As Panel
    Friend WithEvents lbl_header As MaterialSkin.Controls.MaterialLabel
    Friend WithEvents lbl_message As MaterialSkin.Controls.MaterialLabel
    Friend WithEvents pic_image As PictureBox
    Friend WithEvents btn_ok As MaterialSkin.Controls.MaterialButton
    Friend WithEvents btn_cancel As MaterialSkin.Controls.MaterialButton
End Class
