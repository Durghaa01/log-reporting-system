<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form3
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form3))
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.staffRegister_btn = New System.Windows.Forms.Button()
        Me.viewReport_btn = New System.Windows.Forms.Button()
        Me.resetPsw_btn = New System.Windows.Forms.Button()
        Me.cancel_btn = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Button1 = New System.Windows.Forms.Button()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'PictureBox1
        '
        Me.PictureBox1.BackColor = System.Drawing.Color.Transparent
        Me.PictureBox1.BackgroundImage = CType(resources.GetObject("PictureBox1.BackgroundImage"), System.Drawing.Image)
        Me.PictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox1.Location = New System.Drawing.Point(39, 71)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(305, 352)
        Me.PictureBox1.TabIndex = 0
        Me.PictureBox1.TabStop = False
        '
        'staffRegister_btn
        '
        Me.staffRegister_btn.BackColor = System.Drawing.Color.SkyBlue
        Me.staffRegister_btn.Font = New System.Drawing.Font("Constantia", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.staffRegister_btn.Location = New System.Drawing.Point(418, 140)
        Me.staffRegister_btn.Name = "staffRegister_btn"
        Me.staffRegister_btn.Size = New System.Drawing.Size(251, 30)
        Me.staffRegister_btn.TabIndex = 1
        Me.staffRegister_btn.Text = "STAFF REGISTRATION"
        Me.staffRegister_btn.UseVisualStyleBackColor = False
        '
        'viewReport_btn
        '
        Me.viewReport_btn.BackColor = System.Drawing.Color.SkyBlue
        Me.viewReport_btn.Font = New System.Drawing.Font("Constantia", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.viewReport_btn.Location = New System.Drawing.Point(418, 199)
        Me.viewReport_btn.Name = "viewReport_btn"
        Me.viewReport_btn.Size = New System.Drawing.Size(251, 28)
        Me.viewReport_btn.TabIndex = 2
        Me.viewReport_btn.Text = "VIEW REPORT"
        Me.viewReport_btn.UseVisualStyleBackColor = False
        '
        'resetPsw_btn
        '
        Me.resetPsw_btn.BackColor = System.Drawing.Color.SkyBlue
        Me.resetPsw_btn.Font = New System.Drawing.Font("Constantia", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.resetPsw_btn.Location = New System.Drawing.Point(418, 302)
        Me.resetPsw_btn.Name = "resetPsw_btn"
        Me.resetPsw_btn.Size = New System.Drawing.Size(251, 28)
        Me.resetPsw_btn.TabIndex = 3
        Me.resetPsw_btn.Text = "RESET ADMIN PASSWORD"
        Me.resetPsw_btn.UseVisualStyleBackColor = False
        '
        'cancel_btn
        '
        Me.cancel_btn.BackColor = System.Drawing.Color.Tomato
        Me.cancel_btn.Font = New System.Drawing.Font("Constantia", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.cancel_btn.Location = New System.Drawing.Point(665, 418)
        Me.cancel_btn.Name = "cancel_btn"
        Me.cancel_btn.Size = New System.Drawing.Size(94, 30)
        Me.cancel_btn.TabIndex = 4
        Me.cancel_btn.Text = "CANCEL"
        Me.cancel_btn.UseVisualStyleBackColor = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Location = New System.Drawing.Point(273, 17)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(250, 29)
        Me.Label1.TabIndex = 5
        Me.Label1.Text = "LEMBAGA AIR PERAK"
        '
        'Button1
        '
        Me.Button1.BackColor = System.Drawing.Color.SkyBlue
        Me.Button1.Font = New System.Drawing.Font("Constantia", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.Button1.Location = New System.Drawing.Point(418, 254)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(251, 28)
        Me.Button1.TabIndex = 6
        Me.Button1.Text = "STAFF INFORMATION"
        Me.Button1.UseVisualStyleBackColor = False
        '
        'Form3
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(14.0!, 29.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.PowderBlue
        Me.BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), System.Drawing.Image)
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(771, 460)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.cancel_btn)
        Me.Controls.Add(Me.resetPsw_btn)
        Me.Controls.Add(Me.viewReport_btn)
        Me.Controls.Add(Me.staffRegister_btn)
        Me.Controls.Add(Me.PictureBox1)
        Me.Font = New System.Drawing.Font("Constantia", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Form3"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Log Reporting System"
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents staffRegister_btn As Button
    Friend WithEvents viewReport_btn As Button
    Friend WithEvents resetPsw_btn As Button
    Friend WithEvents cancel_btn As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Button1 As Button
End Class
