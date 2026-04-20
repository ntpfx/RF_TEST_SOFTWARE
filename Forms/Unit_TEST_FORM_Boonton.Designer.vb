<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Unit_TEST_FORM_Boonton
    Inherits System.Windows.Forms.Form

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
        Me.RichTextBox_Debug = New System.Windows.Forms.RichTextBox()
        Me.Button_RunTests = New System.Windows.Forms.Button()
        Me.MaterialTextBox21 = New MaterialSkin.Controls.MaterialTextBox2()
        Me.TextBox1 = New System.Windows.Forms.TextBox()
        Me.SuspendLayout()
        '
        'RichTextBox_Debug
        '
        Me.RichTextBox_Debug.Location = New System.Drawing.Point(111, 12)
        Me.RichTextBox_Debug.Name = "RichTextBox_Debug"
        Me.RichTextBox_Debug.Size = New System.Drawing.Size(702, 558)
        Me.RichTextBox_Debug.TabIndex = 0
        Me.RichTextBox_Debug.Text = ""
        '
        'Button_RunTests
        '
        Me.Button_RunTests.Location = New System.Drawing.Point(13, 12)
        Me.Button_RunTests.Name = "Button_RunTests"
        Me.Button_RunTests.Size = New System.Drawing.Size(75, 23)
        Me.Button_RunTests.TabIndex = 1
        Me.Button_RunTests.Text = "Button1"
        Me.Button_RunTests.UseVisualStyleBackColor = True
        '
        'MaterialTextBox21
        '
        Me.MaterialTextBox21.AnimateReadOnly = False
        Me.MaterialTextBox21.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.None
        Me.MaterialTextBox21.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.None
        Me.MaterialTextBox21.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.MaterialTextBox21.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal
        Me.MaterialTextBox21.Depth = 0
        Me.MaterialTextBox21.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        Me.MaterialTextBox21.HideSelection = True
        Me.MaterialTextBox21.LeadingIcon = Nothing
        Me.MaterialTextBox21.Location = New System.Drawing.Point(12, 143)
        Me.MaterialTextBox21.MaxLength = 32767
        Me.MaterialTextBox21.MouseState = MaterialSkin.MouseState.OUT
        Me.MaterialTextBox21.Name = "MaterialTextBox21"
        Me.MaterialTextBox21.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.MaterialTextBox21.PrefixSuffixText = Nothing
        Me.MaterialTextBox21.ReadOnly = False
        Me.MaterialTextBox21.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.MaterialTextBox21.SelectedText = ""
        Me.MaterialTextBox21.SelectionLength = 0
        Me.MaterialTextBox21.SelectionStart = 0
        Me.MaterialTextBox21.ShortcutsEnabled = True
        Me.MaterialTextBox21.Size = New System.Drawing.Size(250, 48)
        Me.MaterialTextBox21.TabIndex = 2
        Me.MaterialTextBox21.TabStop = False
        Me.MaterialTextBox21.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.MaterialTextBox21.TrailingIcon = Nothing
        Me.MaterialTextBox21.UseSystemPasswordChar = False
        '
        'TextBox1
        '
        Me.TextBox1.Location = New System.Drawing.Point(12, 225)
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.Size = New System.Drawing.Size(250, 20)
        Me.TextBox1.TabIndex = 3
        '
        'Unit_TEST_FORM_Boonton
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(825, 582)
        Me.Controls.Add(Me.TextBox1)
        Me.Controls.Add(Me.MaterialTextBox21)
        Me.Controls.Add(Me.Button_RunTests)
        Me.Controls.Add(Me.RichTextBox_Debug)
        Me.Name = "Unit_TEST_FORM_Boonton"
        Me.Text = "Unit_TEST_FORM_Boonton"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents RichTextBox_Debug As RichTextBox
    Friend WithEvents Button_RunTests As Button
    Friend WithEvents MaterialTextBox21 As MaterialSkin.Controls.MaterialTextBox2
    Friend WithEvents TextBox1 As TextBox
End Class
