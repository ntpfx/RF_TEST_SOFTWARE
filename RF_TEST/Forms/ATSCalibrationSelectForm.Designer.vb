<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ATSCalibrationSelectForm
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
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.MaterialLabel1 = New MaterialSkin.Controls.MaterialLabel()
        Me.cboProfiles = New MaterialSkin.Controls.MaterialComboBox()
        Me.FlowLayoutPanel1 = New System.Windows.Forms.FlowLayoutPanel()
        Me.btnCancel = New MaterialSkin.Controls.MaterialButton()
        Me.btnOK = New MaterialSkin.Controls.MaterialButton()
        Me.TableLayoutPanel1.SuspendLayout()
        Me.FlowLayoutPanel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.ColumnCount = 1
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.Controls.Add(Me.MaterialLabel1, 0, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.cboProfiles, 0, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.FlowLayoutPanel1, 0, 2)
        Me.TableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(3, 24)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 3
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 52.17391!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 47.82609!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 82.0!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(525, 255)
        Me.TableLayoutPanel1.TabIndex = 0
        '
        'MaterialLabel1
        '
        Me.MaterialLabel1.CustomBackColor = System.Drawing.Color.Empty
        Me.MaterialLabel1.CustomTextColor = Nothing
        Me.MaterialLabel1.Depth = 0
        Me.MaterialLabel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.MaterialLabel1.Font = New System.Drawing.Font("Roboto Medium", 20.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel)
        Me.MaterialLabel1.FontType = MaterialSkin.MaterialSkinManager.fontType.H6
        Me.MaterialLabel1.Location = New System.Drawing.Point(3, 0)
        Me.MaterialLabel1.MouseState = MaterialSkin.MouseState.HOVER
        Me.MaterialLabel1.Name = "MaterialLabel1"
        Me.MaterialLabel1.Size = New System.Drawing.Size(519, 90)
        Me.MaterialLabel1.TabIndex = 0
        Me.MaterialLabel1.Text = "Please select the ATS calibration profile"
        Me.MaterialLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.MaterialLabel1.UseCustomBackColor = False
        '
        'cboProfiles
        '
        Me.cboProfiles.AutoResize = False
        Me.cboProfiles.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cboProfiles.Depth = 0
        Me.cboProfiles.Dock = System.Windows.Forms.DockStyle.Fill
        Me.cboProfiles.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable
        Me.cboProfiles.DropDownHeight = 174
        Me.cboProfiles.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboProfiles.DropDownWidth = 121
        Me.cboProfiles.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel)
        Me.cboProfiles.ForeColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.cboProfiles.FormattingEnabled = True
        Me.cboProfiles.IntegralHeight = False
        Me.cboProfiles.ItemHeight = 43
        Me.cboProfiles.Location = New System.Drawing.Point(3, 93)
        Me.cboProfiles.MaxDropDownItems = 4
        Me.cboProfiles.MouseState = MaterialSkin.MouseState.OUT
        Me.cboProfiles.Name = "cboProfiles"
        Me.cboProfiles.Size = New System.Drawing.Size(519, 49)
        Me.cboProfiles.StartIndex = 0
        Me.cboProfiles.TabIndex = 1
        '
        'FlowLayoutPanel1
        '
        Me.FlowLayoutPanel1.Controls.Add(Me.btnCancel)
        Me.FlowLayoutPanel1.Controls.Add(Me.btnOK)
        Me.FlowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.FlowLayoutPanel1.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft
        Me.FlowLayoutPanel1.Location = New System.Drawing.Point(3, 175)
        Me.FlowLayoutPanel1.Name = "FlowLayoutPanel1"
        Me.FlowLayoutPanel1.Size = New System.Drawing.Size(519, 77)
        Me.FlowLayoutPanel1.TabIndex = 2
        '
        'btnCancel
        '
        Me.btnCancel.AutoSize = False
        Me.btnCancel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.btnCancel.CustomBackColor = System.Drawing.Color.Red
        Me.btnCancel.CustomFocusColor = Nothing
        Me.btnCancel.CustomHoverColor = Nothing
        Me.btnCancel.CustomOutlineColor = Nothing
        Me.btnCancel.CustomTextColor = Nothing
        Me.btnCancel.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.[Default]
        Me.btnCancel.Depth = 0
        Me.btnCancel.HighEmphasis = True
        Me.btnCancel.Icon = Nothing
        Me.btnCancel.Location = New System.Drawing.Point(422, 6)
        Me.btnCancel.Margin = New System.Windows.Forms.Padding(4, 6, 4, 6)
        Me.btnCancel.MouseState = MaterialSkin.MouseState.HOVER
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.NoAccentTextColor = System.Drawing.Color.Empty
        Me.btnCancel.Size = New System.Drawing.Size(93, 68)
        Me.btnCancel.TabIndex = 1
        Me.btnCancel.Text = "CANCEL"
        Me.btnCancel.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained
        Me.btnCancel.UseAccentColor = False
        Me.btnCancel.UseCustomColors = True
        Me.btnCancel.UseVisualStyleBackColor = True
        '
        'btnOK
        '
        Me.btnOK.AutoSize = False
        Me.btnOK.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.btnOK.CustomBackColor = Nothing
        Me.btnOK.CustomFocusColor = Nothing
        Me.btnOK.CustomHoverColor = Nothing
        Me.btnOK.CustomOutlineColor = Nothing
        Me.btnOK.CustomTextColor = Nothing
        Me.btnOK.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.[Default]
        Me.btnOK.Depth = 0
        Me.btnOK.HighEmphasis = True
        Me.btnOK.Icon = Nothing
        Me.btnOK.Location = New System.Drawing.Point(321, 6)
        Me.btnOK.Margin = New System.Windows.Forms.Padding(4, 6, 4, 6)
        Me.btnOK.MouseState = MaterialSkin.MouseState.HOVER
        Me.btnOK.Name = "btnOK"
        Me.btnOK.NoAccentTextColor = System.Drawing.Color.Empty
        Me.btnOK.Size = New System.Drawing.Size(93, 68)
        Me.btnOK.TabIndex = 0
        Me.btnOK.Text = "OK"
        Me.btnOK.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained
        Me.btnOK.UseAccentColor = False
        Me.btnOK.UseCustomColors = False
        Me.btnOK.UseVisualStyleBackColor = True
        '
        'ATSCalibrationSelectForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(531, 282)
        Me.Controls.Add(Me.TableLayoutPanel1)
        Me.FormStyle = MaterialSkin.Controls.MaterialForm.FormStyles.ActionBar_None
        Me.Name = "ATSCalibrationSelectForm"
        Me.Padding = New System.Windows.Forms.Padding(3, 24, 3, 3)
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "ATS Calibration Profile"
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.FlowLayoutPanel1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents MaterialLabel1 As MaterialSkin.Controls.MaterialLabel
    Friend WithEvents cboProfiles As MaterialSkin.Controls.MaterialComboBox
    Friend WithEvents FlowLayoutPanel1 As FlowLayoutPanel
    Friend WithEvents btnOK As MaterialSkin.Controls.MaterialButton
    Friend WithEvents btnCancel As MaterialSkin.Controls.MaterialButton
End Class
