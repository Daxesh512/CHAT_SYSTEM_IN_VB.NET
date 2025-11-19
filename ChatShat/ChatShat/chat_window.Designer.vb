<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class chat_window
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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(chat_window))
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.chfontcolor = New System.Windows.Forms.PictureBox()
        Me.sendmsj = New System.Windows.Forms.PictureBox()
        Me.dppic = New System.Windows.Forms.PictureBox()
        Me.chatbox = New System.Windows.Forms.RichTextBox()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.chatboxbackend = New System.Windows.Forms.RichTextBox()
        Me.msjbox = New System.Windows.Forms.TextBox()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.bwchat = New System.ComponentModel.BackgroundWorker()
        Me.tmchat = New System.Windows.Forms.Timer(Me.components)
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.ProfileToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.vpm = New System.Windows.Forms.ToolStripMenuItem()
        Me.edprof = New System.Windows.Forms.ToolStripMenuItem()
        Me.mycolor = New System.Windows.Forms.ColorDialog()
        Me.myfont = New System.Windows.Forms.FontDialog()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.lbl0 = New System.Windows.Forms.Label()
        Me.lstfrnds = New System.Windows.Forms.ListBox()
        Me.usr_mob = New System.Windows.Forms.Label()
        Me.usr_email = New System.Windows.Forms.Label()
        Me.usr_name = New System.Windows.Forms.Label()
        Me.about = New System.Windows.Forms.ToolStripMenuItem()
        CType(Me.chfontcolor, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.sendmsj, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dppic, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.MenuStrip1.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.SuspendLayout()
        '
        'chfontcolor
        '
        Me.chfontcolor.Image = CType(resources.GetObject("chfontcolor.Image"), System.Drawing.Image)
        Me.chfontcolor.Location = New System.Drawing.Point(276, 372)
        Me.chfontcolor.Name = "chfontcolor"
        Me.chfontcolor.Size = New System.Drawing.Size(56, 50)
        Me.chfontcolor.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.chfontcolor.TabIndex = 8
        Me.chfontcolor.TabStop = False
        Me.ToolTip1.SetToolTip(Me.chfontcolor, "Change Font and Color")
        '
        'sendmsj
        '
        Me.sendmsj.Cursor = System.Windows.Forms.Cursors.Hand
        Me.sendmsj.Image = CType(resources.GetObject("sendmsj.Image"), System.Drawing.Image)
        Me.sendmsj.Location = New System.Drawing.Point(598, 15)
        Me.sendmsj.Name = "sendmsj"
        Me.sendmsj.Size = New System.Drawing.Size(54, 48)
        Me.sendmsj.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.sendmsj.TabIndex = 4
        Me.sendmsj.TabStop = False
        Me.ToolTip1.SetToolTip(Me.sendmsj, "Send")
        '
        'dppic
        '
        Me.dppic.Cursor = System.Windows.Forms.Cursors.Hand
        Me.dppic.Location = New System.Drawing.Point(6, 12)
        Me.dppic.Name = "dppic"
        Me.dppic.Size = New System.Drawing.Size(72, 65)
        Me.dppic.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.dppic.TabIndex = 5
        Me.dppic.TabStop = False
        Me.ToolTip1.SetToolTip(Me.dppic, "Click to view image")
        '
        'chatbox
        '
        Me.chatbox.BackColor = System.Drawing.Color.White
        Me.chatbox.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.chatbox.Font = New System.Drawing.Font("Candara", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chatbox.Location = New System.Drawing.Point(6, 12)
        Me.chatbox.Name = "chatbox"
        Me.chatbox.ReadOnly = True
        Me.chatbox.Size = New System.Drawing.Size(643, 315)
        Me.chatbox.TabIndex = 1
        Me.chatbox.Text = ""
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.chatbox)
        Me.GroupBox1.Controls.Add(Me.chatboxbackend)
        Me.GroupBox1.Location = New System.Drawing.Point(276, 28)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(655, 335)
        Me.GroupBox1.TabIndex = 2
        Me.GroupBox1.TabStop = False
        '
        'chatboxbackend
        '
        Me.chatboxbackend.Location = New System.Drawing.Point(241, 19)
        Me.chatboxbackend.Name = "chatboxbackend"
        Me.chatboxbackend.Size = New System.Drawing.Size(140, 61)
        Me.chatboxbackend.TabIndex = 2
        Me.chatboxbackend.Text = ""
        '
        'msjbox
        '
        Me.msjbox.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.msjbox.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.msjbox.Location = New System.Drawing.Point(5, 11)
        Me.msjbox.Multiline = True
        Me.msjbox.Name = "msjbox"
        Me.msjbox.Size = New System.Drawing.Size(588, 58)
        Me.msjbox.TabIndex = 3
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.sendmsj)
        Me.GroupBox2.Controls.Add(Me.msjbox)
        Me.GroupBox2.Location = New System.Drawing.Point(276, 435)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(655, 74)
        Me.GroupBox2.TabIndex = 5
        Me.GroupBox2.TabStop = False
        '
        'bwchat
        '
        Me.bwchat.WorkerReportsProgress = True
        Me.bwchat.WorkerSupportsCancellation = True
        '
        'tmchat
        '
        Me.tmchat.Enabled = True
        Me.tmchat.Interval = 1000
        '
        'MenuStrip1
        '
        Me.MenuStrip1.BackColor = System.Drawing.Color.FromArgb(CType(CType(249, Byte), Integer), CType(CType(249, Byte), Integer), CType(CType(249, Byte), Integer))
        Me.MenuStrip1.Font = New System.Drawing.Font("Century Gothic", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ProfileToolStripMenuItem, Me.about})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional
        Me.MenuStrip1.Size = New System.Drawing.Size(937, 28)
        Me.MenuStrip1.TabIndex = 6
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'ProfileToolStripMenuItem
        '
        Me.ProfileToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.vpm, Me.edprof})
        Me.ProfileToolStripMenuItem.ForeColor = System.Drawing.Color.Black
        Me.ProfileToolStripMenuItem.ImageTransparentColor = System.Drawing.Color.Transparent
        Me.ProfileToolStripMenuItem.Name = "ProfileToolStripMenuItem"
        Me.ProfileToolStripMenuItem.Size = New System.Drawing.Size(66, 24)
        Me.ProfileToolStripMenuItem.Text = "Profile"
        '
        'vpm
        '
        Me.vpm.Name = "vpm"
        Me.vpm.Size = New System.Drawing.Size(249, 24)
        Me.vpm.Text = "View Private Messages"
        '
        'edprof
        '
        Me.edprof.Name = "edprof"
        Me.edprof.Size = New System.Drawing.Size(249, 24)
        Me.edprof.Text = "Edit Profile"
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.lbl0)
        Me.GroupBox3.Controls.Add(Me.lstfrnds)
        Me.GroupBox3.Controls.Add(Me.usr_mob)
        Me.GroupBox3.Controls.Add(Me.usr_email)
        Me.GroupBox3.Controls.Add(Me.usr_name)
        Me.GroupBox3.Controls.Add(Me.dppic)
        Me.GroupBox3.Dock = System.Windows.Forms.DockStyle.Left
        Me.GroupBox3.Location = New System.Drawing.Point(0, 28)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(270, 486)
        Me.GroupBox3.TabIndex = 9
        Me.GroupBox3.TabStop = False
        '
        'lbl0
        '
        Me.lbl0.AutoSize = True
        Me.lbl0.Font = New System.Drawing.Font("Arial", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl0.ForeColor = System.Drawing.Color.Black
        Me.lbl0.Location = New System.Drawing.Point(3, 107)
        Me.lbl0.Name = "lbl0"
        Me.lbl0.Size = New System.Drawing.Size(118, 22)
        Me.lbl0.TabIndex = 10
        Me.lbl0.Text = "Group Users"
        '
        'lstfrnds
        '
        Me.lstfrnds.BackColor = System.Drawing.Color.White
        Me.lstfrnds.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.lstfrnds.Font = New System.Drawing.Font("Century Gothic", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lstfrnds.ForeColor = System.Drawing.Color.Black
        Me.lstfrnds.FormattingEnabled = True
        Me.lstfrnds.ItemHeight = 20
        Me.lstfrnds.Location = New System.Drawing.Point(4, 129)
        Me.lstfrnds.Name = "lstfrnds"
        Me.lstfrnds.Size = New System.Drawing.Size(260, 340)
        Me.lstfrnds.TabIndex = 6
        '
        'usr_mob
        '
        Me.usr_mob.AutoSize = True
        Me.usr_mob.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.usr_mob.ForeColor = System.Drawing.Color.Black
        Me.usr_mob.Location = New System.Drawing.Point(85, 48)
        Me.usr_mob.Name = "usr_mob"
        Me.usr_mob.Size = New System.Drawing.Size(37, 14)
        Me.usr_mob.TabIndex = 9
        Me.usr_mob.Text = "mobile"
        '
        'usr_email
        '
        Me.usr_email.AutoSize = True
        Me.usr_email.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.usr_email.ForeColor = System.Drawing.Color.Black
        Me.usr_email.Location = New System.Drawing.Point(85, 34)
        Me.usr_email.Name = "usr_email"
        Me.usr_email.Size = New System.Drawing.Size(31, 14)
        Me.usr_email.TabIndex = 8
        Me.usr_email.Text = "email"
        '
        'usr_name
        '
        Me.usr_name.AutoSize = True
        Me.usr_name.Font = New System.Drawing.Font("Arial", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.usr_name.ForeColor = System.Drawing.Color.Black
        Me.usr_name.Location = New System.Drawing.Point(84, 12)
        Me.usr_name.Name = "usr_name"
        Me.usr_name.Size = New System.Drawing.Size(60, 22)
        Me.usr_name.TabIndex = 7
        Me.usr_name.Text = "Name"
        '
        'about
        '
        Me.about.Name = "about"
        Me.about.Size = New System.Drawing.Size(66, 24)
        Me.about.Text = "About"
        '
        'chat_window
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(937, 514)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.chfontcolor)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.MenuStrip1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MainMenuStrip = Me.MenuStrip1
        Me.MaximizeBox = False
        Me.Name = "chat_window"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "ChatShat"
        CType(Me.chfontcolor, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.sendmsj, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dppic, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents chatbox As System.Windows.Forms.RichTextBox
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents msjbox As System.Windows.Forms.TextBox
    Friend WithEvents sendmsj As System.Windows.Forms.PictureBox
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents bwchat As System.ComponentModel.BackgroundWorker
    Friend WithEvents tmchat As System.Windows.Forms.Timer
    Friend WithEvents MenuStrip1 As System.Windows.Forms.MenuStrip
    Friend WithEvents ProfileToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents vpm As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents edprof As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents chfontcolor As System.Windows.Forms.PictureBox
    Friend WithEvents mycolor As System.Windows.Forms.ColorDialog
    Friend WithEvents myfont As System.Windows.Forms.FontDialog
    Friend WithEvents chatboxbackend As System.Windows.Forms.RichTextBox
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents lbl0 As Label
    Friend WithEvents lstfrnds As ListBox
    Friend WithEvents usr_mob As Label
    Friend WithEvents usr_email As Label
    Friend WithEvents usr_name As Label
    Friend WithEvents dppic As PictureBox
    Friend WithEvents about As ToolStripMenuItem
End Class
