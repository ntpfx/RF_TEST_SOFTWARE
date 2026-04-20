<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Unit_TEST_FORM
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
        Me.Button_RunTests = New System.Windows.Forms.Button()
        Me.RichTextBox_Debug = New System.Windows.Forms.RichTextBox()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'Button_RunTests
        '
        Me.Button_RunTests.Location = New System.Drawing.Point(12, 12)
        Me.Button_RunTests.Name = "Button_RunTests"
        Me.Button_RunTests.Size = New System.Drawing.Size(77, 47)
        Me.Button_RunTests.TabIndex = 0
        Me.Button_RunTests.Text = "Button1"
        Me.Button_RunTests.UseVisualStyleBackColor = True
        '
        'RichTextBox_Debug
        '
        Me.RichTextBox_Debug.Location = New System.Drawing.Point(96, 13)
        Me.RichTextBox_Debug.Name = "RichTextBox_Debug"
        Me.RichTextBox_Debug.Size = New System.Drawing.Size(978, 569)
        Me.RichTextBox_Debug.TabIndex = 1
        Me.RichTextBox_Debug.Text = ""
        '
        'Button2
        '
        Me.Button2.Location = New System.Drawing.Point(13, 81)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(75, 48)
        Me.Button2.TabIndex = 2
        Me.Button2.Text = "Button2"
        Me.Button2.UseVisualStyleBackColor = True
        '
        'Unit_TEST_FORM
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1086, 594)
        Me.Controls.Add(Me.Button2)
        Me.Controls.Add(Me.RichTextBox_Debug)
        Me.Controls.Add(Me.Button_RunTests)
        Me.Name = "Unit_TEST_FORM"
        Me.Text = "Unit_TEST_FORM"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Button_RunTests As Button
    Friend WithEvents RichTextBox_Debug As RichTextBox
    Friend WithEvents Button2 As Button
End Class
