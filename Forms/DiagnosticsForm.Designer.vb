<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class DiagnosticsForm
    Inherits MaterialSkin.Controls.MaterialForm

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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(DiagnosticsForm))
        Me.MaterialTabControl1 = New MaterialSkin.Controls.MaterialTabControl()
        Me.TabPage1 = New System.Windows.Forms.TabPage()
        Me.MaterialButton7 = New MaterialSkin.Controls.MaterialButton()
        Me.send_read_vna_bt = New MaterialSkin.Controls.MaterialButton()
        Me.read_vna_bt = New MaterialSkin.Controls.MaterialButton()
        Me.write_cmd_bt = New MaterialSkin.Controls.MaterialButton()
        Me.cmd_vna_txb = New MaterialSkin.Controls.MaterialTextBox2()
        Me.init_VNA_BT = New MaterialSkin.Controls.MaterialButton()
        Me.vna_rtb = New System.Windows.Forms.RichTextBox()
        Me.TabPage2 = New System.Windows.Forms.TabPage()
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.TableLayoutPanel7 = New System.Windows.Forms.TableLayoutPanel()
        Me.ps_unit_picbtn = New System.Windows.Forms.PictureBox()
        Me.ps_unit_address_txtbox = New MControls.MTextBox()
        Me.Label19 = New System.Windows.Forms.Label()
        Me.TableLayoutPanel4 = New System.Windows.Forms.TableLayoutPanel()
        Me.source_meter_picbtn = New System.Windows.Forms.PictureBox()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.source_meter_address_txtbox = New MControls.MTextBox()
        Me.TableLayoutPanel3 = New System.Windows.Forms.TableLayoutPanel()
        Me.FlowLayoutPanel1 = New System.Windows.Forms.FlowLayoutPanel()
        Me.ps_Unit_output_bt = New System.Windows.Forms.Button()
        Me.get_ps_unit_status_bt = New System.Windows.Forms.Button()
        Me.verify_socket_bt = New System.Windows.Forms.Button()
        Me.ps_bias_pa_bt = New System.Windows.Forms.Button()
        Me.ps_de_bias_pa_bt = New System.Windows.Forms.Button()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.get_VI_ChB_bt = New System.Windows.Forms.Button()
        Me.ps_unit_B_set_bt = New System.Windows.Forms.Button()
        Me.Button6 = New System.Windows.Forms.Button()
        Me.Button10 = New System.Windows.Forms.Button()
        Me.MComboBox3 = New MControls.MComboBox()
        Me.ps_Unit_chB_current_unit_cb = New MControls.MComboBox()
        Me.Label24 = New System.Windows.Forms.Label()
        Me.Unit_chB_Limit_CUR_txt = New MControls.MTextBox()
        Me.Label25 = New System.Windows.Forms.Label()
        Me.Unit_chB_CUR_txt = New MControls.MTextBox()
        Me.Label26 = New System.Windows.Forms.Label()
        Me.Unit_chB_Limit_VOLT_txt = New MControls.MTextBox()
        Me.Label27 = New System.Windows.Forms.Label()
        Me.Unit_chB_VOLT_txt = New MControls.MTextBox()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.get_VI_ChA_bt = New System.Windows.Forms.Button()
        Me.ps_unit_A_set_bt = New System.Windows.Forms.Button()
        Me.Button7 = New System.Windows.Forms.Button()
        Me.Button9 = New System.Windows.Forms.Button()
        Me.MComboBox1 = New MControls.MComboBox()
        Me.ps_Unit_chA_current_unit_cb = New MControls.MComboBox()
        Me.Label20 = New System.Windows.Forms.Label()
        Me.Unit_chA_Limit_CUR_txt = New MControls.MTextBox()
        Me.Label21 = New System.Windows.Forms.Label()
        Me.Unit_chA_CUR_txt = New MControls.MTextBox()
        Me.Label22 = New System.Windows.Forms.Label()
        Me.Unit_chA_Limit_Volt_txt = New MControls.MTextBox()
        Me.Label23 = New System.Windows.Forms.Label()
        Me.Unit_chA_Volt_txt = New MControls.MTextBox()
        Me.source_meter_rtb = New System.Windows.Forms.RichTextBox()
        Me.TableLayoutPanel2 = New System.Windows.Forms.TableLayoutPanel()
        Me.chB_source_meter_gb = New System.Windows.Forms.GroupBox()
        Me.chB_source_meter_get_VI_btn = New System.Windows.Forms.Button()
        Me.chB_source_meter_show_limit_btn = New System.Windows.Forms.Button()
        Me.chB_source_meter_measure_btn = New System.Windows.Forms.Button()
        Me.chB_source_meter_measure_cb = New MControls.MComboBox()
        Me.chB_source_meter_output_btn = New System.Windows.Forms.Button()
        Me.chB_source_meter_set_btn = New System.Windows.Forms.Button()
        Me.chB_current_unit_cb = New MControls.MComboBox()
        Me.chB_auto_range_checkbox = New System.Windows.Forms.CheckBox()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.chB_Limit_Current_txt = New MControls.MTextBox()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.chB_Current_txt = New MControls.MTextBox()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.chB_Limit_Volt_txt = New MControls.MTextBox()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.chB_Volt_txt = New MControls.MTextBox()
        Me.chA_source_meter_gb = New System.Windows.Forms.GroupBox()
        Me.chA_source_meter_get_VI_btn = New System.Windows.Forms.Button()
        Me.chA_source_meter_show_limit_btn = New System.Windows.Forms.Button()
        Me.chA_source_meter_measure_btn = New System.Windows.Forms.Button()
        Me.chA_source_meter_measure_cb = New MControls.MComboBox()
        Me.chA_source_meter_output_btn = New System.Windows.Forms.Button()
        Me.chA_source_meter_set_btn = New System.Windows.Forms.Button()
        Me.chA_current_unit_cb = New MControls.MComboBox()
        Me.chA_auto_range_checkbox = New System.Windows.Forms.CheckBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.chA_Limit_Current_txt = New MControls.MTextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.chA_Current_txt = New MControls.MTextBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.chA_Limit_Volt_txt = New MControls.MTextBox()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.chA_Volt_txt = New MControls.MTextBox()
        Me.TabPage3 = New System.Windows.Forms.TabPage()
        Me.Panel6 = New System.Windows.Forms.Panel()
        Me.Button5 = New System.Windows.Forms.Button()
        Me.Button4 = New System.Windows.Forms.Button()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.debug_rtb = New System.Windows.Forms.RichTextBox()
        Me.power_bt = New System.Windows.Forms.Button()
        Me.power_txb = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.bw_freq_cb = New System.Windows.Forms.ComboBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.freq_bt = New System.Windows.Forms.Button()
        Me.freq_rx_txb = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.freq_tx_txb = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.reset_hard_bt = New System.Windows.Forms.Button()
        Me.tx_mute_bt = New System.Windows.Forms.Button()
        Me.tx_mute_ckeck = New System.Windows.Forms.CheckBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Prbs_check = New System.Windows.Forms.CheckBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.profile_sku_text = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.bw_cb = New System.Windows.Forms.ComboBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.gomodem_bt = New System.Windows.Forms.Button()
        Me.mod_set_bt = New System.Windows.Forms.Button()
        Me.mod_lbl = New System.Windows.Forms.Label()
        Me.modulation_cb = New System.Windows.Forms.ComboBox()
        Me.profile_set_cb = New System.Windows.Forms.Button()
        Me.Profile = New System.Windows.Forms.Label()
        Me.profile_cb = New System.Windows.Forms.ComboBox()
        Me.disconnect_bt = New System.Windows.Forms.Button()
        Me.connect_bt = New System.Windows.Forms.Button()
        Me.com_cb = New System.Windows.Forms.ComboBox()
        Me.relay_control_Tab = New System.Windows.Forms.TabPage()
        Me.relay_all_clear_bt = New MaterialSkin.Controls.MaterialButton()
        Me.relay_16_sw = New MaterialSkin.Controls.MaterialSwitch()
        Me.relay_15_sw = New MaterialSkin.Controls.MaterialSwitch()
        Me.relay_14_sw = New MaterialSkin.Controls.MaterialSwitch()
        Me.relay_13_sw = New MaterialSkin.Controls.MaterialSwitch()
        Me.relay_12_sw = New MaterialSkin.Controls.MaterialSwitch()
        Me.relay_11_sw = New MaterialSkin.Controls.MaterialSwitch()
        Me.relay_10_sw = New MaterialSkin.Controls.MaterialSwitch()
        Me.relay_9_sw = New MaterialSkin.Controls.MaterialSwitch()
        Me.MaterialButton6 = New MaterialSkin.Controls.MaterialButton()
        Me.MaterialButton5 = New MaterialSkin.Controls.MaterialButton()
        Me.MaterialButton4 = New MaterialSkin.Controls.MaterialButton()
        Me.relay_vna_state_bt = New MaterialSkin.Controls.MaterialButton()
        Me.MaterialButton3 = New MaterialSkin.Controls.MaterialButton()
        Me.MaterialSwitch1 = New MaterialSkin.Controls.MaterialSwitch()
        Me.MaterialButton2 = New MaterialSkin.Controls.MaterialButton()
        Me.MaterialButton1 = New MaterialSkin.Controls.MaterialButton()
        Me.relay_8_sw = New MaterialSkin.Controls.MaterialSwitch()
        Me.relay_7_sw = New MaterialSkin.Controls.MaterialSwitch()
        Me.relay_6_sw = New MaterialSkin.Controls.MaterialSwitch()
        Me.relay_5_sw = New MaterialSkin.Controls.MaterialSwitch()
        Me.relay_4_sw = New MaterialSkin.Controls.MaterialSwitch()
        Me.relay_3_sw = New MaterialSkin.Controls.MaterialSwitch()
        Me.relay_2_sw = New MaterialSkin.Controls.MaterialSwitch()
        Me.relay_1_sw = New MaterialSkin.Controls.MaterialSwitch()
        Me.relay_rtb = New System.Windows.Forms.RichTextBox()
        Me.TabPage4 = New System.Windows.Forms.TabPage()
        Me.boonton_read_CWarray_bt = New MaterialSkin.Controls.MaterialButton()
        Me.boonton_resource_cb = New MaterialSkin.Controls.MaterialComboBox()
        Me.boonton_init_bt = New MaterialSkin.Controls.MaterialButton()
        Me.clear_boonton_rtb_bt = New MaterialSkin.Controls.MaterialButton()
        Me._logging_boonton_rtb = New System.Windows.Forms.RichTextBox()
        Me.TabPage5 = New System.Windows.Forms.TabPage()
        Me.Read_VI_All = New MaterialSkin.Controls.MaterialButton()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.TableLayoutPanel5 = New System.Windows.Forms.TableLayoutPanel()
        Me.Panel7 = New System.Windows.Forms.Panel()
        Me.Read_CH4_V_I_Bt = New MaterialSkin.Controls.MaterialButton()
        Me.OUTPUT_Ch4_Bt = New MaterialSkin.Controls.MaterialSwitch()
        Me.Set_CH4_V_I_Bt = New MaterialSkin.Controls.MaterialButton()
        Me.CH4_Current_Limit_txb = New MaterialSkin.Controls.MaterialTextBox2()
        Me.CH4_Current_txb = New MaterialSkin.Controls.MaterialTextBox2()
        Me.CH4_Voltage_Limit_txb = New MaterialSkin.Controls.MaterialTextBox2()
        Me.CH4_Voltage_txb = New MaterialSkin.Controls.MaterialTextBox2()
        Me.MaterialDivider4 = New MaterialSkin.Controls.MaterialDivider()
        Me.MaterialLabel4 = New MaterialSkin.Controls.MaterialLabel()
        Me.Panel5 = New System.Windows.Forms.Panel()
        Me.Read_CH3_V_I_Bt = New MaterialSkin.Controls.MaterialButton()
        Me.OUTPUT_Ch3_Bt = New MaterialSkin.Controls.MaterialSwitch()
        Me.Set_CH3_V_I_Bt = New MaterialSkin.Controls.MaterialButton()
        Me.CH3_Current_Limit_txb = New MaterialSkin.Controls.MaterialTextBox2()
        Me.CH3_Current_txb = New MaterialSkin.Controls.MaterialTextBox2()
        Me.CH3_Voltage_Limit_txb = New MaterialSkin.Controls.MaterialTextBox2()
        Me.CH3_Voltage_txb = New MaterialSkin.Controls.MaterialTextBox2()
        Me.MaterialDivider3 = New MaterialSkin.Controls.MaterialDivider()
        Me.MaterialLabel3 = New MaterialSkin.Controls.MaterialLabel()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.Read_CH2_V_I_Bt = New MaterialSkin.Controls.MaterialButton()
        Me.OUTPUT_Ch2_Bt = New MaterialSkin.Controls.MaterialSwitch()
        Me.Set_CH2_V_I_Bt = New MaterialSkin.Controls.MaterialButton()
        Me.CH2_Current_Limit_txb = New MaterialSkin.Controls.MaterialTextBox2()
        Me.CH2_Current_txb = New MaterialSkin.Controls.MaterialTextBox2()
        Me.CH2_Voltage_Limit_txb = New MaterialSkin.Controls.MaterialTextBox2()
        Me.CH2_Voltage_txb = New MaterialSkin.Controls.MaterialTextBox2()
        Me.MaterialDivider2 = New MaterialSkin.Controls.MaterialDivider()
        Me.MaterialLabel2 = New MaterialSkin.Controls.MaterialLabel()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.Read_CH1_V_I_Bt = New MaterialSkin.Controls.MaterialButton()
        Me.OUTPUT_Bt = New MaterialSkin.Controls.MaterialSwitch()
        Me.Set_CH1_V_I_Bt = New MaterialSkin.Controls.MaterialButton()
        Me.CH1_Current_Limit_txb = New MaterialSkin.Controls.MaterialTextBox2()
        Me.CH1_Current_txb = New MaterialSkin.Controls.MaterialTextBox2()
        Me.CH1_Voltage_Limit_txb = New MaterialSkin.Controls.MaterialTextBox2()
        Me.CH1_Voltage_txb = New MaterialSkin.Controls.MaterialTextBox2()
        Me.MaterialDivider1 = New MaterialSkin.Controls.MaterialDivider()
        Me.MaterialLabel1 = New MaterialSkin.Controls.MaterialLabel()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.ps_odp_write_read_bt = New MaterialSkin.Controls.MaterialButton()
        Me.ps_odp_read_bt = New MaterialSkin.Controls.MaterialButton()
        Me.ps_odp_send_bt = New MaterialSkin.Controls.MaterialButton()
        Me.ps_odp_cmd_txb = New MaterialSkin.Controls.MaterialTextBox2()
        Me.MaterialSwitch2 = New MaterialSkin.Controls.MaterialSwitch()
        Me.ps_odp8354_rtb_clear_bt = New MaterialSkin.Controls.MaterialButton()
        Me.ps_odp8354_rtb = New System.Windows.Forms.RichTextBox()
        Me.ImageList1 = New System.Windows.Forms.ImageList(Me.components)
        Me.MaterialTabSelector1 = New MaterialSkin.Controls.MaterialTabSelector()
        Me.MaterialCheckbox1 = New MaterialSkin.Controls.MaterialCheckbox()
        Me.MaterialCheckbox2 = New MaterialSkin.Controls.MaterialCheckbox()
        Me.MaterialCheckbox3 = New MaterialSkin.Controls.MaterialCheckbox()
        Me.MaterialCheckbox4 = New MaterialSkin.Controls.MaterialCheckbox()
        Me.MaterialCheckbox5 = New MaterialSkin.Controls.MaterialCheckbox()
        Me.MaterialCheckbox6 = New MaterialSkin.Controls.MaterialCheckbox()
        Me.MaterialCheckbox7 = New MaterialSkin.Controls.MaterialCheckbox()
        Me.MaterialCheckbox8 = New MaterialSkin.Controls.MaterialCheckbox()
        Me.DirectoryEntry1 = New System.DirectoryServices.DirectoryEntry()
        Me.Button8 = New System.Windows.Forms.Button()
        Me.MaterialTabControl1.SuspendLayout()
        Me.TabPage1.SuspendLayout()
        Me.TabPage2.SuspendLayout()
        Me.TableLayoutPanel1.SuspendLayout()
        Me.TableLayoutPanel7.SuspendLayout()
        CType(Me.ps_unit_picbtn, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TableLayoutPanel4.SuspendLayout()
        CType(Me.source_meter_picbtn, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TableLayoutPanel3.SuspendLayout()
        Me.FlowLayoutPanel1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.TableLayoutPanel2.SuspendLayout()
        Me.chB_source_meter_gb.SuspendLayout()
        Me.chA_source_meter_gb.SuspendLayout()
        Me.TabPage3.SuspendLayout()
        Me.Panel6.SuspendLayout()
        Me.relay_control_Tab.SuspendLayout()
        Me.TabPage4.SuspendLayout()
        Me.TabPage5.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.TableLayoutPanel5.SuspendLayout()
        Me.Panel7.SuspendLayout()
        Me.Panel5.SuspendLayout()
        Me.Panel4.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'MaterialTabControl1
        '
        Me.MaterialTabControl1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.MaterialTabControl1.Controls.Add(Me.TabPage1)
        Me.MaterialTabControl1.Controls.Add(Me.TabPage2)
        Me.MaterialTabControl1.Controls.Add(Me.TabPage3)
        Me.MaterialTabControl1.Controls.Add(Me.relay_control_Tab)
        Me.MaterialTabControl1.Controls.Add(Me.TabPage4)
        Me.MaterialTabControl1.Controls.Add(Me.TabPage5)
        Me.MaterialTabControl1.Depth = 0
        Me.MaterialTabControl1.Location = New System.Drawing.Point(6, 122)
        Me.MaterialTabControl1.MouseState = MaterialSkin.MouseState.HOVER
        Me.MaterialTabControl1.Multiline = True
        Me.MaterialTabControl1.Name = "MaterialTabControl1"
        Me.MaterialTabControl1.SelectedIndex = 0
        Me.MaterialTabControl1.Size = New System.Drawing.Size(1521, 765)
        Me.MaterialTabControl1.TabIndex = 0
        '
        'TabPage1
        '
        Me.TabPage1.BackColor = System.Drawing.Color.White
        Me.TabPage1.Controls.Add(Me.MaterialButton7)
        Me.TabPage1.Controls.Add(Me.send_read_vna_bt)
        Me.TabPage1.Controls.Add(Me.read_vna_bt)
        Me.TabPage1.Controls.Add(Me.write_cmd_bt)
        Me.TabPage1.Controls.Add(Me.cmd_vna_txb)
        Me.TabPage1.Controls.Add(Me.init_VNA_BT)
        Me.TabPage1.Controls.Add(Me.vna_rtb)
        Me.TabPage1.ImageKey = "(none)"
        Me.TabPage1.Location = New System.Drawing.Point(4, 22)
        Me.TabPage1.Name = "TabPage1"
        Me.TabPage1.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage1.Size = New System.Drawing.Size(1513, 739)
        Me.TabPage1.TabIndex = 0
        Me.TabPage1.Text = "VNA"
        '
        'MaterialButton7
        '
        Me.MaterialButton7.AutoSize = False
        Me.MaterialButton7.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.MaterialButton7.CustomBackColor = Nothing
        Me.MaterialButton7.CustomFocusColor = Nothing
        Me.MaterialButton7.CustomHoverColor = Nothing
        Me.MaterialButton7.CustomOutlineColor = Nothing
        Me.MaterialButton7.CustomTextColor = Nothing
        Me.MaterialButton7.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.[Default]
        Me.MaterialButton7.Depth = 0
        Me.MaterialButton7.HighEmphasis = True
        Me.MaterialButton7.Icon = Nothing
        Me.MaterialButton7.Location = New System.Drawing.Point(7, 159)
        Me.MaterialButton7.Margin = New System.Windows.Forms.Padding(4, 6, 4, 6)
        Me.MaterialButton7.MouseState = MaterialSkin.MouseState.HOVER
        Me.MaterialButton7.Name = "MaterialButton7"
        Me.MaterialButton7.NoAccentTextColor = System.Drawing.Color.Empty
        Me.MaterialButton7.Size = New System.Drawing.Size(118, 36)
        Me.MaterialButton7.TabIndex = 38
        Me.MaterialButton7.Text = "PIC"
        Me.MaterialButton7.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained
        Me.MaterialButton7.UseAccentColor = False
        Me.MaterialButton7.UseCustomColors = False
        Me.MaterialButton7.UseVisualStyleBackColor = True
        '
        'send_read_vna_bt
        '
        Me.send_read_vna_bt.AutoSize = False
        Me.send_read_vna_bt.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.send_read_vna_bt.CustomBackColor = Nothing
        Me.send_read_vna_bt.CustomFocusColor = Nothing
        Me.send_read_vna_bt.CustomHoverColor = Nothing
        Me.send_read_vna_bt.CustomOutlineColor = Nothing
        Me.send_read_vna_bt.CustomTextColor = Nothing
        Me.send_read_vna_bt.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.[Default]
        Me.send_read_vna_bt.Depth = 0
        Me.send_read_vna_bt.HighEmphasis = True
        Me.send_read_vna_bt.Icon = Nothing
        Me.send_read_vna_bt.Location = New System.Drawing.Point(259, 111)
        Me.send_read_vna_bt.Margin = New System.Windows.Forms.Padding(4, 6, 4, 6)
        Me.send_read_vna_bt.MouseState = MaterialSkin.MouseState.HOVER
        Me.send_read_vna_bt.Name = "send_read_vna_bt"
        Me.send_read_vna_bt.NoAccentTextColor = System.Drawing.Color.Empty
        Me.send_read_vna_bt.Size = New System.Drawing.Size(118, 36)
        Me.send_read_vna_bt.TabIndex = 37
        Me.send_read_vna_bt.Text = "SEND && READ"
        Me.send_read_vna_bt.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained
        Me.send_read_vna_bt.UseAccentColor = False
        Me.send_read_vna_bt.UseCustomColors = False
        Me.send_read_vna_bt.UseVisualStyleBackColor = True
        '
        'read_vna_bt
        '
        Me.read_vna_bt.AutoSize = False
        Me.read_vna_bt.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.read_vna_bt.CustomBackColor = Nothing
        Me.read_vna_bt.CustomFocusColor = Nothing
        Me.read_vna_bt.CustomHoverColor = Nothing
        Me.read_vna_bt.CustomOutlineColor = Nothing
        Me.read_vna_bt.CustomTextColor = Nothing
        Me.read_vna_bt.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.[Default]
        Me.read_vna_bt.Depth = 0
        Me.read_vna_bt.HighEmphasis = True
        Me.read_vna_bt.Icon = Nothing
        Me.read_vna_bt.Location = New System.Drawing.Point(133, 111)
        Me.read_vna_bt.Margin = New System.Windows.Forms.Padding(4, 6, 4, 6)
        Me.read_vna_bt.MouseState = MaterialSkin.MouseState.HOVER
        Me.read_vna_bt.Name = "read_vna_bt"
        Me.read_vna_bt.NoAccentTextColor = System.Drawing.Color.Empty
        Me.read_vna_bt.Size = New System.Drawing.Size(118, 36)
        Me.read_vna_bt.TabIndex = 36
        Me.read_vna_bt.Text = "READ"
        Me.read_vna_bt.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained
        Me.read_vna_bt.UseAccentColor = False
        Me.read_vna_bt.UseCustomColors = False
        Me.read_vna_bt.UseVisualStyleBackColor = True
        '
        'write_cmd_bt
        '
        Me.write_cmd_bt.AutoSize = False
        Me.write_cmd_bt.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.write_cmd_bt.CustomBackColor = Nothing
        Me.write_cmd_bt.CustomFocusColor = Nothing
        Me.write_cmd_bt.CustomHoverColor = Nothing
        Me.write_cmd_bt.CustomOutlineColor = Nothing
        Me.write_cmd_bt.CustomTextColor = Nothing
        Me.write_cmd_bt.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.[Default]
        Me.write_cmd_bt.Depth = 0
        Me.write_cmd_bt.HighEmphasis = True
        Me.write_cmd_bt.Icon = Nothing
        Me.write_cmd_bt.Location = New System.Drawing.Point(7, 111)
        Me.write_cmd_bt.Margin = New System.Windows.Forms.Padding(4, 6, 4, 6)
        Me.write_cmd_bt.MouseState = MaterialSkin.MouseState.HOVER
        Me.write_cmd_bt.Name = "write_cmd_bt"
        Me.write_cmd_bt.NoAccentTextColor = System.Drawing.Color.Empty
        Me.write_cmd_bt.Size = New System.Drawing.Size(118, 36)
        Me.write_cmd_bt.TabIndex = 35
        Me.write_cmd_bt.Text = "SEND"
        Me.write_cmd_bt.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained
        Me.write_cmd_bt.UseAccentColor = False
        Me.write_cmd_bt.UseCustomColors = False
        Me.write_cmd_bt.UseVisualStyleBackColor = True
        '
        'cmd_vna_txb
        '
        Me.cmd_vna_txb.AnimateReadOnly = False
        Me.cmd_vna_txb.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.None
        Me.cmd_vna_txb.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.None
        Me.cmd_vna_txb.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.cmd_vna_txb.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal
        Me.cmd_vna_txb.Depth = 0
        Me.cmd_vna_txb.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        Me.cmd_vna_txb.HelperText = "Command"
        Me.cmd_vna_txb.HideSelection = True
        Me.cmd_vna_txb.LeadingIcon = Nothing
        Me.cmd_vna_txb.Location = New System.Drawing.Point(7, 54)
        Me.cmd_vna_txb.MaxLength = 32767
        Me.cmd_vna_txb.MouseState = MaterialSkin.MouseState.OUT
        Me.cmd_vna_txb.Name = "cmd_vna_txb"
        Me.cmd_vna_txb.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.cmd_vna_txb.PrefixSuffixText = Nothing
        Me.cmd_vna_txb.ReadOnly = False
        Me.cmd_vna_txb.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.cmd_vna_txb.SelectedText = ""
        Me.cmd_vna_txb.SelectionLength = 0
        Me.cmd_vna_txb.SelectionStart = 0
        Me.cmd_vna_txb.ShortcutsEnabled = True
        Me.cmd_vna_txb.Size = New System.Drawing.Size(454, 48)
        Me.cmd_vna_txb.TabIndex = 34
        Me.cmd_vna_txb.TabStop = False
        Me.cmd_vna_txb.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.cmd_vna_txb.TrailingIcon = Nothing
        Me.cmd_vna_txb.UseSystemPasswordChar = False
        '
        'init_VNA_BT
        '
        Me.init_VNA_BT.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.init_VNA_BT.CustomBackColor = Nothing
        Me.init_VNA_BT.CustomFocusColor = Nothing
        Me.init_VNA_BT.CustomHoverColor = Nothing
        Me.init_VNA_BT.CustomOutlineColor = Nothing
        Me.init_VNA_BT.CustomTextColor = Nothing
        Me.init_VNA_BT.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.[Default]
        Me.init_VNA_BT.Depth = 0
        Me.init_VNA_BT.HighEmphasis = True
        Me.init_VNA_BT.Icon = Nothing
        Me.init_VNA_BT.Location = New System.Drawing.Point(7, 9)
        Me.init_VNA_BT.Margin = New System.Windows.Forms.Padding(4, 6, 4, 6)
        Me.init_VNA_BT.MouseState = MaterialSkin.MouseState.HOVER
        Me.init_VNA_BT.Name = "init_VNA_BT"
        Me.init_VNA_BT.NoAccentTextColor = System.Drawing.Color.Empty
        Me.init_VNA_BT.Size = New System.Drawing.Size(64, 36)
        Me.init_VNA_BT.TabIndex = 33
        Me.init_VNA_BT.Text = "INIT"
        Me.init_VNA_BT.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained
        Me.init_VNA_BT.UseAccentColor = False
        Me.init_VNA_BT.UseCustomColors = False
        Me.init_VNA_BT.UseVisualStyleBackColor = True
        '
        'vna_rtb
        '
        Me.vna_rtb.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.vna_rtb.Location = New System.Drawing.Point(3, 545)
        Me.vna_rtb.Name = "vna_rtb"
        Me.vna_rtb.Size = New System.Drawing.Size(1507, 191)
        Me.vna_rtb.TabIndex = 32
        Me.vna_rtb.Text = ""
        '
        'TabPage2
        '
        Me.TabPage2.BackColor = System.Drawing.Color.White
        Me.TabPage2.Controls.Add(Me.TableLayoutPanel1)
        Me.TabPage2.Location = New System.Drawing.Point(4, 22)
        Me.TabPage2.Name = "TabPage2"
        Me.TabPage2.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage2.Size = New System.Drawing.Size(1513, 739)
        Me.TabPage2.TabIndex = 1
        Me.TabPage2.Text = "Power Supply"
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.ColumnCount = 2
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.TableLayoutPanel1.Controls.Add(Me.TableLayoutPanel7, 1, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.TableLayoutPanel4, 0, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.TableLayoutPanel3, 1, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.source_meter_rtb, 0, 2)
        Me.TableLayoutPanel1.Controls.Add(Me.TableLayoutPanel2, 0, 1)
        Me.TableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(3, 3)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 3
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.022388!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 91.97762!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 196.0!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(1507, 733)
        Me.TableLayoutPanel1.TabIndex = 0
        '
        'TableLayoutPanel7
        '
        Me.TableLayoutPanel7.ColumnCount = 3
        Me.TableLayoutPanel7.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 62.13152!))
        Me.TableLayoutPanel7.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 28.34225!))
        Me.TableLayoutPanel7.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 9.625669!))
        Me.TableLayoutPanel7.Controls.Add(Me.ps_unit_picbtn, 2, 0)
        Me.TableLayoutPanel7.Controls.Add(Me.ps_unit_address_txtbox, 1, 0)
        Me.TableLayoutPanel7.Controls.Add(Me.Label19, 0, 0)
        Me.TableLayoutPanel7.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel7.Location = New System.Drawing.Point(756, 3)
        Me.TableLayoutPanel7.Name = "TableLayoutPanel7"
        Me.TableLayoutPanel7.RowCount = 1
        Me.TableLayoutPanel7.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel7.Size = New System.Drawing.Size(748, 37)
        Me.TableLayoutPanel7.TabIndex = 35
        '
        'ps_unit_picbtn
        '
        Me.ps_unit_picbtn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.ps_unit_picbtn.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ps_unit_picbtn.Location = New System.Drawing.Point(678, 3)
        Me.ps_unit_picbtn.Name = "ps_unit_picbtn"
        Me.ps_unit_picbtn.Size = New System.Drawing.Size(67, 31)
        Me.ps_unit_picbtn.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.ps_unit_picbtn.TabIndex = 7
        Me.ps_unit_picbtn.TabStop = False
        '
        'ps_unit_address_txtbox
        '
        Me.ps_unit_address_txtbox.BackColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.ps_unit_address_txtbox.BorderColor = System.Drawing.Color.Lime
        Me.ps_unit_address_txtbox.BorderFocusColor = System.Drawing.Color.Lime
        Me.ps_unit_address_txtbox.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.ps_unit_address_txtbox.Dock = System.Windows.Forms.DockStyle.Top
        Me.ps_unit_address_txtbox.Font = New System.Drawing.Font("Segoe UI", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ps_unit_address_txtbox.ForeColor = System.Drawing.Color.Lime
        Me.ps_unit_address_txtbox.Location = New System.Drawing.Point(467, 3)
        Me.ps_unit_address_txtbox.MinimumSize = New System.Drawing.Size(0, 23)
        Me.ps_unit_address_txtbox.Multiline = True
        Me.ps_unit_address_txtbox.Name = "ps_unit_address_txtbox"
        Me.ps_unit_address_txtbox.NumberMode = False
        Me.ps_unit_address_txtbox.PlaceHolderText = ""
        Me.ps_unit_address_txtbox.Size = New System.Drawing.Size(205, 31)
        Me.ps_unit_address_txtbox.TabIndex = 5
        Me.ps_unit_address_txtbox.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label19
        '
        Me.Label19.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Label19.Font = New System.Drawing.Font("Segoe UI", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label19.ForeColor = System.Drawing.Color.Lime
        Me.Label19.Location = New System.Drawing.Point(3, 0)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(458, 37)
        Me.Label19.TabIndex = 1
        Me.Label19.Text = "Power Supply UNIT"
        Me.Label19.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'TableLayoutPanel4
        '
        Me.TableLayoutPanel4.ColumnCount = 3
        Me.TableLayoutPanel4.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 62.93396!))
        Me.TableLayoutPanel4.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 26.55928!))
        Me.TableLayoutPanel4.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 10.50676!))
        Me.TableLayoutPanel4.Controls.Add(Me.source_meter_picbtn, 2, 0)
        Me.TableLayoutPanel4.Controls.Add(Me.Label17, 0, 0)
        Me.TableLayoutPanel4.Controls.Add(Me.source_meter_address_txtbox, 1, 0)
        Me.TableLayoutPanel4.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel4.Location = New System.Drawing.Point(0, 0)
        Me.TableLayoutPanel4.Margin = New System.Windows.Forms.Padding(0)
        Me.TableLayoutPanel4.Name = "TableLayoutPanel4"
        Me.TableLayoutPanel4.RowCount = 1
        Me.TableLayoutPanel4.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel4.Size = New System.Drawing.Size(753, 43)
        Me.TableLayoutPanel4.TabIndex = 34
        '
        'source_meter_picbtn
        '
        Me.source_meter_picbtn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.source_meter_picbtn.Dock = System.Windows.Forms.DockStyle.Fill
        Me.source_meter_picbtn.Image = Global.RF_TEST.My.Resources.Resources.disconnect_plug
        Me.source_meter_picbtn.Location = New System.Drawing.Point(675, 3)
        Me.source_meter_picbtn.Name = "source_meter_picbtn"
        Me.source_meter_picbtn.Size = New System.Drawing.Size(75, 37)
        Me.source_meter_picbtn.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.source_meter_picbtn.TabIndex = 7
        Me.source_meter_picbtn.TabStop = False
        '
        'Label17
        '
        Me.Label17.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Label17.Font = New System.Drawing.Font("Segoe UI", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label17.ForeColor = System.Drawing.Color.Lime
        Me.Label17.Location = New System.Drawing.Point(3, 0)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(467, 43)
        Me.Label17.TabIndex = 0
        Me.Label17.Text = "Source Meter 2612B Address"
        Me.Label17.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'source_meter_address_txtbox
        '
        Me.source_meter_address_txtbox.BackColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.source_meter_address_txtbox.BorderColor = System.Drawing.Color.Lime
        Me.source_meter_address_txtbox.BorderFocusColor = System.Drawing.Color.Lime
        Me.source_meter_address_txtbox.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.source_meter_address_txtbox.Dock = System.Windows.Forms.DockStyle.Top
        Me.source_meter_address_txtbox.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.source_meter_address_txtbox.ForeColor = System.Drawing.Color.Lime
        Me.source_meter_address_txtbox.Location = New System.Drawing.Point(476, 3)
        Me.source_meter_address_txtbox.MinimumSize = New System.Drawing.Size(0, 23)
        Me.source_meter_address_txtbox.Multiline = True
        Me.source_meter_address_txtbox.Name = "source_meter_address_txtbox"
        Me.source_meter_address_txtbox.NumberMode = False
        Me.source_meter_address_txtbox.PlaceHolderText = ""
        Me.source_meter_address_txtbox.Size = New System.Drawing.Size(193, 37)
        Me.source_meter_address_txtbox.TabIndex = 4
        Me.source_meter_address_txtbox.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.source_meter_address_txtbox.WordWrap = False
        '
        'TableLayoutPanel3
        '
        Me.TableLayoutPanel3.ColumnCount = 1
        Me.TableLayoutPanel3.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel3.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel3.Controls.Add(Me.FlowLayoutPanel1, 0, 2)
        Me.TableLayoutPanel3.Controls.Add(Me.GroupBox2, 0, 1)
        Me.TableLayoutPanel3.Controls.Add(Me.GroupBox1, 0, 0)
        Me.TableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel3.Location = New System.Drawing.Point(756, 46)
        Me.TableLayoutPanel3.Name = "TableLayoutPanel3"
        Me.TableLayoutPanel3.RowCount = 3
        Me.TableLayoutPanel3.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel3.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel3.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 99.0!))
        Me.TableLayoutPanel3.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.TableLayoutPanel3.Size = New System.Drawing.Size(748, 487)
        Me.TableLayoutPanel3.TabIndex = 33
        '
        'FlowLayoutPanel1
        '
        Me.FlowLayoutPanel1.Controls.Add(Me.ps_Unit_output_bt)
        Me.FlowLayoutPanel1.Controls.Add(Me.get_ps_unit_status_bt)
        Me.FlowLayoutPanel1.Controls.Add(Me.verify_socket_bt)
        Me.FlowLayoutPanel1.Controls.Add(Me.ps_bias_pa_bt)
        Me.FlowLayoutPanel1.Controls.Add(Me.ps_de_bias_pa_bt)
        Me.FlowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.FlowLayoutPanel1.Location = New System.Drawing.Point(3, 391)
        Me.FlowLayoutPanel1.Name = "FlowLayoutPanel1"
        Me.FlowLayoutPanel1.Size = New System.Drawing.Size(742, 93)
        Me.FlowLayoutPanel1.TabIndex = 4
        Me.FlowLayoutPanel1.WrapContents = False
        '
        'ps_Unit_output_bt
        '
        Me.ps_Unit_output_bt.BackColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.ps_Unit_output_bt.FlatAppearance.BorderColor = System.Drawing.Color.Lime
        Me.ps_Unit_output_bt.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.ps_Unit_output_bt.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ps_Unit_output_bt.ForeColor = System.Drawing.Color.Lime
        Me.ps_Unit_output_bt.Location = New System.Drawing.Point(3, 3)
        Me.ps_Unit_output_bt.Name = "ps_Unit_output_bt"
        Me.ps_Unit_output_bt.Size = New System.Drawing.Size(94, 54)
        Me.ps_Unit_output_bt.TabIndex = 17
        Me.ps_Unit_output_bt.Text = "Turn ON"
        Me.ps_Unit_output_bt.UseVisualStyleBackColor = False
        '
        'get_ps_unit_status_bt
        '
        Me.get_ps_unit_status_bt.BackColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.get_ps_unit_status_bt.FlatAppearance.BorderColor = System.Drawing.Color.Lime
        Me.get_ps_unit_status_bt.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.get_ps_unit_status_bt.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.get_ps_unit_status_bt.ForeColor = System.Drawing.Color.Lime
        Me.get_ps_unit_status_bt.Location = New System.Drawing.Point(103, 3)
        Me.get_ps_unit_status_bt.Name = "get_ps_unit_status_bt"
        Me.get_ps_unit_status_bt.Size = New System.Drawing.Size(94, 54)
        Me.get_ps_unit_status_bt.TabIndex = 18
        Me.get_ps_unit_status_bt.Text = "Get Status"
        Me.get_ps_unit_status_bt.UseVisualStyleBackColor = False
        '
        'verify_socket_bt
        '
        Me.verify_socket_bt.BackColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.verify_socket_bt.FlatAppearance.BorderColor = System.Drawing.Color.Lime
        Me.verify_socket_bt.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.verify_socket_bt.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.verify_socket_bt.ForeColor = System.Drawing.Color.Lime
        Me.verify_socket_bt.Location = New System.Drawing.Point(203, 3)
        Me.verify_socket_bt.Name = "verify_socket_bt"
        Me.verify_socket_bt.Size = New System.Drawing.Size(94, 54)
        Me.verify_socket_bt.TabIndex = 19
        Me.verify_socket_bt.Text = "Verify Form"
        Me.verify_socket_bt.UseVisualStyleBackColor = False
        '
        'ps_bias_pa_bt
        '
        Me.ps_bias_pa_bt.BackColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.ps_bias_pa_bt.FlatAppearance.BorderColor = System.Drawing.Color.Lime
        Me.ps_bias_pa_bt.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.ps_bias_pa_bt.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ps_bias_pa_bt.ForeColor = System.Drawing.Color.Lime
        Me.ps_bias_pa_bt.Location = New System.Drawing.Point(303, 3)
        Me.ps_bias_pa_bt.Name = "ps_bias_pa_bt"
        Me.ps_bias_pa_bt.Size = New System.Drawing.Size(94, 54)
        Me.ps_bias_pa_bt.TabIndex = 20
        Me.ps_bias_pa_bt.Text = "BIAS PA"
        Me.ps_bias_pa_bt.UseVisualStyleBackColor = False
        '
        'ps_de_bias_pa_bt
        '
        Me.ps_de_bias_pa_bt.BackColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.ps_de_bias_pa_bt.FlatAppearance.BorderColor = System.Drawing.Color.Lime
        Me.ps_de_bias_pa_bt.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.ps_de_bias_pa_bt.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ps_de_bias_pa_bt.ForeColor = System.Drawing.Color.Lime
        Me.ps_de_bias_pa_bt.Location = New System.Drawing.Point(403, 3)
        Me.ps_de_bias_pa_bt.Name = "ps_de_bias_pa_bt"
        Me.ps_de_bias_pa_bt.Size = New System.Drawing.Size(94, 54)
        Me.ps_de_bias_pa_bt.TabIndex = 21
        Me.ps_de_bias_pa_bt.Text = "DE BIAS PA"
        Me.ps_de_bias_pa_bt.UseVisualStyleBackColor = False
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.get_VI_ChB_bt)
        Me.GroupBox2.Controls.Add(Me.ps_unit_B_set_bt)
        Me.GroupBox2.Controls.Add(Me.Button6)
        Me.GroupBox2.Controls.Add(Me.Button10)
        Me.GroupBox2.Controls.Add(Me.MComboBox3)
        Me.GroupBox2.Controls.Add(Me.ps_Unit_chB_current_unit_cb)
        Me.GroupBox2.Controls.Add(Me.Label24)
        Me.GroupBox2.Controls.Add(Me.Unit_chB_Limit_CUR_txt)
        Me.GroupBox2.Controls.Add(Me.Label25)
        Me.GroupBox2.Controls.Add(Me.Unit_chB_CUR_txt)
        Me.GroupBox2.Controls.Add(Me.Label26)
        Me.GroupBox2.Controls.Add(Me.Unit_chB_Limit_VOLT_txt)
        Me.GroupBox2.Controls.Add(Me.Label27)
        Me.GroupBox2.Controls.Add(Me.Unit_chB_VOLT_txt)
        Me.GroupBox2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.GroupBox2.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox2.ForeColor = System.Drawing.Color.Lime
        Me.GroupBox2.Location = New System.Drawing.Point(3, 197)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(742, 188)
        Me.GroupBox2.TabIndex = 3
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Channel B"
        '
        'get_VI_ChB_bt
        '
        Me.get_VI_ChB_bt.BackColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.get_VI_ChB_bt.FlatAppearance.BorderColor = System.Drawing.Color.Lime
        Me.get_VI_ChB_bt.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.get_VI_ChB_bt.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.get_VI_ChB_bt.ForeColor = System.Drawing.Color.Lime
        Me.get_VI_ChB_bt.Location = New System.Drawing.Point(263, 41)
        Me.get_VI_ChB_bt.Name = "get_VI_ChB_bt"
        Me.get_VI_ChB_bt.Size = New System.Drawing.Size(60, 36)
        Me.get_VI_ChB_bt.TabIndex = 22
        Me.get_VI_ChB_bt.Text = "Get VI"
        Me.get_VI_ChB_bt.UseVisualStyleBackColor = False
        '
        'ps_unit_B_set_bt
        '
        Me.ps_unit_B_set_bt.BackColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.ps_unit_B_set_bt.FlatAppearance.BorderColor = System.Drawing.Color.Lime
        Me.ps_unit_B_set_bt.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.ps_unit_B_set_bt.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ps_unit_B_set_bt.ForeColor = System.Drawing.Color.Lime
        Me.ps_unit_B_set_bt.Location = New System.Drawing.Point(153, 138)
        Me.ps_unit_B_set_bt.Name = "ps_unit_B_set_bt"
        Me.ps_unit_B_set_bt.Size = New System.Drawing.Size(100, 31)
        Me.ps_unit_B_set_bt.TabIndex = 21
        Me.ps_unit_B_set_bt.Text = "SET"
        Me.ps_unit_B_set_bt.UseVisualStyleBackColor = False
        '
        'Button6
        '
        Me.Button6.BackColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.Button6.FlatAppearance.BorderColor = System.Drawing.Color.Lime
        Me.Button6.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button6.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button6.ForeColor = System.Drawing.Color.Lime
        Me.Button6.Location = New System.Drawing.Point(402, 101)
        Me.Button6.Name = "Button6"
        Me.Button6.Size = New System.Drawing.Size(106, 33)
        Me.Button6.TabIndex = 19
        Me.Button6.Text = "Show Limit A"
        Me.Button6.UseVisualStyleBackColor = False
        '
        'Button10
        '
        Me.Button10.BackColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.Button10.FlatAppearance.BorderColor = System.Drawing.Color.Lime
        Me.Button10.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button10.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button10.ForeColor = System.Drawing.Color.Lime
        Me.Button10.Location = New System.Drawing.Point(402, 44)
        Me.Button10.Name = "Button10"
        Me.Button10.Size = New System.Drawing.Size(106, 31)
        Me.Button10.TabIndex = 18
        Me.Button10.Text = "Measure Mode"
        Me.Button10.UseVisualStyleBackColor = False
        '
        'MComboBox3
        '
        Me.MComboBox3.ArrowColor = System.Drawing.Color.Lime
        Me.MComboBox3.BackColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.MComboBox3.BorderColor = System.Drawing.Color.Lime
        Me.MComboBox3.BorderFocusColor = System.Drawing.Color.Lime
        Me.MComboBox3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.MComboBox3.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.MComboBox3.Font = New System.Drawing.Font("Segoe UI", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.MComboBox3.ForeColor = System.Drawing.Color.Lime
        Me.MComboBox3.FormattingEnabled = True
        Me.MComboBox3.Items.AddRange(New Object() {"A", "mA", "uA"})
        Me.MComboBox3.Location = New System.Drawing.Point(337, 44)
        Me.MComboBox3.Name = "MComboBox3"
        Me.MComboBox3.Size = New System.Drawing.Size(59, 33)
        Me.MComboBox3.TabIndex = 17
        '
        'ps_Unit_chB_current_unit_cb
        '
        Me.ps_Unit_chB_current_unit_cb.ArrowColor = System.Drawing.Color.Lime
        Me.ps_Unit_chB_current_unit_cb.BackColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.ps_Unit_chB_current_unit_cb.BorderColor = System.Drawing.Color.Lime
        Me.ps_Unit_chB_current_unit_cb.BorderFocusColor = System.Drawing.Color.Lime
        Me.ps_Unit_chB_current_unit_cb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ps_Unit_chB_current_unit_cb.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.ps_Unit_chB_current_unit_cb.Font = New System.Drawing.Font("Segoe UI", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ps_Unit_chB_current_unit_cb.ForeColor = System.Drawing.Color.Lime
        Me.ps_Unit_chB_current_unit_cb.FormattingEnabled = True
        Me.ps_Unit_chB_current_unit_cb.Items.AddRange(New Object() {"A", "mA", "uA"})
        Me.ps_Unit_chB_current_unit_cb.Location = New System.Drawing.Point(20, 138)
        Me.ps_Unit_chB_current_unit_cb.Name = "ps_Unit_chB_current_unit_cb"
        Me.ps_Unit_chB_current_unit_cb.Size = New System.Drawing.Size(50, 33)
        Me.ps_Unit_chB_current_unit_cb.TabIndex = 14
        '
        'Label24
        '
        Me.Label24.AutoSize = True
        Me.Label24.Location = New System.Drawing.Point(150, 79)
        Me.Label24.Name = "Label24"
        Me.Label24.Size = New System.Drawing.Size(82, 17)
        Me.Label24.TabIndex = 12
        Me.Label24.Text = "Limit Current"
        '
        'Unit_chB_Limit_CUR_txt
        '
        Me.Unit_chB_Limit_CUR_txt.BackColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.Unit_chB_Limit_CUR_txt.BorderColor = System.Drawing.Color.Lime
        Me.Unit_chB_Limit_CUR_txt.BorderFocusColor = System.Drawing.Color.Lime
        Me.Unit_chB_Limit_CUR_txt.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.Unit_chB_Limit_CUR_txt.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Unit_chB_Limit_CUR_txt.ForeColor = System.Drawing.Color.Lime
        Me.Unit_chB_Limit_CUR_txt.Location = New System.Drawing.Point(153, 101)
        Me.Unit_chB_Limit_CUR_txt.MinimumSize = New System.Drawing.Size(0, 23)
        Me.Unit_chB_Limit_CUR_txt.Multiline = True
        Me.Unit_chB_Limit_CUR_txt.Name = "Unit_chB_Limit_CUR_txt"
        Me.Unit_chB_Limit_CUR_txt.NumberMode = False
        Me.Unit_chB_Limit_CUR_txt.PlaceHolderText = ""
        Me.Unit_chB_Limit_CUR_txt.Size = New System.Drawing.Size(100, 31)
        Me.Unit_chB_Limit_CUR_txt.TabIndex = 11
        Me.Unit_chB_Limit_CUR_txt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label25
        '
        Me.Label25.AutoSize = True
        Me.Label25.Location = New System.Drawing.Point(17, 79)
        Me.Label25.Name = "Label25"
        Me.Label25.Size = New System.Drawing.Size(51, 17)
        Me.Label25.TabIndex = 10
        Me.Label25.Text = "Current"
        '
        'Unit_chB_CUR_txt
        '
        Me.Unit_chB_CUR_txt.BackColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.Unit_chB_CUR_txt.BorderColor = System.Drawing.Color.Lime
        Me.Unit_chB_CUR_txt.BorderFocusColor = System.Drawing.Color.Lime
        Me.Unit_chB_CUR_txt.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.Unit_chB_CUR_txt.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Unit_chB_CUR_txt.ForeColor = System.Drawing.Color.Lime
        Me.Unit_chB_CUR_txt.Location = New System.Drawing.Point(20, 101)
        Me.Unit_chB_CUR_txt.MinimumSize = New System.Drawing.Size(0, 23)
        Me.Unit_chB_CUR_txt.Multiline = True
        Me.Unit_chB_CUR_txt.Name = "Unit_chB_CUR_txt"
        Me.Unit_chB_CUR_txt.NumberMode = False
        Me.Unit_chB_CUR_txt.PlaceHolderText = ""
        Me.Unit_chB_CUR_txt.Size = New System.Drawing.Size(100, 31)
        Me.Unit_chB_CUR_txt.TabIndex = 9
        Me.Unit_chB_CUR_txt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label26
        '
        Me.Label26.AutoSize = True
        Me.Label26.Location = New System.Drawing.Point(150, 21)
        Me.Label26.Name = "Label26"
        Me.Label26.Size = New System.Drawing.Size(61, 17)
        Me.Label26.TabIndex = 8
        Me.Label26.Text = "Limit Volt"
        '
        'Unit_chB_Limit_VOLT_txt
        '
        Me.Unit_chB_Limit_VOLT_txt.BackColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.Unit_chB_Limit_VOLT_txt.BorderColor = System.Drawing.Color.Lime
        Me.Unit_chB_Limit_VOLT_txt.BorderFocusColor = System.Drawing.Color.Lime
        Me.Unit_chB_Limit_VOLT_txt.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.Unit_chB_Limit_VOLT_txt.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Unit_chB_Limit_VOLT_txt.ForeColor = System.Drawing.Color.Lime
        Me.Unit_chB_Limit_VOLT_txt.Location = New System.Drawing.Point(153, 44)
        Me.Unit_chB_Limit_VOLT_txt.MinimumSize = New System.Drawing.Size(0, 23)
        Me.Unit_chB_Limit_VOLT_txt.Multiline = True
        Me.Unit_chB_Limit_VOLT_txt.Name = "Unit_chB_Limit_VOLT_txt"
        Me.Unit_chB_Limit_VOLT_txt.NumberMode = False
        Me.Unit_chB_Limit_VOLT_txt.PlaceHolderText = ""
        Me.Unit_chB_Limit_VOLT_txt.Size = New System.Drawing.Size(100, 31)
        Me.Unit_chB_Limit_VOLT_txt.TabIndex = 7
        Me.Unit_chB_Limit_VOLT_txt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label27
        '
        Me.Label27.AutoSize = True
        Me.Label27.Location = New System.Drawing.Point(17, 21)
        Me.Label27.Name = "Label27"
        Me.Label27.Size = New System.Drawing.Size(30, 17)
        Me.Label27.TabIndex = 6
        Me.Label27.Text = "Volt"
        '
        'Unit_chB_VOLT_txt
        '
        Me.Unit_chB_VOLT_txt.BackColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.Unit_chB_VOLT_txt.BorderColor = System.Drawing.Color.Lime
        Me.Unit_chB_VOLT_txt.BorderFocusColor = System.Drawing.Color.Lime
        Me.Unit_chB_VOLT_txt.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.Unit_chB_VOLT_txt.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Unit_chB_VOLT_txt.ForeColor = System.Drawing.Color.Lime
        Me.Unit_chB_VOLT_txt.Location = New System.Drawing.Point(20, 44)
        Me.Unit_chB_VOLT_txt.MinimumSize = New System.Drawing.Size(0, 23)
        Me.Unit_chB_VOLT_txt.Multiline = True
        Me.Unit_chB_VOLT_txt.Name = "Unit_chB_VOLT_txt"
        Me.Unit_chB_VOLT_txt.NumberMode = False
        Me.Unit_chB_VOLT_txt.PlaceHolderText = "Volt"
        Me.Unit_chB_VOLT_txt.Size = New System.Drawing.Size(100, 31)
        Me.Unit_chB_VOLT_txt.TabIndex = 5
        Me.Unit_chB_VOLT_txt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.get_VI_ChA_bt)
        Me.GroupBox1.Controls.Add(Me.ps_unit_A_set_bt)
        Me.GroupBox1.Controls.Add(Me.Button7)
        Me.GroupBox1.Controls.Add(Me.Button9)
        Me.GroupBox1.Controls.Add(Me.MComboBox1)
        Me.GroupBox1.Controls.Add(Me.ps_Unit_chA_current_unit_cb)
        Me.GroupBox1.Controls.Add(Me.Label20)
        Me.GroupBox1.Controls.Add(Me.Unit_chA_Limit_CUR_txt)
        Me.GroupBox1.Controls.Add(Me.Label21)
        Me.GroupBox1.Controls.Add(Me.Unit_chA_CUR_txt)
        Me.GroupBox1.Controls.Add(Me.Label22)
        Me.GroupBox1.Controls.Add(Me.Unit_chA_Limit_Volt_txt)
        Me.GroupBox1.Controls.Add(Me.Label23)
        Me.GroupBox1.Controls.Add(Me.Unit_chA_Volt_txt)
        Me.GroupBox1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.GroupBox1.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.ForeColor = System.Drawing.Color.Lime
        Me.GroupBox1.Location = New System.Drawing.Point(3, 3)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(742, 188)
        Me.GroupBox1.TabIndex = 2
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Channel A"
        '
        'get_VI_ChA_bt
        '
        Me.get_VI_ChA_bt.BackColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.get_VI_ChA_bt.FlatAppearance.BorderColor = System.Drawing.Color.Lime
        Me.get_VI_ChA_bt.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.get_VI_ChA_bt.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.get_VI_ChA_bt.ForeColor = System.Drawing.Color.Lime
        Me.get_VI_ChA_bt.Location = New System.Drawing.Point(263, 41)
        Me.get_VI_ChA_bt.Name = "get_VI_ChA_bt"
        Me.get_VI_ChA_bt.Size = New System.Drawing.Size(60, 36)
        Me.get_VI_ChA_bt.TabIndex = 21
        Me.get_VI_ChA_bt.Text = "Get VI"
        Me.get_VI_ChA_bt.UseVisualStyleBackColor = False
        '
        'ps_unit_A_set_bt
        '
        Me.ps_unit_A_set_bt.BackColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.ps_unit_A_set_bt.FlatAppearance.BorderColor = System.Drawing.Color.Lime
        Me.ps_unit_A_set_bt.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.ps_unit_A_set_bt.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ps_unit_A_set_bt.ForeColor = System.Drawing.Color.Lime
        Me.ps_unit_A_set_bt.Location = New System.Drawing.Point(153, 138)
        Me.ps_unit_A_set_bt.Name = "ps_unit_A_set_bt"
        Me.ps_unit_A_set_bt.Size = New System.Drawing.Size(100, 31)
        Me.ps_unit_A_set_bt.TabIndex = 20
        Me.ps_unit_A_set_bt.Text = "SET"
        Me.ps_unit_A_set_bt.UseVisualStyleBackColor = False
        '
        'Button7
        '
        Me.Button7.BackColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.Button7.FlatAppearance.BorderColor = System.Drawing.Color.Lime
        Me.Button7.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button7.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button7.ForeColor = System.Drawing.Color.Lime
        Me.Button7.Location = New System.Drawing.Point(402, 101)
        Me.Button7.Name = "Button7"
        Me.Button7.Size = New System.Drawing.Size(106, 33)
        Me.Button7.TabIndex = 19
        Me.Button7.Text = "Show Limit A"
        Me.Button7.UseVisualStyleBackColor = False
        '
        'Button9
        '
        Me.Button9.BackColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.Button9.FlatAppearance.BorderColor = System.Drawing.Color.Lime
        Me.Button9.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button9.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button9.ForeColor = System.Drawing.Color.Lime
        Me.Button9.Location = New System.Drawing.Point(402, 44)
        Me.Button9.Name = "Button9"
        Me.Button9.Size = New System.Drawing.Size(106, 31)
        Me.Button9.TabIndex = 18
        Me.Button9.Text = "Measure Mode"
        Me.Button9.UseVisualStyleBackColor = False
        '
        'MComboBox1
        '
        Me.MComboBox1.ArrowColor = System.Drawing.Color.Lime
        Me.MComboBox1.BackColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.MComboBox1.BorderColor = System.Drawing.Color.Lime
        Me.MComboBox1.BorderFocusColor = System.Drawing.Color.Lime
        Me.MComboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.MComboBox1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.MComboBox1.Font = New System.Drawing.Font("Segoe UI", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.MComboBox1.ForeColor = System.Drawing.Color.Lime
        Me.MComboBox1.FormattingEnabled = True
        Me.MComboBox1.Items.AddRange(New Object() {"A", "mA", "uA"})
        Me.MComboBox1.Location = New System.Drawing.Point(337, 44)
        Me.MComboBox1.Name = "MComboBox1"
        Me.MComboBox1.Size = New System.Drawing.Size(59, 33)
        Me.MComboBox1.TabIndex = 17
        '
        'ps_Unit_chA_current_unit_cb
        '
        Me.ps_Unit_chA_current_unit_cb.ArrowColor = System.Drawing.Color.Lime
        Me.ps_Unit_chA_current_unit_cb.BackColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.ps_Unit_chA_current_unit_cb.BorderColor = System.Drawing.Color.Lime
        Me.ps_Unit_chA_current_unit_cb.BorderFocusColor = System.Drawing.Color.Lime
        Me.ps_Unit_chA_current_unit_cb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ps_Unit_chA_current_unit_cb.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.ps_Unit_chA_current_unit_cb.Font = New System.Drawing.Font("Segoe UI", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ps_Unit_chA_current_unit_cb.ForeColor = System.Drawing.Color.Lime
        Me.ps_Unit_chA_current_unit_cb.FormattingEnabled = True
        Me.ps_Unit_chA_current_unit_cb.Items.AddRange(New Object() {"A", "mA", "uA"})
        Me.ps_Unit_chA_current_unit_cb.Location = New System.Drawing.Point(20, 138)
        Me.ps_Unit_chA_current_unit_cb.Name = "ps_Unit_chA_current_unit_cb"
        Me.ps_Unit_chA_current_unit_cb.Size = New System.Drawing.Size(50, 33)
        Me.ps_Unit_chA_current_unit_cb.TabIndex = 14
        '
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.Location = New System.Drawing.Point(150, 79)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(82, 17)
        Me.Label20.TabIndex = 12
        Me.Label20.Text = "Limit Current"
        '
        'Unit_chA_Limit_CUR_txt
        '
        Me.Unit_chA_Limit_CUR_txt.BackColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.Unit_chA_Limit_CUR_txt.BorderColor = System.Drawing.Color.Lime
        Me.Unit_chA_Limit_CUR_txt.BorderFocusColor = System.Drawing.Color.Lime
        Me.Unit_chA_Limit_CUR_txt.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.Unit_chA_Limit_CUR_txt.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Unit_chA_Limit_CUR_txt.ForeColor = System.Drawing.Color.Lime
        Me.Unit_chA_Limit_CUR_txt.Location = New System.Drawing.Point(153, 101)
        Me.Unit_chA_Limit_CUR_txt.MinimumSize = New System.Drawing.Size(0, 23)
        Me.Unit_chA_Limit_CUR_txt.Multiline = True
        Me.Unit_chA_Limit_CUR_txt.Name = "Unit_chA_Limit_CUR_txt"
        Me.Unit_chA_Limit_CUR_txt.NumberMode = False
        Me.Unit_chA_Limit_CUR_txt.PlaceHolderText = ""
        Me.Unit_chA_Limit_CUR_txt.Size = New System.Drawing.Size(100, 31)
        Me.Unit_chA_Limit_CUR_txt.TabIndex = 11
        Me.Unit_chA_Limit_CUR_txt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label21
        '
        Me.Label21.AutoSize = True
        Me.Label21.Location = New System.Drawing.Point(17, 79)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(51, 17)
        Me.Label21.TabIndex = 10
        Me.Label21.Text = "Current"
        '
        'Unit_chA_CUR_txt
        '
        Me.Unit_chA_CUR_txt.BackColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.Unit_chA_CUR_txt.BorderColor = System.Drawing.Color.Lime
        Me.Unit_chA_CUR_txt.BorderFocusColor = System.Drawing.Color.Lime
        Me.Unit_chA_CUR_txt.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.Unit_chA_CUR_txt.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Unit_chA_CUR_txt.ForeColor = System.Drawing.Color.Lime
        Me.Unit_chA_CUR_txt.Location = New System.Drawing.Point(20, 101)
        Me.Unit_chA_CUR_txt.MinimumSize = New System.Drawing.Size(0, 23)
        Me.Unit_chA_CUR_txt.Multiline = True
        Me.Unit_chA_CUR_txt.Name = "Unit_chA_CUR_txt"
        Me.Unit_chA_CUR_txt.NumberMode = False
        Me.Unit_chA_CUR_txt.PlaceHolderText = ""
        Me.Unit_chA_CUR_txt.Size = New System.Drawing.Size(100, 31)
        Me.Unit_chA_CUR_txt.TabIndex = 9
        Me.Unit_chA_CUR_txt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label22
        '
        Me.Label22.AutoSize = True
        Me.Label22.Location = New System.Drawing.Point(150, 21)
        Me.Label22.Name = "Label22"
        Me.Label22.Size = New System.Drawing.Size(61, 17)
        Me.Label22.TabIndex = 8
        Me.Label22.Text = "Limit Volt"
        '
        'Unit_chA_Limit_Volt_txt
        '
        Me.Unit_chA_Limit_Volt_txt.BackColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.Unit_chA_Limit_Volt_txt.BorderColor = System.Drawing.Color.Lime
        Me.Unit_chA_Limit_Volt_txt.BorderFocusColor = System.Drawing.Color.Lime
        Me.Unit_chA_Limit_Volt_txt.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.Unit_chA_Limit_Volt_txt.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Unit_chA_Limit_Volt_txt.ForeColor = System.Drawing.Color.Lime
        Me.Unit_chA_Limit_Volt_txt.Location = New System.Drawing.Point(153, 44)
        Me.Unit_chA_Limit_Volt_txt.MinimumSize = New System.Drawing.Size(0, 23)
        Me.Unit_chA_Limit_Volt_txt.Multiline = True
        Me.Unit_chA_Limit_Volt_txt.Name = "Unit_chA_Limit_Volt_txt"
        Me.Unit_chA_Limit_Volt_txt.NumberMode = False
        Me.Unit_chA_Limit_Volt_txt.PlaceHolderText = ""
        Me.Unit_chA_Limit_Volt_txt.Size = New System.Drawing.Size(100, 31)
        Me.Unit_chA_Limit_Volt_txt.TabIndex = 7
        Me.Unit_chA_Limit_Volt_txt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label23
        '
        Me.Label23.AutoSize = True
        Me.Label23.Location = New System.Drawing.Point(17, 21)
        Me.Label23.Name = "Label23"
        Me.Label23.Size = New System.Drawing.Size(30, 17)
        Me.Label23.TabIndex = 6
        Me.Label23.Text = "Volt"
        '
        'Unit_chA_Volt_txt
        '
        Me.Unit_chA_Volt_txt.BackColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.Unit_chA_Volt_txt.BorderColor = System.Drawing.Color.Lime
        Me.Unit_chA_Volt_txt.BorderFocusColor = System.Drawing.Color.Lime
        Me.Unit_chA_Volt_txt.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.Unit_chA_Volt_txt.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Unit_chA_Volt_txt.ForeColor = System.Drawing.Color.Lime
        Me.Unit_chA_Volt_txt.Location = New System.Drawing.Point(20, 44)
        Me.Unit_chA_Volt_txt.MinimumSize = New System.Drawing.Size(0, 23)
        Me.Unit_chA_Volt_txt.Multiline = True
        Me.Unit_chA_Volt_txt.Name = "Unit_chA_Volt_txt"
        Me.Unit_chA_Volt_txt.NumberMode = False
        Me.Unit_chA_Volt_txt.PlaceHolderText = "Volt"
        Me.Unit_chA_Volt_txt.Size = New System.Drawing.Size(100, 31)
        Me.Unit_chA_Volt_txt.TabIndex = 5
        Me.Unit_chA_Volt_txt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'source_meter_rtb
        '
        Me.TableLayoutPanel1.SetColumnSpan(Me.source_meter_rtb, 2)
        Me.source_meter_rtb.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.source_meter_rtb.Location = New System.Drawing.Point(3, 539)
        Me.source_meter_rtb.Name = "source_meter_rtb"
        Me.source_meter_rtb.Size = New System.Drawing.Size(1501, 191)
        Me.source_meter_rtb.TabIndex = 31
        Me.source_meter_rtb.Text = ""
        '
        'TableLayoutPanel2
        '
        Me.TableLayoutPanel2.ColumnCount = 1
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel2.Controls.Add(Me.chB_source_meter_gb, 0, 1)
        Me.TableLayoutPanel2.Controls.Add(Me.chA_source_meter_gb, 0, 0)
        Me.TableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel2.Location = New System.Drawing.Point(3, 46)
        Me.TableLayoutPanel2.Name = "TableLayoutPanel2"
        Me.TableLayoutPanel2.RowCount = 2
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel2.Size = New System.Drawing.Size(747, 487)
        Me.TableLayoutPanel2.TabIndex = 32
        '
        'chB_source_meter_gb
        '
        Me.chB_source_meter_gb.Controls.Add(Me.chB_source_meter_get_VI_btn)
        Me.chB_source_meter_gb.Controls.Add(Me.chB_source_meter_show_limit_btn)
        Me.chB_source_meter_gb.Controls.Add(Me.chB_source_meter_measure_btn)
        Me.chB_source_meter_gb.Controls.Add(Me.chB_source_meter_measure_cb)
        Me.chB_source_meter_gb.Controls.Add(Me.chB_source_meter_output_btn)
        Me.chB_source_meter_gb.Controls.Add(Me.chB_source_meter_set_btn)
        Me.chB_source_meter_gb.Controls.Add(Me.chB_current_unit_cb)
        Me.chB_source_meter_gb.Controls.Add(Me.chB_auto_range_checkbox)
        Me.chB_source_meter_gb.Controls.Add(Me.Label13)
        Me.chB_source_meter_gb.Controls.Add(Me.chB_Limit_Current_txt)
        Me.chB_source_meter_gb.Controls.Add(Me.Label14)
        Me.chB_source_meter_gb.Controls.Add(Me.chB_Current_txt)
        Me.chB_source_meter_gb.Controls.Add(Me.Label15)
        Me.chB_source_meter_gb.Controls.Add(Me.chB_Limit_Volt_txt)
        Me.chB_source_meter_gb.Controls.Add(Me.Label16)
        Me.chB_source_meter_gb.Controls.Add(Me.chB_Volt_txt)
        Me.chB_source_meter_gb.Dock = System.Windows.Forms.DockStyle.Fill
        Me.chB_source_meter_gb.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.chB_source_meter_gb.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chB_source_meter_gb.ForeColor = System.Drawing.Color.Lime
        Me.chB_source_meter_gb.Location = New System.Drawing.Point(3, 246)
        Me.chB_source_meter_gb.Name = "chB_source_meter_gb"
        Me.chB_source_meter_gb.Size = New System.Drawing.Size(741, 238)
        Me.chB_source_meter_gb.TabIndex = 2
        Me.chB_source_meter_gb.TabStop = False
        Me.chB_source_meter_gb.Text = "Channel B"
        '
        'chB_source_meter_get_VI_btn
        '
        Me.chB_source_meter_get_VI_btn.BackColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.chB_source_meter_get_VI_btn.FlatAppearance.BorderColor = System.Drawing.Color.Lime
        Me.chB_source_meter_get_VI_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.chB_source_meter_get_VI_btn.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chB_source_meter_get_VI_btn.ForeColor = System.Drawing.Color.Lime
        Me.chB_source_meter_get_VI_btn.Location = New System.Drawing.Point(290, 165)
        Me.chB_source_meter_get_VI_btn.Name = "chB_source_meter_get_VI_btn"
        Me.chB_source_meter_get_VI_btn.Size = New System.Drawing.Size(106, 69)
        Me.chB_source_meter_get_VI_btn.TabIndex = 20
        Me.chB_source_meter_get_VI_btn.Text = "GET V/I"
        Me.chB_source_meter_get_VI_btn.UseVisualStyleBackColor = False
        '
        'chB_source_meter_show_limit_btn
        '
        Me.chB_source_meter_show_limit_btn.BackColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.chB_source_meter_show_limit_btn.FlatAppearance.BorderColor = System.Drawing.Color.Lime
        Me.chB_source_meter_show_limit_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.chB_source_meter_show_limit_btn.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chB_source_meter_show_limit_btn.ForeColor = System.Drawing.Color.Lime
        Me.chB_source_meter_show_limit_btn.Location = New System.Drawing.Point(402, 101)
        Me.chB_source_meter_show_limit_btn.Name = "chB_source_meter_show_limit_btn"
        Me.chB_source_meter_show_limit_btn.Size = New System.Drawing.Size(106, 33)
        Me.chB_source_meter_show_limit_btn.TabIndex = 19
        Me.chB_source_meter_show_limit_btn.Text = "Show Limit A"
        Me.chB_source_meter_show_limit_btn.UseVisualStyleBackColor = False
        '
        'chB_source_meter_measure_btn
        '
        Me.chB_source_meter_measure_btn.BackColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.chB_source_meter_measure_btn.FlatAppearance.BorderColor = System.Drawing.Color.Lime
        Me.chB_source_meter_measure_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.chB_source_meter_measure_btn.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chB_source_meter_measure_btn.ForeColor = System.Drawing.Color.Lime
        Me.chB_source_meter_measure_btn.Location = New System.Drawing.Point(402, 44)
        Me.chB_source_meter_measure_btn.Name = "chB_source_meter_measure_btn"
        Me.chB_source_meter_measure_btn.Size = New System.Drawing.Size(106, 31)
        Me.chB_source_meter_measure_btn.TabIndex = 18
        Me.chB_source_meter_measure_btn.Text = "Measure Mode"
        Me.chB_source_meter_measure_btn.UseVisualStyleBackColor = False
        '
        'chB_source_meter_measure_cb
        '
        Me.chB_source_meter_measure_cb.ArrowColor = System.Drawing.Color.Lime
        Me.chB_source_meter_measure_cb.BackColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.chB_source_meter_measure_cb.BorderColor = System.Drawing.Color.Lime
        Me.chB_source_meter_measure_cb.BorderFocusColor = System.Drawing.Color.Lime
        Me.chB_source_meter_measure_cb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.chB_source_meter_measure_cb.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.chB_source_meter_measure_cb.Font = New System.Drawing.Font("Segoe UI", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chB_source_meter_measure_cb.ForeColor = System.Drawing.Color.Lime
        Me.chB_source_meter_measure_cb.FormattingEnabled = True
        Me.chB_source_meter_measure_cb.Items.AddRange(New Object() {"A", "mA", "uA"})
        Me.chB_source_meter_measure_cb.Location = New System.Drawing.Point(337, 44)
        Me.chB_source_meter_measure_cb.Name = "chB_source_meter_measure_cb"
        Me.chB_source_meter_measure_cb.Size = New System.Drawing.Size(59, 33)
        Me.chB_source_meter_measure_cb.TabIndex = 17
        '
        'chB_source_meter_output_btn
        '
        Me.chB_source_meter_output_btn.BackColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.chB_source_meter_output_btn.FlatAppearance.BorderColor = System.Drawing.Color.Lime
        Me.chB_source_meter_output_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.chB_source_meter_output_btn.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chB_source_meter_output_btn.ForeColor = System.Drawing.Color.Lime
        Me.chB_source_meter_output_btn.Location = New System.Drawing.Point(153, 165)
        Me.chB_source_meter_output_btn.Name = "chB_source_meter_output_btn"
        Me.chB_source_meter_output_btn.Size = New System.Drawing.Size(122, 69)
        Me.chB_source_meter_output_btn.TabIndex = 16
        Me.chB_source_meter_output_btn.Text = "Turn ON"
        Me.chB_source_meter_output_btn.UseVisualStyleBackColor = False
        '
        'chB_source_meter_set_btn
        '
        Me.chB_source_meter_set_btn.BackColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.chB_source_meter_set_btn.FlatAppearance.BorderColor = System.Drawing.Color.Lime
        Me.chB_source_meter_set_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.chB_source_meter_set_btn.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chB_source_meter_set_btn.ForeColor = System.Drawing.Color.Lime
        Me.chB_source_meter_set_btn.Location = New System.Drawing.Point(18, 165)
        Me.chB_source_meter_set_btn.Name = "chB_source_meter_set_btn"
        Me.chB_source_meter_set_btn.Size = New System.Drawing.Size(122, 69)
        Me.chB_source_meter_set_btn.TabIndex = 15
        Me.chB_source_meter_set_btn.Text = "SET"
        Me.chB_source_meter_set_btn.UseVisualStyleBackColor = False
        '
        'chB_current_unit_cb
        '
        Me.chB_current_unit_cb.ArrowColor = System.Drawing.Color.Lime
        Me.chB_current_unit_cb.BackColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.chB_current_unit_cb.BorderColor = System.Drawing.Color.Lime
        Me.chB_current_unit_cb.BorderFocusColor = System.Drawing.Color.Lime
        Me.chB_current_unit_cb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.chB_current_unit_cb.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.chB_current_unit_cb.Font = New System.Drawing.Font("Segoe UI", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chB_current_unit_cb.ForeColor = System.Drawing.Color.Lime
        Me.chB_current_unit_cb.FormattingEnabled = True
        Me.chB_current_unit_cb.Items.AddRange(New Object() {"A", "mA", "uA"})
        Me.chB_current_unit_cb.Location = New System.Drawing.Point(281, 101)
        Me.chB_current_unit_cb.Name = "chB_current_unit_cb"
        Me.chB_current_unit_cb.Size = New System.Drawing.Size(50, 33)
        Me.chB_current_unit_cb.TabIndex = 14
        '
        'chB_auto_range_checkbox
        '
        Me.chB_auto_range_checkbox.AutoSize = True
        Me.chB_auto_range_checkbox.Checked = True
        Me.chB_auto_range_checkbox.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chB_auto_range_checkbox.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.chB_auto_range_checkbox.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chB_auto_range_checkbox.Location = New System.Drawing.Point(20, 138)
        Me.chB_auto_range_checkbox.Name = "chB_auto_range_checkbox"
        Me.chB_auto_range_checkbox.Size = New System.Drawing.Size(92, 21)
        Me.chB_auto_range_checkbox.TabIndex = 13
        Me.chB_auto_range_checkbox.Text = "Auto Range"
        Me.chB_auto_range_checkbox.UseVisualStyleBackColor = True
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(150, 79)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(82, 17)
        Me.Label13.TabIndex = 12
        Me.Label13.Text = "Limit Current"
        '
        'chB_Limit_Current_txt
        '
        Me.chB_Limit_Current_txt.BackColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.chB_Limit_Current_txt.BorderColor = System.Drawing.Color.Lime
        Me.chB_Limit_Current_txt.BorderFocusColor = System.Drawing.Color.Lime
        Me.chB_Limit_Current_txt.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.chB_Limit_Current_txt.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chB_Limit_Current_txt.ForeColor = System.Drawing.Color.Lime
        Me.chB_Limit_Current_txt.Location = New System.Drawing.Point(153, 101)
        Me.chB_Limit_Current_txt.MinimumSize = New System.Drawing.Size(0, 23)
        Me.chB_Limit_Current_txt.Multiline = True
        Me.chB_Limit_Current_txt.Name = "chB_Limit_Current_txt"
        Me.chB_Limit_Current_txt.NumberMode = False
        Me.chB_Limit_Current_txt.PlaceHolderText = ""
        Me.chB_Limit_Current_txt.Size = New System.Drawing.Size(122, 31)
        Me.chB_Limit_Current_txt.TabIndex = 11
        Me.chB_Limit_Current_txt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Location = New System.Drawing.Point(17, 79)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(51, 17)
        Me.Label14.TabIndex = 10
        Me.Label14.Text = "Current"
        '
        'chB_Current_txt
        '
        Me.chB_Current_txt.BackColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.chB_Current_txt.BorderColor = System.Drawing.Color.Lime
        Me.chB_Current_txt.BorderFocusColor = System.Drawing.Color.Lime
        Me.chB_Current_txt.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.chB_Current_txt.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chB_Current_txt.ForeColor = System.Drawing.Color.Lime
        Me.chB_Current_txt.Location = New System.Drawing.Point(20, 101)
        Me.chB_Current_txt.MinimumSize = New System.Drawing.Size(0, 23)
        Me.chB_Current_txt.Multiline = True
        Me.chB_Current_txt.Name = "chB_Current_txt"
        Me.chB_Current_txt.NumberMode = False
        Me.chB_Current_txt.PlaceHolderText = ""
        Me.chB_Current_txt.Size = New System.Drawing.Size(122, 31)
        Me.chB_Current_txt.TabIndex = 9
        Me.chB_Current_txt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Location = New System.Drawing.Point(150, 21)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(61, 17)
        Me.Label15.TabIndex = 8
        Me.Label15.Text = "Limit Volt"
        '
        'chB_Limit_Volt_txt
        '
        Me.chB_Limit_Volt_txt.BackColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.chB_Limit_Volt_txt.BorderColor = System.Drawing.Color.Lime
        Me.chB_Limit_Volt_txt.BorderFocusColor = System.Drawing.Color.Lime
        Me.chB_Limit_Volt_txt.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.chB_Limit_Volt_txt.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chB_Limit_Volt_txt.ForeColor = System.Drawing.Color.Lime
        Me.chB_Limit_Volt_txt.Location = New System.Drawing.Point(153, 44)
        Me.chB_Limit_Volt_txt.MinimumSize = New System.Drawing.Size(0, 23)
        Me.chB_Limit_Volt_txt.Multiline = True
        Me.chB_Limit_Volt_txt.Name = "chB_Limit_Volt_txt"
        Me.chB_Limit_Volt_txt.NumberMode = False
        Me.chB_Limit_Volt_txt.PlaceHolderText = ""
        Me.chB_Limit_Volt_txt.Size = New System.Drawing.Size(122, 31)
        Me.chB_Limit_Volt_txt.TabIndex = 7
        Me.chB_Limit_Volt_txt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Location = New System.Drawing.Point(17, 21)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(30, 17)
        Me.Label16.TabIndex = 6
        Me.Label16.Text = "Volt"
        '
        'chB_Volt_txt
        '
        Me.chB_Volt_txt.BackColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.chB_Volt_txt.BorderColor = System.Drawing.Color.Lime
        Me.chB_Volt_txt.BorderFocusColor = System.Drawing.Color.Lime
        Me.chB_Volt_txt.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.chB_Volt_txt.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chB_Volt_txt.ForeColor = System.Drawing.Color.Lime
        Me.chB_Volt_txt.Location = New System.Drawing.Point(20, 44)
        Me.chB_Volt_txt.MinimumSize = New System.Drawing.Size(0, 23)
        Me.chB_Volt_txt.Multiline = True
        Me.chB_Volt_txt.Name = "chB_Volt_txt"
        Me.chB_Volt_txt.NumberMode = False
        Me.chB_Volt_txt.PlaceHolderText = ""
        Me.chB_Volt_txt.Size = New System.Drawing.Size(122, 31)
        Me.chB_Volt_txt.TabIndex = 5
        Me.chB_Volt_txt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'chA_source_meter_gb
        '
        Me.chA_source_meter_gb.Controls.Add(Me.chA_source_meter_get_VI_btn)
        Me.chA_source_meter_gb.Controls.Add(Me.chA_source_meter_show_limit_btn)
        Me.chA_source_meter_gb.Controls.Add(Me.chA_source_meter_measure_btn)
        Me.chA_source_meter_gb.Controls.Add(Me.chA_source_meter_measure_cb)
        Me.chA_source_meter_gb.Controls.Add(Me.chA_source_meter_output_btn)
        Me.chA_source_meter_gb.Controls.Add(Me.chA_source_meter_set_btn)
        Me.chA_source_meter_gb.Controls.Add(Me.chA_current_unit_cb)
        Me.chA_source_meter_gb.Controls.Add(Me.chA_auto_range_checkbox)
        Me.chA_source_meter_gb.Controls.Add(Me.Label1)
        Me.chA_source_meter_gb.Controls.Add(Me.chA_Limit_Current_txt)
        Me.chA_source_meter_gb.Controls.Add(Me.Label10)
        Me.chA_source_meter_gb.Controls.Add(Me.chA_Current_txt)
        Me.chA_source_meter_gb.Controls.Add(Me.Label11)
        Me.chA_source_meter_gb.Controls.Add(Me.chA_Limit_Volt_txt)
        Me.chA_source_meter_gb.Controls.Add(Me.Label12)
        Me.chA_source_meter_gb.Controls.Add(Me.chA_Volt_txt)
        Me.chA_source_meter_gb.Dock = System.Windows.Forms.DockStyle.Fill
        Me.chA_source_meter_gb.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.chA_source_meter_gb.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chA_source_meter_gb.ForeColor = System.Drawing.Color.Lime
        Me.chA_source_meter_gb.Location = New System.Drawing.Point(3, 3)
        Me.chA_source_meter_gb.Name = "chA_source_meter_gb"
        Me.chA_source_meter_gb.Size = New System.Drawing.Size(741, 237)
        Me.chA_source_meter_gb.TabIndex = 1
        Me.chA_source_meter_gb.TabStop = False
        Me.chA_source_meter_gb.Text = "Channel A"
        '
        'chA_source_meter_get_VI_btn
        '
        Me.chA_source_meter_get_VI_btn.BackColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.chA_source_meter_get_VI_btn.FlatAppearance.BorderColor = System.Drawing.Color.Lime
        Me.chA_source_meter_get_VI_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.chA_source_meter_get_VI_btn.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chA_source_meter_get_VI_btn.ForeColor = System.Drawing.Color.Lime
        Me.chA_source_meter_get_VI_btn.Location = New System.Drawing.Point(290, 165)
        Me.chA_source_meter_get_VI_btn.Name = "chA_source_meter_get_VI_btn"
        Me.chA_source_meter_get_VI_btn.Size = New System.Drawing.Size(106, 69)
        Me.chA_source_meter_get_VI_btn.TabIndex = 20
        Me.chA_source_meter_get_VI_btn.Text = "GET V/I"
        Me.chA_source_meter_get_VI_btn.UseVisualStyleBackColor = False
        '
        'chA_source_meter_show_limit_btn
        '
        Me.chA_source_meter_show_limit_btn.BackColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.chA_source_meter_show_limit_btn.FlatAppearance.BorderColor = System.Drawing.Color.Lime
        Me.chA_source_meter_show_limit_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.chA_source_meter_show_limit_btn.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chA_source_meter_show_limit_btn.ForeColor = System.Drawing.Color.Lime
        Me.chA_source_meter_show_limit_btn.Location = New System.Drawing.Point(402, 101)
        Me.chA_source_meter_show_limit_btn.Name = "chA_source_meter_show_limit_btn"
        Me.chA_source_meter_show_limit_btn.Size = New System.Drawing.Size(106, 33)
        Me.chA_source_meter_show_limit_btn.TabIndex = 19
        Me.chA_source_meter_show_limit_btn.Text = "Show Limit A"
        Me.chA_source_meter_show_limit_btn.UseVisualStyleBackColor = False
        '
        'chA_source_meter_measure_btn
        '
        Me.chA_source_meter_measure_btn.BackColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.chA_source_meter_measure_btn.FlatAppearance.BorderColor = System.Drawing.Color.Lime
        Me.chA_source_meter_measure_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.chA_source_meter_measure_btn.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chA_source_meter_measure_btn.ForeColor = System.Drawing.Color.Lime
        Me.chA_source_meter_measure_btn.Location = New System.Drawing.Point(402, 44)
        Me.chA_source_meter_measure_btn.Name = "chA_source_meter_measure_btn"
        Me.chA_source_meter_measure_btn.Size = New System.Drawing.Size(106, 31)
        Me.chA_source_meter_measure_btn.TabIndex = 18
        Me.chA_source_meter_measure_btn.Text = "Measure Mode"
        Me.chA_source_meter_measure_btn.UseVisualStyleBackColor = False
        '
        'chA_source_meter_measure_cb
        '
        Me.chA_source_meter_measure_cb.ArrowColor = System.Drawing.Color.Lime
        Me.chA_source_meter_measure_cb.BackColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.chA_source_meter_measure_cb.BorderColor = System.Drawing.Color.Lime
        Me.chA_source_meter_measure_cb.BorderFocusColor = System.Drawing.Color.Lime
        Me.chA_source_meter_measure_cb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.chA_source_meter_measure_cb.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.chA_source_meter_measure_cb.Font = New System.Drawing.Font("Segoe UI", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chA_source_meter_measure_cb.ForeColor = System.Drawing.Color.Lime
        Me.chA_source_meter_measure_cb.FormattingEnabled = True
        Me.chA_source_meter_measure_cb.Items.AddRange(New Object() {"A", "mA", "uA"})
        Me.chA_source_meter_measure_cb.Location = New System.Drawing.Point(337, 44)
        Me.chA_source_meter_measure_cb.Name = "chA_source_meter_measure_cb"
        Me.chA_source_meter_measure_cb.Size = New System.Drawing.Size(59, 33)
        Me.chA_source_meter_measure_cb.TabIndex = 17
        '
        'chA_source_meter_output_btn
        '
        Me.chA_source_meter_output_btn.BackColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.chA_source_meter_output_btn.FlatAppearance.BorderColor = System.Drawing.Color.Lime
        Me.chA_source_meter_output_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.chA_source_meter_output_btn.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chA_source_meter_output_btn.ForeColor = System.Drawing.Color.Lime
        Me.chA_source_meter_output_btn.Location = New System.Drawing.Point(153, 165)
        Me.chA_source_meter_output_btn.Name = "chA_source_meter_output_btn"
        Me.chA_source_meter_output_btn.Size = New System.Drawing.Size(122, 69)
        Me.chA_source_meter_output_btn.TabIndex = 16
        Me.chA_source_meter_output_btn.Text = "Turn ON"
        Me.chA_source_meter_output_btn.UseVisualStyleBackColor = False
        '
        'chA_source_meter_set_btn
        '
        Me.chA_source_meter_set_btn.BackColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.chA_source_meter_set_btn.FlatAppearance.BorderColor = System.Drawing.Color.Lime
        Me.chA_source_meter_set_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.chA_source_meter_set_btn.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chA_source_meter_set_btn.ForeColor = System.Drawing.Color.Lime
        Me.chA_source_meter_set_btn.Location = New System.Drawing.Point(18, 165)
        Me.chA_source_meter_set_btn.Name = "chA_source_meter_set_btn"
        Me.chA_source_meter_set_btn.Size = New System.Drawing.Size(122, 69)
        Me.chA_source_meter_set_btn.TabIndex = 15
        Me.chA_source_meter_set_btn.Text = "SET"
        Me.chA_source_meter_set_btn.UseVisualStyleBackColor = False
        '
        'chA_current_unit_cb
        '
        Me.chA_current_unit_cb.ArrowColor = System.Drawing.Color.Lime
        Me.chA_current_unit_cb.BackColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.chA_current_unit_cb.BorderColor = System.Drawing.Color.Lime
        Me.chA_current_unit_cb.BorderFocusColor = System.Drawing.Color.Lime
        Me.chA_current_unit_cb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.chA_current_unit_cb.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.chA_current_unit_cb.Font = New System.Drawing.Font("Segoe UI", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chA_current_unit_cb.ForeColor = System.Drawing.Color.Lime
        Me.chA_current_unit_cb.FormattingEnabled = True
        Me.chA_current_unit_cb.Items.AddRange(New Object() {"A", "mA", "uA"})
        Me.chA_current_unit_cb.Location = New System.Drawing.Point(281, 101)
        Me.chA_current_unit_cb.Name = "chA_current_unit_cb"
        Me.chA_current_unit_cb.Size = New System.Drawing.Size(50, 33)
        Me.chA_current_unit_cb.TabIndex = 14
        '
        'chA_auto_range_checkbox
        '
        Me.chA_auto_range_checkbox.AutoSize = True
        Me.chA_auto_range_checkbox.Checked = True
        Me.chA_auto_range_checkbox.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chA_auto_range_checkbox.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.chA_auto_range_checkbox.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chA_auto_range_checkbox.Location = New System.Drawing.Point(20, 138)
        Me.chA_auto_range_checkbox.Name = "chA_auto_range_checkbox"
        Me.chA_auto_range_checkbox.Size = New System.Drawing.Size(92, 21)
        Me.chA_auto_range_checkbox.TabIndex = 13
        Me.chA_auto_range_checkbox.Text = "Auto Range"
        Me.chA_auto_range_checkbox.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(150, 79)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(82, 17)
        Me.Label1.TabIndex = 12
        Me.Label1.Text = "Limit Current"
        '
        'chA_Limit_Current_txt
        '
        Me.chA_Limit_Current_txt.BackColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.chA_Limit_Current_txt.BorderColor = System.Drawing.Color.Lime
        Me.chA_Limit_Current_txt.BorderFocusColor = System.Drawing.Color.Lime
        Me.chA_Limit_Current_txt.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.chA_Limit_Current_txt.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chA_Limit_Current_txt.ForeColor = System.Drawing.Color.Lime
        Me.chA_Limit_Current_txt.Location = New System.Drawing.Point(153, 101)
        Me.chA_Limit_Current_txt.MinimumSize = New System.Drawing.Size(0, 23)
        Me.chA_Limit_Current_txt.Multiline = True
        Me.chA_Limit_Current_txt.Name = "chA_Limit_Current_txt"
        Me.chA_Limit_Current_txt.NumberMode = False
        Me.chA_Limit_Current_txt.PlaceHolderText = ""
        Me.chA_Limit_Current_txt.Size = New System.Drawing.Size(122, 31)
        Me.chA_Limit_Current_txt.TabIndex = 11
        Me.chA_Limit_Current_txt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(17, 79)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(51, 17)
        Me.Label10.TabIndex = 10
        Me.Label10.Text = "Current"
        '
        'chA_Current_txt
        '
        Me.chA_Current_txt.BackColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.chA_Current_txt.BorderColor = System.Drawing.Color.Lime
        Me.chA_Current_txt.BorderFocusColor = System.Drawing.Color.Lime
        Me.chA_Current_txt.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.chA_Current_txt.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chA_Current_txt.ForeColor = System.Drawing.Color.Lime
        Me.chA_Current_txt.Location = New System.Drawing.Point(20, 101)
        Me.chA_Current_txt.MinimumSize = New System.Drawing.Size(0, 23)
        Me.chA_Current_txt.Multiline = True
        Me.chA_Current_txt.Name = "chA_Current_txt"
        Me.chA_Current_txt.NumberMode = False
        Me.chA_Current_txt.PlaceHolderText = ""
        Me.chA_Current_txt.Size = New System.Drawing.Size(122, 31)
        Me.chA_Current_txt.TabIndex = 9
        Me.chA_Current_txt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(150, 21)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(61, 17)
        Me.Label11.TabIndex = 8
        Me.Label11.Text = "Limit Volt"
        '
        'chA_Limit_Volt_txt
        '
        Me.chA_Limit_Volt_txt.BackColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.chA_Limit_Volt_txt.BorderColor = System.Drawing.Color.Lime
        Me.chA_Limit_Volt_txt.BorderFocusColor = System.Drawing.Color.Lime
        Me.chA_Limit_Volt_txt.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.chA_Limit_Volt_txt.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chA_Limit_Volt_txt.ForeColor = System.Drawing.Color.Lime
        Me.chA_Limit_Volt_txt.Location = New System.Drawing.Point(153, 44)
        Me.chA_Limit_Volt_txt.MinimumSize = New System.Drawing.Size(0, 23)
        Me.chA_Limit_Volt_txt.Multiline = True
        Me.chA_Limit_Volt_txt.Name = "chA_Limit_Volt_txt"
        Me.chA_Limit_Volt_txt.NumberMode = False
        Me.chA_Limit_Volt_txt.PlaceHolderText = ""
        Me.chA_Limit_Volt_txt.Size = New System.Drawing.Size(122, 31)
        Me.chA_Limit_Volt_txt.TabIndex = 7
        Me.chA_Limit_Volt_txt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Location = New System.Drawing.Point(17, 21)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(30, 17)
        Me.Label12.TabIndex = 6
        Me.Label12.Text = "Volt"
        '
        'chA_Volt_txt
        '
        Me.chA_Volt_txt.BackColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.chA_Volt_txt.BorderColor = System.Drawing.Color.Lime
        Me.chA_Volt_txt.BorderFocusColor = System.Drawing.Color.Lime
        Me.chA_Volt_txt.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.chA_Volt_txt.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chA_Volt_txt.ForeColor = System.Drawing.Color.Lime
        Me.chA_Volt_txt.Location = New System.Drawing.Point(20, 44)
        Me.chA_Volt_txt.MinimumSize = New System.Drawing.Size(0, 23)
        Me.chA_Volt_txt.Multiline = True
        Me.chA_Volt_txt.Name = "chA_Volt_txt"
        Me.chA_Volt_txt.NumberMode = False
        Me.chA_Volt_txt.PlaceHolderText = "Volt"
        Me.chA_Volt_txt.Size = New System.Drawing.Size(122, 31)
        Me.chA_Volt_txt.TabIndex = 5
        Me.chA_Volt_txt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'TabPage3
        '
        Me.TabPage3.BackColor = System.Drawing.Color.White
        Me.TabPage3.Controls.Add(Me.Panel6)
        Me.TabPage3.Location = New System.Drawing.Point(4, 22)
        Me.TabPage3.Name = "TabPage3"
        Me.TabPage3.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage3.Size = New System.Drawing.Size(1513, 739)
        Me.TabPage3.TabIndex = 2
        Me.TabPage3.Text = "WTM4K"
        '
        'Panel6
        '
        Me.Panel6.Controls.Add(Me.Button8)
        Me.Panel6.Controls.Add(Me.Button5)
        Me.Panel6.Controls.Add(Me.Button4)
        Me.Panel6.Controls.Add(Me.Button3)
        Me.Panel6.Controls.Add(Me.Button2)
        Me.Panel6.Controls.Add(Me.Button1)
        Me.Panel6.Controls.Add(Me.debug_rtb)
        Me.Panel6.Controls.Add(Me.power_bt)
        Me.Panel6.Controls.Add(Me.power_txb)
        Me.Panel6.Controls.Add(Me.Label9)
        Me.Panel6.Controls.Add(Me.bw_freq_cb)
        Me.Panel6.Controls.Add(Me.Label8)
        Me.Panel6.Controls.Add(Me.freq_bt)
        Me.Panel6.Controls.Add(Me.freq_rx_txb)
        Me.Panel6.Controls.Add(Me.Label7)
        Me.Panel6.Controls.Add(Me.freq_tx_txb)
        Me.Panel6.Controls.Add(Me.Label6)
        Me.Panel6.Controls.Add(Me.reset_hard_bt)
        Me.Panel6.Controls.Add(Me.tx_mute_bt)
        Me.Panel6.Controls.Add(Me.tx_mute_ckeck)
        Me.Panel6.Controls.Add(Me.Label5)
        Me.Panel6.Controls.Add(Me.Prbs_check)
        Me.Panel6.Controls.Add(Me.Label4)
        Me.Panel6.Controls.Add(Me.profile_sku_text)
        Me.Panel6.Controls.Add(Me.Label3)
        Me.Panel6.Controls.Add(Me.bw_cb)
        Me.Panel6.Controls.Add(Me.Label2)
        Me.Panel6.Controls.Add(Me.gomodem_bt)
        Me.Panel6.Controls.Add(Me.mod_set_bt)
        Me.Panel6.Controls.Add(Me.mod_lbl)
        Me.Panel6.Controls.Add(Me.modulation_cb)
        Me.Panel6.Controls.Add(Me.profile_set_cb)
        Me.Panel6.Controls.Add(Me.Profile)
        Me.Panel6.Controls.Add(Me.profile_cb)
        Me.Panel6.Controls.Add(Me.disconnect_bt)
        Me.Panel6.Controls.Add(Me.connect_bt)
        Me.Panel6.Controls.Add(Me.com_cb)
        Me.Panel6.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel6.Location = New System.Drawing.Point(3, 3)
        Me.Panel6.Name = "Panel6"
        Me.Panel6.Size = New System.Drawing.Size(1507, 733)
        Me.Panel6.TabIndex = 2
        '
        'Button5
        '
        Me.Button5.BackColor = System.Drawing.Color.Lime
        Me.Button5.FlatAppearance.BorderSize = 0
        Me.Button5.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button5.Location = New System.Drawing.Point(770, 7)
        Me.Button5.Margin = New System.Windows.Forms.Padding(4)
        Me.Button5.Name = "Button5"
        Me.Button5.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Button5.Size = New System.Drawing.Size(105, 25)
        Me.Button5.TabIndex = 35
        Me.Button5.Text = "Get Modulation"
        Me.Button5.UseVisualStyleBackColor = False
        '
        'Button4
        '
        Me.Button4.BackColor = System.Drawing.Color.Lime
        Me.Button4.FlatAppearance.BorderSize = 0
        Me.Button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button4.Location = New System.Drawing.Point(657, 7)
        Me.Button4.Margin = New System.Windows.Forms.Padding(4)
        Me.Button4.Name = "Button4"
        Me.Button4.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Button4.Size = New System.Drawing.Size(105, 25)
        Me.Button4.TabIndex = 34
        Me.Button4.Text = "Get Tx Max Power"
        Me.Button4.UseVisualStyleBackColor = False
        '
        'Button3
        '
        Me.Button3.BackColor = System.Drawing.Color.Lime
        Me.Button3.FlatAppearance.BorderSize = 0
        Me.Button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button3.Location = New System.Drawing.Point(883, 7)
        Me.Button3.Margin = New System.Windows.Forms.Padding(4)
        Me.Button3.Name = "Button3"
        Me.Button3.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Button3.Size = New System.Drawing.Size(86, 25)
        Me.Button3.TabIndex = 33
        Me.Button3.Text = "Get Profile ID"
        Me.Button3.UseVisualStyleBackColor = False
        '
        'Button2
        '
        Me.Button2.BackColor = System.Drawing.Color.Lime
        Me.Button2.FlatAppearance.BorderSize = 0
        Me.Button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button2.Location = New System.Drawing.Point(563, 7)
        Me.Button2.Margin = New System.Windows.Forms.Padding(4)
        Me.Button2.Name = "Button2"
        Me.Button2.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Button2.Size = New System.Drawing.Size(86, 25)
        Me.Button2.TabIndex = 32
        Me.Button2.Text = "Get Tx Power"
        Me.Button2.UseVisualStyleBackColor = False
        '
        'Button1
        '
        Me.Button1.BackColor = System.Drawing.Color.Lime
        Me.Button1.FlatAppearance.BorderSize = 0
        Me.Button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button1.Location = New System.Drawing.Point(469, 7)
        Me.Button1.Margin = New System.Windows.Forms.Padding(4)
        Me.Button1.Name = "Button1"
        Me.Button1.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Button1.Size = New System.Drawing.Size(86, 25)
        Me.Button1.TabIndex = 31
        Me.Button1.Text = "Get Tx Mute"
        Me.Button1.UseVisualStyleBackColor = False
        '
        'debug_rtb
        '
        Me.debug_rtb.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.debug_rtb.Location = New System.Drawing.Point(0, 542)
        Me.debug_rtb.Name = "debug_rtb"
        Me.debug_rtb.Size = New System.Drawing.Size(1507, 191)
        Me.debug_rtb.TabIndex = 30
        Me.debug_rtb.Text = ""
        '
        'power_bt
        '
        Me.power_bt.BackColor = System.Drawing.Color.Lime
        Me.power_bt.FlatAppearance.BorderSize = 0
        Me.power_bt.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.power_bt.Location = New System.Drawing.Point(442, 320)
        Me.power_bt.Margin = New System.Windows.Forms.Padding(4)
        Me.power_bt.Name = "power_bt"
        Me.power_bt.Size = New System.Drawing.Size(86, 25)
        Me.power_bt.TabIndex = 29
        Me.power_bt.Text = "Set"
        Me.power_bt.UseVisualStyleBackColor = False
        '
        'power_txb
        '
        Me.power_txb.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.power_txb.Location = New System.Drawing.Point(8, 320)
        Me.power_txb.Name = "power_txb"
        Me.power_txb.Size = New System.Drawing.Size(80, 25)
        Me.power_txb.TabIndex = 28
        Me.power_txb.Text = "100"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(5, 291)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(40, 13)
        Me.Label9.TabIndex = 27
        Me.Label9.Text = "Power:"
        '
        'bw_freq_cb
        '
        Me.bw_freq_cb.BackColor = System.Drawing.Color.White
        Me.bw_freq_cb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.bw_freq_cb.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.bw_freq_cb.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.bw_freq_cb.FormattingEnabled = True
        Me.bw_freq_cb.Items.AddRange(New Object() {"1", "2", "3", "4", "5", "6", "7", "8", "9", "10"})
        Me.bw_freq_cb.Location = New System.Drawing.Point(187, 257)
        Me.bw_freq_cb.Name = "bw_freq_cb"
        Me.bw_freq_cb.Size = New System.Drawing.Size(81, 25)
        Me.bw_freq_cb.TabIndex = 26
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(184, 229)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(54, 13)
        Me.Label8.TabIndex = 25
        Me.Label8.Text = "Bandwith:"
        '
        'freq_bt
        '
        Me.freq_bt.BackColor = System.Drawing.Color.Lime
        Me.freq_bt.FlatAppearance.BorderSize = 0
        Me.freq_bt.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.freq_bt.Location = New System.Drawing.Point(442, 257)
        Me.freq_bt.Margin = New System.Windows.Forms.Padding(4)
        Me.freq_bt.Name = "freq_bt"
        Me.freq_bt.Size = New System.Drawing.Size(86, 25)
        Me.freq_bt.TabIndex = 24
        Me.freq_bt.Text = "Set"
        Me.freq_bt.UseVisualStyleBackColor = False
        '
        'freq_rx_txb
        '
        Me.freq_rx_txb.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.freq_rx_txb.Location = New System.Drawing.Point(95, 258)
        Me.freq_rx_txb.Name = "freq_rx_txb"
        Me.freq_rx_txb.Size = New System.Drawing.Size(80, 25)
        Me.freq_rx_txb.TabIndex = 23
        Me.freq_rx_txb.Text = "100"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(92, 229)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(47, 13)
        Me.Label7.TabIndex = 22
        Me.Label7.Text = "Freq Rx:"
        '
        'freq_tx_txb
        '
        Me.freq_tx_txb.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.freq_tx_txb.Location = New System.Drawing.Point(6, 258)
        Me.freq_tx_txb.Name = "freq_tx_txb"
        Me.freq_tx_txb.Size = New System.Drawing.Size(80, 25)
        Me.freq_tx_txb.TabIndex = 21
        Me.freq_tx_txb.Text = "100"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(3, 229)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(46, 13)
        Me.Label6.TabIndex = 20
        Me.Label6.Text = "Freq Tx:"
        '
        'reset_hard_bt
        '
        Me.reset_hard_bt.BackColor = System.Drawing.Color.Gold
        Me.reset_hard_bt.FlatAppearance.BorderSize = 0
        Me.reset_hard_bt.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.reset_hard_bt.Location = New System.Drawing.Point(375, 7)
        Me.reset_hard_bt.Margin = New System.Windows.Forms.Padding(4)
        Me.reset_hard_bt.Name = "reset_hard_bt"
        Me.reset_hard_bt.Size = New System.Drawing.Size(86, 25)
        Me.reset_hard_bt.TabIndex = 19
        Me.reset_hard_bt.Text = "Reset Hard"
        Me.reset_hard_bt.UseVisualStyleBackColor = False
        '
        'tx_mute_bt
        '
        Me.tx_mute_bt.BackColor = System.Drawing.Color.Lime
        Me.tx_mute_bt.FlatAppearance.BorderSize = 0
        Me.tx_mute_bt.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.tx_mute_bt.Location = New System.Drawing.Point(442, 192)
        Me.tx_mute_bt.Margin = New System.Windows.Forms.Padding(4)
        Me.tx_mute_bt.Name = "tx_mute_bt"
        Me.tx_mute_bt.Size = New System.Drawing.Size(86, 25)
        Me.tx_mute_bt.TabIndex = 18
        Me.tx_mute_bt.Text = "Set"
        Me.tx_mute_bt.UseVisualStyleBackColor = False
        '
        'tx_mute_ckeck
        '
        Me.tx_mute_ckeck.AutoSize = True
        Me.tx_mute_ckeck.Font = New System.Drawing.Font("Segoe UI", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tx_mute_ckeck.Location = New System.Drawing.Point(6, 203)
        Me.tx_mute_ckeck.Name = "tx_mute_ckeck"
        Me.tx_mute_ckeck.Size = New System.Drawing.Size(15, 14)
        Me.tx_mute_ckeck.TabIndex = 17
        Me.tx_mute_ckeck.UseVisualStyleBackColor = True
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(3, 174)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(49, 13)
        Me.Label5.TabIndex = 16
        Me.Label5.Text = "Tx Mute:"
        '
        'Prbs_check
        '
        Me.Prbs_check.AutoSize = True
        Me.Prbs_check.Font = New System.Drawing.Font("Segoe UI", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Prbs_check.Location = New System.Drawing.Point(281, 72)
        Me.Prbs_check.Name = "Prbs_check"
        Me.Prbs_check.Size = New System.Drawing.Size(15, 14)
        Me.Prbs_check.TabIndex = 15
        Me.Prbs_check.UseVisualStyleBackColor = True
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(278, 43)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(30, 13)
        Me.Label4.TabIndex = 14
        Me.Label4.Text = "prbs:"
        '
        'profile_sku_text
        '
        Me.profile_sku_text.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.profile_sku_text.Location = New System.Drawing.Point(187, 72)
        Me.profile_sku_text.Name = "profile_sku_text"
        Me.profile_sku_text.Size = New System.Drawing.Size(86, 25)
        Me.profile_sku_text.TabIndex = 13
        Me.profile_sku_text.Text = "100"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(184, 43)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(64, 13)
        Me.Label3.TabIndex = 12
        Me.Label3.Text = "Profile SKU:"
        '
        'bw_cb
        '
        Me.bw_cb.BackColor = System.Drawing.Color.White
        Me.bw_cb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.bw_cb.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.bw_cb.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.bw_cb.FormattingEnabled = True
        Me.bw_cb.Items.AddRange(New Object() {"1", "2", "3", "4", "5", "6", "7", "8", "9", "10"})
        Me.bw_cb.Location = New System.Drawing.Point(93, 72)
        Me.bw_cb.Name = "bw_cb"
        Me.bw_cb.Size = New System.Drawing.Size(81, 25)
        Me.bw_cb.TabIndex = 11
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(92, 43)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(54, 13)
        Me.Label2.TabIndex = 10
        Me.Label2.Text = "Bandwith:"
        '
        'gomodem_bt
        '
        Me.gomodem_bt.BackColor = System.Drawing.Color.Cyan
        Me.gomodem_bt.FlatAppearance.BorderSize = 0
        Me.gomodem_bt.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.gomodem_bt.Location = New System.Drawing.Point(281, 7)
        Me.gomodem_bt.Margin = New System.Windows.Forms.Padding(4)
        Me.gomodem_bt.Name = "gomodem_bt"
        Me.gomodem_bt.Size = New System.Drawing.Size(86, 25)
        Me.gomodem_bt.TabIndex = 9
        Me.gomodem_bt.Text = "GoModem"
        Me.gomodem_bt.UseVisualStyleBackColor = False
        '
        'mod_set_bt
        '
        Me.mod_set_bt.BackColor = System.Drawing.Color.Lime
        Me.mod_set_bt.FlatAppearance.BorderSize = 0
        Me.mod_set_bt.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.mod_set_bt.Location = New System.Drawing.Point(442, 136)
        Me.mod_set_bt.Margin = New System.Windows.Forms.Padding(4)
        Me.mod_set_bt.Name = "mod_set_bt"
        Me.mod_set_bt.Size = New System.Drawing.Size(86, 25)
        Me.mod_set_bt.TabIndex = 8
        Me.mod_set_bt.Text = "Set"
        Me.mod_set_bt.UseVisualStyleBackColor = False
        '
        'mod_lbl
        '
        Me.mod_lbl.AutoSize = True
        Me.mod_lbl.Location = New System.Drawing.Point(3, 108)
        Me.mod_lbl.Name = "mod_lbl"
        Me.mod_lbl.Size = New System.Drawing.Size(62, 13)
        Me.mod_lbl.TabIndex = 7
        Me.mod_lbl.Text = "Modulation:"
        '
        'modulation_cb
        '
        Me.modulation_cb.BackColor = System.Drawing.Color.White
        Me.modulation_cb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.modulation_cb.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.modulation_cb.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.modulation_cb.FormattingEnabled = True
        Me.modulation_cb.Items.AddRange(New Object() {"1", "2", "3", "4", "5", "6", "7", "8", "9", "10"})
        Me.modulation_cb.Location = New System.Drawing.Point(5, 136)
        Me.modulation_cb.Name = "modulation_cb"
        Me.modulation_cb.Size = New System.Drawing.Size(81, 25)
        Me.modulation_cb.TabIndex = 6
        '
        'profile_set_cb
        '
        Me.profile_set_cb.BackColor = System.Drawing.Color.Lime
        Me.profile_set_cb.FlatAppearance.BorderSize = 0
        Me.profile_set_cb.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.profile_set_cb.Location = New System.Drawing.Point(442, 72)
        Me.profile_set_cb.Margin = New System.Windows.Forms.Padding(4)
        Me.profile_set_cb.Name = "profile_set_cb"
        Me.profile_set_cb.Size = New System.Drawing.Size(86, 25)
        Me.profile_set_cb.TabIndex = 5
        Me.profile_set_cb.Text = "Set"
        Me.profile_set_cb.UseVisualStyleBackColor = False
        '
        'Profile
        '
        Me.Profile.AutoSize = True
        Me.Profile.Location = New System.Drawing.Point(3, 43)
        Me.Profile.Name = "Profile"
        Me.Profile.Size = New System.Drawing.Size(39, 13)
        Me.Profile.TabIndex = 4
        Me.Profile.Text = "Profile:"
        '
        'profile_cb
        '
        Me.profile_cb.BackColor = System.Drawing.Color.White
        Me.profile_cb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.profile_cb.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.profile_cb.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.profile_cb.FormattingEnabled = True
        Me.profile_cb.Items.AddRange(New Object() {"1", "2", "3", "4", "5", "6", "7", "8", "9", "10"})
        Me.profile_cb.Location = New System.Drawing.Point(5, 72)
        Me.profile_cb.Name = "profile_cb"
        Me.profile_cb.Size = New System.Drawing.Size(81, 25)
        Me.profile_cb.TabIndex = 3
        '
        'disconnect_bt
        '
        Me.disconnect_bt.BackColor = System.Drawing.Color.Red
        Me.disconnect_bt.FlatAppearance.BorderSize = 0
        Me.disconnect_bt.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.disconnect_bt.Location = New System.Drawing.Point(187, 7)
        Me.disconnect_bt.Margin = New System.Windows.Forms.Padding(4)
        Me.disconnect_bt.Name = "disconnect_bt"
        Me.disconnect_bt.Size = New System.Drawing.Size(86, 25)
        Me.disconnect_bt.TabIndex = 2
        Me.disconnect_bt.Text = "Disconnect"
        Me.disconnect_bt.UseVisualStyleBackColor = False
        '
        'connect_bt
        '
        Me.connect_bt.BackColor = System.Drawing.Color.Lime
        Me.connect_bt.FlatAppearance.BorderSize = 0
        Me.connect_bt.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.connect_bt.Location = New System.Drawing.Point(93, 7)
        Me.connect_bt.Margin = New System.Windows.Forms.Padding(4)
        Me.connect_bt.Name = "connect_bt"
        Me.connect_bt.Size = New System.Drawing.Size(86, 25)
        Me.connect_bt.TabIndex = 1
        Me.connect_bt.Text = "Connect"
        Me.connect_bt.UseVisualStyleBackColor = False
        '
        'com_cb
        '
        Me.com_cb.BackColor = System.Drawing.Color.White
        Me.com_cb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.com_cb.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.com_cb.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.com_cb.FormattingEnabled = True
        Me.com_cb.Location = New System.Drawing.Point(5, 8)
        Me.com_cb.Name = "com_cb"
        Me.com_cb.Size = New System.Drawing.Size(81, 25)
        Me.com_cb.TabIndex = 0
        '
        'relay_control_Tab
        '
        Me.relay_control_Tab.BackColor = System.Drawing.Color.White
        Me.relay_control_Tab.Controls.Add(Me.relay_all_clear_bt)
        Me.relay_control_Tab.Controls.Add(Me.relay_16_sw)
        Me.relay_control_Tab.Controls.Add(Me.relay_15_sw)
        Me.relay_control_Tab.Controls.Add(Me.relay_14_sw)
        Me.relay_control_Tab.Controls.Add(Me.relay_13_sw)
        Me.relay_control_Tab.Controls.Add(Me.relay_12_sw)
        Me.relay_control_Tab.Controls.Add(Me.relay_11_sw)
        Me.relay_control_Tab.Controls.Add(Me.relay_10_sw)
        Me.relay_control_Tab.Controls.Add(Me.relay_9_sw)
        Me.relay_control_Tab.Controls.Add(Me.MaterialButton6)
        Me.relay_control_Tab.Controls.Add(Me.MaterialButton5)
        Me.relay_control_Tab.Controls.Add(Me.MaterialButton4)
        Me.relay_control_Tab.Controls.Add(Me.relay_vna_state_bt)
        Me.relay_control_Tab.Controls.Add(Me.MaterialButton3)
        Me.relay_control_Tab.Controls.Add(Me.MaterialSwitch1)
        Me.relay_control_Tab.Controls.Add(Me.MaterialButton2)
        Me.relay_control_Tab.Controls.Add(Me.MaterialButton1)
        Me.relay_control_Tab.Controls.Add(Me.relay_8_sw)
        Me.relay_control_Tab.Controls.Add(Me.relay_7_sw)
        Me.relay_control_Tab.Controls.Add(Me.relay_6_sw)
        Me.relay_control_Tab.Controls.Add(Me.relay_5_sw)
        Me.relay_control_Tab.Controls.Add(Me.relay_4_sw)
        Me.relay_control_Tab.Controls.Add(Me.relay_3_sw)
        Me.relay_control_Tab.Controls.Add(Me.relay_2_sw)
        Me.relay_control_Tab.Controls.Add(Me.relay_1_sw)
        Me.relay_control_Tab.Controls.Add(Me.relay_rtb)
        Me.relay_control_Tab.Location = New System.Drawing.Point(4, 22)
        Me.relay_control_Tab.Name = "relay_control_Tab"
        Me.relay_control_Tab.Padding = New System.Windows.Forms.Padding(3)
        Me.relay_control_Tab.Size = New System.Drawing.Size(1513, 739)
        Me.relay_control_Tab.TabIndex = 3
        Me.relay_control_Tab.Text = "Relay Control"
        '
        'relay_all_clear_bt
        '
        Me.relay_all_clear_bt.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.relay_all_clear_bt.CustomBackColor = Nothing
        Me.relay_all_clear_bt.CustomFocusColor = Nothing
        Me.relay_all_clear_bt.CustomHoverColor = Nothing
        Me.relay_all_clear_bt.CustomOutlineColor = Nothing
        Me.relay_all_clear_bt.CustomTextColor = Nothing
        Me.relay_all_clear_bt.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.[Default]
        Me.relay_all_clear_bt.Depth = 0
        Me.relay_all_clear_bt.HighEmphasis = True
        Me.relay_all_clear_bt.Icon = Nothing
        Me.relay_all_clear_bt.Location = New System.Drawing.Point(421, 321)
        Me.relay_all_clear_bt.Margin = New System.Windows.Forms.Padding(4, 6, 4, 6)
        Me.relay_all_clear_bt.MouseState = MaterialSkin.MouseState.HOVER
        Me.relay_all_clear_bt.Name = "relay_all_clear_bt"
        Me.relay_all_clear_bt.NoAccentTextColor = System.Drawing.Color.Empty
        Me.relay_all_clear_bt.Size = New System.Drawing.Size(143, 36)
        Me.relay_all_clear_bt.TabIndex = 34
        Me.relay_all_clear_bt.Text = "RELAY ALL CLEAR"
        Me.relay_all_clear_bt.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained
        Me.relay_all_clear_bt.UseAccentColor = False
        Me.relay_all_clear_bt.UseCustomColors = False
        Me.relay_all_clear_bt.UseVisualStyleBackColor = True
        '
        'relay_16_sw
        '
        Me.relay_16_sw.AutoSize = True
        Me.relay_16_sw.Depth = 0
        Me.relay_16_sw.Location = New System.Drawing.Point(136, 324)
        Me.relay_16_sw.Margin = New System.Windows.Forms.Padding(0)
        Me.relay_16_sw.MouseLocation = New System.Drawing.Point(-1, -1)
        Me.relay_16_sw.MouseState = MaterialSkin.MouseState.HOVER
        Me.relay_16_sw.Name = "relay_16_sw"
        Me.relay_16_sw.Ripple = True
        Me.relay_16_sw.Size = New System.Drawing.Size(119, 37)
        Me.relay_16_sw.TabIndex = 33
        Me.relay_16_sw.Tag = "16"
        Me.relay_16_sw.Text = "Relay 16"
        Me.relay_16_sw.UseVisualStyleBackColor = True
        '
        'relay_15_sw
        '
        Me.relay_15_sw.AutoSize = True
        Me.relay_15_sw.Depth = 0
        Me.relay_15_sw.Location = New System.Drawing.Point(136, 287)
        Me.relay_15_sw.Margin = New System.Windows.Forms.Padding(0)
        Me.relay_15_sw.MouseLocation = New System.Drawing.Point(-1, -1)
        Me.relay_15_sw.MouseState = MaterialSkin.MouseState.HOVER
        Me.relay_15_sw.Name = "relay_15_sw"
        Me.relay_15_sw.Ripple = True
        Me.relay_15_sw.Size = New System.Drawing.Size(119, 37)
        Me.relay_15_sw.TabIndex = 32
        Me.relay_15_sw.Tag = "15"
        Me.relay_15_sw.Text = "Relay 15"
        Me.relay_15_sw.UseVisualStyleBackColor = True
        '
        'relay_14_sw
        '
        Me.relay_14_sw.AutoSize = True
        Me.relay_14_sw.Depth = 0
        Me.relay_14_sw.Location = New System.Drawing.Point(136, 250)
        Me.relay_14_sw.Margin = New System.Windows.Forms.Padding(0)
        Me.relay_14_sw.MouseLocation = New System.Drawing.Point(-1, -1)
        Me.relay_14_sw.MouseState = MaterialSkin.MouseState.HOVER
        Me.relay_14_sw.Name = "relay_14_sw"
        Me.relay_14_sw.Ripple = True
        Me.relay_14_sw.Size = New System.Drawing.Size(119, 37)
        Me.relay_14_sw.TabIndex = 31
        Me.relay_14_sw.Tag = "14"
        Me.relay_14_sw.Text = "Relay 14"
        Me.relay_14_sw.UseVisualStyleBackColor = True
        '
        'relay_13_sw
        '
        Me.relay_13_sw.AutoSize = True
        Me.relay_13_sw.Depth = 0
        Me.relay_13_sw.Location = New System.Drawing.Point(136, 213)
        Me.relay_13_sw.Margin = New System.Windows.Forms.Padding(0)
        Me.relay_13_sw.MouseLocation = New System.Drawing.Point(-1, -1)
        Me.relay_13_sw.MouseState = MaterialSkin.MouseState.HOVER
        Me.relay_13_sw.Name = "relay_13_sw"
        Me.relay_13_sw.Ripple = True
        Me.relay_13_sw.Size = New System.Drawing.Size(119, 37)
        Me.relay_13_sw.TabIndex = 30
        Me.relay_13_sw.Tag = "13"
        Me.relay_13_sw.Text = "Relay 13"
        Me.relay_13_sw.UseVisualStyleBackColor = True
        '
        'relay_12_sw
        '
        Me.relay_12_sw.AutoSize = True
        Me.relay_12_sw.Depth = 0
        Me.relay_12_sw.Location = New System.Drawing.Point(136, 176)
        Me.relay_12_sw.Margin = New System.Windows.Forms.Padding(0)
        Me.relay_12_sw.MouseLocation = New System.Drawing.Point(-1, -1)
        Me.relay_12_sw.MouseState = MaterialSkin.MouseState.HOVER
        Me.relay_12_sw.Name = "relay_12_sw"
        Me.relay_12_sw.Ripple = True
        Me.relay_12_sw.Size = New System.Drawing.Size(119, 37)
        Me.relay_12_sw.TabIndex = 29
        Me.relay_12_sw.Tag = "12"
        Me.relay_12_sw.Text = "Relay 12"
        Me.relay_12_sw.UseVisualStyleBackColor = True
        '
        'relay_11_sw
        '
        Me.relay_11_sw.AutoSize = True
        Me.relay_11_sw.Depth = 0
        Me.relay_11_sw.Location = New System.Drawing.Point(136, 139)
        Me.relay_11_sw.Margin = New System.Windows.Forms.Padding(0)
        Me.relay_11_sw.MouseLocation = New System.Drawing.Point(-1, -1)
        Me.relay_11_sw.MouseState = MaterialSkin.MouseState.HOVER
        Me.relay_11_sw.Name = "relay_11_sw"
        Me.relay_11_sw.Ripple = True
        Me.relay_11_sw.Size = New System.Drawing.Size(119, 37)
        Me.relay_11_sw.TabIndex = 28
        Me.relay_11_sw.Tag = "11"
        Me.relay_11_sw.Text = "Relay 11"
        Me.relay_11_sw.UseVisualStyleBackColor = True
        '
        'relay_10_sw
        '
        Me.relay_10_sw.AutoSize = True
        Me.relay_10_sw.Depth = 0
        Me.relay_10_sw.Location = New System.Drawing.Point(136, 102)
        Me.relay_10_sw.Margin = New System.Windows.Forms.Padding(0)
        Me.relay_10_sw.MouseLocation = New System.Drawing.Point(-1, -1)
        Me.relay_10_sw.MouseState = MaterialSkin.MouseState.HOVER
        Me.relay_10_sw.Name = "relay_10_sw"
        Me.relay_10_sw.Ripple = True
        Me.relay_10_sw.Size = New System.Drawing.Size(119, 37)
        Me.relay_10_sw.TabIndex = 27
        Me.relay_10_sw.Tag = "10"
        Me.relay_10_sw.Text = "Relay 10"
        Me.relay_10_sw.UseVisualStyleBackColor = True
        '
        'relay_9_sw
        '
        Me.relay_9_sw.AutoSize = True
        Me.relay_9_sw.Depth = 0
        Me.relay_9_sw.Location = New System.Drawing.Point(136, 65)
        Me.relay_9_sw.Margin = New System.Windows.Forms.Padding(0)
        Me.relay_9_sw.MouseLocation = New System.Drawing.Point(-1, -1)
        Me.relay_9_sw.MouseState = MaterialSkin.MouseState.HOVER
        Me.relay_9_sw.Name = "relay_9_sw"
        Me.relay_9_sw.Ripple = True
        Me.relay_9_sw.Size = New System.Drawing.Size(110, 37)
        Me.relay_9_sw.TabIndex = 26
        Me.relay_9_sw.Tag = "9"
        Me.relay_9_sw.Text = "Relay 9"
        Me.relay_9_sw.UseVisualStyleBackColor = True
        '
        'MaterialButton6
        '
        Me.MaterialButton6.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.MaterialButton6.CustomBackColor = Nothing
        Me.MaterialButton6.CustomFocusColor = Nothing
        Me.MaterialButton6.CustomHoverColor = Nothing
        Me.MaterialButton6.CustomOutlineColor = Nothing
        Me.MaterialButton6.CustomTextColor = Nothing
        Me.MaterialButton6.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.[Default]
        Me.MaterialButton6.Depth = 0
        Me.MaterialButton6.HighEmphasis = True
        Me.MaterialButton6.Icon = Nothing
        Me.MaterialButton6.Location = New System.Drawing.Point(421, 271)
        Me.MaterialButton6.Margin = New System.Windows.Forms.Padding(4, 6, 4, 6)
        Me.MaterialButton6.MouseState = MaterialSkin.MouseState.HOVER
        Me.MaterialButton6.Name = "MaterialButton6"
        Me.MaterialButton6.NoAccentTextColor = System.Drawing.Color.Empty
        Me.MaterialButton6.Size = New System.Drawing.Size(246, 36)
        Me.MaterialButton6.TabIndex = 25
        Me.MaterialButton6.Text = "SET COUPLER PM STATE CONFIG"
        Me.MaterialButton6.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained
        Me.MaterialButton6.UseAccentColor = False
        Me.MaterialButton6.UseCustomColors = False
        Me.MaterialButton6.UseVisualStyleBackColor = True
        '
        'MaterialButton5
        '
        Me.MaterialButton5.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.MaterialButton5.CustomBackColor = Nothing
        Me.MaterialButton5.CustomFocusColor = Nothing
        Me.MaterialButton5.CustomHoverColor = Nothing
        Me.MaterialButton5.CustomOutlineColor = Nothing
        Me.MaterialButton5.CustomTextColor = Nothing
        Me.MaterialButton5.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.[Default]
        Me.MaterialButton5.Depth = 0
        Me.MaterialButton5.HighEmphasis = True
        Me.MaterialButton5.Icon = Nothing
        Me.MaterialButton5.Location = New System.Drawing.Point(421, 223)
        Me.MaterialButton5.Margin = New System.Windows.Forms.Padding(4, 6, 4, 6)
        Me.MaterialButton5.MouseState = MaterialSkin.MouseState.HOVER
        Me.MaterialButton5.Name = "MaterialButton5"
        Me.MaterialButton5.NoAccentTextColor = System.Drawing.Color.Empty
        Me.MaterialButton5.Size = New System.Drawing.Size(228, 36)
        Me.MaterialButton5.TabIndex = 24
        Me.MaterialButton5.Text = "SET PORT2 PM STATE CONFIG"
        Me.MaterialButton5.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained
        Me.MaterialButton5.UseAccentColor = False
        Me.MaterialButton5.UseCustomColors = False
        Me.MaterialButton5.UseVisualStyleBackColor = True
        '
        'MaterialButton4
        '
        Me.MaterialButton4.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.MaterialButton4.CustomBackColor = Nothing
        Me.MaterialButton4.CustomFocusColor = Nothing
        Me.MaterialButton4.CustomHoverColor = Nothing
        Me.MaterialButton4.CustomOutlineColor = Nothing
        Me.MaterialButton4.CustomTextColor = Nothing
        Me.MaterialButton4.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.[Default]
        Me.MaterialButton4.Depth = 0
        Me.MaterialButton4.HighEmphasis = True
        Me.MaterialButton4.Icon = Nothing
        Me.MaterialButton4.Location = New System.Drawing.Point(421, 175)
        Me.MaterialButton4.Margin = New System.Windows.Forms.Padding(4, 6, 4, 6)
        Me.MaterialButton4.MouseState = MaterialSkin.MouseState.HOVER
        Me.MaterialButton4.Name = "MaterialButton4"
        Me.MaterialButton4.NoAccentTextColor = System.Drawing.Color.Empty
        Me.MaterialButton4.Size = New System.Drawing.Size(186, 36)
        Me.MaterialButton4.TabIndex = 23
        Me.MaterialButton4.Text = "SET VNA STATE CONFIG"
        Me.MaterialButton4.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained
        Me.MaterialButton4.UseAccentColor = False
        Me.MaterialButton4.UseCustomColors = False
        Me.MaterialButton4.UseVisualStyleBackColor = True
        '
        'relay_vna_state_bt
        '
        Me.relay_vna_state_bt.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.relay_vna_state_bt.CustomBackColor = Nothing
        Me.relay_vna_state_bt.CustomFocusColor = Nothing
        Me.relay_vna_state_bt.CustomHoverColor = Nothing
        Me.relay_vna_state_bt.CustomOutlineColor = Nothing
        Me.relay_vna_state_bt.CustomTextColor = Nothing
        Me.relay_vna_state_bt.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.[Default]
        Me.relay_vna_state_bt.Depth = 0
        Me.relay_vna_state_bt.HighEmphasis = True
        Me.relay_vna_state_bt.Icon = Nothing
        Me.relay_vna_state_bt.Location = New System.Drawing.Point(421, 126)
        Me.relay_vna_state_bt.Margin = New System.Windows.Forms.Padding(4, 6, 4, 6)
        Me.relay_vna_state_bt.MouseState = MaterialSkin.MouseState.HOVER
        Me.relay_vna_state_bt.Name = "relay_vna_state_bt"
        Me.relay_vna_state_bt.NoAccentTextColor = System.Drawing.Color.Empty
        Me.relay_vna_state_bt.Size = New System.Drawing.Size(129, 36)
        Me.relay_vna_state_bt.TabIndex = 22
        Me.relay_vna_state_bt.Text = "SET VNA STATE"
        Me.relay_vna_state_bt.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained
        Me.relay_vna_state_bt.UseAccentColor = False
        Me.relay_vna_state_bt.UseCustomColors = False
        Me.relay_vna_state_bt.UseVisualStyleBackColor = True
        '
        'MaterialButton3
        '
        Me.MaterialButton3.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.MaterialButton3.CustomBackColor = Nothing
        Me.MaterialButton3.CustomFocusColor = Nothing
        Me.MaterialButton3.CustomHoverColor = Nothing
        Me.MaterialButton3.CustomOutlineColor = Nothing
        Me.MaterialButton3.CustomTextColor = Nothing
        Me.MaterialButton3.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.[Default]
        Me.MaterialButton3.Depth = 0
        Me.MaterialButton3.HighEmphasis = True
        Me.MaterialButton3.Icon = Nothing
        Me.MaterialButton3.Location = New System.Drawing.Point(4, 500)
        Me.MaterialButton3.Margin = New System.Windows.Forms.Padding(4, 6, 4, 6)
        Me.MaterialButton3.MouseState = MaterialSkin.MouseState.HOVER
        Me.MaterialButton3.Name = "MaterialButton3"
        Me.MaterialButton3.NoAccentTextColor = System.Drawing.Color.Empty
        Me.MaterialButton3.Size = New System.Drawing.Size(66, 36)
        Me.MaterialButton3.TabIndex = 21
        Me.MaterialButton3.Text = "Clear"
        Me.MaterialButton3.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Outlined
        Me.MaterialButton3.UseAccentColor = False
        Me.MaterialButton3.UseCustomColors = False
        Me.MaterialButton3.UseVisualStyleBackColor = True
        '
        'MaterialSwitch1
        '
        Me.MaterialSwitch1.AutoSize = True
        Me.MaterialSwitch1.Depth = 0
        Me.MaterialSwitch1.Location = New System.Drawing.Point(4, 3)
        Me.MaterialSwitch1.Margin = New System.Windows.Forms.Padding(0)
        Me.MaterialSwitch1.MouseLocation = New System.Drawing.Point(-1, -1)
        Me.MaterialSwitch1.MouseState = MaterialSkin.MouseState.HOVER
        Me.MaterialSwitch1.Name = "MaterialSwitch1"
        Me.MaterialSwitch1.Ripple = True
        Me.MaterialSwitch1.Size = New System.Drawing.Size(119, 37)
        Me.MaterialSwitch1.TabIndex = 20
        Me.MaterialSwitch1.Text = "Comport"
        Me.MaterialSwitch1.UseVisualStyleBackColor = True
        '
        'MaterialButton2
        '
        Me.MaterialButton2.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.MaterialButton2.CustomBackColor = Nothing
        Me.MaterialButton2.CustomFocusColor = Nothing
        Me.MaterialButton2.CustomHoverColor = Nothing
        Me.MaterialButton2.CustomOutlineColor = Nothing
        Me.MaterialButton2.CustomTextColor = Nothing
        Me.MaterialButton2.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.[Default]
        Me.MaterialButton2.Depth = 0
        Me.MaterialButton2.HighEmphasis = True
        Me.MaterialButton2.Icon = Nothing
        Me.MaterialButton2.Location = New System.Drawing.Point(421, 64)
        Me.MaterialButton2.Margin = New System.Windows.Forms.Padding(4, 6, 4, 6)
        Me.MaterialButton2.MouseState = MaterialSkin.MouseState.HOVER
        Me.MaterialButton2.Name = "MaterialButton2"
        Me.MaterialButton2.NoAccentTextColor = System.Drawing.Color.Empty
        Me.MaterialButton2.Size = New System.Drawing.Size(168, 36)
        Me.MaterialButton2.TabIndex = 11
        Me.MaterialButton2.Text = "Loop Test Com List"
        Me.MaterialButton2.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained
        Me.MaterialButton2.UseAccentColor = False
        Me.MaterialButton2.UseCustomColors = False
        Me.MaterialButton2.UseVisualStyleBackColor = True
        '
        'MaterialButton1
        '
        Me.MaterialButton1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.MaterialButton1.CustomBackColor = Nothing
        Me.MaterialButton1.CustomFocusColor = Nothing
        Me.MaterialButton1.CustomHoverColor = Nothing
        Me.MaterialButton1.CustomOutlineColor = Nothing
        Me.MaterialButton1.CustomTextColor = Nothing
        Me.MaterialButton1.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.[Default]
        Me.MaterialButton1.Depth = 0
        Me.MaterialButton1.HighEmphasis = True
        Me.MaterialButton1.Icon = Nothing
        Me.MaterialButton1.Location = New System.Drawing.Point(421, 9)
        Me.MaterialButton1.Margin = New System.Windows.Forms.Padding(4, 6, 4, 6)
        Me.MaterialButton1.MouseState = MaterialSkin.MouseState.HOVER
        Me.MaterialButton1.Name = "MaterialButton1"
        Me.MaterialButton1.NoAccentTextColor = System.Drawing.Color.Empty
        Me.MaterialButton1.Size = New System.Drawing.Size(134, 36)
        Me.MaterialButton1.TabIndex = 10
        Me.MaterialButton1.Text = "Loop Test Com"
        Me.MaterialButton1.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained
        Me.MaterialButton1.UseAccentColor = False
        Me.MaterialButton1.UseCustomColors = False
        Me.MaterialButton1.UseVisualStyleBackColor = True
        '
        'relay_8_sw
        '
        Me.relay_8_sw.AutoSize = True
        Me.relay_8_sw.Depth = 0
        Me.relay_8_sw.Location = New System.Drawing.Point(3, 322)
        Me.relay_8_sw.Margin = New System.Windows.Forms.Padding(0)
        Me.relay_8_sw.MouseLocation = New System.Drawing.Point(-1, -1)
        Me.relay_8_sw.MouseState = MaterialSkin.MouseState.HOVER
        Me.relay_8_sw.Name = "relay_8_sw"
        Me.relay_8_sw.Ripple = True
        Me.relay_8_sw.Size = New System.Drawing.Size(110, 37)
        Me.relay_8_sw.TabIndex = 8
        Me.relay_8_sw.Tag = "8"
        Me.relay_8_sw.Text = "Relay 8"
        Me.relay_8_sw.UseVisualStyleBackColor = True
        '
        'relay_7_sw
        '
        Me.relay_7_sw.AutoSize = True
        Me.relay_7_sw.Depth = 0
        Me.relay_7_sw.Location = New System.Drawing.Point(3, 285)
        Me.relay_7_sw.Margin = New System.Windows.Forms.Padding(0)
        Me.relay_7_sw.MouseLocation = New System.Drawing.Point(-1, -1)
        Me.relay_7_sw.MouseState = MaterialSkin.MouseState.HOVER
        Me.relay_7_sw.Name = "relay_7_sw"
        Me.relay_7_sw.Ripple = True
        Me.relay_7_sw.Size = New System.Drawing.Size(110, 37)
        Me.relay_7_sw.TabIndex = 7
        Me.relay_7_sw.Tag = "7"
        Me.relay_7_sw.Text = "Relay 7"
        Me.relay_7_sw.UseVisualStyleBackColor = True
        '
        'relay_6_sw
        '
        Me.relay_6_sw.AutoSize = True
        Me.relay_6_sw.Depth = 0
        Me.relay_6_sw.Location = New System.Drawing.Point(3, 248)
        Me.relay_6_sw.Margin = New System.Windows.Forms.Padding(0)
        Me.relay_6_sw.MouseLocation = New System.Drawing.Point(-1, -1)
        Me.relay_6_sw.MouseState = MaterialSkin.MouseState.HOVER
        Me.relay_6_sw.Name = "relay_6_sw"
        Me.relay_6_sw.Ripple = True
        Me.relay_6_sw.Size = New System.Drawing.Size(110, 37)
        Me.relay_6_sw.TabIndex = 6
        Me.relay_6_sw.Tag = "6"
        Me.relay_6_sw.Text = "Relay 6"
        Me.relay_6_sw.UseVisualStyleBackColor = True
        '
        'relay_5_sw
        '
        Me.relay_5_sw.AutoSize = True
        Me.relay_5_sw.Depth = 0
        Me.relay_5_sw.Location = New System.Drawing.Point(3, 211)
        Me.relay_5_sw.Margin = New System.Windows.Forms.Padding(0)
        Me.relay_5_sw.MouseLocation = New System.Drawing.Point(-1, -1)
        Me.relay_5_sw.MouseState = MaterialSkin.MouseState.HOVER
        Me.relay_5_sw.Name = "relay_5_sw"
        Me.relay_5_sw.Ripple = True
        Me.relay_5_sw.Size = New System.Drawing.Size(110, 37)
        Me.relay_5_sw.TabIndex = 5
        Me.relay_5_sw.Tag = "5"
        Me.relay_5_sw.Text = "Relay 5"
        Me.relay_5_sw.UseVisualStyleBackColor = True
        '
        'relay_4_sw
        '
        Me.relay_4_sw.AutoSize = True
        Me.relay_4_sw.Depth = 0
        Me.relay_4_sw.Location = New System.Drawing.Point(3, 174)
        Me.relay_4_sw.Margin = New System.Windows.Forms.Padding(0)
        Me.relay_4_sw.MouseLocation = New System.Drawing.Point(-1, -1)
        Me.relay_4_sw.MouseState = MaterialSkin.MouseState.HOVER
        Me.relay_4_sw.Name = "relay_4_sw"
        Me.relay_4_sw.Ripple = True
        Me.relay_4_sw.Size = New System.Drawing.Size(110, 37)
        Me.relay_4_sw.TabIndex = 4
        Me.relay_4_sw.Tag = "4"
        Me.relay_4_sw.Text = "Relay 4"
        Me.relay_4_sw.UseVisualStyleBackColor = True
        '
        'relay_3_sw
        '
        Me.relay_3_sw.AutoSize = True
        Me.relay_3_sw.Depth = 0
        Me.relay_3_sw.Location = New System.Drawing.Point(3, 137)
        Me.relay_3_sw.Margin = New System.Windows.Forms.Padding(0)
        Me.relay_3_sw.MouseLocation = New System.Drawing.Point(-1, -1)
        Me.relay_3_sw.MouseState = MaterialSkin.MouseState.HOVER
        Me.relay_3_sw.Name = "relay_3_sw"
        Me.relay_3_sw.Ripple = True
        Me.relay_3_sw.Size = New System.Drawing.Size(110, 37)
        Me.relay_3_sw.TabIndex = 3
        Me.relay_3_sw.Tag = "3"
        Me.relay_3_sw.Text = "Relay 3"
        Me.relay_3_sw.UseVisualStyleBackColor = True
        '
        'relay_2_sw
        '
        Me.relay_2_sw.AutoSize = True
        Me.relay_2_sw.Depth = 0
        Me.relay_2_sw.Location = New System.Drawing.Point(3, 100)
        Me.relay_2_sw.Margin = New System.Windows.Forms.Padding(0)
        Me.relay_2_sw.MouseLocation = New System.Drawing.Point(-1, -1)
        Me.relay_2_sw.MouseState = MaterialSkin.MouseState.HOVER
        Me.relay_2_sw.Name = "relay_2_sw"
        Me.relay_2_sw.Ripple = True
        Me.relay_2_sw.Size = New System.Drawing.Size(110, 37)
        Me.relay_2_sw.TabIndex = 2
        Me.relay_2_sw.Tag = "2"
        Me.relay_2_sw.Text = "Relay 2"
        Me.relay_2_sw.UseVisualStyleBackColor = True
        '
        'relay_1_sw
        '
        Me.relay_1_sw.AutoSize = True
        Me.relay_1_sw.Depth = 0
        Me.relay_1_sw.Location = New System.Drawing.Point(3, 63)
        Me.relay_1_sw.Margin = New System.Windows.Forms.Padding(0)
        Me.relay_1_sw.MouseLocation = New System.Drawing.Point(-1, -1)
        Me.relay_1_sw.MouseState = MaterialSkin.MouseState.HOVER
        Me.relay_1_sw.Name = "relay_1_sw"
        Me.relay_1_sw.Ripple = True
        Me.relay_1_sw.Size = New System.Drawing.Size(110, 37)
        Me.relay_1_sw.TabIndex = 1
        Me.relay_1_sw.Tag = "1"
        Me.relay_1_sw.Text = "Relay 1"
        Me.relay_1_sw.UseVisualStyleBackColor = True
        '
        'relay_rtb
        '
        Me.relay_rtb.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.relay_rtb.Location = New System.Drawing.Point(3, 545)
        Me.relay_rtb.Name = "relay_rtb"
        Me.relay_rtb.Size = New System.Drawing.Size(1507, 191)
        Me.relay_rtb.TabIndex = 0
        Me.relay_rtb.Text = ""
        '
        'TabPage4
        '
        Me.TabPage4.BackColor = System.Drawing.Color.White
        Me.TabPage4.Controls.Add(Me.boonton_read_CWarray_bt)
        Me.TabPage4.Controls.Add(Me.boonton_resource_cb)
        Me.TabPage4.Controls.Add(Me.boonton_init_bt)
        Me.TabPage4.Controls.Add(Me.clear_boonton_rtb_bt)
        Me.TabPage4.Controls.Add(Me._logging_boonton_rtb)
        Me.TabPage4.Location = New System.Drawing.Point(4, 22)
        Me.TabPage4.Name = "TabPage4"
        Me.TabPage4.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage4.Size = New System.Drawing.Size(1513, 739)
        Me.TabPage4.TabIndex = 4
        Me.TabPage4.Text = "PWR Sensor Boonton"
        '
        'boonton_read_CWarray_bt
        '
        Me.boonton_read_CWarray_bt.AutoSize = False
        Me.boonton_read_CWarray_bt.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.boonton_read_CWarray_bt.CustomBackColor = Nothing
        Me.boonton_read_CWarray_bt.CustomFocusColor = Nothing
        Me.boonton_read_CWarray_bt.CustomHoverColor = Nothing
        Me.boonton_read_CWarray_bt.CustomOutlineColor = Nothing
        Me.boonton_read_CWarray_bt.CustomTextColor = Nothing
        Me.boonton_read_CWarray_bt.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.[Default]
        Me.boonton_read_CWarray_bt.Depth = 0
        Me.boonton_read_CWarray_bt.HighEmphasis = True
        Me.boonton_read_CWarray_bt.Icon = Nothing
        Me.boonton_read_CWarray_bt.Location = New System.Drawing.Point(7, 67)
        Me.boonton_read_CWarray_bt.Margin = New System.Windows.Forms.Padding(4, 6, 4, 6)
        Me.boonton_read_CWarray_bt.MouseState = MaterialSkin.MouseState.HOVER
        Me.boonton_read_CWarray_bt.Name = "boonton_read_CWarray_bt"
        Me.boonton_read_CWarray_bt.NoAccentTextColor = System.Drawing.Color.Empty
        Me.boonton_read_CWarray_bt.Size = New System.Drawing.Size(124, 36)
        Me.boonton_read_CWarray_bt.TabIndex = 26
        Me.boonton_read_CWarray_bt.Text = "Read CW Array"
        Me.boonton_read_CWarray_bt.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained
        Me.boonton_read_CWarray_bt.UseAccentColor = False
        Me.boonton_read_CWarray_bt.UseCustomColors = False
        Me.boonton_read_CWarray_bt.UseVisualStyleBackColor = True
        '
        'boonton_resource_cb
        '
        Me.boonton_resource_cb.AutoResize = False
        Me.boonton_resource_cb.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.boonton_resource_cb.Depth = 0
        Me.boonton_resource_cb.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable
        Me.boonton_resource_cb.DropDownHeight = 174
        Me.boonton_resource_cb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.boonton_resource_cb.DropDownWidth = 121
        Me.boonton_resource_cb.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel)
        Me.boonton_resource_cb.ForeColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.boonton_resource_cb.FormattingEnabled = True
        Me.boonton_resource_cb.IntegralHeight = False
        Me.boonton_resource_cb.ItemHeight = 43
        Me.boonton_resource_cb.Location = New System.Drawing.Point(6, 9)
        Me.boonton_resource_cb.MaxDropDownItems = 4
        Me.boonton_resource_cb.MouseState = MaterialSkin.MouseState.OUT
        Me.boonton_resource_cb.Name = "boonton_resource_cb"
        Me.boonton_resource_cb.Size = New System.Drawing.Size(386, 49)
        Me.boonton_resource_cb.StartIndex = 0
        Me.boonton_resource_cb.TabIndex = 25
        '
        'boonton_init_bt
        '
        Me.boonton_init_bt.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.boonton_init_bt.CustomBackColor = Nothing
        Me.boonton_init_bt.CustomFocusColor = Nothing
        Me.boonton_init_bt.CustomHoverColor = Nothing
        Me.boonton_init_bt.CustomOutlineColor = Nothing
        Me.boonton_init_bt.CustomTextColor = Nothing
        Me.boonton_init_bt.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.[Default]
        Me.boonton_init_bt.Depth = 0
        Me.boonton_init_bt.HighEmphasis = True
        Me.boonton_init_bt.Icon = Nothing
        Me.boonton_init_bt.Location = New System.Drawing.Point(399, 9)
        Me.boonton_init_bt.Margin = New System.Windows.Forms.Padding(4, 6, 4, 6)
        Me.boonton_init_bt.MouseState = MaterialSkin.MouseState.HOVER
        Me.boonton_init_bt.Name = "boonton_init_bt"
        Me.boonton_init_bt.NoAccentTextColor = System.Drawing.Color.Empty
        Me.boonton_init_bt.Size = New System.Drawing.Size(64, 36)
        Me.boonton_init_bt.TabIndex = 24
        Me.boonton_init_bt.Text = "INIT"
        Me.boonton_init_bt.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained
        Me.boonton_init_bt.UseAccentColor = False
        Me.boonton_init_bt.UseCustomColors = False
        Me.boonton_init_bt.UseVisualStyleBackColor = True
        '
        'clear_boonton_rtb_bt
        '
        Me.clear_boonton_rtb_bt.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.clear_boonton_rtb_bt.CustomBackColor = Nothing
        Me.clear_boonton_rtb_bt.CustomFocusColor = Nothing
        Me.clear_boonton_rtb_bt.CustomHoverColor = Nothing
        Me.clear_boonton_rtb_bt.CustomOutlineColor = Nothing
        Me.clear_boonton_rtb_bt.CustomTextColor = Nothing
        Me.clear_boonton_rtb_bt.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.[Default]
        Me.clear_boonton_rtb_bt.Depth = 0
        Me.clear_boonton_rtb_bt.HighEmphasis = True
        Me.clear_boonton_rtb_bt.Icon = Nothing
        Me.clear_boonton_rtb_bt.Location = New System.Drawing.Point(4, 500)
        Me.clear_boonton_rtb_bt.Margin = New System.Windows.Forms.Padding(4, 6, 4, 6)
        Me.clear_boonton_rtb_bt.MouseState = MaterialSkin.MouseState.HOVER
        Me.clear_boonton_rtb_bt.Name = "clear_boonton_rtb_bt"
        Me.clear_boonton_rtb_bt.NoAccentTextColor = System.Drawing.Color.Empty
        Me.clear_boonton_rtb_bt.Size = New System.Drawing.Size(66, 36)
        Me.clear_boonton_rtb_bt.TabIndex = 23
        Me.clear_boonton_rtb_bt.Text = "Clear"
        Me.clear_boonton_rtb_bt.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Outlined
        Me.clear_boonton_rtb_bt.UseAccentColor = False
        Me.clear_boonton_rtb_bt.UseCustomColors = False
        Me.clear_boonton_rtb_bt.UseVisualStyleBackColor = True
        '
        '_logging_boonton_rtb
        '
        Me._logging_boonton_rtb.Dock = System.Windows.Forms.DockStyle.Bottom
        Me._logging_boonton_rtb.Location = New System.Drawing.Point(3, 545)
        Me._logging_boonton_rtb.Name = "_logging_boonton_rtb"
        Me._logging_boonton_rtb.Size = New System.Drawing.Size(1507, 191)
        Me._logging_boonton_rtb.TabIndex = 22
        Me._logging_boonton_rtb.Text = ""
        '
        'TabPage5
        '
        Me.TabPage5.BackColor = System.Drawing.Color.White
        Me.TabPage5.Controls.Add(Me.Read_VI_All)
        Me.TabPage5.Controls.Add(Me.Panel2)
        Me.TabPage5.Controls.Add(Me.Panel1)
        Me.TabPage5.Controls.Add(Me.ps_odp8354_rtb_clear_bt)
        Me.TabPage5.Controls.Add(Me.ps_odp8354_rtb)
        Me.TabPage5.Location = New System.Drawing.Point(4, 22)
        Me.TabPage5.Name = "TabPage5"
        Me.TabPage5.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage5.Size = New System.Drawing.Size(1513, 739)
        Me.TabPage5.TabIndex = 5
        Me.TabPage5.Text = "Power Supply ODP8354"
        '
        'Read_VI_All
        '
        Me.Read_VI_All.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.Read_VI_All.CustomBackColor = Nothing
        Me.Read_VI_All.CustomFocusColor = Nothing
        Me.Read_VI_All.CustomHoverColor = Nothing
        Me.Read_VI_All.CustomOutlineColor = Nothing
        Me.Read_VI_All.CustomTextColor = Nothing
        Me.Read_VI_All.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.[Default]
        Me.Read_VI_All.Depth = 0
        Me.Read_VI_All.HighEmphasis = True
        Me.Read_VI_All.Icon = Nothing
        Me.Read_VI_All.Location = New System.Drawing.Point(94, 500)
        Me.Read_VI_All.Margin = New System.Windows.Forms.Padding(4, 6, 4, 6)
        Me.Read_VI_All.MouseState = MaterialSkin.MouseState.HOVER
        Me.Read_VI_All.Name = "Read_VI_All"
        Me.Read_VI_All.NoAccentTextColor = System.Drawing.Color.Empty
        Me.Read_VI_All.Size = New System.Drawing.Size(111, 36)
        Me.Read_VI_All.TabIndex = 29
        Me.Read_VI_All.Text = "READ V/I All"
        Me.Read_VI_All.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained
        Me.Read_VI_All.UseAccentColor = False
        Me.Read_VI_All.UseCustomColors = False
        Me.Read_VI_All.UseVisualStyleBackColor = True
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.TableLayoutPanel5)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel2.Location = New System.Drawing.Point(3, 56)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(1507, 445)
        Me.Panel2.TabIndex = 28
        '
        'TableLayoutPanel5
        '
        Me.TableLayoutPanel5.ColumnCount = 4
        Me.TableLayoutPanel5.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.TableLayoutPanel5.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.TableLayoutPanel5.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.TableLayoutPanel5.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.TableLayoutPanel5.Controls.Add(Me.Panel7, 3, 0)
        Me.TableLayoutPanel5.Controls.Add(Me.Panel5, 2, 0)
        Me.TableLayoutPanel5.Controls.Add(Me.Panel4, 1, 0)
        Me.TableLayoutPanel5.Controls.Add(Me.Panel3, 0, 0)
        Me.TableLayoutPanel5.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel5.Location = New System.Drawing.Point(0, 0)
        Me.TableLayoutPanel5.Name = "TableLayoutPanel5"
        Me.TableLayoutPanel5.RowCount = 1
        Me.TableLayoutPanel5.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel5.Size = New System.Drawing.Size(1507, 445)
        Me.TableLayoutPanel5.TabIndex = 0
        '
        'Panel7
        '
        Me.Panel7.Controls.Add(Me.Read_CH4_V_I_Bt)
        Me.Panel7.Controls.Add(Me.OUTPUT_Ch4_Bt)
        Me.Panel7.Controls.Add(Me.Set_CH4_V_I_Bt)
        Me.Panel7.Controls.Add(Me.CH4_Current_Limit_txb)
        Me.Panel7.Controls.Add(Me.CH4_Current_txb)
        Me.Panel7.Controls.Add(Me.CH4_Voltage_Limit_txb)
        Me.Panel7.Controls.Add(Me.CH4_Voltage_txb)
        Me.Panel7.Controls.Add(Me.MaterialDivider4)
        Me.Panel7.Controls.Add(Me.MaterialLabel4)
        Me.Panel7.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel7.Location = New System.Drawing.Point(1131, 3)
        Me.Panel7.Name = "Panel7"
        Me.Panel7.Size = New System.Drawing.Size(373, 439)
        Me.Panel7.TabIndex = 3
        '
        'Read_CH4_V_I_Bt
        '
        Me.Read_CH4_V_I_Bt.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.Read_CH4_V_I_Bt.CustomBackColor = Nothing
        Me.Read_CH4_V_I_Bt.CustomFocusColor = Nothing
        Me.Read_CH4_V_I_Bt.CustomHoverColor = Nothing
        Me.Read_CH4_V_I_Bt.CustomOutlineColor = Nothing
        Me.Read_CH4_V_I_Bt.CustomTextColor = Nothing
        Me.Read_CH4_V_I_Bt.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.[Default]
        Me.Read_CH4_V_I_Bt.Depth = 0
        Me.Read_CH4_V_I_Bt.HighEmphasis = True
        Me.Read_CH4_V_I_Bt.Icon = Nothing
        Me.Read_CH4_V_I_Bt.Location = New System.Drawing.Point(4, 302)
        Me.Read_CH4_V_I_Bt.Margin = New System.Windows.Forms.Padding(4, 6, 4, 6)
        Me.Read_CH4_V_I_Bt.MouseState = MaterialSkin.MouseState.HOVER
        Me.Read_CH4_V_I_Bt.Name = "Read_CH4_V_I_Bt"
        Me.Read_CH4_V_I_Bt.NoAccentTextColor = System.Drawing.Color.Empty
        Me.Read_CH4_V_I_Bt.Size = New System.Drawing.Size(82, 36)
        Me.Read_CH4_V_I_Bt.TabIndex = 28
        Me.Read_CH4_V_I_Bt.Text = "READ V/I"
        Me.Read_CH4_V_I_Bt.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained
        Me.Read_CH4_V_I_Bt.UseAccentColor = False
        Me.Read_CH4_V_I_Bt.UseCustomColors = False
        Me.Read_CH4_V_I_Bt.UseVisualStyleBackColor = True
        '
        'OUTPUT_Ch4_Bt
        '
        Me.OUTPUT_Ch4_Bt.AutoSize = True
        Me.OUTPUT_Ch4_Bt.Depth = 0
        Me.OUTPUT_Ch4_Bt.Location = New System.Drawing.Point(131, 254)
        Me.OUTPUT_Ch4_Bt.Margin = New System.Windows.Forms.Padding(0)
        Me.OUTPUT_Ch4_Bt.MouseLocation = New System.Drawing.Point(-1, -1)
        Me.OUTPUT_Ch4_Bt.MouseState = MaterialSkin.MouseState.HOVER
        Me.OUTPUT_Ch4_Bt.Name = "OUTPUT_Ch4_Bt"
        Me.OUTPUT_Ch4_Bt.Ripple = True
        Me.OUTPUT_Ch4_Bt.Size = New System.Drawing.Size(106, 37)
        Me.OUTPUT_Ch4_Bt.TabIndex = 27
        Me.OUTPUT_Ch4_Bt.Text = "Output"
        Me.OUTPUT_Ch4_Bt.UseVisualStyleBackColor = True
        '
        'Set_CH4_V_I_Bt
        '
        Me.Set_CH4_V_I_Bt.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.Set_CH4_V_I_Bt.CustomBackColor = Nothing
        Me.Set_CH4_V_I_Bt.CustomFocusColor = Nothing
        Me.Set_CH4_V_I_Bt.CustomHoverColor = Nothing
        Me.Set_CH4_V_I_Bt.CustomOutlineColor = Nothing
        Me.Set_CH4_V_I_Bt.CustomTextColor = Nothing
        Me.Set_CH4_V_I_Bt.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.[Default]
        Me.Set_CH4_V_I_Bt.Depth = 0
        Me.Set_CH4_V_I_Bt.HighEmphasis = True
        Me.Set_CH4_V_I_Bt.Icon = Nothing
        Me.Set_CH4_V_I_Bt.Location = New System.Drawing.Point(4, 254)
        Me.Set_CH4_V_I_Bt.Margin = New System.Windows.Forms.Padding(4, 6, 4, 6)
        Me.Set_CH4_V_I_Bt.MouseState = MaterialSkin.MouseState.HOVER
        Me.Set_CH4_V_I_Bt.Name = "Set_CH4_V_I_Bt"
        Me.Set_CH4_V_I_Bt.NoAccentTextColor = System.Drawing.Color.Empty
        Me.Set_CH4_V_I_Bt.Size = New System.Drawing.Size(64, 36)
        Me.Set_CH4_V_I_Bt.TabIndex = 11
        Me.Set_CH4_V_I_Bt.Text = "SET"
        Me.Set_CH4_V_I_Bt.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained
        Me.Set_CH4_V_I_Bt.UseAccentColor = False
        Me.Set_CH4_V_I_Bt.UseCustomColors = False
        Me.Set_CH4_V_I_Bt.UseVisualStyleBackColor = True
        '
        'CH4_Current_Limit_txb
        '
        Me.CH4_Current_Limit_txb.AnimateReadOnly = False
        Me.CH4_Current_Limit_txb.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.None
        Me.CH4_Current_Limit_txb.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.None
        Me.CH4_Current_Limit_txb.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.CH4_Current_Limit_txb.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal
        Me.CH4_Current_Limit_txb.Depth = 0
        Me.CH4_Current_Limit_txb.Dock = System.Windows.Forms.DockStyle.Top
        Me.CH4_Current_Limit_txb.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        Me.CH4_Current_Limit_txb.HelperText = "Voltage"
        Me.CH4_Current_Limit_txb.HideSelection = True
        Me.CH4_Current_Limit_txb.Hint = "Please fill the voltage limit(A)"
        Me.CH4_Current_Limit_txb.LeadingIcon = Nothing
        Me.CH4_Current_Limit_txb.Location = New System.Drawing.Point(0, 197)
        Me.CH4_Current_Limit_txb.Margin = New System.Windows.Forms.Padding(10)
        Me.CH4_Current_Limit_txb.MaxLength = 32767
        Me.CH4_Current_Limit_txb.MouseState = MaterialSkin.MouseState.OUT
        Me.CH4_Current_Limit_txb.Name = "CH4_Current_Limit_txb"
        Me.CH4_Current_Limit_txb.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.CH4_Current_Limit_txb.PrefixSuffixText = Nothing
        Me.CH4_Current_Limit_txb.ReadOnly = False
        Me.CH4_Current_Limit_txb.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.CH4_Current_Limit_txb.SelectedText = ""
        Me.CH4_Current_Limit_txb.SelectionLength = 0
        Me.CH4_Current_Limit_txb.SelectionStart = 0
        Me.CH4_Current_Limit_txb.ShortcutsEnabled = True
        Me.CH4_Current_Limit_txb.Size = New System.Drawing.Size(373, 48)
        Me.CH4_Current_Limit_txb.TabIndex = 6
        Me.CH4_Current_Limit_txb.TabStop = False
        Me.CH4_Current_Limit_txb.Text = "5"
        Me.CH4_Current_Limit_txb.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.CH4_Current_Limit_txb.TrailingIcon = Nothing
        Me.CH4_Current_Limit_txb.UseSystemPasswordChar = False
        '
        'CH4_Current_txb
        '
        Me.CH4_Current_txb.AnimateReadOnly = False
        Me.CH4_Current_txb.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.None
        Me.CH4_Current_txb.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.None
        Me.CH4_Current_txb.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.CH4_Current_txb.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal
        Me.CH4_Current_txb.Depth = 0
        Me.CH4_Current_txb.Dock = System.Windows.Forms.DockStyle.Top
        Me.CH4_Current_txb.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        Me.CH4_Current_txb.HelperText = "Voltage"
        Me.CH4_Current_txb.HideSelection = True
        Me.CH4_Current_txb.Hint = "Please fill the current(A)"
        Me.CH4_Current_txb.LeadingIcon = Nothing
        Me.CH4_Current_txb.Location = New System.Drawing.Point(0, 149)
        Me.CH4_Current_txb.Margin = New System.Windows.Forms.Padding(10)
        Me.CH4_Current_txb.MaxLength = 32767
        Me.CH4_Current_txb.MouseState = MaterialSkin.MouseState.OUT
        Me.CH4_Current_txb.Name = "CH4_Current_txb"
        Me.CH4_Current_txb.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.CH4_Current_txb.PrefixSuffixText = Nothing
        Me.CH4_Current_txb.ReadOnly = False
        Me.CH4_Current_txb.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.CH4_Current_txb.SelectedText = ""
        Me.CH4_Current_txb.SelectionLength = 0
        Me.CH4_Current_txb.SelectionStart = 0
        Me.CH4_Current_txb.ShortcutsEnabled = True
        Me.CH4_Current_txb.Size = New System.Drawing.Size(373, 48)
        Me.CH4_Current_txb.TabIndex = 5
        Me.CH4_Current_txb.TabStop = False
        Me.CH4_Current_txb.Text = "0.5"
        Me.CH4_Current_txb.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.CH4_Current_txb.TrailingIcon = Nothing
        Me.CH4_Current_txb.UseSystemPasswordChar = False
        '
        'CH4_Voltage_Limit_txb
        '
        Me.CH4_Voltage_Limit_txb.AnimateReadOnly = False
        Me.CH4_Voltage_Limit_txb.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.None
        Me.CH4_Voltage_Limit_txb.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.None
        Me.CH4_Voltage_Limit_txb.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.CH4_Voltage_Limit_txb.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal
        Me.CH4_Voltage_Limit_txb.Depth = 0
        Me.CH4_Voltage_Limit_txb.Dock = System.Windows.Forms.DockStyle.Top
        Me.CH4_Voltage_Limit_txb.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        Me.CH4_Voltage_Limit_txb.HelperText = "Voltage"
        Me.CH4_Voltage_Limit_txb.HideSelection = True
        Me.CH4_Voltage_Limit_txb.Hint = "Please fill the voltage limit(V)"
        Me.CH4_Voltage_Limit_txb.LeadingIcon = Nothing
        Me.CH4_Voltage_Limit_txb.Location = New System.Drawing.Point(0, 101)
        Me.CH4_Voltage_Limit_txb.Margin = New System.Windows.Forms.Padding(10)
        Me.CH4_Voltage_Limit_txb.MaxLength = 32767
        Me.CH4_Voltage_Limit_txb.MouseState = MaterialSkin.MouseState.OUT
        Me.CH4_Voltage_Limit_txb.Name = "CH4_Voltage_Limit_txb"
        Me.CH4_Voltage_Limit_txb.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.CH4_Voltage_Limit_txb.PrefixSuffixText = Nothing
        Me.CH4_Voltage_Limit_txb.ReadOnly = False
        Me.CH4_Voltage_Limit_txb.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.CH4_Voltage_Limit_txb.SelectedText = ""
        Me.CH4_Voltage_Limit_txb.SelectionLength = 0
        Me.CH4_Voltage_Limit_txb.SelectionStart = 0
        Me.CH4_Voltage_Limit_txb.ShortcutsEnabled = True
        Me.CH4_Voltage_Limit_txb.Size = New System.Drawing.Size(373, 48)
        Me.CH4_Voltage_Limit_txb.TabIndex = 4
        Me.CH4_Voltage_Limit_txb.TabStop = False
        Me.CH4_Voltage_Limit_txb.Text = "5"
        Me.CH4_Voltage_Limit_txb.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.CH4_Voltage_Limit_txb.TrailingIcon = Nothing
        Me.CH4_Voltage_Limit_txb.UseSystemPasswordChar = False
        '
        'CH4_Voltage_txb
        '
        Me.CH4_Voltage_txb.AnimateReadOnly = False
        Me.CH4_Voltage_txb.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.None
        Me.CH4_Voltage_txb.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.None
        Me.CH4_Voltage_txb.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.CH4_Voltage_txb.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal
        Me.CH4_Voltage_txb.Depth = 0
        Me.CH4_Voltage_txb.Dock = System.Windows.Forms.DockStyle.Top
        Me.CH4_Voltage_txb.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        Me.CH4_Voltage_txb.HelperText = "Voltage"
        Me.CH4_Voltage_txb.HideSelection = True
        Me.CH4_Voltage_txb.Hint = "Please fill the voltage(V)"
        Me.CH4_Voltage_txb.LeadingIcon = Nothing
        Me.CH4_Voltage_txb.Location = New System.Drawing.Point(0, 53)
        Me.CH4_Voltage_txb.Margin = New System.Windows.Forms.Padding(10)
        Me.CH4_Voltage_txb.MaxLength = 32767
        Me.CH4_Voltage_txb.MouseState = MaterialSkin.MouseState.OUT
        Me.CH4_Voltage_txb.Name = "CH4_Voltage_txb"
        Me.CH4_Voltage_txb.Padding = New System.Windows.Forms.Padding(10)
        Me.CH4_Voltage_txb.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.CH4_Voltage_txb.PrefixSuffixText = Nothing
        Me.CH4_Voltage_txb.ReadOnly = False
        Me.CH4_Voltage_txb.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.CH4_Voltage_txb.SelectedText = ""
        Me.CH4_Voltage_txb.SelectionLength = 0
        Me.CH4_Voltage_txb.SelectionStart = 0
        Me.CH4_Voltage_txb.ShortcutsEnabled = True
        Me.CH4_Voltage_txb.Size = New System.Drawing.Size(373, 48)
        Me.CH4_Voltage_txb.TabIndex = 3
        Me.CH4_Voltage_txb.TabStop = False
        Me.CH4_Voltage_txb.Text = "4"
        Me.CH4_Voltage_txb.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.CH4_Voltage_txb.TrailingIcon = Nothing
        Me.CH4_Voltage_txb.UseSystemPasswordChar = False
        '
        'MaterialDivider4
        '
        Me.MaterialDivider4.BackColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.MaterialDivider4.Depth = 0
        Me.MaterialDivider4.Dock = System.Windows.Forms.DockStyle.Top
        Me.MaterialDivider4.Location = New System.Drawing.Point(0, 50)
        Me.MaterialDivider4.MouseState = MaterialSkin.MouseState.HOVER
        Me.MaterialDivider4.Name = "MaterialDivider4"
        Me.MaterialDivider4.Size = New System.Drawing.Size(373, 3)
        Me.MaterialDivider4.TabIndex = 2
        Me.MaterialDivider4.Text = "MaterialDivider4"
        '
        'MaterialLabel4
        '
        Me.MaterialLabel4.CustomBackColor = System.Drawing.Color.Empty
        Me.MaterialLabel4.CustomTextColor = Nothing
        Me.MaterialLabel4.Depth = 0
        Me.MaterialLabel4.Dock = System.Windows.Forms.DockStyle.Top
        Me.MaterialLabel4.Font = New System.Drawing.Font("Roboto", 34.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel)
        Me.MaterialLabel4.FontType = MaterialSkin.MaterialSkinManager.fontType.H4
        Me.MaterialLabel4.Location = New System.Drawing.Point(0, 0)
        Me.MaterialLabel4.MouseState = MaterialSkin.MouseState.HOVER
        Me.MaterialLabel4.Name = "MaterialLabel4"
        Me.MaterialLabel4.Size = New System.Drawing.Size(373, 50)
        Me.MaterialLabel4.TabIndex = 1
        Me.MaterialLabel4.Text = "CH4"
        Me.MaterialLabel4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.MaterialLabel4.UseCustomBackColor = False
        '
        'Panel5
        '
        Me.Panel5.Controls.Add(Me.Read_CH3_V_I_Bt)
        Me.Panel5.Controls.Add(Me.OUTPUT_Ch3_Bt)
        Me.Panel5.Controls.Add(Me.Set_CH3_V_I_Bt)
        Me.Panel5.Controls.Add(Me.CH3_Current_Limit_txb)
        Me.Panel5.Controls.Add(Me.CH3_Current_txb)
        Me.Panel5.Controls.Add(Me.CH3_Voltage_Limit_txb)
        Me.Panel5.Controls.Add(Me.CH3_Voltage_txb)
        Me.Panel5.Controls.Add(Me.MaterialDivider3)
        Me.Panel5.Controls.Add(Me.MaterialLabel3)
        Me.Panel5.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel5.Location = New System.Drawing.Point(755, 3)
        Me.Panel5.Name = "Panel5"
        Me.Panel5.Size = New System.Drawing.Size(370, 439)
        Me.Panel5.TabIndex = 2
        '
        'Read_CH3_V_I_Bt
        '
        Me.Read_CH3_V_I_Bt.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.Read_CH3_V_I_Bt.CustomBackColor = Nothing
        Me.Read_CH3_V_I_Bt.CustomFocusColor = Nothing
        Me.Read_CH3_V_I_Bt.CustomHoverColor = Nothing
        Me.Read_CH3_V_I_Bt.CustomOutlineColor = Nothing
        Me.Read_CH3_V_I_Bt.CustomTextColor = Nothing
        Me.Read_CH3_V_I_Bt.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.[Default]
        Me.Read_CH3_V_I_Bt.Depth = 0
        Me.Read_CH3_V_I_Bt.HighEmphasis = True
        Me.Read_CH3_V_I_Bt.Icon = Nothing
        Me.Read_CH3_V_I_Bt.Location = New System.Drawing.Point(4, 302)
        Me.Read_CH3_V_I_Bt.Margin = New System.Windows.Forms.Padding(4, 6, 4, 6)
        Me.Read_CH3_V_I_Bt.MouseState = MaterialSkin.MouseState.HOVER
        Me.Read_CH3_V_I_Bt.Name = "Read_CH3_V_I_Bt"
        Me.Read_CH3_V_I_Bt.NoAccentTextColor = System.Drawing.Color.Empty
        Me.Read_CH3_V_I_Bt.Size = New System.Drawing.Size(82, 36)
        Me.Read_CH3_V_I_Bt.TabIndex = 28
        Me.Read_CH3_V_I_Bt.Text = "READ V/I"
        Me.Read_CH3_V_I_Bt.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained
        Me.Read_CH3_V_I_Bt.UseAccentColor = False
        Me.Read_CH3_V_I_Bt.UseCustomColors = False
        Me.Read_CH3_V_I_Bt.UseVisualStyleBackColor = True
        '
        'OUTPUT_Ch3_Bt
        '
        Me.OUTPUT_Ch3_Bt.AutoSize = True
        Me.OUTPUT_Ch3_Bt.Depth = 0
        Me.OUTPUT_Ch3_Bt.Location = New System.Drawing.Point(131, 254)
        Me.OUTPUT_Ch3_Bt.Margin = New System.Windows.Forms.Padding(0)
        Me.OUTPUT_Ch3_Bt.MouseLocation = New System.Drawing.Point(-1, -1)
        Me.OUTPUT_Ch3_Bt.MouseState = MaterialSkin.MouseState.HOVER
        Me.OUTPUT_Ch3_Bt.Name = "OUTPUT_Ch3_Bt"
        Me.OUTPUT_Ch3_Bt.Ripple = True
        Me.OUTPUT_Ch3_Bt.Size = New System.Drawing.Size(106, 37)
        Me.OUTPUT_Ch3_Bt.TabIndex = 27
        Me.OUTPUT_Ch3_Bt.Text = "Output"
        Me.OUTPUT_Ch3_Bt.UseVisualStyleBackColor = True
        '
        'Set_CH3_V_I_Bt
        '
        Me.Set_CH3_V_I_Bt.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.Set_CH3_V_I_Bt.CustomBackColor = Nothing
        Me.Set_CH3_V_I_Bt.CustomFocusColor = Nothing
        Me.Set_CH3_V_I_Bt.CustomHoverColor = Nothing
        Me.Set_CH3_V_I_Bt.CustomOutlineColor = Nothing
        Me.Set_CH3_V_I_Bt.CustomTextColor = Nothing
        Me.Set_CH3_V_I_Bt.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.[Default]
        Me.Set_CH3_V_I_Bt.Depth = 0
        Me.Set_CH3_V_I_Bt.HighEmphasis = True
        Me.Set_CH3_V_I_Bt.Icon = Nothing
        Me.Set_CH3_V_I_Bt.Location = New System.Drawing.Point(4, 254)
        Me.Set_CH3_V_I_Bt.Margin = New System.Windows.Forms.Padding(4, 6, 4, 6)
        Me.Set_CH3_V_I_Bt.MouseState = MaterialSkin.MouseState.HOVER
        Me.Set_CH3_V_I_Bt.Name = "Set_CH3_V_I_Bt"
        Me.Set_CH3_V_I_Bt.NoAccentTextColor = System.Drawing.Color.Empty
        Me.Set_CH3_V_I_Bt.Size = New System.Drawing.Size(64, 36)
        Me.Set_CH3_V_I_Bt.TabIndex = 11
        Me.Set_CH3_V_I_Bt.Text = "SET"
        Me.Set_CH3_V_I_Bt.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained
        Me.Set_CH3_V_I_Bt.UseAccentColor = False
        Me.Set_CH3_V_I_Bt.UseCustomColors = False
        Me.Set_CH3_V_I_Bt.UseVisualStyleBackColor = True
        '
        'CH3_Current_Limit_txb
        '
        Me.CH3_Current_Limit_txb.AnimateReadOnly = False
        Me.CH3_Current_Limit_txb.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.None
        Me.CH3_Current_Limit_txb.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.None
        Me.CH3_Current_Limit_txb.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.CH3_Current_Limit_txb.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal
        Me.CH3_Current_Limit_txb.Depth = 0
        Me.CH3_Current_Limit_txb.Dock = System.Windows.Forms.DockStyle.Top
        Me.CH3_Current_Limit_txb.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        Me.CH3_Current_Limit_txb.HelperText = "Voltage"
        Me.CH3_Current_Limit_txb.HideSelection = True
        Me.CH3_Current_Limit_txb.Hint = "Please fill the voltage limit(A)"
        Me.CH3_Current_Limit_txb.LeadingIcon = Nothing
        Me.CH3_Current_Limit_txb.Location = New System.Drawing.Point(0, 197)
        Me.CH3_Current_Limit_txb.Margin = New System.Windows.Forms.Padding(10)
        Me.CH3_Current_Limit_txb.MaxLength = 32767
        Me.CH3_Current_Limit_txb.MouseState = MaterialSkin.MouseState.OUT
        Me.CH3_Current_Limit_txb.Name = "CH3_Current_Limit_txb"
        Me.CH3_Current_Limit_txb.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.CH3_Current_Limit_txb.PrefixSuffixText = Nothing
        Me.CH3_Current_Limit_txb.ReadOnly = False
        Me.CH3_Current_Limit_txb.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.CH3_Current_Limit_txb.SelectedText = ""
        Me.CH3_Current_Limit_txb.SelectionLength = 0
        Me.CH3_Current_Limit_txb.SelectionStart = 0
        Me.CH3_Current_Limit_txb.ShortcutsEnabled = True
        Me.CH3_Current_Limit_txb.Size = New System.Drawing.Size(370, 48)
        Me.CH3_Current_Limit_txb.TabIndex = 6
        Me.CH3_Current_Limit_txb.TabStop = False
        Me.CH3_Current_Limit_txb.Text = "5"
        Me.CH3_Current_Limit_txb.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.CH3_Current_Limit_txb.TrailingIcon = Nothing
        Me.CH3_Current_Limit_txb.UseSystemPasswordChar = False
        '
        'CH3_Current_txb
        '
        Me.CH3_Current_txb.AnimateReadOnly = False
        Me.CH3_Current_txb.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.None
        Me.CH3_Current_txb.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.None
        Me.CH3_Current_txb.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.CH3_Current_txb.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal
        Me.CH3_Current_txb.Depth = 0
        Me.CH3_Current_txb.Dock = System.Windows.Forms.DockStyle.Top
        Me.CH3_Current_txb.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        Me.CH3_Current_txb.HelperText = "Voltage"
        Me.CH3_Current_txb.HideSelection = True
        Me.CH3_Current_txb.Hint = "Please fill the current(A)"
        Me.CH3_Current_txb.LeadingIcon = Nothing
        Me.CH3_Current_txb.Location = New System.Drawing.Point(0, 149)
        Me.CH3_Current_txb.Margin = New System.Windows.Forms.Padding(10)
        Me.CH3_Current_txb.MaxLength = 32767
        Me.CH3_Current_txb.MouseState = MaterialSkin.MouseState.OUT
        Me.CH3_Current_txb.Name = "CH3_Current_txb"
        Me.CH3_Current_txb.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.CH3_Current_txb.PrefixSuffixText = Nothing
        Me.CH3_Current_txb.ReadOnly = False
        Me.CH3_Current_txb.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.CH3_Current_txb.SelectedText = ""
        Me.CH3_Current_txb.SelectionLength = 0
        Me.CH3_Current_txb.SelectionStart = 0
        Me.CH3_Current_txb.ShortcutsEnabled = True
        Me.CH3_Current_txb.Size = New System.Drawing.Size(370, 48)
        Me.CH3_Current_txb.TabIndex = 5
        Me.CH3_Current_txb.TabStop = False
        Me.CH3_Current_txb.Text = "0.5"
        Me.CH3_Current_txb.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.CH3_Current_txb.TrailingIcon = Nothing
        Me.CH3_Current_txb.UseSystemPasswordChar = False
        '
        'CH3_Voltage_Limit_txb
        '
        Me.CH3_Voltage_Limit_txb.AnimateReadOnly = False
        Me.CH3_Voltage_Limit_txb.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.None
        Me.CH3_Voltage_Limit_txb.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.None
        Me.CH3_Voltage_Limit_txb.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.CH3_Voltage_Limit_txb.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal
        Me.CH3_Voltage_Limit_txb.Depth = 0
        Me.CH3_Voltage_Limit_txb.Dock = System.Windows.Forms.DockStyle.Top
        Me.CH3_Voltage_Limit_txb.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        Me.CH3_Voltage_Limit_txb.HelperText = "Voltage"
        Me.CH3_Voltage_Limit_txb.HideSelection = True
        Me.CH3_Voltage_Limit_txb.Hint = "Please fill the voltage limit(V)"
        Me.CH3_Voltage_Limit_txb.LeadingIcon = Nothing
        Me.CH3_Voltage_Limit_txb.Location = New System.Drawing.Point(0, 101)
        Me.CH3_Voltage_Limit_txb.Margin = New System.Windows.Forms.Padding(10)
        Me.CH3_Voltage_Limit_txb.MaxLength = 32767
        Me.CH3_Voltage_Limit_txb.MouseState = MaterialSkin.MouseState.OUT
        Me.CH3_Voltage_Limit_txb.Name = "CH3_Voltage_Limit_txb"
        Me.CH3_Voltage_Limit_txb.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.CH3_Voltage_Limit_txb.PrefixSuffixText = Nothing
        Me.CH3_Voltage_Limit_txb.ReadOnly = False
        Me.CH3_Voltage_Limit_txb.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.CH3_Voltage_Limit_txb.SelectedText = ""
        Me.CH3_Voltage_Limit_txb.SelectionLength = 0
        Me.CH3_Voltage_Limit_txb.SelectionStart = 0
        Me.CH3_Voltage_Limit_txb.ShortcutsEnabled = True
        Me.CH3_Voltage_Limit_txb.Size = New System.Drawing.Size(370, 48)
        Me.CH3_Voltage_Limit_txb.TabIndex = 4
        Me.CH3_Voltage_Limit_txb.TabStop = False
        Me.CH3_Voltage_Limit_txb.Text = "5"
        Me.CH3_Voltage_Limit_txb.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.CH3_Voltage_Limit_txb.TrailingIcon = Nothing
        Me.CH3_Voltage_Limit_txb.UseSystemPasswordChar = False
        '
        'CH3_Voltage_txb
        '
        Me.CH3_Voltage_txb.AnimateReadOnly = False
        Me.CH3_Voltage_txb.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.None
        Me.CH3_Voltage_txb.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.None
        Me.CH3_Voltage_txb.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.CH3_Voltage_txb.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal
        Me.CH3_Voltage_txb.Depth = 0
        Me.CH3_Voltage_txb.Dock = System.Windows.Forms.DockStyle.Top
        Me.CH3_Voltage_txb.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        Me.CH3_Voltage_txb.HelperText = "Voltage"
        Me.CH3_Voltage_txb.HideSelection = True
        Me.CH3_Voltage_txb.Hint = "Please fill the voltage(V)"
        Me.CH3_Voltage_txb.LeadingIcon = Nothing
        Me.CH3_Voltage_txb.Location = New System.Drawing.Point(0, 53)
        Me.CH3_Voltage_txb.Margin = New System.Windows.Forms.Padding(10)
        Me.CH3_Voltage_txb.MaxLength = 32767
        Me.CH3_Voltage_txb.MouseState = MaterialSkin.MouseState.OUT
        Me.CH3_Voltage_txb.Name = "CH3_Voltage_txb"
        Me.CH3_Voltage_txb.Padding = New System.Windows.Forms.Padding(10)
        Me.CH3_Voltage_txb.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.CH3_Voltage_txb.PrefixSuffixText = Nothing
        Me.CH3_Voltage_txb.ReadOnly = False
        Me.CH3_Voltage_txb.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.CH3_Voltage_txb.SelectedText = ""
        Me.CH3_Voltage_txb.SelectionLength = 0
        Me.CH3_Voltage_txb.SelectionStart = 0
        Me.CH3_Voltage_txb.ShortcutsEnabled = True
        Me.CH3_Voltage_txb.Size = New System.Drawing.Size(370, 48)
        Me.CH3_Voltage_txb.TabIndex = 3
        Me.CH3_Voltage_txb.TabStop = False
        Me.CH3_Voltage_txb.Text = "4"
        Me.CH3_Voltage_txb.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.CH3_Voltage_txb.TrailingIcon = Nothing
        Me.CH3_Voltage_txb.UseSystemPasswordChar = False
        '
        'MaterialDivider3
        '
        Me.MaterialDivider3.BackColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.MaterialDivider3.Depth = 0
        Me.MaterialDivider3.Dock = System.Windows.Forms.DockStyle.Top
        Me.MaterialDivider3.Location = New System.Drawing.Point(0, 50)
        Me.MaterialDivider3.MouseState = MaterialSkin.MouseState.HOVER
        Me.MaterialDivider3.Name = "MaterialDivider3"
        Me.MaterialDivider3.Size = New System.Drawing.Size(370, 3)
        Me.MaterialDivider3.TabIndex = 2
        Me.MaterialDivider3.Text = "MaterialDivider3"
        '
        'MaterialLabel3
        '
        Me.MaterialLabel3.CustomBackColor = System.Drawing.Color.Empty
        Me.MaterialLabel3.CustomTextColor = Nothing
        Me.MaterialLabel3.Depth = 0
        Me.MaterialLabel3.Dock = System.Windows.Forms.DockStyle.Top
        Me.MaterialLabel3.Font = New System.Drawing.Font("Roboto", 34.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel)
        Me.MaterialLabel3.FontType = MaterialSkin.MaterialSkinManager.fontType.H4
        Me.MaterialLabel3.Location = New System.Drawing.Point(0, 0)
        Me.MaterialLabel3.MouseState = MaterialSkin.MouseState.HOVER
        Me.MaterialLabel3.Name = "MaterialLabel3"
        Me.MaterialLabel3.Size = New System.Drawing.Size(370, 50)
        Me.MaterialLabel3.TabIndex = 1
        Me.MaterialLabel3.Text = "CH3"
        Me.MaterialLabel3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.MaterialLabel3.UseCustomBackColor = False
        '
        'Panel4
        '
        Me.Panel4.Controls.Add(Me.Read_CH2_V_I_Bt)
        Me.Panel4.Controls.Add(Me.OUTPUT_Ch2_Bt)
        Me.Panel4.Controls.Add(Me.Set_CH2_V_I_Bt)
        Me.Panel4.Controls.Add(Me.CH2_Current_Limit_txb)
        Me.Panel4.Controls.Add(Me.CH2_Current_txb)
        Me.Panel4.Controls.Add(Me.CH2_Voltage_Limit_txb)
        Me.Panel4.Controls.Add(Me.CH2_Voltage_txb)
        Me.Panel4.Controls.Add(Me.MaterialDivider2)
        Me.Panel4.Controls.Add(Me.MaterialLabel2)
        Me.Panel4.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel4.Location = New System.Drawing.Point(379, 3)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(370, 439)
        Me.Panel4.TabIndex = 1
        '
        'Read_CH2_V_I_Bt
        '
        Me.Read_CH2_V_I_Bt.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.Read_CH2_V_I_Bt.CustomBackColor = Nothing
        Me.Read_CH2_V_I_Bt.CustomFocusColor = Nothing
        Me.Read_CH2_V_I_Bt.CustomHoverColor = Nothing
        Me.Read_CH2_V_I_Bt.CustomOutlineColor = Nothing
        Me.Read_CH2_V_I_Bt.CustomTextColor = Nothing
        Me.Read_CH2_V_I_Bt.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.[Default]
        Me.Read_CH2_V_I_Bt.Depth = 0
        Me.Read_CH2_V_I_Bt.HighEmphasis = True
        Me.Read_CH2_V_I_Bt.Icon = Nothing
        Me.Read_CH2_V_I_Bt.Location = New System.Drawing.Point(4, 302)
        Me.Read_CH2_V_I_Bt.Margin = New System.Windows.Forms.Padding(4, 6, 4, 6)
        Me.Read_CH2_V_I_Bt.MouseState = MaterialSkin.MouseState.HOVER
        Me.Read_CH2_V_I_Bt.Name = "Read_CH2_V_I_Bt"
        Me.Read_CH2_V_I_Bt.NoAccentTextColor = System.Drawing.Color.Empty
        Me.Read_CH2_V_I_Bt.Size = New System.Drawing.Size(82, 36)
        Me.Read_CH2_V_I_Bt.TabIndex = 28
        Me.Read_CH2_V_I_Bt.Text = "READ V/I"
        Me.Read_CH2_V_I_Bt.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained
        Me.Read_CH2_V_I_Bt.UseAccentColor = False
        Me.Read_CH2_V_I_Bt.UseCustomColors = False
        Me.Read_CH2_V_I_Bt.UseVisualStyleBackColor = True
        '
        'OUTPUT_Ch2_Bt
        '
        Me.OUTPUT_Ch2_Bt.AutoSize = True
        Me.OUTPUT_Ch2_Bt.Depth = 0
        Me.OUTPUT_Ch2_Bt.Location = New System.Drawing.Point(131, 254)
        Me.OUTPUT_Ch2_Bt.Margin = New System.Windows.Forms.Padding(0)
        Me.OUTPUT_Ch2_Bt.MouseLocation = New System.Drawing.Point(-1, -1)
        Me.OUTPUT_Ch2_Bt.MouseState = MaterialSkin.MouseState.HOVER
        Me.OUTPUT_Ch2_Bt.Name = "OUTPUT_Ch2_Bt"
        Me.OUTPUT_Ch2_Bt.Ripple = True
        Me.OUTPUT_Ch2_Bt.Size = New System.Drawing.Size(106, 37)
        Me.OUTPUT_Ch2_Bt.TabIndex = 27
        Me.OUTPUT_Ch2_Bt.Text = "Output"
        Me.OUTPUT_Ch2_Bt.UseVisualStyleBackColor = True
        '
        'Set_CH2_V_I_Bt
        '
        Me.Set_CH2_V_I_Bt.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.Set_CH2_V_I_Bt.CustomBackColor = Nothing
        Me.Set_CH2_V_I_Bt.CustomFocusColor = Nothing
        Me.Set_CH2_V_I_Bt.CustomHoverColor = Nothing
        Me.Set_CH2_V_I_Bt.CustomOutlineColor = Nothing
        Me.Set_CH2_V_I_Bt.CustomTextColor = Nothing
        Me.Set_CH2_V_I_Bt.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.[Default]
        Me.Set_CH2_V_I_Bt.Depth = 0
        Me.Set_CH2_V_I_Bt.HighEmphasis = True
        Me.Set_CH2_V_I_Bt.Icon = Nothing
        Me.Set_CH2_V_I_Bt.Location = New System.Drawing.Point(4, 254)
        Me.Set_CH2_V_I_Bt.Margin = New System.Windows.Forms.Padding(4, 6, 4, 6)
        Me.Set_CH2_V_I_Bt.MouseState = MaterialSkin.MouseState.HOVER
        Me.Set_CH2_V_I_Bt.Name = "Set_CH2_V_I_Bt"
        Me.Set_CH2_V_I_Bt.NoAccentTextColor = System.Drawing.Color.Empty
        Me.Set_CH2_V_I_Bt.Size = New System.Drawing.Size(64, 36)
        Me.Set_CH2_V_I_Bt.TabIndex = 11
        Me.Set_CH2_V_I_Bt.Text = "SET"
        Me.Set_CH2_V_I_Bt.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained
        Me.Set_CH2_V_I_Bt.UseAccentColor = False
        Me.Set_CH2_V_I_Bt.UseCustomColors = False
        Me.Set_CH2_V_I_Bt.UseVisualStyleBackColor = True
        '
        'CH2_Current_Limit_txb
        '
        Me.CH2_Current_Limit_txb.AnimateReadOnly = False
        Me.CH2_Current_Limit_txb.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.None
        Me.CH2_Current_Limit_txb.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.None
        Me.CH2_Current_Limit_txb.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.CH2_Current_Limit_txb.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal
        Me.CH2_Current_Limit_txb.Depth = 0
        Me.CH2_Current_Limit_txb.Dock = System.Windows.Forms.DockStyle.Top
        Me.CH2_Current_Limit_txb.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        Me.CH2_Current_Limit_txb.HelperText = "Voltage"
        Me.CH2_Current_Limit_txb.HideSelection = True
        Me.CH2_Current_Limit_txb.Hint = "Please fill the voltage limit(A)"
        Me.CH2_Current_Limit_txb.LeadingIcon = Nothing
        Me.CH2_Current_Limit_txb.Location = New System.Drawing.Point(0, 197)
        Me.CH2_Current_Limit_txb.Margin = New System.Windows.Forms.Padding(10)
        Me.CH2_Current_Limit_txb.MaxLength = 32767
        Me.CH2_Current_Limit_txb.MouseState = MaterialSkin.MouseState.OUT
        Me.CH2_Current_Limit_txb.Name = "CH2_Current_Limit_txb"
        Me.CH2_Current_Limit_txb.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.CH2_Current_Limit_txb.PrefixSuffixText = Nothing
        Me.CH2_Current_Limit_txb.ReadOnly = False
        Me.CH2_Current_Limit_txb.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.CH2_Current_Limit_txb.SelectedText = ""
        Me.CH2_Current_Limit_txb.SelectionLength = 0
        Me.CH2_Current_Limit_txb.SelectionStart = 0
        Me.CH2_Current_Limit_txb.ShortcutsEnabled = True
        Me.CH2_Current_Limit_txb.Size = New System.Drawing.Size(370, 48)
        Me.CH2_Current_Limit_txb.TabIndex = 6
        Me.CH2_Current_Limit_txb.TabStop = False
        Me.CH2_Current_Limit_txb.Text = "5"
        Me.CH2_Current_Limit_txb.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.CH2_Current_Limit_txb.TrailingIcon = Nothing
        Me.CH2_Current_Limit_txb.UseSystemPasswordChar = False
        '
        'CH2_Current_txb
        '
        Me.CH2_Current_txb.AnimateReadOnly = False
        Me.CH2_Current_txb.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.None
        Me.CH2_Current_txb.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.None
        Me.CH2_Current_txb.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.CH2_Current_txb.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal
        Me.CH2_Current_txb.Depth = 0
        Me.CH2_Current_txb.Dock = System.Windows.Forms.DockStyle.Top
        Me.CH2_Current_txb.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        Me.CH2_Current_txb.HelperText = "Voltage"
        Me.CH2_Current_txb.HideSelection = True
        Me.CH2_Current_txb.Hint = "Please fill the current(A)"
        Me.CH2_Current_txb.LeadingIcon = Nothing
        Me.CH2_Current_txb.Location = New System.Drawing.Point(0, 149)
        Me.CH2_Current_txb.Margin = New System.Windows.Forms.Padding(10)
        Me.CH2_Current_txb.MaxLength = 32767
        Me.CH2_Current_txb.MouseState = MaterialSkin.MouseState.OUT
        Me.CH2_Current_txb.Name = "CH2_Current_txb"
        Me.CH2_Current_txb.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.CH2_Current_txb.PrefixSuffixText = Nothing
        Me.CH2_Current_txb.ReadOnly = False
        Me.CH2_Current_txb.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.CH2_Current_txb.SelectedText = ""
        Me.CH2_Current_txb.SelectionLength = 0
        Me.CH2_Current_txb.SelectionStart = 0
        Me.CH2_Current_txb.ShortcutsEnabled = True
        Me.CH2_Current_txb.Size = New System.Drawing.Size(370, 48)
        Me.CH2_Current_txb.TabIndex = 5
        Me.CH2_Current_txb.TabStop = False
        Me.CH2_Current_txb.Text = "0.330"
        Me.CH2_Current_txb.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.CH2_Current_txb.TrailingIcon = Nothing
        Me.CH2_Current_txb.UseSystemPasswordChar = False
        '
        'CH2_Voltage_Limit_txb
        '
        Me.CH2_Voltage_Limit_txb.AnimateReadOnly = False
        Me.CH2_Voltage_Limit_txb.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.None
        Me.CH2_Voltage_Limit_txb.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.None
        Me.CH2_Voltage_Limit_txb.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.CH2_Voltage_Limit_txb.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal
        Me.CH2_Voltage_Limit_txb.Depth = 0
        Me.CH2_Voltage_Limit_txb.Dock = System.Windows.Forms.DockStyle.Top
        Me.CH2_Voltage_Limit_txb.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        Me.CH2_Voltage_Limit_txb.HelperText = "Voltage"
        Me.CH2_Voltage_Limit_txb.HideSelection = True
        Me.CH2_Voltage_Limit_txb.Hint = "Please fill the voltage limit(V)"
        Me.CH2_Voltage_Limit_txb.LeadingIcon = Nothing
        Me.CH2_Voltage_Limit_txb.Location = New System.Drawing.Point(0, 101)
        Me.CH2_Voltage_Limit_txb.Margin = New System.Windows.Forms.Padding(10)
        Me.CH2_Voltage_Limit_txb.MaxLength = 32767
        Me.CH2_Voltage_Limit_txb.MouseState = MaterialSkin.MouseState.OUT
        Me.CH2_Voltage_Limit_txb.Name = "CH2_Voltage_Limit_txb"
        Me.CH2_Voltage_Limit_txb.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.CH2_Voltage_Limit_txb.PrefixSuffixText = Nothing
        Me.CH2_Voltage_Limit_txb.ReadOnly = False
        Me.CH2_Voltage_Limit_txb.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.CH2_Voltage_Limit_txb.SelectedText = ""
        Me.CH2_Voltage_Limit_txb.SelectionLength = 0
        Me.CH2_Voltage_Limit_txb.SelectionStart = 0
        Me.CH2_Voltage_Limit_txb.ShortcutsEnabled = True
        Me.CH2_Voltage_Limit_txb.Size = New System.Drawing.Size(370, 48)
        Me.CH2_Voltage_Limit_txb.TabIndex = 4
        Me.CH2_Voltage_Limit_txb.TabStop = False
        Me.CH2_Voltage_Limit_txb.Text = "28.5"
        Me.CH2_Voltage_Limit_txb.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.CH2_Voltage_Limit_txb.TrailingIcon = Nothing
        Me.CH2_Voltage_Limit_txb.UseSystemPasswordChar = False
        '
        'CH2_Voltage_txb
        '
        Me.CH2_Voltage_txb.AnimateReadOnly = False
        Me.CH2_Voltage_txb.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.None
        Me.CH2_Voltage_txb.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.None
        Me.CH2_Voltage_txb.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.CH2_Voltage_txb.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal
        Me.CH2_Voltage_txb.Depth = 0
        Me.CH2_Voltage_txb.Dock = System.Windows.Forms.DockStyle.Top
        Me.CH2_Voltage_txb.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        Me.CH2_Voltage_txb.HelperText = "Voltage"
        Me.CH2_Voltage_txb.HideSelection = True
        Me.CH2_Voltage_txb.Hint = "Please fill the voltage(V)"
        Me.CH2_Voltage_txb.LeadingIcon = Nothing
        Me.CH2_Voltage_txb.Location = New System.Drawing.Point(0, 53)
        Me.CH2_Voltage_txb.Margin = New System.Windows.Forms.Padding(10)
        Me.CH2_Voltage_txb.MaxLength = 32767
        Me.CH2_Voltage_txb.MouseState = MaterialSkin.MouseState.OUT
        Me.CH2_Voltage_txb.Name = "CH2_Voltage_txb"
        Me.CH2_Voltage_txb.Padding = New System.Windows.Forms.Padding(10)
        Me.CH2_Voltage_txb.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.CH2_Voltage_txb.PrefixSuffixText = Nothing
        Me.CH2_Voltage_txb.ReadOnly = False
        Me.CH2_Voltage_txb.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.CH2_Voltage_txb.SelectedText = ""
        Me.CH2_Voltage_txb.SelectionLength = 0
        Me.CH2_Voltage_txb.SelectionStart = 0
        Me.CH2_Voltage_txb.ShortcutsEnabled = True
        Me.CH2_Voltage_txb.Size = New System.Drawing.Size(370, 48)
        Me.CH2_Voltage_txb.TabIndex = 3
        Me.CH2_Voltage_txb.TabStop = False
        Me.CH2_Voltage_txb.Text = "28"
        Me.CH2_Voltage_txb.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.CH2_Voltage_txb.TrailingIcon = Nothing
        Me.CH2_Voltage_txb.UseSystemPasswordChar = False
        '
        'MaterialDivider2
        '
        Me.MaterialDivider2.BackColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.MaterialDivider2.Depth = 0
        Me.MaterialDivider2.Dock = System.Windows.Forms.DockStyle.Top
        Me.MaterialDivider2.Location = New System.Drawing.Point(0, 50)
        Me.MaterialDivider2.MouseState = MaterialSkin.MouseState.HOVER
        Me.MaterialDivider2.Name = "MaterialDivider2"
        Me.MaterialDivider2.Size = New System.Drawing.Size(370, 3)
        Me.MaterialDivider2.TabIndex = 2
        Me.MaterialDivider2.Text = "MaterialDivider2"
        '
        'MaterialLabel2
        '
        Me.MaterialLabel2.CustomBackColor = System.Drawing.Color.Empty
        Me.MaterialLabel2.CustomTextColor = Nothing
        Me.MaterialLabel2.Depth = 0
        Me.MaterialLabel2.Dock = System.Windows.Forms.DockStyle.Top
        Me.MaterialLabel2.Font = New System.Drawing.Font("Roboto", 34.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel)
        Me.MaterialLabel2.FontType = MaterialSkin.MaterialSkinManager.fontType.H4
        Me.MaterialLabel2.Location = New System.Drawing.Point(0, 0)
        Me.MaterialLabel2.MouseState = MaterialSkin.MouseState.HOVER
        Me.MaterialLabel2.Name = "MaterialLabel2"
        Me.MaterialLabel2.Size = New System.Drawing.Size(370, 50)
        Me.MaterialLabel2.TabIndex = 1
        Me.MaterialLabel2.Text = "CH2"
        Me.MaterialLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.MaterialLabel2.UseCustomBackColor = False
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.Read_CH1_V_I_Bt)
        Me.Panel3.Controls.Add(Me.OUTPUT_Bt)
        Me.Panel3.Controls.Add(Me.Set_CH1_V_I_Bt)
        Me.Panel3.Controls.Add(Me.CH1_Current_Limit_txb)
        Me.Panel3.Controls.Add(Me.CH1_Current_txb)
        Me.Panel3.Controls.Add(Me.CH1_Voltage_Limit_txb)
        Me.Panel3.Controls.Add(Me.CH1_Voltage_txb)
        Me.Panel3.Controls.Add(Me.MaterialDivider1)
        Me.Panel3.Controls.Add(Me.MaterialLabel1)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel3.Location = New System.Drawing.Point(3, 3)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(370, 439)
        Me.Panel3.TabIndex = 0
        '
        'Read_CH1_V_I_Bt
        '
        Me.Read_CH1_V_I_Bt.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.Read_CH1_V_I_Bt.CustomBackColor = Nothing
        Me.Read_CH1_V_I_Bt.CustomFocusColor = Nothing
        Me.Read_CH1_V_I_Bt.CustomHoverColor = Nothing
        Me.Read_CH1_V_I_Bt.CustomOutlineColor = Nothing
        Me.Read_CH1_V_I_Bt.CustomTextColor = Nothing
        Me.Read_CH1_V_I_Bt.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.[Default]
        Me.Read_CH1_V_I_Bt.Depth = 0
        Me.Read_CH1_V_I_Bt.HighEmphasis = True
        Me.Read_CH1_V_I_Bt.Icon = Nothing
        Me.Read_CH1_V_I_Bt.Location = New System.Drawing.Point(4, 302)
        Me.Read_CH1_V_I_Bt.Margin = New System.Windows.Forms.Padding(4, 6, 4, 6)
        Me.Read_CH1_V_I_Bt.MouseState = MaterialSkin.MouseState.HOVER
        Me.Read_CH1_V_I_Bt.Name = "Read_CH1_V_I_Bt"
        Me.Read_CH1_V_I_Bt.NoAccentTextColor = System.Drawing.Color.Empty
        Me.Read_CH1_V_I_Bt.Size = New System.Drawing.Size(82, 36)
        Me.Read_CH1_V_I_Bt.TabIndex = 28
        Me.Read_CH1_V_I_Bt.Text = "READ V/I"
        Me.Read_CH1_V_I_Bt.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained
        Me.Read_CH1_V_I_Bt.UseAccentColor = False
        Me.Read_CH1_V_I_Bt.UseCustomColors = False
        Me.Read_CH1_V_I_Bt.UseVisualStyleBackColor = True
        '
        'OUTPUT_Bt
        '
        Me.OUTPUT_Bt.AutoSize = True
        Me.OUTPUT_Bt.Depth = 0
        Me.OUTPUT_Bt.Location = New System.Drawing.Point(131, 254)
        Me.OUTPUT_Bt.Margin = New System.Windows.Forms.Padding(0)
        Me.OUTPUT_Bt.MouseLocation = New System.Drawing.Point(-1, -1)
        Me.OUTPUT_Bt.MouseState = MaterialSkin.MouseState.HOVER
        Me.OUTPUT_Bt.Name = "OUTPUT_Bt"
        Me.OUTPUT_Bt.Ripple = True
        Me.OUTPUT_Bt.Size = New System.Drawing.Size(106, 37)
        Me.OUTPUT_Bt.TabIndex = 27
        Me.OUTPUT_Bt.Text = "Output"
        Me.OUTPUT_Bt.UseVisualStyleBackColor = True
        '
        'Set_CH1_V_I_Bt
        '
        Me.Set_CH1_V_I_Bt.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.Set_CH1_V_I_Bt.CustomBackColor = Nothing
        Me.Set_CH1_V_I_Bt.CustomFocusColor = Nothing
        Me.Set_CH1_V_I_Bt.CustomHoverColor = Nothing
        Me.Set_CH1_V_I_Bt.CustomOutlineColor = Nothing
        Me.Set_CH1_V_I_Bt.CustomTextColor = Nothing
        Me.Set_CH1_V_I_Bt.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.[Default]
        Me.Set_CH1_V_I_Bt.Depth = 0
        Me.Set_CH1_V_I_Bt.HighEmphasis = True
        Me.Set_CH1_V_I_Bt.Icon = Nothing
        Me.Set_CH1_V_I_Bt.Location = New System.Drawing.Point(4, 254)
        Me.Set_CH1_V_I_Bt.Margin = New System.Windows.Forms.Padding(4, 6, 4, 6)
        Me.Set_CH1_V_I_Bt.MouseState = MaterialSkin.MouseState.HOVER
        Me.Set_CH1_V_I_Bt.Name = "Set_CH1_V_I_Bt"
        Me.Set_CH1_V_I_Bt.NoAccentTextColor = System.Drawing.Color.Empty
        Me.Set_CH1_V_I_Bt.Size = New System.Drawing.Size(64, 36)
        Me.Set_CH1_V_I_Bt.TabIndex = 11
        Me.Set_CH1_V_I_Bt.Text = "SET"
        Me.Set_CH1_V_I_Bt.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained
        Me.Set_CH1_V_I_Bt.UseAccentColor = False
        Me.Set_CH1_V_I_Bt.UseCustomColors = False
        Me.Set_CH1_V_I_Bt.UseVisualStyleBackColor = True
        '
        'CH1_Current_Limit_txb
        '
        Me.CH1_Current_Limit_txb.AnimateReadOnly = False
        Me.CH1_Current_Limit_txb.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.None
        Me.CH1_Current_Limit_txb.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.None
        Me.CH1_Current_Limit_txb.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.CH1_Current_Limit_txb.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal
        Me.CH1_Current_Limit_txb.Depth = 0
        Me.CH1_Current_Limit_txb.Dock = System.Windows.Forms.DockStyle.Top
        Me.CH1_Current_Limit_txb.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        Me.CH1_Current_Limit_txb.HelperText = "Voltage"
        Me.CH1_Current_Limit_txb.HideSelection = True
        Me.CH1_Current_Limit_txb.Hint = "Please fill the voltage limit(A)"
        Me.CH1_Current_Limit_txb.LeadingIcon = Nothing
        Me.CH1_Current_Limit_txb.Location = New System.Drawing.Point(0, 197)
        Me.CH1_Current_Limit_txb.Margin = New System.Windows.Forms.Padding(10)
        Me.CH1_Current_Limit_txb.MaxLength = 32767
        Me.CH1_Current_Limit_txb.MouseState = MaterialSkin.MouseState.OUT
        Me.CH1_Current_Limit_txb.Name = "CH1_Current_Limit_txb"
        Me.CH1_Current_Limit_txb.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.CH1_Current_Limit_txb.PrefixSuffixText = Nothing
        Me.CH1_Current_Limit_txb.ReadOnly = False
        Me.CH1_Current_Limit_txb.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.CH1_Current_Limit_txb.SelectedText = ""
        Me.CH1_Current_Limit_txb.SelectionLength = 0
        Me.CH1_Current_Limit_txb.SelectionStart = 0
        Me.CH1_Current_Limit_txb.ShortcutsEnabled = True
        Me.CH1_Current_Limit_txb.Size = New System.Drawing.Size(370, 48)
        Me.CH1_Current_Limit_txb.TabIndex = 6
        Me.CH1_Current_Limit_txb.TabStop = False
        Me.CH1_Current_Limit_txb.Text = "5"
        Me.CH1_Current_Limit_txb.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.CH1_Current_Limit_txb.TrailingIcon = Nothing
        Me.CH1_Current_Limit_txb.UseSystemPasswordChar = False
        '
        'CH1_Current_txb
        '
        Me.CH1_Current_txb.AnimateReadOnly = False
        Me.CH1_Current_txb.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.None
        Me.CH1_Current_txb.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.None
        Me.CH1_Current_txb.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.CH1_Current_txb.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal
        Me.CH1_Current_txb.Depth = 0
        Me.CH1_Current_txb.Dock = System.Windows.Forms.DockStyle.Top
        Me.CH1_Current_txb.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        Me.CH1_Current_txb.HelperText = "Voltage"
        Me.CH1_Current_txb.HideSelection = True
        Me.CH1_Current_txb.Hint = "Please fill the current(A)"
        Me.CH1_Current_txb.LeadingIcon = Nothing
        Me.CH1_Current_txb.Location = New System.Drawing.Point(0, 149)
        Me.CH1_Current_txb.Margin = New System.Windows.Forms.Padding(10)
        Me.CH1_Current_txb.MaxLength = 32767
        Me.CH1_Current_txb.MouseState = MaterialSkin.MouseState.OUT
        Me.CH1_Current_txb.Name = "CH1_Current_txb"
        Me.CH1_Current_txb.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.CH1_Current_txb.PrefixSuffixText = Nothing
        Me.CH1_Current_txb.ReadOnly = False
        Me.CH1_Current_txb.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.CH1_Current_txb.SelectedText = ""
        Me.CH1_Current_txb.SelectionLength = 0
        Me.CH1_Current_txb.SelectionStart = 0
        Me.CH1_Current_txb.ShortcutsEnabled = True
        Me.CH1_Current_txb.Size = New System.Drawing.Size(370, 48)
        Me.CH1_Current_txb.TabIndex = 5
        Me.CH1_Current_txb.TabStop = False
        Me.CH1_Current_txb.Text = "0.330"
        Me.CH1_Current_txb.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.CH1_Current_txb.TrailingIcon = Nothing
        Me.CH1_Current_txb.UseSystemPasswordChar = False
        '
        'CH1_Voltage_Limit_txb
        '
        Me.CH1_Voltage_Limit_txb.AnimateReadOnly = False
        Me.CH1_Voltage_Limit_txb.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.None
        Me.CH1_Voltage_Limit_txb.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.None
        Me.CH1_Voltage_Limit_txb.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.CH1_Voltage_Limit_txb.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal
        Me.CH1_Voltage_Limit_txb.Depth = 0
        Me.CH1_Voltage_Limit_txb.Dock = System.Windows.Forms.DockStyle.Top
        Me.CH1_Voltage_Limit_txb.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        Me.CH1_Voltage_Limit_txb.HelperText = "Voltage"
        Me.CH1_Voltage_Limit_txb.HideSelection = True
        Me.CH1_Voltage_Limit_txb.Hint = "Please fill the voltage limit(V)"
        Me.CH1_Voltage_Limit_txb.LeadingIcon = Nothing
        Me.CH1_Voltage_Limit_txb.Location = New System.Drawing.Point(0, 101)
        Me.CH1_Voltage_Limit_txb.Margin = New System.Windows.Forms.Padding(10)
        Me.CH1_Voltage_Limit_txb.MaxLength = 32767
        Me.CH1_Voltage_Limit_txb.MouseState = MaterialSkin.MouseState.OUT
        Me.CH1_Voltage_Limit_txb.Name = "CH1_Voltage_Limit_txb"
        Me.CH1_Voltage_Limit_txb.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.CH1_Voltage_Limit_txb.PrefixSuffixText = Nothing
        Me.CH1_Voltage_Limit_txb.ReadOnly = False
        Me.CH1_Voltage_Limit_txb.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.CH1_Voltage_Limit_txb.SelectedText = ""
        Me.CH1_Voltage_Limit_txb.SelectionLength = 0
        Me.CH1_Voltage_Limit_txb.SelectionStart = 0
        Me.CH1_Voltage_Limit_txb.ShortcutsEnabled = True
        Me.CH1_Voltage_Limit_txb.Size = New System.Drawing.Size(370, 48)
        Me.CH1_Voltage_Limit_txb.TabIndex = 4
        Me.CH1_Voltage_Limit_txb.TabStop = False
        Me.CH1_Voltage_Limit_txb.Text = "28.5"
        Me.CH1_Voltage_Limit_txb.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.CH1_Voltage_Limit_txb.TrailingIcon = Nothing
        Me.CH1_Voltage_Limit_txb.UseSystemPasswordChar = False
        '
        'CH1_Voltage_txb
        '
        Me.CH1_Voltage_txb.AnimateReadOnly = False
        Me.CH1_Voltage_txb.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.None
        Me.CH1_Voltage_txb.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.None
        Me.CH1_Voltage_txb.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.CH1_Voltage_txb.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal
        Me.CH1_Voltage_txb.Depth = 0
        Me.CH1_Voltage_txb.Dock = System.Windows.Forms.DockStyle.Top
        Me.CH1_Voltage_txb.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        Me.CH1_Voltage_txb.HelperText = "Voltage"
        Me.CH1_Voltage_txb.HideSelection = True
        Me.CH1_Voltage_txb.Hint = "Please fill the voltage(V)"
        Me.CH1_Voltage_txb.LeadingIcon = Nothing
        Me.CH1_Voltage_txb.Location = New System.Drawing.Point(0, 53)
        Me.CH1_Voltage_txb.Margin = New System.Windows.Forms.Padding(10)
        Me.CH1_Voltage_txb.MaxLength = 32767
        Me.CH1_Voltage_txb.MouseState = MaterialSkin.MouseState.OUT
        Me.CH1_Voltage_txb.Name = "CH1_Voltage_txb"
        Me.CH1_Voltage_txb.Padding = New System.Windows.Forms.Padding(10)
        Me.CH1_Voltage_txb.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.CH1_Voltage_txb.PrefixSuffixText = Nothing
        Me.CH1_Voltage_txb.ReadOnly = False
        Me.CH1_Voltage_txb.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.CH1_Voltage_txb.SelectedText = ""
        Me.CH1_Voltage_txb.SelectionLength = 0
        Me.CH1_Voltage_txb.SelectionStart = 0
        Me.CH1_Voltage_txb.ShortcutsEnabled = True
        Me.CH1_Voltage_txb.Size = New System.Drawing.Size(370, 48)
        Me.CH1_Voltage_txb.TabIndex = 3
        Me.CH1_Voltage_txb.TabStop = False
        Me.CH1_Voltage_txb.Text = "28"
        Me.CH1_Voltage_txb.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.CH1_Voltage_txb.TrailingIcon = Nothing
        Me.CH1_Voltage_txb.UseSystemPasswordChar = False
        '
        'MaterialDivider1
        '
        Me.MaterialDivider1.BackColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.MaterialDivider1.Depth = 0
        Me.MaterialDivider1.Dock = System.Windows.Forms.DockStyle.Top
        Me.MaterialDivider1.Location = New System.Drawing.Point(0, 50)
        Me.MaterialDivider1.MouseState = MaterialSkin.MouseState.HOVER
        Me.MaterialDivider1.Name = "MaterialDivider1"
        Me.MaterialDivider1.Size = New System.Drawing.Size(370, 3)
        Me.MaterialDivider1.TabIndex = 2
        Me.MaterialDivider1.Text = "MaterialDivider1"
        '
        'MaterialLabel1
        '
        Me.MaterialLabel1.CustomBackColor = System.Drawing.Color.Empty
        Me.MaterialLabel1.CustomTextColor = Nothing
        Me.MaterialLabel1.Depth = 0
        Me.MaterialLabel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.MaterialLabel1.Font = New System.Drawing.Font("Roboto", 34.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel)
        Me.MaterialLabel1.FontType = MaterialSkin.MaterialSkinManager.fontType.H4
        Me.MaterialLabel1.Location = New System.Drawing.Point(0, 0)
        Me.MaterialLabel1.MouseState = MaterialSkin.MouseState.HOVER
        Me.MaterialLabel1.Name = "MaterialLabel1"
        Me.MaterialLabel1.Size = New System.Drawing.Size(370, 50)
        Me.MaterialLabel1.TabIndex = 1
        Me.MaterialLabel1.Text = "CH1"
        Me.MaterialLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.MaterialLabel1.UseCustomBackColor = False
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.ps_odp_write_read_bt)
        Me.Panel1.Controls.Add(Me.ps_odp_read_bt)
        Me.Panel1.Controls.Add(Me.ps_odp_send_bt)
        Me.Panel1.Controls.Add(Me.ps_odp_cmd_txb)
        Me.Panel1.Controls.Add(Me.MaterialSwitch2)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(3, 3)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1507, 53)
        Me.Panel1.TabIndex = 27
        '
        'ps_odp_write_read_bt
        '
        Me.ps_odp_write_read_bt.AutoSize = False
        Me.ps_odp_write_read_bt.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.ps_odp_write_read_bt.CustomBackColor = Nothing
        Me.ps_odp_write_read_bt.CustomFocusColor = Nothing
        Me.ps_odp_write_read_bt.CustomHoverColor = Nothing
        Me.ps_odp_write_read_bt.CustomOutlineColor = Nothing
        Me.ps_odp_write_read_bt.CustomTextColor = Nothing
        Me.ps_odp_write_read_bt.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.[Default]
        Me.ps_odp_write_read_bt.Depth = 0
        Me.ps_odp_write_read_bt.HighEmphasis = True
        Me.ps_odp_write_read_bt.Icon = Nothing
        Me.ps_odp_write_read_bt.Location = New System.Drawing.Point(820, 8)
        Me.ps_odp_write_read_bt.Margin = New System.Windows.Forms.Padding(4, 6, 4, 6)
        Me.ps_odp_write_read_bt.MouseState = MaterialSkin.MouseState.HOVER
        Me.ps_odp_write_read_bt.Name = "ps_odp_write_read_bt"
        Me.ps_odp_write_read_bt.NoAccentTextColor = System.Drawing.Color.Empty
        Me.ps_odp_write_read_bt.Size = New System.Drawing.Size(118, 36)
        Me.ps_odp_write_read_bt.TabIndex = 40
        Me.ps_odp_write_read_bt.Text = "SEND && READ"
        Me.ps_odp_write_read_bt.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained
        Me.ps_odp_write_read_bt.UseAccentColor = False
        Me.ps_odp_write_read_bt.UseCustomColors = False
        Me.ps_odp_write_read_bt.UseVisualStyleBackColor = True
        '
        'ps_odp_read_bt
        '
        Me.ps_odp_read_bt.AutoSize = False
        Me.ps_odp_read_bt.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.ps_odp_read_bt.CustomBackColor = Nothing
        Me.ps_odp_read_bt.CustomFocusColor = Nothing
        Me.ps_odp_read_bt.CustomHoverColor = Nothing
        Me.ps_odp_read_bt.CustomOutlineColor = Nothing
        Me.ps_odp_read_bt.CustomTextColor = Nothing
        Me.ps_odp_read_bt.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.[Default]
        Me.ps_odp_read_bt.Depth = 0
        Me.ps_odp_read_bt.HighEmphasis = True
        Me.ps_odp_read_bt.Icon = Nothing
        Me.ps_odp_read_bt.Location = New System.Drawing.Point(694, 8)
        Me.ps_odp_read_bt.Margin = New System.Windows.Forms.Padding(4, 6, 4, 6)
        Me.ps_odp_read_bt.MouseState = MaterialSkin.MouseState.HOVER
        Me.ps_odp_read_bt.Name = "ps_odp_read_bt"
        Me.ps_odp_read_bt.NoAccentTextColor = System.Drawing.Color.Empty
        Me.ps_odp_read_bt.Size = New System.Drawing.Size(118, 36)
        Me.ps_odp_read_bt.TabIndex = 39
        Me.ps_odp_read_bt.Text = "READ"
        Me.ps_odp_read_bt.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained
        Me.ps_odp_read_bt.UseAccentColor = False
        Me.ps_odp_read_bt.UseCustomColors = False
        Me.ps_odp_read_bt.UseVisualStyleBackColor = True
        '
        'ps_odp_send_bt
        '
        Me.ps_odp_send_bt.AutoSize = False
        Me.ps_odp_send_bt.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.ps_odp_send_bt.CustomBackColor = Nothing
        Me.ps_odp_send_bt.CustomFocusColor = Nothing
        Me.ps_odp_send_bt.CustomHoverColor = Nothing
        Me.ps_odp_send_bt.CustomOutlineColor = Nothing
        Me.ps_odp_send_bt.CustomTextColor = Nothing
        Me.ps_odp_send_bt.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.[Default]
        Me.ps_odp_send_bt.Depth = 0
        Me.ps_odp_send_bt.HighEmphasis = True
        Me.ps_odp_send_bt.Icon = Nothing
        Me.ps_odp_send_bt.Location = New System.Drawing.Point(568, 8)
        Me.ps_odp_send_bt.Margin = New System.Windows.Forms.Padding(4, 6, 4, 6)
        Me.ps_odp_send_bt.MouseState = MaterialSkin.MouseState.HOVER
        Me.ps_odp_send_bt.Name = "ps_odp_send_bt"
        Me.ps_odp_send_bt.NoAccentTextColor = System.Drawing.Color.Empty
        Me.ps_odp_send_bt.Size = New System.Drawing.Size(118, 36)
        Me.ps_odp_send_bt.TabIndex = 38
        Me.ps_odp_send_bt.Text = "SEND"
        Me.ps_odp_send_bt.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained
        Me.ps_odp_send_bt.UseAccentColor = False
        Me.ps_odp_send_bt.UseCustomColors = False
        Me.ps_odp_send_bt.UseVisualStyleBackColor = True
        '
        'ps_odp_cmd_txb
        '
        Me.ps_odp_cmd_txb.AnimateReadOnly = False
        Me.ps_odp_cmd_txb.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.None
        Me.ps_odp_cmd_txb.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.None
        Me.ps_odp_cmd_txb.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.ps_odp_cmd_txb.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal
        Me.ps_odp_cmd_txb.Depth = 0
        Me.ps_odp_cmd_txb.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        Me.ps_odp_cmd_txb.HelperText = "Voltage"
        Me.ps_odp_cmd_txb.HideSelection = True
        Me.ps_odp_cmd_txb.Hint = "Please fill the command"
        Me.ps_odp_cmd_txb.LeadingIcon = Nothing
        Me.ps_odp_cmd_txb.Location = New System.Drawing.Point(169, 3)
        Me.ps_odp_cmd_txb.Margin = New System.Windows.Forms.Padding(10)
        Me.ps_odp_cmd_txb.MaxLength = 32767
        Me.ps_odp_cmd_txb.MouseState = MaterialSkin.MouseState.OUT
        Me.ps_odp_cmd_txb.Name = "ps_odp_cmd_txb"
        Me.ps_odp_cmd_txb.Padding = New System.Windows.Forms.Padding(10)
        Me.ps_odp_cmd_txb.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.ps_odp_cmd_txb.PrefixSuffixText = Nothing
        Me.ps_odp_cmd_txb.ReadOnly = False
        Me.ps_odp_cmd_txb.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.ps_odp_cmd_txb.SelectedText = ""
        Me.ps_odp_cmd_txb.SelectionLength = 0
        Me.ps_odp_cmd_txb.SelectionStart = 0
        Me.ps_odp_cmd_txb.ShortcutsEnabled = True
        Me.ps_odp_cmd_txb.Size = New System.Drawing.Size(363, 48)
        Me.ps_odp_cmd_txb.TabIndex = 27
        Me.ps_odp_cmd_txb.TabStop = False
        Me.ps_odp_cmd_txb.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.ps_odp_cmd_txb.TrailingIcon = Nothing
        Me.ps_odp_cmd_txb.UseSystemPasswordChar = False
        '
        'MaterialSwitch2
        '
        Me.MaterialSwitch2.AutoSize = True
        Me.MaterialSwitch2.Depth = 0
        Me.MaterialSwitch2.Dock = System.Windows.Forms.DockStyle.Left
        Me.MaterialSwitch2.Location = New System.Drawing.Point(0, 0)
        Me.MaterialSwitch2.Margin = New System.Windows.Forms.Padding(0)
        Me.MaterialSwitch2.MouseLocation = New System.Drawing.Point(-1, -1)
        Me.MaterialSwitch2.MouseState = MaterialSkin.MouseState.HOVER
        Me.MaterialSwitch2.Name = "MaterialSwitch2"
        Me.MaterialSwitch2.Ripple = True
        Me.MaterialSwitch2.Size = New System.Drawing.Size(119, 53)
        Me.MaterialSwitch2.TabIndex = 26
        Me.MaterialSwitch2.Text = "Comport"
        Me.MaterialSwitch2.UseVisualStyleBackColor = True
        '
        'ps_odp8354_rtb_clear_bt
        '
        Me.ps_odp8354_rtb_clear_bt.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.ps_odp8354_rtb_clear_bt.CustomBackColor = Nothing
        Me.ps_odp8354_rtb_clear_bt.CustomFocusColor = Nothing
        Me.ps_odp8354_rtb_clear_bt.CustomHoverColor = Nothing
        Me.ps_odp8354_rtb_clear_bt.CustomOutlineColor = Nothing
        Me.ps_odp8354_rtb_clear_bt.CustomTextColor = Nothing
        Me.ps_odp8354_rtb_clear_bt.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.[Default]
        Me.ps_odp8354_rtb_clear_bt.Depth = 0
        Me.ps_odp8354_rtb_clear_bt.HighEmphasis = True
        Me.ps_odp8354_rtb_clear_bt.Icon = Nothing
        Me.ps_odp8354_rtb_clear_bt.Location = New System.Drawing.Point(7, 500)
        Me.ps_odp8354_rtb_clear_bt.Margin = New System.Windows.Forms.Padding(4, 6, 4, 6)
        Me.ps_odp8354_rtb_clear_bt.MouseState = MaterialSkin.MouseState.HOVER
        Me.ps_odp8354_rtb_clear_bt.Name = "ps_odp8354_rtb_clear_bt"
        Me.ps_odp8354_rtb_clear_bt.NoAccentTextColor = System.Drawing.Color.Empty
        Me.ps_odp8354_rtb_clear_bt.Size = New System.Drawing.Size(66, 36)
        Me.ps_odp8354_rtb_clear_bt.TabIndex = 25
        Me.ps_odp8354_rtb_clear_bt.Text = "Clear"
        Me.ps_odp8354_rtb_clear_bt.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Outlined
        Me.ps_odp8354_rtb_clear_bt.UseAccentColor = False
        Me.ps_odp8354_rtb_clear_bt.UseCustomColors = False
        Me.ps_odp8354_rtb_clear_bt.UseVisualStyleBackColor = True
        '
        'ps_odp8354_rtb
        '
        Me.ps_odp8354_rtb.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.ps_odp8354_rtb.Location = New System.Drawing.Point(3, 545)
        Me.ps_odp8354_rtb.Name = "ps_odp8354_rtb"
        Me.ps_odp8354_rtb.Size = New System.Drawing.Size(1507, 191)
        Me.ps_odp8354_rtb.TabIndex = 24
        Me.ps_odp8354_rtb.Text = ""
        '
        'ImageList1
        '
        Me.ImageList1.ImageStream = CType(resources.GetObject("ImageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.ImageList1.TransparentColor = System.Drawing.Color.Transparent
        Me.ImageList1.Images.SetKeyName(0, "power-meter.png")
        Me.ImageList1.Images.SetKeyName(1, "search.png")
        Me.ImageList1.Images.SetKeyName(2, "antenna.png")
        Me.ImageList1.Images.SetKeyName(3, "uninterrupted-power-supply.png")
        '
        'MaterialTabSelector1
        '
        Me.MaterialTabSelector1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.MaterialTabSelector1.BaseTabControl = Me.MaterialTabControl1
        Me.MaterialTabSelector1.CharacterCasing = MaterialSkin.Controls.MaterialTabSelector.CustomCharacterCasing.Normal
        Me.MaterialTabSelector1.Depth = 0
        Me.MaterialTabSelector1.Font = New System.Drawing.Font("Roboto", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        Me.MaterialTabSelector1.Location = New System.Drawing.Point(7, 68)
        Me.MaterialTabSelector1.MouseState = MaterialSkin.MouseState.HOVER
        Me.MaterialTabSelector1.Name = "MaterialTabSelector1"
        Me.MaterialTabSelector1.Size = New System.Drawing.Size(1520, 48)
        Me.MaterialTabSelector1.TabIndex = 1
        Me.MaterialTabSelector1.Text = "MaterialTabSelector1"
        '
        'MaterialCheckbox1
        '
        Me.MaterialCheckbox1.Depth = 0
        Me.MaterialCheckbox1.Location = New System.Drawing.Point(0, 0)
        Me.MaterialCheckbox1.Margin = New System.Windows.Forms.Padding(0)
        Me.MaterialCheckbox1.MouseLocation = New System.Drawing.Point(-1, -1)
        Me.MaterialCheckbox1.MouseState = MaterialSkin.MouseState.HOVER
        Me.MaterialCheckbox1.Name = "MaterialCheckbox1"
        Me.MaterialCheckbox1.ReadOnly = False
        Me.MaterialCheckbox1.Ripple = True
        Me.MaterialCheckbox1.Size = New System.Drawing.Size(104, 37)
        Me.MaterialCheckbox1.TabIndex = 0
        Me.MaterialCheckbox1.Text = "MaterialCheckbox1"
        Me.MaterialCheckbox1.UseVisualStyleBackColor = True
        '
        'MaterialCheckbox2
        '
        Me.MaterialCheckbox2.Depth = 0
        Me.MaterialCheckbox2.Location = New System.Drawing.Point(0, 0)
        Me.MaterialCheckbox2.Margin = New System.Windows.Forms.Padding(0)
        Me.MaterialCheckbox2.MouseLocation = New System.Drawing.Point(-1, -1)
        Me.MaterialCheckbox2.MouseState = MaterialSkin.MouseState.HOVER
        Me.MaterialCheckbox2.Name = "MaterialCheckbox2"
        Me.MaterialCheckbox2.ReadOnly = False
        Me.MaterialCheckbox2.Ripple = True
        Me.MaterialCheckbox2.Size = New System.Drawing.Size(104, 37)
        Me.MaterialCheckbox2.TabIndex = 0
        Me.MaterialCheckbox2.Text = "MaterialCheckbox2"
        Me.MaterialCheckbox2.UseVisualStyleBackColor = True
        '
        'MaterialCheckbox3
        '
        Me.MaterialCheckbox3.Depth = 0
        Me.MaterialCheckbox3.Location = New System.Drawing.Point(0, 0)
        Me.MaterialCheckbox3.Margin = New System.Windows.Forms.Padding(0)
        Me.MaterialCheckbox3.MouseLocation = New System.Drawing.Point(-1, -1)
        Me.MaterialCheckbox3.MouseState = MaterialSkin.MouseState.HOVER
        Me.MaterialCheckbox3.Name = "MaterialCheckbox3"
        Me.MaterialCheckbox3.ReadOnly = False
        Me.MaterialCheckbox3.Ripple = True
        Me.MaterialCheckbox3.Size = New System.Drawing.Size(104, 37)
        Me.MaterialCheckbox3.TabIndex = 0
        Me.MaterialCheckbox3.Text = "MaterialCheckbox3"
        Me.MaterialCheckbox3.UseVisualStyleBackColor = True
        '
        'MaterialCheckbox4
        '
        Me.MaterialCheckbox4.Depth = 0
        Me.MaterialCheckbox4.Location = New System.Drawing.Point(0, 0)
        Me.MaterialCheckbox4.Margin = New System.Windows.Forms.Padding(0)
        Me.MaterialCheckbox4.MouseLocation = New System.Drawing.Point(-1, -1)
        Me.MaterialCheckbox4.MouseState = MaterialSkin.MouseState.HOVER
        Me.MaterialCheckbox4.Name = "MaterialCheckbox4"
        Me.MaterialCheckbox4.ReadOnly = False
        Me.MaterialCheckbox4.Ripple = True
        Me.MaterialCheckbox4.Size = New System.Drawing.Size(104, 37)
        Me.MaterialCheckbox4.TabIndex = 0
        Me.MaterialCheckbox4.Text = "MaterialCheckbox4"
        Me.MaterialCheckbox4.UseVisualStyleBackColor = True
        '
        'MaterialCheckbox5
        '
        Me.MaterialCheckbox5.Depth = 0
        Me.MaterialCheckbox5.Location = New System.Drawing.Point(0, 0)
        Me.MaterialCheckbox5.Margin = New System.Windows.Forms.Padding(0)
        Me.MaterialCheckbox5.MouseLocation = New System.Drawing.Point(-1, -1)
        Me.MaterialCheckbox5.MouseState = MaterialSkin.MouseState.HOVER
        Me.MaterialCheckbox5.Name = "MaterialCheckbox5"
        Me.MaterialCheckbox5.ReadOnly = False
        Me.MaterialCheckbox5.Ripple = True
        Me.MaterialCheckbox5.Size = New System.Drawing.Size(104, 37)
        Me.MaterialCheckbox5.TabIndex = 0
        Me.MaterialCheckbox5.Text = "MaterialCheckbox5"
        Me.MaterialCheckbox5.UseVisualStyleBackColor = True
        '
        'MaterialCheckbox6
        '
        Me.MaterialCheckbox6.Depth = 0
        Me.MaterialCheckbox6.Location = New System.Drawing.Point(0, 0)
        Me.MaterialCheckbox6.Margin = New System.Windows.Forms.Padding(0)
        Me.MaterialCheckbox6.MouseLocation = New System.Drawing.Point(-1, -1)
        Me.MaterialCheckbox6.MouseState = MaterialSkin.MouseState.HOVER
        Me.MaterialCheckbox6.Name = "MaterialCheckbox6"
        Me.MaterialCheckbox6.ReadOnly = False
        Me.MaterialCheckbox6.Ripple = True
        Me.MaterialCheckbox6.Size = New System.Drawing.Size(104, 37)
        Me.MaterialCheckbox6.TabIndex = 0
        Me.MaterialCheckbox6.Text = "MaterialCheckbox6"
        Me.MaterialCheckbox6.UseVisualStyleBackColor = True
        '
        'MaterialCheckbox7
        '
        Me.MaterialCheckbox7.Depth = 0
        Me.MaterialCheckbox7.Location = New System.Drawing.Point(0, 0)
        Me.MaterialCheckbox7.Margin = New System.Windows.Forms.Padding(0)
        Me.MaterialCheckbox7.MouseLocation = New System.Drawing.Point(-1, -1)
        Me.MaterialCheckbox7.MouseState = MaterialSkin.MouseState.HOVER
        Me.MaterialCheckbox7.Name = "MaterialCheckbox7"
        Me.MaterialCheckbox7.ReadOnly = False
        Me.MaterialCheckbox7.Ripple = True
        Me.MaterialCheckbox7.Size = New System.Drawing.Size(104, 37)
        Me.MaterialCheckbox7.TabIndex = 0
        Me.MaterialCheckbox7.Text = "MaterialCheckbox7"
        Me.MaterialCheckbox7.UseVisualStyleBackColor = True
        '
        'MaterialCheckbox8
        '
        Me.MaterialCheckbox8.Depth = 0
        Me.MaterialCheckbox8.Location = New System.Drawing.Point(0, 0)
        Me.MaterialCheckbox8.Margin = New System.Windows.Forms.Padding(0)
        Me.MaterialCheckbox8.MouseLocation = New System.Drawing.Point(-1, -1)
        Me.MaterialCheckbox8.MouseState = MaterialSkin.MouseState.HOVER
        Me.MaterialCheckbox8.Name = "MaterialCheckbox8"
        Me.MaterialCheckbox8.ReadOnly = False
        Me.MaterialCheckbox8.Ripple = True
        Me.MaterialCheckbox8.Size = New System.Drawing.Size(104, 37)
        Me.MaterialCheckbox8.TabIndex = 0
        Me.MaterialCheckbox8.Text = "MaterialCheckbox8"
        Me.MaterialCheckbox8.UseVisualStyleBackColor = True
        '
        'Button8
        '
        Me.Button8.BackColor = System.Drawing.Color.Lime
        Me.Button8.FlatAppearance.BorderSize = 0
        Me.Button8.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button8.Location = New System.Drawing.Point(977, 7)
        Me.Button8.Margin = New System.Windows.Forms.Padding(4)
        Me.Button8.Name = "Button8"
        Me.Button8.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Button8.Size = New System.Drawing.Size(108, 25)
        Me.Button8.TabIndex = 36
        Me.Button8.Text = "Get Profile Stardard"
        Me.Button8.UseVisualStyleBackColor = False
        '
        'DiagnosticsForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1533, 893)
        Me.Controls.Add(Me.MaterialTabSelector1)
        Me.Controls.Add(Me.MaterialTabControl1)
        Me.Name = "DiagnosticsForm"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "DiagnosticsForm"
        Me.MaterialTabControl1.ResumeLayout(False)
        Me.TabPage1.ResumeLayout(False)
        Me.TabPage1.PerformLayout()
        Me.TabPage2.ResumeLayout(False)
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.TableLayoutPanel7.ResumeLayout(False)
        Me.TableLayoutPanel7.PerformLayout()
        CType(Me.ps_unit_picbtn, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TableLayoutPanel4.ResumeLayout(False)
        Me.TableLayoutPanel4.PerformLayout()
        CType(Me.source_meter_picbtn, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TableLayoutPanel3.ResumeLayout(False)
        Me.FlowLayoutPanel1.ResumeLayout(False)
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.TableLayoutPanel2.ResumeLayout(False)
        Me.chB_source_meter_gb.ResumeLayout(False)
        Me.chB_source_meter_gb.PerformLayout()
        Me.chA_source_meter_gb.ResumeLayout(False)
        Me.chA_source_meter_gb.PerformLayout()
        Me.TabPage3.ResumeLayout(False)
        Me.Panel6.ResumeLayout(False)
        Me.Panel6.PerformLayout()
        Me.relay_control_Tab.ResumeLayout(False)
        Me.relay_control_Tab.PerformLayout()
        Me.TabPage4.ResumeLayout(False)
        Me.TabPage4.PerformLayout()
        Me.TabPage5.ResumeLayout(False)
        Me.TabPage5.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.TableLayoutPanel5.ResumeLayout(False)
        Me.Panel7.ResumeLayout(False)
        Me.Panel7.PerformLayout()
        Me.Panel5.ResumeLayout(False)
        Me.Panel5.PerformLayout()
        Me.Panel4.ResumeLayout(False)
        Me.Panel4.PerformLayout()
        Me.Panel3.ResumeLayout(False)
        Me.Panel3.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents MaterialTabControl1 As MaterialSkin.Controls.MaterialTabControl
    Friend WithEvents TabPage1 As TabPage
    Friend WithEvents TabPage2 As TabPage
    Friend WithEvents ImageList1 As ImageList
    Friend WithEvents MaterialTabSelector1 As MaterialSkin.Controls.MaterialTabSelector
    Friend WithEvents TabPage3 As TabPage
    Friend WithEvents Panel6 As Panel
    Friend WithEvents power_bt As Button
    Friend WithEvents power_txb As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents bw_freq_cb As ComboBox
    Friend WithEvents Label8 As Label
    Friend WithEvents freq_bt As Button
    Friend WithEvents freq_rx_txb As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents freq_tx_txb As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents reset_hard_bt As Button
    Friend WithEvents tx_mute_bt As Button
    Friend WithEvents tx_mute_ckeck As CheckBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Prbs_check As CheckBox
    Friend WithEvents Label4 As Label
    Friend WithEvents profile_sku_text As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents bw_cb As ComboBox
    Friend WithEvents Label2 As Label
    Friend WithEvents gomodem_bt As Button
    Friend WithEvents mod_set_bt As Button
    Friend WithEvents mod_lbl As Label
    Friend WithEvents modulation_cb As ComboBox
    Friend WithEvents profile_set_cb As Button
    Friend WithEvents Profile As Label
    Friend WithEvents profile_cb As ComboBox
    Friend WithEvents disconnect_bt As Button
    Friend WithEvents connect_bt As Button
    Friend WithEvents com_cb As ComboBox
    Friend WithEvents debug_rtb As RichTextBox
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents source_meter_rtb As RichTextBox
    Friend WithEvents TableLayoutPanel2 As TableLayoutPanel
    Friend WithEvents chA_source_meter_gb As GroupBox
    Friend WithEvents chA_source_meter_get_VI_btn As Button
    Friend WithEvents chA_source_meter_show_limit_btn As Button
    Friend WithEvents chA_source_meter_measure_btn As Button
    Friend WithEvents chA_source_meter_measure_cb As MControls.MComboBox
    Friend WithEvents chA_source_meter_output_btn As Button
    Friend WithEvents chA_source_meter_set_btn As Button
    Friend WithEvents chA_current_unit_cb As MControls.MComboBox
    Friend WithEvents chA_auto_range_checkbox As CheckBox
    Friend WithEvents Label1 As Label
    Friend WithEvents chA_Limit_Current_txt As MControls.MTextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents chA_Current_txt As MControls.MTextBox
    Friend WithEvents Label11 As Label
    Friend WithEvents chA_Limit_Volt_txt As MControls.MTextBox
    Friend WithEvents Label12 As Label
    Friend WithEvents chA_Volt_txt As MControls.MTextBox
    Friend WithEvents chB_source_meter_gb As GroupBox
    Friend WithEvents chB_source_meter_get_VI_btn As Button
    Friend WithEvents chB_source_meter_show_limit_btn As Button
    Friend WithEvents chB_source_meter_measure_btn As Button
    Friend WithEvents chB_source_meter_measure_cb As MControls.MComboBox
    Friend WithEvents chB_source_meter_output_btn As Button
    Friend WithEvents chB_source_meter_set_btn As Button
    Friend WithEvents chB_current_unit_cb As MControls.MComboBox
    Friend WithEvents chB_auto_range_checkbox As CheckBox
    Friend WithEvents Label13 As Label
    Friend WithEvents chB_Limit_Current_txt As MControls.MTextBox
    Friend WithEvents Label14 As Label
    Friend WithEvents chB_Current_txt As MControls.MTextBox
    Friend WithEvents Label15 As Label
    Friend WithEvents chB_Limit_Volt_txt As MControls.MTextBox
    Friend WithEvents Label16 As Label
    Friend WithEvents chB_Volt_txt As MControls.MTextBox
    Friend WithEvents TableLayoutPanel3 As TableLayoutPanel
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents get_VI_ChA_bt As Button
    Friend WithEvents ps_unit_A_set_bt As Button
    Friend WithEvents Button7 As Button
    Friend WithEvents Button9 As Button
    Friend WithEvents MComboBox1 As MControls.MComboBox
    Friend WithEvents ps_Unit_chA_current_unit_cb As MControls.MComboBox
    Friend WithEvents Label20 As Label
    Friend WithEvents Unit_chA_Limit_CUR_txt As MControls.MTextBox
    Friend WithEvents Label21 As Label
    Friend WithEvents Unit_chA_CUR_txt As MControls.MTextBox
    Friend WithEvents Label22 As Label
    Friend WithEvents Unit_chA_Limit_Volt_txt As MControls.MTextBox
    Friend WithEvents Label23 As Label
    Friend WithEvents Unit_chA_Volt_txt As MControls.MTextBox
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents get_VI_ChB_bt As Button
    Friend WithEvents ps_unit_B_set_bt As Button
    Friend WithEvents Button6 As Button
    Friend WithEvents Button10 As Button
    Friend WithEvents MComboBox3 As MControls.MComboBox
    Friend WithEvents ps_Unit_chB_current_unit_cb As MControls.MComboBox
    Friend WithEvents Label24 As Label
    Friend WithEvents Unit_chB_Limit_CUR_txt As MControls.MTextBox
    Friend WithEvents Label25 As Label
    Friend WithEvents Unit_chB_CUR_txt As MControls.MTextBox
    Friend WithEvents Label26 As Label
    Friend WithEvents Unit_chB_Limit_VOLT_txt As MControls.MTextBox
    Friend WithEvents Label27 As Label
    Friend WithEvents Unit_chB_VOLT_txt As MControls.MTextBox
    Friend WithEvents FlowLayoutPanel1 As FlowLayoutPanel
    Friend WithEvents ps_Unit_output_bt As Button
    Friend WithEvents get_ps_unit_status_bt As Button
    Friend WithEvents verify_socket_bt As Button
    Friend WithEvents relay_control_Tab As TabPage
    Friend WithEvents relay_rtb As RichTextBox
    Friend WithEvents MaterialCheckbox1 As MaterialSkin.Controls.MaterialCheckbox
    Friend WithEvents MaterialCheckbox2 As MaterialSkin.Controls.MaterialCheckbox
    Friend WithEvents MaterialCheckbox3 As MaterialSkin.Controls.MaterialCheckbox
    Friend WithEvents MaterialCheckbox4 As MaterialSkin.Controls.MaterialCheckbox
    Friend WithEvents MaterialCheckbox5 As MaterialSkin.Controls.MaterialCheckbox
    Friend WithEvents MaterialCheckbox6 As MaterialSkin.Controls.MaterialCheckbox
    Friend WithEvents MaterialCheckbox7 As MaterialSkin.Controls.MaterialCheckbox
    Friend WithEvents MaterialCheckbox8 As MaterialSkin.Controls.MaterialCheckbox
    Friend WithEvents relay_8_sw As MaterialSkin.Controls.MaterialSwitch
    Friend WithEvents relay_7_sw As MaterialSkin.Controls.MaterialSwitch
    Friend WithEvents relay_6_sw As MaterialSkin.Controls.MaterialSwitch
    Friend WithEvents relay_5_sw As MaterialSkin.Controls.MaterialSwitch
    Friend WithEvents relay_4_sw As MaterialSkin.Controls.MaterialSwitch
    Friend WithEvents relay_3_sw As MaterialSkin.Controls.MaterialSwitch
    Friend WithEvents relay_2_sw As MaterialSkin.Controls.MaterialSwitch
    Friend WithEvents relay_1_sw As MaterialSkin.Controls.MaterialSwitch
    Friend WithEvents MaterialButton1 As MaterialSkin.Controls.MaterialButton
    Friend WithEvents MaterialButton2 As MaterialSkin.Controls.MaterialButton
    Friend WithEvents MaterialSwitch1 As MaterialSkin.Controls.MaterialSwitch
    Friend WithEvents MaterialButton3 As MaterialSkin.Controls.MaterialButton
    Friend WithEvents TabPage4 As TabPage
    Friend WithEvents clear_boonton_rtb_bt As MaterialSkin.Controls.MaterialButton
    Friend WithEvents _logging_boonton_rtb As RichTextBox
    Friend WithEvents boonton_init_bt As MaterialSkin.Controls.MaterialButton
    Friend WithEvents boonton_resource_cb As MaterialSkin.Controls.MaterialComboBox
    Friend WithEvents vna_rtb As RichTextBox
    Friend WithEvents init_VNA_BT As MaterialSkin.Controls.MaterialButton
    Friend WithEvents DirectoryEntry1 As DirectoryServices.DirectoryEntry
    Friend WithEvents cmd_vna_txb As MaterialSkin.Controls.MaterialTextBox2
    Friend WithEvents send_read_vna_bt As MaterialSkin.Controls.MaterialButton
    Friend WithEvents read_vna_bt As MaterialSkin.Controls.MaterialButton
    Friend WithEvents write_cmd_bt As MaterialSkin.Controls.MaterialButton
    Friend WithEvents boonton_read_CWarray_bt As MaterialSkin.Controls.MaterialButton
    Friend WithEvents relay_vna_state_bt As MaterialSkin.Controls.MaterialButton
    Friend WithEvents MaterialButton4 As MaterialSkin.Controls.MaterialButton
    Friend WithEvents MaterialButton5 As MaterialSkin.Controls.MaterialButton
    Friend WithEvents MaterialButton6 As MaterialSkin.Controls.MaterialButton
    Friend WithEvents TableLayoutPanel4 As TableLayoutPanel
    Friend WithEvents source_meter_picbtn As PictureBox
    Friend WithEvents Label17 As Label
    Friend WithEvents source_meter_address_txtbox As MControls.MTextBox
    Friend WithEvents TableLayoutPanel7 As TableLayoutPanel
    Friend WithEvents ps_unit_picbtn As PictureBox
    Friend WithEvents ps_unit_address_txtbox As MControls.MTextBox
    Friend WithEvents Label19 As Label
    Friend WithEvents ps_bias_pa_bt As Button
    Friend WithEvents ps_de_bias_pa_bt As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Button1 As Button
    Friend WithEvents Button3 As Button
    Friend WithEvents TabPage5 As TabPage
    Friend WithEvents ps_odp8354_rtb_clear_bt As MaterialSkin.Controls.MaterialButton
    Friend WithEvents ps_odp8354_rtb As RichTextBox
    Friend WithEvents MaterialSwitch2 As MaterialSkin.Controls.MaterialSwitch
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents TableLayoutPanel5 As TableLayoutPanel
    Friend WithEvents Panel3 As Panel
    Friend WithEvents MaterialDivider1 As MaterialSkin.Controls.MaterialDivider
    Friend WithEvents MaterialLabel1 As MaterialSkin.Controls.MaterialLabel
    Friend WithEvents CH1_Voltage_Limit_txb As MaterialSkin.Controls.MaterialTextBox2
    Friend WithEvents CH1_Voltage_txb As MaterialSkin.Controls.MaterialTextBox2
    Friend WithEvents CH1_Current_Limit_txb As MaterialSkin.Controls.MaterialTextBox2
    Friend WithEvents CH1_Current_txb As MaterialSkin.Controls.MaterialTextBox2
    Friend WithEvents Set_CH1_V_I_Bt As MaterialSkin.Controls.MaterialButton
    Friend WithEvents OUTPUT_Bt As MaterialSkin.Controls.MaterialSwitch
    Friend WithEvents ps_odp_cmd_txb As MaterialSkin.Controls.MaterialTextBox2
    Friend WithEvents ps_odp_write_read_bt As MaterialSkin.Controls.MaterialButton
    Friend WithEvents ps_odp_read_bt As MaterialSkin.Controls.MaterialButton
    Friend WithEvents ps_odp_send_bt As MaterialSkin.Controls.MaterialButton
    Friend WithEvents Read_CH1_V_I_Bt As MaterialSkin.Controls.MaterialButton
    Friend WithEvents Panel7 As Panel
    Friend WithEvents Read_CH4_V_I_Bt As MaterialSkin.Controls.MaterialButton
    Friend WithEvents OUTPUT_Ch4_Bt As MaterialSkin.Controls.MaterialSwitch
    Friend WithEvents Set_CH4_V_I_Bt As MaterialSkin.Controls.MaterialButton
    Friend WithEvents CH4_Current_Limit_txb As MaterialSkin.Controls.MaterialTextBox2
    Friend WithEvents CH4_Current_txb As MaterialSkin.Controls.MaterialTextBox2
    Friend WithEvents CH4_Voltage_Limit_txb As MaterialSkin.Controls.MaterialTextBox2
    Friend WithEvents CH4_Voltage_txb As MaterialSkin.Controls.MaterialTextBox2
    Friend WithEvents MaterialDivider4 As MaterialSkin.Controls.MaterialDivider
    Friend WithEvents MaterialLabel4 As MaterialSkin.Controls.MaterialLabel
    Friend WithEvents Panel5 As Panel
    Friend WithEvents Read_CH3_V_I_Bt As MaterialSkin.Controls.MaterialButton
    Friend WithEvents OUTPUT_Ch3_Bt As MaterialSkin.Controls.MaterialSwitch
    Friend WithEvents Set_CH3_V_I_Bt As MaterialSkin.Controls.MaterialButton
    Friend WithEvents CH3_Current_Limit_txb As MaterialSkin.Controls.MaterialTextBox2
    Friend WithEvents CH3_Current_txb As MaterialSkin.Controls.MaterialTextBox2
    Friend WithEvents CH3_Voltage_Limit_txb As MaterialSkin.Controls.MaterialTextBox2
    Friend WithEvents CH3_Voltage_txb As MaterialSkin.Controls.MaterialTextBox2
    Friend WithEvents MaterialDivider3 As MaterialSkin.Controls.MaterialDivider
    Friend WithEvents MaterialLabel3 As MaterialSkin.Controls.MaterialLabel
    Friend WithEvents Panel4 As Panel
    Friend WithEvents Read_CH2_V_I_Bt As MaterialSkin.Controls.MaterialButton
    Friend WithEvents OUTPUT_Ch2_Bt As MaterialSkin.Controls.MaterialSwitch
    Friend WithEvents Set_CH2_V_I_Bt As MaterialSkin.Controls.MaterialButton
    Friend WithEvents CH2_Current_Limit_txb As MaterialSkin.Controls.MaterialTextBox2
    Friend WithEvents CH2_Current_txb As MaterialSkin.Controls.MaterialTextBox2
    Friend WithEvents CH2_Voltage_Limit_txb As MaterialSkin.Controls.MaterialTextBox2
    Friend WithEvents CH2_Voltage_txb As MaterialSkin.Controls.MaterialTextBox2
    Friend WithEvents MaterialDivider2 As MaterialSkin.Controls.MaterialDivider
    Friend WithEvents MaterialLabel2 As MaterialSkin.Controls.MaterialLabel
    Friend WithEvents Read_VI_All As MaterialSkin.Controls.MaterialButton
    Friend WithEvents relay_16_sw As MaterialSkin.Controls.MaterialSwitch
    Friend WithEvents relay_15_sw As MaterialSkin.Controls.MaterialSwitch
    Friend WithEvents relay_14_sw As MaterialSkin.Controls.MaterialSwitch
    Friend WithEvents relay_13_sw As MaterialSkin.Controls.MaterialSwitch
    Friend WithEvents relay_12_sw As MaterialSkin.Controls.MaterialSwitch
    Friend WithEvents relay_11_sw As MaterialSkin.Controls.MaterialSwitch
    Friend WithEvents relay_10_sw As MaterialSkin.Controls.MaterialSwitch
    Friend WithEvents relay_9_sw As MaterialSkin.Controls.MaterialSwitch
    Friend WithEvents relay_all_clear_bt As MaterialSkin.Controls.MaterialButton
    Friend WithEvents MaterialButton7 As MaterialSkin.Controls.MaterialButton
    Friend WithEvents Button4 As Button
    Friend WithEvents Button5 As Button
    Friend WithEvents Button8 As Button
End Class
