<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class dblogindetails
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(dblogindetails))
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.host_Text = New System.Windows.Forms.TextBox()
        Me.port_Text = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.user_Text = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.pass_Text = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.db_text = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.auto_db = New System.Windows.Forms.RadioButton()
        Me.man_db = New System.Windows.Forms.RadioButton()
        Me.login_btn = New System.Windows.Forms.Button()
        Me.close_btn = New System.Windows.Forms.Button()
        Me.edit = New System.Windows.Forms.CheckBox()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.MediumAquamarine
        Me.Label1.Location = New System.Drawing.Point(28, 19)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(217, 19)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Enter your Database Details"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.MediumAquamarine
        Me.Label2.Location = New System.Drawing.Point(28, 65)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(99, 21)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Host/Server"
        '
        'host_Text
        '
        Me.host_Text.Enabled = False
        Me.host_Text.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.host_Text.ForeColor = System.Drawing.Color.DarkOrange
        Me.host_Text.Location = New System.Drawing.Point(32, 87)
        Me.host_Text.Name = "host_Text"
        Me.host_Text.Size = New System.Drawing.Size(299, 27)
        Me.host_Text.TabIndex = 2
        Me.host_Text.Text = "localhost"
        '
        'port_Text
        '
        Me.port_Text.Enabled = False
        Me.port_Text.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.port_Text.ForeColor = System.Drawing.Color.DarkOrange
        Me.port_Text.Location = New System.Drawing.Point(32, 139)
        Me.port_Text.Name = "port_Text"
        Me.port_Text.Size = New System.Drawing.Size(299, 27)
        Me.port_Text.TabIndex = 4
        Me.port_Text.Text = "3306"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.MediumAquamarine
        Me.Label3.Location = New System.Drawing.Point(28, 117)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(41, 21)
        Me.Label3.TabIndex = 3
        Me.Label3.Text = "Port"
        '
        'user_Text
        '
        Me.user_Text.Enabled = False
        Me.user_Text.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.user_Text.ForeColor = System.Drawing.Color.DarkOrange
        Me.user_Text.Location = New System.Drawing.Point(32, 191)
        Me.user_Text.Name = "user_Text"
        Me.user_Text.Size = New System.Drawing.Size(299, 27)
        Me.user_Text.TabIndex = 6
        Me.user_Text.Text = "root"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.MediumAquamarine
        Me.Label4.Location = New System.Drawing.Point(28, 169)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(42, 21)
        Me.Label4.TabIndex = 5
        Me.Label4.Text = "User"
        '
        'pass_Text
        '
        Me.pass_Text.Enabled = False
        Me.pass_Text.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pass_Text.ForeColor = System.Drawing.Color.DarkOrange
        Me.pass_Text.Location = New System.Drawing.Point(32, 243)
        Me.pass_Text.Name = "pass_Text"
        Me.pass_Text.Size = New System.Drawing.Size(299, 27)
        Me.pass_Text.TabIndex = 8
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.MediumAquamarine
        Me.Label5.Location = New System.Drawing.Point(28, 221)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(82, 21)
        Me.Label5.TabIndex = 7
        Me.Label5.Text = "Password"
        '
        'db_text
        '
        Me.db_text.Enabled = False
        Me.db_text.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.db_text.ForeColor = System.Drawing.Color.DarkOrange
        Me.db_text.Location = New System.Drawing.Point(32, 326)
        Me.db_text.Name = "db_text"
        Me.db_text.Size = New System.Drawing.Size(299, 27)
        Me.db_text.TabIndex = 10
        Me.db_text.Text = "db_chatshat"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.MediumAquamarine
        Me.Label6.Location = New System.Drawing.Point(28, 304)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(89, 21)
        Me.Label6.TabIndex = 9
        Me.Label6.Text = "Database"
        '
        'auto_db
        '
        Me.auto_db.AutoSize = True
        Me.auto_db.Checked = True
        Me.auto_db.Enabled = False
        Me.auto_db.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.auto_db.ForeColor = System.Drawing.Color.MediumAquamarine
        Me.auto_db.Location = New System.Drawing.Point(32, 276)
        Me.auto_db.Name = "auto_db"
        Me.auto_db.Size = New System.Drawing.Size(151, 25)
        Me.auto_db.TabIndex = 11
        Me.auto_db.TabStop = True
        Me.auto_db.Text = "Auto Database"
        Me.auto_db.UseVisualStyleBackColor = True
        '
        'man_db
        '
        Me.man_db.AutoSize = True
        Me.man_db.Enabled = False
        Me.man_db.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.man_db.ForeColor = System.Drawing.Color.MediumAquamarine
        Me.man_db.Location = New System.Drawing.Point(184, 276)
        Me.man_db.Name = "man_db"
        Me.man_db.Size = New System.Drawing.Size(171, 25)
        Me.man_db.TabIndex = 12
        Me.man_db.Text = "Manual Database"
        Me.man_db.UseVisualStyleBackColor = True
        '
        'login_btn
        '
        Me.login_btn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.login_btn.FlatAppearance.BorderColor = System.Drawing.Color.MediumAquamarine
        Me.login_btn.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White
        Me.login_btn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White
        Me.login_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.login_btn.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.login_btn.ForeColor = System.Drawing.Color.MediumAquamarine
        Me.login_btn.Location = New System.Drawing.Point(32, 364)
        Me.login_btn.Name = "login_btn"
        Me.login_btn.Size = New System.Drawing.Size(112, 41)
        Me.login_btn.TabIndex = 13
        Me.login_btn.Text = "Login"
        Me.login_btn.UseVisualStyleBackColor = True
        '
        'close_btn
        '
        Me.close_btn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.close_btn.FlatAppearance.BorderColor = System.Drawing.Color.MediumAquamarine
        Me.close_btn.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White
        Me.close_btn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White
        Me.close_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.close_btn.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.close_btn.ForeColor = System.Drawing.Color.MediumAquamarine
        Me.close_btn.Location = New System.Drawing.Point(219, 364)
        Me.close_btn.Name = "close_btn"
        Me.close_btn.Size = New System.Drawing.Size(112, 41)
        Me.close_btn.TabIndex = 14
        Me.close_btn.Text = "Close App"
        Me.close_btn.UseVisualStyleBackColor = True
        '
        'edit
        '
        Me.edit.AutoSize = True
        Me.edit.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.edit.ForeColor = System.Drawing.Color.MediumAquamarine
        Me.edit.Location = New System.Drawing.Point(219, 51)
        Me.edit.Name = "edit"
        Me.edit.Size = New System.Drawing.Size(114, 25)
        Me.edit.TabIndex = 15
        Me.edit.Text = "Edit Values"
        Me.edit.UseVisualStyleBackColor = True
        '
        'dblogindetails
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(367, 413)
        Me.Controls.Add(Me.edit)
        Me.Controls.Add(Me.close_btn)
        Me.Controls.Add(Me.login_btn)
        Me.Controls.Add(Me.man_db)
        Me.Controls.Add(Me.auto_db)
        Me.Controls.Add(Me.db_text)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.pass_Text)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.user_Text)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.port_Text)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.host_Text)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "dblogindetails"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Database Login"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents host_Text As TextBox
    Friend WithEvents port_Text As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents user_Text As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents pass_Text As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents db_text As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents auto_db As RadioButton
    Friend WithEvents man_db As RadioButton
    Friend WithEvents login_btn As Button
    Friend WithEvents close_btn As Button
    Friend WithEvents edit As CheckBox
End Class
