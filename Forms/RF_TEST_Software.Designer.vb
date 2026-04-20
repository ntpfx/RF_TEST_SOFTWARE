Imports MaterialSkin.Controls

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class RF_TEST_Software
    Inherits MaterialForm

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.Panel1 = New MaterialSkin.Controls.MaterialCard()
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.TableLayoutPanel2 = New System.Windows.Forms.TableLayoutPanel()
        Me.MaterialCard1 = New MaterialSkin.Controls.MaterialCard()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.MaterialCard2 = New MaterialSkin.Controls.MaterialCard()
        Me.TableLayoutPanel5 = New System.Windows.Forms.TableLayoutPanel()
        Me.txtSerial = New MaterialSkin.Controls.MaterialTextBox2()
        Me.MaterialLabel3 = New MaterialSkin.Controls.MaterialLabel()
        Me.MaterialDivider3 = New MaterialSkin.Controls.MaterialDivider()
        Me.TableLayoutPanel3 = New System.Windows.Forms.TableLayoutPanel()
        Me.Panel = New System.Windows.Forms.Panel()
        Me.btnAbort = New MaterialSkin.Controls.MaterialButton()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.btnLoad = New MaterialSkin.Controls.MaterialButton()
        Me.Panel5 = New System.Windows.Forms.Panel()
        Me.btnStart = New MaterialSkin.Controls.MaterialButton()
        Me.pnel = New System.Windows.Forms.Panel()
        Me.Main_pb = New MaterialSkin.Controls.MaterialProgressBar()
        Me.TableLayoutPanel4 = New System.Windows.Forms.TableLayoutPanel()
        Me.MaterialCard5 = New MaterialSkin.Controls.MaterialCard()
        Me.TableLayoutPanel8 = New System.Windows.Forms.TableLayoutPanel()
        Me.MaterialLabel5 = New MaterialSkin.Controls.MaterialLabel()
        Me.MaterialDivider6 = New MaterialSkin.Controls.MaterialDivider()
        Me.test_type_lbl = New MaterialSkin.Controls.MaterialLabel()
        Me.MaterialCard4 = New MaterialSkin.Controls.MaterialCard()
        Me.TableLayoutPanel7 = New System.Windows.Forms.TableLayoutPanel()
        Me.MaterialLabel4 = New MaterialSkin.Controls.MaterialLabel()
        Me.MaterialDivider5 = New MaterialSkin.Controls.MaterialDivider()
        Me.Profile_Select_Label = New MaterialSkin.Controls.MaterialLabel()
        Me.MaterialCard3 = New MaterialSkin.Controls.MaterialCard()
        Me.TableLayoutPanel6 = New System.Windows.Forms.TableLayoutPanel()
        Me.MaterialLabel1 = New MaterialSkin.Controls.MaterialLabel()
        Me.MaterialDivider4 = New MaterialSkin.Controls.MaterialDivider()
        Me.start_time_lbl = New MaterialSkin.Controls.MaterialLabel()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.dgvTestSteps = New System.Windows.Forms.DataGridView()
        Me.RichTextBox_Log = New System.Windows.Forms.RichTextBox()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.TableLayoutPanel9 = New System.Windows.Forms.TableLayoutPanel()
        Me.MaterialLabel2 = New MaterialSkin.Controls.MaterialLabel()
        Me.test_result_lbl = New MaterialSkin.Controls.MaterialLabel()
        Me.MaterialDivider2 = New MaterialSkin.Controls.MaterialDivider()
        Me.StatusStrip1 = New System.Windows.Forms.StatusStrip()
        Me.ToolStripStatusLabel1 = New System.Windows.Forms.ToolStripStatusLabel()
        Me.MaterialDivider1 = New MaterialSkin.Controls.MaterialDivider()
        Me.Main_Menu_Strip = New System.Windows.Forms.MenuStrip()
        Me.Panel1.SuspendLayout()
        Me.TableLayoutPanel1.SuspendLayout()
        Me.TableLayoutPanel2.SuspendLayout()
        Me.MaterialCard1.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.MaterialCard2.SuspendLayout()
        Me.TableLayoutPanel5.SuspendLayout()
        Me.TableLayoutPanel3.SuspendLayout()
        Me.Panel.SuspendLayout()
        Me.Panel4.SuspendLayout()
        Me.Panel5.SuspendLayout()
        Me.pnel.SuspendLayout()
        Me.TableLayoutPanel4.SuspendLayout()
        Me.MaterialCard5.SuspendLayout()
        Me.TableLayoutPanel8.SuspendLayout()
        Me.MaterialCard4.SuspendLayout()
        Me.TableLayoutPanel7.SuspendLayout()
        Me.MaterialCard3.SuspendLayout()
        Me.TableLayoutPanel6.SuspendLayout()
        Me.Panel2.SuspendLayout()
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        CType(Me.dgvTestSteps, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel3.SuspendLayout()
        Me.TableLayoutPanel9.SuspendLayout()
        Me.StatusStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Panel1.Controls.Add(Me.TableLayoutPanel1)
        Me.Panel1.Controls.Add(Me.MaterialDivider2)
        Me.Panel1.Controls.Add(Me.StatusStrip1)
        Me.Panel1.Controls.Add(Me.MaterialDivider1)
        Me.Panel1.Controls.Add(Me.Main_Menu_Strip)
        Me.Panel1.Depth = 0
        Me.Panel1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.Panel1.Location = New System.Drawing.Point(17, 88)
        Me.Panel1.Margin = New System.Windows.Forms.Padding(14)
        Me.Panel1.MouseState = MaterialSkin.MouseState.HOVER
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Padding = New System.Windows.Forms.Padding(14)
        Me.Panel1.Size = New System.Drawing.Size(1666, 819)
        Me.Panel1.TabIndex = 0
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.ColumnCount = 1
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.Controls.Add(Me.TableLayoutPanel2, 0, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.Panel2, 0, 1)
        Me.TableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(14, 40)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 2
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 21.05263!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 78.94736!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(1638, 741)
        Me.TableLayoutPanel1.TabIndex = 11
        '
        'TableLayoutPanel2
        '
        Me.TableLayoutPanel2.ColumnCount = 4
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 13.82834!))
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 29.22794!))
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 29.84069!))
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 27.08333!))
        Me.TableLayoutPanel2.Controls.Add(Me.MaterialCard1, 0, 0)
        Me.TableLayoutPanel2.Controls.Add(Me.MaterialCard2, 1, 0)
        Me.TableLayoutPanel2.Controls.Add(Me.TableLayoutPanel3, 3, 0)
        Me.TableLayoutPanel2.Controls.Add(Me.TableLayoutPanel4, 2, 0)
        Me.TableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel2.Location = New System.Drawing.Point(3, 3)
        Me.TableLayoutPanel2.Name = "TableLayoutPanel2"
        Me.TableLayoutPanel2.RowCount = 1
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel2.Size = New System.Drawing.Size(1632, 150)
        Me.TableLayoutPanel2.TabIndex = 0
        '
        'MaterialCard1
        '
        Me.MaterialCard1.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.MaterialCard1.Controls.Add(Me.PictureBox1)
        Me.MaterialCard1.Depth = 0
        Me.MaterialCard1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.MaterialCard1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.MaterialCard1.Location = New System.Drawing.Point(2, 14)
        Me.MaterialCard1.Margin = New System.Windows.Forms.Padding(2, 14, 14, 14)
        Me.MaterialCard1.MouseState = MaterialSkin.MouseState.HOVER
        Me.MaterialCard1.Name = "MaterialCard1"
        Me.MaterialCard1.Padding = New System.Windows.Forms.Padding(14)
        Me.MaterialCard1.Size = New System.Drawing.Size(209, 122)
        Me.MaterialCard1.TabIndex = 0
        '
        'PictureBox1
        '
        Me.PictureBox1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PictureBox1.Image = Global.RF_TEST.My.Resources.Resources.aviat_networks_logo
        Me.PictureBox1.Location = New System.Drawing.Point(14, 14)
        Me.PictureBox1.Margin = New System.Windows.Forms.Padding(0)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(181, 94)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox1.TabIndex = 0
        Me.PictureBox1.TabStop = False
        '
        'MaterialCard2
        '
        Me.MaterialCard2.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.MaterialCard2.Controls.Add(Me.TableLayoutPanel5)
        Me.MaterialCard2.Depth = 0
        Me.MaterialCard2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.MaterialCard2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.MaterialCard2.Location = New System.Drawing.Point(239, 14)
        Me.MaterialCard2.Margin = New System.Windows.Forms.Padding(14)
        Me.MaterialCard2.MouseState = MaterialSkin.MouseState.HOVER
        Me.MaterialCard2.Name = "MaterialCard2"
        Me.MaterialCard2.Padding = New System.Windows.Forms.Padding(14)
        Me.MaterialCard2.Size = New System.Drawing.Size(449, 122)
        Me.MaterialCard2.TabIndex = 1
        '
        'TableLayoutPanel5
        '
        Me.TableLayoutPanel5.ColumnCount = 1
        Me.TableLayoutPanel5.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel5.Controls.Add(Me.txtSerial, 0, 2)
        Me.TableLayoutPanel5.Controls.Add(Me.MaterialLabel3, 0, 0)
        Me.TableLayoutPanel5.Controls.Add(Me.MaterialDivider3, 0, 1)
        Me.TableLayoutPanel5.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel5.Location = New System.Drawing.Point(14, 14)
        Me.TableLayoutPanel5.Name = "TableLayoutPanel5"
        Me.TableLayoutPanel5.Padding = New System.Windows.Forms.Padding(1)
        Me.TableLayoutPanel5.RowCount = 3
        Me.TableLayoutPanel5.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 40.0!))
        Me.TableLayoutPanel5.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 5.0!))
        Me.TableLayoutPanel5.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 60.0!))
        Me.TableLayoutPanel5.Size = New System.Drawing.Size(421, 94)
        Me.TableLayoutPanel5.TabIndex = 0
        '
        'txtSerial
        '
        Me.txtSerial.AnimateReadOnly = False
        Me.txtSerial.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.None
        Me.txtSerial.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.None
        Me.txtSerial.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.txtSerial.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal
        Me.txtSerial.Depth = 0
        Me.txtSerial.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtSerial.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSerial.HideSelection = True
        Me.txtSerial.Hint = "Please scan the sn"
        Me.txtSerial.LeadingIcon = Global.RF_TEST.My.Resources.Resources.barcode
        Me.txtSerial.Location = New System.Drawing.Point(4, 43)
        Me.txtSerial.MaxLength = 32767
        Me.txtSerial.MouseState = MaterialSkin.MouseState.OUT
        Me.txtSerial.Name = "txtSerial"
        Me.txtSerial.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtSerial.PrefixSuffixText = Nothing
        Me.txtSerial.ReadOnly = False
        Me.txtSerial.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.txtSerial.SelectedText = ""
        Me.txtSerial.SelectionLength = 0
        Me.txtSerial.SelectionStart = 0
        Me.txtSerial.ShortcutsEnabled = True
        Me.txtSerial.ShowAssistiveText = True
        Me.txtSerial.Size = New System.Drawing.Size(413, 64)
        Me.txtSerial.TabIndex = 0
        Me.txtSerial.TabStop = False
        Me.txtSerial.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.txtSerial.TrailingIcon = Nothing
        Me.txtSerial.UseAccent = False
        Me.txtSerial.UseSystemPasswordChar = False
        '
        'MaterialLabel3
        '
        Me.MaterialLabel3.CustomBackColor = System.Drawing.Color.Empty
        Me.MaterialLabel3.CustomTextColor = Nothing
        Me.MaterialLabel3.Depth = 0
        Me.MaterialLabel3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.MaterialLabel3.Font = New System.Drawing.Font("Roboto Medium", 20.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel)
        Me.MaterialLabel3.FontType = MaterialSkin.MaterialSkinManager.fontType.H6
        Me.MaterialLabel3.HighEmphasis = True
        Me.MaterialLabel3.Location = New System.Drawing.Point(4, 1)
        Me.MaterialLabel3.MouseState = MaterialSkin.MouseState.HOVER
        Me.MaterialLabel3.Name = "MaterialLabel3"
        Me.MaterialLabel3.Size = New System.Drawing.Size(413, 34)
        Me.MaterialLabel3.TabIndex = 2
        Me.MaterialLabel3.Text = "SCAN SN"
        Me.MaterialLabel3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.MaterialLabel3.UseCustomBackColor = False
        '
        'MaterialDivider3
        '
        Me.MaterialDivider3.BackColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.MaterialDivider3.Depth = 0
        Me.MaterialDivider3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.MaterialDivider3.Location = New System.Drawing.Point(4, 38)
        Me.MaterialDivider3.MouseState = MaterialSkin.MouseState.HOVER
        Me.MaterialDivider3.Name = "MaterialDivider3"
        Me.MaterialDivider3.Size = New System.Drawing.Size(413, 1)
        Me.MaterialDivider3.TabIndex = 3
        Me.MaterialDivider3.Text = "MaterialDivider3"
        '
        'TableLayoutPanel3
        '
        Me.TableLayoutPanel3.ColumnCount = 4
        Me.TableLayoutPanel3.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.TableLayoutPanel3.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.TableLayoutPanel3.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.TableLayoutPanel3.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.TableLayoutPanel3.Controls.Add(Me.Panel, 1, 0)
        Me.TableLayoutPanel3.Controls.Add(Me.Panel4, 3, 0)
        Me.TableLayoutPanel3.Controls.Add(Me.Panel5, 0, 0)
        Me.TableLayoutPanel3.Controls.Add(Me.pnel, 0, 1)
        Me.TableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel3.Location = New System.Drawing.Point(1192, 3)
        Me.TableLayoutPanel3.Name = "TableLayoutPanel3"
        Me.TableLayoutPanel3.RowCount = 2
        Me.TableLayoutPanel3.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel3.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29.0!))
        Me.TableLayoutPanel3.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.TableLayoutPanel3.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.TableLayoutPanel3.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.TableLayoutPanel3.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.TableLayoutPanel3.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.TableLayoutPanel3.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.TableLayoutPanel3.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.TableLayoutPanel3.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.TableLayoutPanel3.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.TableLayoutPanel3.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.TableLayoutPanel3.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.TableLayoutPanel3.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.TableLayoutPanel3.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.TableLayoutPanel3.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.TableLayoutPanel3.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.TableLayoutPanel3.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.TableLayoutPanel3.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.TableLayoutPanel3.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.TableLayoutPanel3.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.TableLayoutPanel3.Size = New System.Drawing.Size(437, 144)
        Me.TableLayoutPanel3.TabIndex = 2
        '
        'Panel
        '
        Me.Panel.Controls.Add(Me.btnAbort)
        Me.Panel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel.Location = New System.Drawing.Point(112, 3)
        Me.Panel.Name = "Panel"
        Me.Panel.Padding = New System.Windows.Forms.Padding(5, 10, 5, 10)
        Me.Panel.Size = New System.Drawing.Size(103, 109)
        Me.Panel.TabIndex = 7
        '
        'btnAbort
        '
        Me.btnAbort.AutoSize = False
        Me.btnAbort.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.btnAbort.BackColor = System.Drawing.Color.Lime
        Me.btnAbort.CustomBackColor = System.Drawing.Color.Gold
        Me.btnAbort.CustomFocusColor = Nothing
        Me.btnAbort.CustomHoverColor = Nothing
        Me.btnAbort.CustomOutlineColor = Nothing
        Me.btnAbort.CustomTextColor = Nothing
        Me.btnAbort.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Dense
        Me.btnAbort.Depth = 0
        Me.btnAbort.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btnAbort.HighEmphasis = True
        Me.btnAbort.Icon = Nothing
        Me.btnAbort.Location = New System.Drawing.Point(5, 10)
        Me.btnAbort.Margin = New System.Windows.Forms.Padding(4, 6, 4, 6)
        Me.btnAbort.MouseState = MaterialSkin.MouseState.HOVER
        Me.btnAbort.Name = "btnAbort"
        Me.btnAbort.NoAccentTextColor = System.Drawing.Color.Empty
        Me.btnAbort.Size = New System.Drawing.Size(93, 89)
        Me.btnAbort.TabIndex = 4
        Me.btnAbort.Text = "ABORT"
        Me.btnAbort.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained
        Me.btnAbort.UseAccentColor = False
        Me.btnAbort.UseCustomColors = True
        Me.btnAbort.UseVisualStyleBackColor = False
        '
        'Panel4
        '
        Me.Panel4.Controls.Add(Me.btnLoad)
        Me.Panel4.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel4.Location = New System.Drawing.Point(330, 3)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Padding = New System.Windows.Forms.Padding(5, 10, 5, 10)
        Me.Panel4.Size = New System.Drawing.Size(104, 109)
        Me.Panel4.TabIndex = 4
        '
        'btnLoad
        '
        Me.btnLoad.AutoSize = False
        Me.btnLoad.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.btnLoad.BackColor = System.Drawing.Color.Lime
        Me.btnLoad.CustomBackColor = System.Drawing.Color.Aqua
        Me.btnLoad.CustomFocusColor = Nothing
        Me.btnLoad.CustomHoverColor = Nothing
        Me.btnLoad.CustomOutlineColor = Nothing
        Me.btnLoad.CustomTextColor = Nothing
        Me.btnLoad.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Dense
        Me.btnLoad.Depth = 0
        Me.btnLoad.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btnLoad.HighEmphasis = True
        Me.btnLoad.Icon = Nothing
        Me.btnLoad.Location = New System.Drawing.Point(5, 10)
        Me.btnLoad.Margin = New System.Windows.Forms.Padding(4, 6, 4, 6)
        Me.btnLoad.MouseState = MaterialSkin.MouseState.HOVER
        Me.btnLoad.Name = "btnLoad"
        Me.btnLoad.NoAccentTextColor = System.Drawing.Color.Empty
        Me.btnLoad.Padding = New System.Windows.Forms.Padding(0, 20, 0, 0)
        Me.btnLoad.Size = New System.Drawing.Size(94, 89)
        Me.btnLoad.TabIndex = 3
        Me.btnLoad.Text = "Load"
        Me.btnLoad.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained
        Me.btnLoad.UseAccentColor = False
        Me.btnLoad.UseCustomColors = True
        Me.btnLoad.UseVisualStyleBackColor = False
        '
        'Panel5
        '
        Me.Panel5.Controls.Add(Me.btnStart)
        Me.Panel5.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel5.Location = New System.Drawing.Point(3, 3)
        Me.Panel5.Name = "Panel5"
        Me.Panel5.Padding = New System.Windows.Forms.Padding(5, 10, 5, 10)
        Me.Panel5.Size = New System.Drawing.Size(103, 109)
        Me.Panel5.TabIndex = 5
        '
        'btnStart
        '
        Me.btnStart.AutoSize = False
        Me.btnStart.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.btnStart.BackColor = System.Drawing.Color.Lime
        Me.btnStart.CustomBackColor = Nothing
        Me.btnStart.CustomFocusColor = Nothing
        Me.btnStart.CustomHoverColor = Nothing
        Me.btnStart.CustomOutlineColor = Nothing
        Me.btnStart.CustomTextColor = Nothing
        Me.btnStart.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Dense
        Me.btnStart.Depth = 0
        Me.btnStart.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btnStart.HighEmphasis = True
        Me.btnStart.Icon = Nothing
        Me.btnStart.Location = New System.Drawing.Point(5, 10)
        Me.btnStart.Margin = New System.Windows.Forms.Padding(4, 6, 4, 6)
        Me.btnStart.MouseState = MaterialSkin.MouseState.HOVER
        Me.btnStart.Name = "btnStart"
        Me.btnStart.NoAccentTextColor = System.Drawing.Color.Empty
        Me.btnStart.Size = New System.Drawing.Size(93, 89)
        Me.btnStart.TabIndex = 4
        Me.btnStart.Text = "Start"
        Me.btnStart.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained
        Me.btnStart.UseAccentColor = False
        Me.btnStart.UseCustomColors = False
        Me.btnStart.UseVisualStyleBackColor = False
        '
        'pnel
        '
        Me.TableLayoutPanel3.SetColumnSpan(Me.pnel, 4)
        Me.pnel.Controls.Add(Me.Main_pb)
        Me.pnel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnel.Location = New System.Drawing.Point(3, 118)
        Me.pnel.Name = "pnel"
        Me.pnel.Padding = New System.Windows.Forms.Padding(5, 10, 5, 10)
        Me.pnel.Size = New System.Drawing.Size(431, 23)
        Me.pnel.TabIndex = 6
        '
        'Main_pb
        '
        Me.Main_pb.Depth = 0
        Me.Main_pb.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Main_pb.Location = New System.Drawing.Point(5, 10)
        Me.Main_pb.MouseState = MaterialSkin.MouseState.HOVER
        Me.Main_pb.Name = "Main_pb"
        Me.Main_pb.Size = New System.Drawing.Size(421, 5)
        Me.Main_pb.TabIndex = 0
        '
        'TableLayoutPanel4
        '
        Me.TableLayoutPanel4.ColumnCount = 3
        Me.TableLayoutPanel4.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.TableLayoutPanel4.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.TableLayoutPanel4.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.TableLayoutPanel4.Controls.Add(Me.MaterialCard5, 2, 0)
        Me.TableLayoutPanel4.Controls.Add(Me.MaterialCard4, 0, 0)
        Me.TableLayoutPanel4.Controls.Add(Me.MaterialCard3, 1, 0)
        Me.TableLayoutPanel4.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel4.Location = New System.Drawing.Point(705, 3)
        Me.TableLayoutPanel4.Name = "TableLayoutPanel4"
        Me.TableLayoutPanel4.RowCount = 1
        Me.TableLayoutPanel4.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel4.Size = New System.Drawing.Size(481, 144)
        Me.TableLayoutPanel4.TabIndex = 3
        '
        'MaterialCard5
        '
        Me.MaterialCard5.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.MaterialCard5.Controls.Add(Me.TableLayoutPanel8)
        Me.MaterialCard5.Depth = 0
        Me.MaterialCard5.Dock = System.Windows.Forms.DockStyle.Fill
        Me.MaterialCard5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.MaterialCard5.Location = New System.Drawing.Point(334, 14)
        Me.MaterialCard5.Margin = New System.Windows.Forms.Padding(14)
        Me.MaterialCard5.MouseState = MaterialSkin.MouseState.HOVER
        Me.MaterialCard5.Name = "MaterialCard5"
        Me.MaterialCard5.Padding = New System.Windows.Forms.Padding(14)
        Me.MaterialCard5.Size = New System.Drawing.Size(133, 116)
        Me.MaterialCard5.TabIndex = 6
        '
        'TableLayoutPanel8
        '
        Me.TableLayoutPanel8.ColumnCount = 1
        Me.TableLayoutPanel8.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel8.Controls.Add(Me.MaterialLabel5, 0, 0)
        Me.TableLayoutPanel8.Controls.Add(Me.MaterialDivider6, 0, 1)
        Me.TableLayoutPanel8.Controls.Add(Me.test_type_lbl, 0, 2)
        Me.TableLayoutPanel8.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel8.Location = New System.Drawing.Point(14, 14)
        Me.TableLayoutPanel8.Name = "TableLayoutPanel8"
        Me.TableLayoutPanel8.RowCount = 3
        Me.TableLayoutPanel8.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 38.18182!))
        Me.TableLayoutPanel8.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 1.0!))
        Me.TableLayoutPanel8.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 61.81818!))
        Me.TableLayoutPanel8.Size = New System.Drawing.Size(105, 88)
        Me.TableLayoutPanel8.TabIndex = 0
        '
        'MaterialLabel5
        '
        Me.MaterialLabel5.CustomBackColor = System.Drawing.Color.Empty
        Me.MaterialLabel5.CustomTextColor = Nothing
        Me.MaterialLabel5.Depth = 0
        Me.MaterialLabel5.Dock = System.Windows.Forms.DockStyle.Fill
        Me.MaterialLabel5.Font = New System.Drawing.Font("Roboto Medium", 20.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel)
        Me.MaterialLabel5.FontType = MaterialSkin.MaterialSkinManager.fontType.H6
        Me.MaterialLabel5.HighEmphasis = True
        Me.MaterialLabel5.Location = New System.Drawing.Point(3, 0)
        Me.MaterialLabel5.MouseState = MaterialSkin.MouseState.HOVER
        Me.MaterialLabel5.Name = "MaterialLabel5"
        Me.MaterialLabel5.Size = New System.Drawing.Size(99, 33)
        Me.MaterialLabel5.TabIndex = 0
        Me.MaterialLabel5.Text = "TEST TYPE"
        Me.MaterialLabel5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.MaterialLabel5.UseCustomBackColor = False
        '
        'MaterialDivider6
        '
        Me.MaterialDivider6.BackColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.MaterialDivider6.Depth = 0
        Me.MaterialDivider6.Dock = System.Windows.Forms.DockStyle.Fill
        Me.MaterialDivider6.Location = New System.Drawing.Point(3, 36)
        Me.MaterialDivider6.MouseState = MaterialSkin.MouseState.HOVER
        Me.MaterialDivider6.Name = "MaterialDivider6"
        Me.MaterialDivider6.Size = New System.Drawing.Size(99, 1)
        Me.MaterialDivider6.TabIndex = 1
        Me.MaterialDivider6.Text = "MaterialDivider6"
        '
        'test_type_lbl
        '
        Me.test_type_lbl.AutoSize = True
        Me.test_type_lbl.CustomBackColor = System.Drawing.Color.Empty
        Me.test_type_lbl.CustomTextColor = Nothing
        Me.test_type_lbl.Depth = 0
        Me.test_type_lbl.Dock = System.Windows.Forms.DockStyle.Fill
        Me.test_type_lbl.Font = New System.Drawing.Font("Roboto", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        Me.test_type_lbl.Location = New System.Drawing.Point(3, 34)
        Me.test_type_lbl.MouseState = MaterialSkin.MouseState.HOVER
        Me.test_type_lbl.Name = "test_type_lbl"
        Me.test_type_lbl.Size = New System.Drawing.Size(99, 54)
        Me.test_type_lbl.TabIndex = 2
        Me.test_type_lbl.Text = "00:00:00"
        Me.test_type_lbl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.test_type_lbl.UseCustomBackColor = False
        '
        'MaterialCard4
        '
        Me.MaterialCard4.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.MaterialCard4.Controls.Add(Me.TableLayoutPanel7)
        Me.MaterialCard4.Depth = 0
        Me.MaterialCard4.Dock = System.Windows.Forms.DockStyle.Fill
        Me.MaterialCard4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.MaterialCard4.Location = New System.Drawing.Point(14, 14)
        Me.MaterialCard4.Margin = New System.Windows.Forms.Padding(14)
        Me.MaterialCard4.MouseState = MaterialSkin.MouseState.HOVER
        Me.MaterialCard4.Name = "MaterialCard4"
        Me.MaterialCard4.Padding = New System.Windows.Forms.Padding(14)
        Me.MaterialCard4.Size = New System.Drawing.Size(132, 116)
        Me.MaterialCard4.TabIndex = 5
        '
        'TableLayoutPanel7
        '
        Me.TableLayoutPanel7.ColumnCount = 1
        Me.TableLayoutPanel7.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel7.Controls.Add(Me.MaterialLabel4, 0, 0)
        Me.TableLayoutPanel7.Controls.Add(Me.MaterialDivider5, 0, 1)
        Me.TableLayoutPanel7.Controls.Add(Me.Profile_Select_Label, 0, 2)
        Me.TableLayoutPanel7.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel7.Location = New System.Drawing.Point(14, 14)
        Me.TableLayoutPanel7.Name = "TableLayoutPanel7"
        Me.TableLayoutPanel7.RowCount = 3
        Me.TableLayoutPanel7.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 38.18182!))
        Me.TableLayoutPanel7.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 1.0!))
        Me.TableLayoutPanel7.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 61.81818!))
        Me.TableLayoutPanel7.Size = New System.Drawing.Size(104, 88)
        Me.TableLayoutPanel7.TabIndex = 0
        '
        'MaterialLabel4
        '
        Me.MaterialLabel4.CustomBackColor = System.Drawing.Color.Empty
        Me.MaterialLabel4.CustomTextColor = Nothing
        Me.MaterialLabel4.Depth = 0
        Me.MaterialLabel4.Dock = System.Windows.Forms.DockStyle.Fill
        Me.MaterialLabel4.Font = New System.Drawing.Font("Roboto Medium", 20.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel)
        Me.MaterialLabel4.FontType = MaterialSkin.MaterialSkinManager.fontType.H6
        Me.MaterialLabel4.HighEmphasis = True
        Me.MaterialLabel4.Location = New System.Drawing.Point(3, 0)
        Me.MaterialLabel4.MouseState = MaterialSkin.MouseState.HOVER
        Me.MaterialLabel4.Name = "MaterialLabel4"
        Me.MaterialLabel4.Size = New System.Drawing.Size(98, 33)
        Me.MaterialLabel4.TabIndex = 0
        Me.MaterialLabel4.Text = "PROFILE"
        Me.MaterialLabel4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.MaterialLabel4.UseCustomBackColor = False
        '
        'MaterialDivider5
        '
        Me.MaterialDivider5.BackColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.MaterialDivider5.Depth = 0
        Me.MaterialDivider5.Dock = System.Windows.Forms.DockStyle.Fill
        Me.MaterialDivider5.Location = New System.Drawing.Point(3, 36)
        Me.MaterialDivider5.MouseState = MaterialSkin.MouseState.HOVER
        Me.MaterialDivider5.Name = "MaterialDivider5"
        Me.MaterialDivider5.Size = New System.Drawing.Size(98, 1)
        Me.MaterialDivider5.TabIndex = 1
        Me.MaterialDivider5.Text = "MaterialDivider5"
        '
        'Profile_Select_Label
        '
        Me.Profile_Select_Label.AutoSize = True
        Me.Profile_Select_Label.CustomBackColor = System.Drawing.Color.Empty
        Me.Profile_Select_Label.CustomTextColor = Nothing
        Me.Profile_Select_Label.Depth = 0
        Me.Profile_Select_Label.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Profile_Select_Label.Font = New System.Drawing.Font("Roboto", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        Me.Profile_Select_Label.FontType = MaterialSkin.MaterialSkinManager.fontType.Subtitle1
        Me.Profile_Select_Label.Location = New System.Drawing.Point(3, 34)
        Me.Profile_Select_Label.MouseState = MaterialSkin.MouseState.HOVER
        Me.Profile_Select_Label.Name = "Profile_Select_Label"
        Me.Profile_Select_Label.Size = New System.Drawing.Size(98, 54)
        Me.Profile_Select_Label.TabIndex = 2
        Me.Profile_Select_Label.Text = "1"
        Me.Profile_Select_Label.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.Profile_Select_Label.UseCustomBackColor = False
        '
        'MaterialCard3
        '
        Me.MaterialCard3.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.MaterialCard3.Controls.Add(Me.TableLayoutPanel6)
        Me.MaterialCard3.Depth = 0
        Me.MaterialCard3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.MaterialCard3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.MaterialCard3.Location = New System.Drawing.Point(174, 14)
        Me.MaterialCard3.Margin = New System.Windows.Forms.Padding(14)
        Me.MaterialCard3.MouseState = MaterialSkin.MouseState.HOVER
        Me.MaterialCard3.Name = "MaterialCard3"
        Me.MaterialCard3.Padding = New System.Windows.Forms.Padding(14)
        Me.MaterialCard3.Size = New System.Drawing.Size(132, 116)
        Me.MaterialCard3.TabIndex = 4
        '
        'TableLayoutPanel6
        '
        Me.TableLayoutPanel6.ColumnCount = 1
        Me.TableLayoutPanel6.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel6.Controls.Add(Me.MaterialLabel1, 0, 0)
        Me.TableLayoutPanel6.Controls.Add(Me.MaterialDivider4, 0, 1)
        Me.TableLayoutPanel6.Controls.Add(Me.start_time_lbl, 0, 2)
        Me.TableLayoutPanel6.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel6.Location = New System.Drawing.Point(14, 14)
        Me.TableLayoutPanel6.Name = "TableLayoutPanel6"
        Me.TableLayoutPanel6.RowCount = 3
        Me.TableLayoutPanel6.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 38.18182!))
        Me.TableLayoutPanel6.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 1.0!))
        Me.TableLayoutPanel6.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 61.81818!))
        Me.TableLayoutPanel6.Size = New System.Drawing.Size(104, 88)
        Me.TableLayoutPanel6.TabIndex = 0
        '
        'MaterialLabel1
        '
        Me.MaterialLabel1.CustomBackColor = System.Drawing.Color.Empty
        Me.MaterialLabel1.CustomTextColor = Nothing
        Me.MaterialLabel1.Depth = 0
        Me.MaterialLabel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.MaterialLabel1.Font = New System.Drawing.Font("Roboto Medium", 20.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel)
        Me.MaterialLabel1.FontType = MaterialSkin.MaterialSkinManager.fontType.H6
        Me.MaterialLabel1.HighEmphasis = True
        Me.MaterialLabel1.Location = New System.Drawing.Point(3, 0)
        Me.MaterialLabel1.MouseState = MaterialSkin.MouseState.HOVER
        Me.MaterialLabel1.Name = "MaterialLabel1"
        Me.MaterialLabel1.Size = New System.Drawing.Size(98, 33)
        Me.MaterialLabel1.TabIndex = 0
        Me.MaterialLabel1.Text = "TIME"
        Me.MaterialLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.MaterialLabel1.UseCustomBackColor = False
        '
        'MaterialDivider4
        '
        Me.MaterialDivider4.BackColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.MaterialDivider4.Depth = 0
        Me.MaterialDivider4.Dock = System.Windows.Forms.DockStyle.Fill
        Me.MaterialDivider4.Location = New System.Drawing.Point(3, 36)
        Me.MaterialDivider4.MouseState = MaterialSkin.MouseState.HOVER
        Me.MaterialDivider4.Name = "MaterialDivider4"
        Me.MaterialDivider4.Size = New System.Drawing.Size(98, 1)
        Me.MaterialDivider4.TabIndex = 1
        Me.MaterialDivider4.Text = "MaterialDivider4"
        '
        'start_time_lbl
        '
        Me.start_time_lbl.AutoSize = True
        Me.start_time_lbl.CustomBackColor = System.Drawing.Color.Empty
        Me.start_time_lbl.CustomTextColor = Nothing
        Me.start_time_lbl.Depth = 0
        Me.start_time_lbl.Dock = System.Windows.Forms.DockStyle.Fill
        Me.start_time_lbl.Font = New System.Drawing.Font("Roboto", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        Me.start_time_lbl.Location = New System.Drawing.Point(3, 34)
        Me.start_time_lbl.MouseState = MaterialSkin.MouseState.HOVER
        Me.start_time_lbl.Name = "start_time_lbl"
        Me.start_time_lbl.Size = New System.Drawing.Size(98, 54)
        Me.start_time_lbl.TabIndex = 2
        Me.start_time_lbl.Text = "00:00:00"
        Me.start_time_lbl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.start_time_lbl.UseCustomBackColor = False
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.SplitContainer1)
        Me.Panel2.Controls.Add(Me.Panel3)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel2.Location = New System.Drawing.Point(3, 159)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(1632, 579)
        Me.Panel2.TabIndex = 1
        '
        'SplitContainer1
        '
        Me.SplitContainer1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer1.Location = New System.Drawing.Point(0, 0)
        Me.SplitContainer1.Name = "SplitContainer1"
        '
        'SplitContainer1.Panel1
        '
        Me.SplitContainer1.Panel1.Controls.Add(Me.dgvTestSteps)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.RichTextBox_Log)
        Me.SplitContainer1.Size = New System.Drawing.Size(1632, 534)
        Me.SplitContainer1.SplitterDistance = 1105
        Me.SplitContainer1.TabIndex = 1
        '
        'dgvTestSteps
        '
        Me.dgvTestSteps.AllowUserToAddRows = False
        Me.dgvTestSteps.AllowUserToDeleteRows = False
        Me.dgvTestSteps.BackgroundColor = System.Drawing.Color.White
        Me.dgvTestSteps.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.[Single]
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvTestSteps.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.dgvTestSteps.ColumnHeadersHeight = 10
        Me.dgvTestSteps.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.White
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvTestSteps.DefaultCellStyle = DataGridViewCellStyle2
        Me.dgvTestSteps.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvTestSteps.GridColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.dgvTestSteps.Location = New System.Drawing.Point(0, 0)
        Me.dgvTestSteps.Name = "dgvTestSteps"
        Me.dgvTestSteps.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.[Single]
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvTestSteps.RowHeadersDefaultCellStyle = DataGridViewCellStyle3
        Me.dgvTestSteps.Size = New System.Drawing.Size(1105, 534)
        Me.dgvTestSteps.TabIndex = 0
        '
        'RichTextBox_Log
        '
        Me.RichTextBox_Log.Dock = System.Windows.Forms.DockStyle.Fill
        Me.RichTextBox_Log.Location = New System.Drawing.Point(0, 0)
        Me.RichTextBox_Log.Name = "RichTextBox_Log"
        Me.RichTextBox_Log.Size = New System.Drawing.Size(523, 534)
        Me.RichTextBox_Log.TabIndex = 0
        Me.RichTextBox_Log.Text = ""
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.TableLayoutPanel9)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel3.Location = New System.Drawing.Point(0, 534)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(1632, 45)
        Me.Panel3.TabIndex = 0
        '
        'TableLayoutPanel9
        '
        Me.TableLayoutPanel9.ColumnCount = 2
        Me.TableLayoutPanel9.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel9.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel9.Controls.Add(Me.MaterialLabel2, 0, 0)
        Me.TableLayoutPanel9.Controls.Add(Me.test_result_lbl, 1, 0)
        Me.TableLayoutPanel9.Dock = System.Windows.Forms.DockStyle.Left
        Me.TableLayoutPanel9.Location = New System.Drawing.Point(0, 0)
        Me.TableLayoutPanel9.Name = "TableLayoutPanel9"
        Me.TableLayoutPanel9.RowCount = 1
        Me.TableLayoutPanel9.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel9.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel9.Size = New System.Drawing.Size(363, 45)
        Me.TableLayoutPanel9.TabIndex = 0
        '
        'MaterialLabel2
        '
        Me.MaterialLabel2.CustomBackColor = System.Drawing.Color.Empty
        Me.MaterialLabel2.CustomTextColor = Nothing
        Me.MaterialLabel2.Depth = 0
        Me.MaterialLabel2.Font = New System.Drawing.Font("Roboto", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel)
        Me.MaterialLabel2.FontType = MaterialSkin.MaterialSkinManager.fontType.H5
        Me.MaterialLabel2.Location = New System.Drawing.Point(3, 0)
        Me.MaterialLabel2.MouseState = MaterialSkin.MouseState.HOVER
        Me.MaterialLabel2.Name = "MaterialLabel2"
        Me.MaterialLabel2.Size = New System.Drawing.Size(175, 45)
        Me.MaterialLabel2.TabIndex = 1
        Me.MaterialLabel2.Text = "TEST RESULT:"
        Me.MaterialLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.MaterialLabel2.UseCustomBackColor = False
        '
        'test_result_lbl
        '
        Me.test_result_lbl.CustomBackColor = System.Drawing.Color.Empty
        Me.test_result_lbl.CustomTextColor = System.Drawing.Color.Black
        Me.test_result_lbl.Depth = 0
        Me.test_result_lbl.Font = New System.Drawing.Font("Roboto", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel)
        Me.test_result_lbl.FontType = MaterialSkin.MaterialSkinManager.fontType.H5
        Me.test_result_lbl.Location = New System.Drawing.Point(184, 0)
        Me.test_result_lbl.MouseState = MaterialSkin.MouseState.HOVER
        Me.test_result_lbl.Name = "test_result_lbl"
        Me.test_result_lbl.Size = New System.Drawing.Size(176, 45)
        Me.test_result_lbl.TabIndex = 0
        Me.test_result_lbl.Text = "MaterialLabel5"
        Me.test_result_lbl.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.test_result_lbl.UseCustomBackColor = True
        '
        'MaterialDivider2
        '
        Me.MaterialDivider2.BackColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.MaterialDivider2.Depth = 0
        Me.MaterialDivider2.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.MaterialDivider2.Location = New System.Drawing.Point(14, 781)
        Me.MaterialDivider2.MouseState = MaterialSkin.MouseState.HOVER
        Me.MaterialDivider2.Name = "MaterialDivider2"
        Me.MaterialDivider2.Size = New System.Drawing.Size(1638, 2)
        Me.MaterialDivider2.TabIndex = 10
        Me.MaterialDivider2.Text = "MaterialDivider2"
        '
        'StatusStrip1
        '
        Me.StatusStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripStatusLabel1})
        Me.StatusStrip1.Location = New System.Drawing.Point(14, 783)
        Me.StatusStrip1.Name = "StatusStrip1"
        Me.StatusStrip1.Size = New System.Drawing.Size(1638, 22)
        Me.StatusStrip1.TabIndex = 6
        Me.StatusStrip1.Text = "StatusStrip1"
        '
        'ToolStripStatusLabel1
        '
        Me.ToolStripStatusLabel1.Name = "ToolStripStatusLabel1"
        Me.ToolStripStatusLabel1.Size = New System.Drawing.Size(87, 17)
        Me.ToolStripStatusLabel1.Text = "Change Theme"
        '
        'MaterialDivider1
        '
        Me.MaterialDivider1.BackColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.MaterialDivider1.Depth = 0
        Me.MaterialDivider1.Dock = System.Windows.Forms.DockStyle.Top
        Me.MaterialDivider1.Location = New System.Drawing.Point(14, 38)
        Me.MaterialDivider1.MouseState = MaterialSkin.MouseState.HOVER
        Me.MaterialDivider1.Name = "MaterialDivider1"
        Me.MaterialDivider1.Size = New System.Drawing.Size(1638, 2)
        Me.MaterialDivider1.TabIndex = 7
        Me.MaterialDivider1.Text = "MaterialDivider1"
        '
        'Main_Menu_Strip
        '
        Me.Main_Menu_Strip.Location = New System.Drawing.Point(14, 14)
        Me.Main_Menu_Strip.Name = "Main_Menu_Strip"
        Me.Main_Menu_Strip.Size = New System.Drawing.Size(1638, 24)
        Me.Main_Menu_Strip.TabIndex = 9
        Me.Main_Menu_Strip.Text = "MenuStrip1"
        '
        'RF_TEST_Software
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(1700, 924)
        Me.Controls.Add(Me.Panel1)
        Me.Name = "RF_TEST_Software"
        Me.Text = "Main_Form"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.TableLayoutPanel2.ResumeLayout(False)
        Me.MaterialCard1.ResumeLayout(False)
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.MaterialCard2.ResumeLayout(False)
        Me.TableLayoutPanel5.ResumeLayout(False)
        Me.TableLayoutPanel3.ResumeLayout(False)
        Me.Panel.ResumeLayout(False)
        Me.Panel4.ResumeLayout(False)
        Me.Panel5.ResumeLayout(False)
        Me.pnel.ResumeLayout(False)
        Me.TableLayoutPanel4.ResumeLayout(False)
        Me.MaterialCard5.ResumeLayout(False)
        Me.TableLayoutPanel8.ResumeLayout(False)
        Me.TableLayoutPanel8.PerformLayout()
        Me.MaterialCard4.ResumeLayout(False)
        Me.TableLayoutPanel7.ResumeLayout(False)
        Me.TableLayoutPanel7.PerformLayout()
        Me.MaterialCard3.ResumeLayout(False)
        Me.TableLayoutPanel6.ResumeLayout(False)
        Me.TableLayoutPanel6.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer1.ResumeLayout(False)
        CType(Me.dgvTestSteps, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel3.ResumeLayout(False)
        Me.TableLayoutPanel9.ResumeLayout(False)
        Me.StatusStrip1.ResumeLayout(False)
        Me.StatusStrip1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents MaterialDivider1 As MaterialDivider
    Friend WithEvents Main_Menu_Strip As MenuStrip
    Friend WithEvents Panel1 As MaterialCard
    Friend WithEvents StatusStrip1 As StatusStrip
    Friend WithEvents ToolStripStatusLabel1 As ToolStripStatusLabel
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents TableLayoutPanel2 As TableLayoutPanel
    Friend WithEvents MaterialCard1 As MaterialCard
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents MaterialCard2 As MaterialCard
    Friend WithEvents TableLayoutPanel5 As TableLayoutPanel
    Friend WithEvents MaterialLabel3 As MaterialLabel
    Friend WithEvents MaterialDivider3 As MaterialDivider
    Friend WithEvents TableLayoutPanel3 As TableLayoutPanel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents SplitContainer1 As SplitContainer
    Friend WithEvents RichTextBox_Log As RichTextBox
    Friend WithEvents Panel3 As Panel
    Friend WithEvents MaterialDivider2 As MaterialDivider
    Friend WithEvents dgvTestSteps As DataGridView
    Friend WithEvents Panel4 As Panel
    Friend WithEvents btnLoad As MaterialButton
    Friend WithEvents Panel5 As Panel
    Friend WithEvents btnStart As MaterialButton
    Friend WithEvents pnel As Panel
    Friend WithEvents TableLayoutPanel4 As TableLayoutPanel
    Friend WithEvents MaterialCard3 As MaterialCard
    Friend WithEvents TableLayoutPanel6 As TableLayoutPanel
    Friend WithEvents MaterialLabel1 As MaterialLabel
    Friend WithEvents MaterialDivider4 As MaterialDivider
    Friend WithEvents start_time_lbl As MaterialLabel
    Friend WithEvents MaterialCard4 As MaterialCard
    Friend WithEvents TableLayoutPanel7 As TableLayoutPanel
    Friend WithEvents MaterialLabel4 As MaterialLabel
    Friend WithEvents MaterialDivider5 As MaterialDivider
    Friend WithEvents Profile_Select_Label As MaterialLabel
    Friend WithEvents txtSerial As MaterialTextBox2
    Friend WithEvents test_result_lbl As MaterialLabel
    Friend WithEvents MaterialCard5 As MaterialCard
    Friend WithEvents TableLayoutPanel8 As TableLayoutPanel
    Friend WithEvents MaterialLabel5 As MaterialLabel
    Friend WithEvents MaterialDivider6 As MaterialDivider
    Friend WithEvents test_type_lbl As MaterialLabel
    Friend WithEvents Panel As Panel
    Friend WithEvents btnAbort As MaterialButton
    Friend WithEvents Main_pb As MaterialProgressBar
    Friend WithEvents TableLayoutPanel9 As TableLayoutPanel
    Friend WithEvents MaterialLabel2 As MaterialLabel
End Class
