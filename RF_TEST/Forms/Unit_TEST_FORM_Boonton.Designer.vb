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
        'Unit_TEST_FORM_Boonton
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(825, 582)
        Me.Controls.Add(Me.Button_RunTests)
        Me.Controls.Add(Me.RichTextBox_Debug)
        Me.Name = "Unit_TEST_FORM_Boonton"
        Me.Text = "Unit_TEST_FORM_Boonton"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents RichTextBox_Debug As RichTextBox
    Friend WithEvents Button_RunTests As Button
End Class
