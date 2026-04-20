<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormBoontonTest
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
        Me.txtDllPath = New System.Windows.Forms.TextBox()
        Me.txtResource = New System.Windows.Forms.TextBox()
        Me.cboChannel = New System.Windows.Forms.ComboBox()
        Me.btnConnect = New System.Windows.Forms.Button()
        Me.btnIDN = New System.Windows.Forms.Button()
        Me.btndisconnect = New System.Windows.Forms.Button()
        Me.btnmeasure = New System.Windows.Forms.Button()
        Me.btnscan = New System.Windows.Forms.Button()
        Me.rtbLog = New System.Windows.Forms.RichTextBox()
        Me.lstResources = New System.Windows.Forms.ListBox()
        Me.btnSetDll = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'txtDllPath
        '
        Me.txtDllPath.Location = New System.Drawing.Point(13, 13)
        Me.txtDllPath.Name = "txtDllPath"
        Me.txtDllPath.Size = New System.Drawing.Size(397, 20)
        Me.txtDllPath.TabIndex = 0
        '
        'txtResource
        '
        Me.txtResource.Location = New System.Drawing.Point(12, 39)
        Me.txtResource.Name = "txtResource"
        Me.txtResource.Size = New System.Drawing.Size(397, 20)
        Me.txtResource.TabIndex = 1
        '
        'cboChannel
        '
        Me.cboChannel.FormattingEnabled = True
        Me.cboChannel.Location = New System.Drawing.Point(12, 77)
        Me.cboChannel.Name = "cboChannel"
        Me.cboChannel.Size = New System.Drawing.Size(121, 21)
        Me.cboChannel.TabIndex = 2
        '
        'btnConnect
        '
        Me.btnConnect.Location = New System.Drawing.Point(13, 128)
        Me.btnConnect.Name = "btnConnect"
        Me.btnConnect.Size = New System.Drawing.Size(75, 23)
        Me.btnConnect.TabIndex = 3
        Me.btnConnect.Text = "CN"
        Me.btnConnect.UseVisualStyleBackColor = True
        '
        'btnIDN
        '
        Me.btnIDN.Location = New System.Drawing.Point(175, 128)
        Me.btnIDN.Name = "btnIDN"
        Me.btnIDN.Size = New System.Drawing.Size(75, 23)
        Me.btnIDN.TabIndex = 4
        Me.btnIDN.Text = "IDN"
        Me.btnIDN.UseVisualStyleBackColor = True
        '
        'btndisconnect
        '
        Me.btndisconnect.Location = New System.Drawing.Point(94, 128)
        Me.btndisconnect.Name = "btndisconnect"
        Me.btndisconnect.Size = New System.Drawing.Size(75, 23)
        Me.btndisconnect.TabIndex = 5
        Me.btndisconnect.Text = "DN"
        Me.btndisconnect.UseVisualStyleBackColor = True
        '
        'btnmeasure
        '
        Me.btnmeasure.Location = New System.Drawing.Point(13, 175)
        Me.btnmeasure.Name = "btnmeasure"
        Me.btnmeasure.Size = New System.Drawing.Size(75, 23)
        Me.btnmeasure.TabIndex = 6
        Me.btnmeasure.Text = "MS"
        Me.btnmeasure.UseVisualStyleBackColor = True
        '
        'btnscan
        '
        Me.btnscan.Location = New System.Drawing.Point(94, 175)
        Me.btnscan.Name = "btnscan"
        Me.btnscan.Size = New System.Drawing.Size(75, 23)
        Me.btnscan.TabIndex = 7
        Me.btnscan.Text = "SC"
        Me.btnscan.UseVisualStyleBackColor = True
        '
        'rtbLog
        '
        Me.rtbLog.Location = New System.Drawing.Point(12, 345)
        Me.rtbLog.Name = "rtbLog"
        Me.rtbLog.Size = New System.Drawing.Size(775, 233)
        Me.rtbLog.TabIndex = 8
        Me.rtbLog.Text = ""
        '
        'lstResources
        '
        Me.lstResources.FormattingEnabled = True
        Me.lstResources.Location = New System.Drawing.Point(435, 13)
        Me.lstResources.Name = "lstResources"
        Me.lstResources.Size = New System.Drawing.Size(353, 173)
        Me.lstResources.TabIndex = 9
        '
        'btnSetDll
        '
        Me.btnSetDll.Location = New System.Drawing.Point(13, 214)
        Me.btnSetDll.Name = "btnSetDll"
        Me.btnSetDll.Size = New System.Drawing.Size(75, 23)
        Me.btnSetDll.TabIndex = 10
        Me.btnSetDll.Text = "SetDll"
        Me.btnSetDll.UseVisualStyleBackColor = True
        '
        'FormBoontonTest
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 590)
        Me.Controls.Add(Me.btnSetDll)
        Me.Controls.Add(Me.lstResources)
        Me.Controls.Add(Me.rtbLog)
        Me.Controls.Add(Me.btnscan)
        Me.Controls.Add(Me.btnmeasure)
        Me.Controls.Add(Me.btndisconnect)
        Me.Controls.Add(Me.btnIDN)
        Me.Controls.Add(Me.btnConnect)
        Me.Controls.Add(Me.cboChannel)
        Me.Controls.Add(Me.txtResource)
        Me.Controls.Add(Me.txtDllPath)
        Me.Name = "FormBoontonTest"
        Me.Text = "FormBoontonTest"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents txtDllPath As TextBox
    Friend WithEvents txtResource As TextBox
    Friend WithEvents cboChannel As ComboBox
    Friend WithEvents btnConnect As Button
    Friend WithEvents btnIDN As Button
    Friend WithEvents btndisconnect As Button
    Friend WithEvents btnmeasure As Button
    Friend WithEvents btnscan As Button
    Friend WithEvents rtbLog As RichTextBox
    Friend WithEvents lstResources As ListBox
    Friend WithEvents btnSetDll As Button
End Class
