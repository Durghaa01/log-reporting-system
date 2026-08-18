<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.admin_btn = New System.Windows.Forms.Button()
        Me.staff_btn = New System.Windows.Forms.Button()
        Me.ext_btn = New System.Windows.Forms.Button()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'PictureBox1
        '
        Me.PictureBox1.BackColor = System.Drawing.Color.Transparent
        Me.PictureBox1.BackgroundImage = CType(resources.GetObject("PictureBox1.BackgroundImage"), System.Drawing.Image)
        Me.PictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox1.Location = New System.Drawing.Point(228, 61)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(244, 256)
        Me.PictureBox1.TabIndex = 0
        Me.PictureBox1.TabStop = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Constantia", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.Label1.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1.Location = New System.Drawing.Point(203, 29)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(297, 29)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "LOG REPORTING SYSTEM"
        '
        'admin_btn
        '
        Me.admin_btn.BackColor = System.Drawing.Color.SkyBlue
        Me.admin_btn.Location = New System.Drawing.Point(228, 343)
        Me.admin_btn.Name = "admin_btn"
        Me.admin_btn.Size = New System.Drawing.Size(99, 29)
        Me.admin_btn.TabIndex = 2
        Me.admin_btn.Text = "ADMIN"
        Me.admin_btn.UseVisualStyleBackColor = False
        '
        'staff_btn
        '
        Me.staff_btn.BackColor = System.Drawing.Color.SkyBlue
        Me.staff_btn.Location = New System.Drawing.Point(372, 343)
        Me.staff_btn.Name = "staff_btn"
        Me.staff_btn.Size = New System.Drawing.Size(100, 29)
        Me.staff_btn.TabIndex = 3
        Me.staff_btn.Text = "STAFF"
        Me.staff_btn.UseVisualStyleBackColor = False
        '
        'ext_btn
        '
        Me.ext_btn.BackColor = System.Drawing.Color.Tomato
        Me.ext_btn.Location = New System.Drawing.Point(586, 391)
        Me.ext_btn.Name = "ext_btn"
        Me.ext_btn.Size = New System.Drawing.Size(98, 29)
        Me.ext_btn.TabIndex = 4
        Me.ext_btn.Text = "EXIT"
        Me.ext_btn.UseVisualStyleBackColor = False
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(10.0!, 22.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.PowderBlue
        Me.BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), System.Drawing.Image)
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(726, 448)
        Me.Controls.Add(Me.ext_btn)
        Me.Controls.Add(Me.staff_btn)
        Me.Controls.Add(Me.admin_btn)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.PictureBox1)
        Me.Font = New System.Drawing.Font("Constantia", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Form1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Log Reporting System"
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Label1 As Label
    Friend WithEvents admin_btn As Button
    Friend WithEvents staff_btn As Button
    Friend WithEvents ext_btn As Button
End Class
