<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmLogin
    Inherits System.Windows.Forms.Form

    ' Form overrides Dispose to clean up the component list.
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

    #Region "Windows Form Designer generated code"

    ' Required by the Windows Form Designer.
    Private components As System.ComponentModel.IContainer

    ' NOTE: The following procedure is required by the Windows Form Designer.
    ' It can be modified using the Windows Form Designer.
    ' Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.lblSubtitle = New System.Windows.Forms.Label()
        Me.pnlAccent = New System.Windows.Forms.Panel()
        Me.lblStaffLogin = New System.Windows.Forms.Label()
        Me.lblUsername = New System.Windows.Forms.Label()
        Me.txtUsername = New System.Windows.Forms.TextBox()
        Me.lblPassword = New System.Windows.Forms.Label()
        Me.txtPassword = New System.Windows.Forms.TextBox()
        Me.btnLogin = New System.Windows.Forms.Button()
        Me.btnExit = New System.Windows.Forms.Button()
        Me.lblHint = New System.Windows.Forms.Label()
        Me.lblStudent = New System.Windows.Forms.Label()
        Me.pnlHeader.SuspendLayout()
        Me.pnlAccent.SuspendLayout()
        Me.SuspendLayout()
        '
        ' pnlHeader
        '
        Me.pnlHeader.Controls.Add(Me.lblTitle)
        Me.pnlHeader.Controls.Add(Me.lblSubtitle)
        Me.pnlHeader.BackColor = System.Drawing.Color.FromArgb(15, 42, 68)
        Me.pnlHeader.Font = New System.Drawing.Font("Segoe UI", 10!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnlHeader.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41)
        Me.pnlHeader.Location = New System.Drawing.Point(0, 0)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(560, 105)
        Me.pnlHeader.TabIndex = 0
        ' lblTitle
        '
        Me.lblTitle.AutoSize = False
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 20!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTitle.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.lblTitle.Location = New System.Drawing.Point(35, 18)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(490, 38)
        Me.lblTitle.TabIndex = 1
        Me.lblTitle.Text = "Airline Travel Loan System"
        ' lblSubtitle
        '
        Me.lblSubtitle.AutoSize = False
        Me.lblSubtitle.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(190, 215, 235)
        Me.lblSubtitle.Location = New System.Drawing.Point(35, 60)
        Me.lblSubtitle.Name = "lblSubtitle"
        Me.lblSubtitle.Size = New System.Drawing.Size(490, 28)
        Me.lblSubtitle.TabIndex = 2
        Me.lblSubtitle.Text = "Integrated Airline Ticket Billing and Travel Loan Management"
        ' pnlAccent
        '
        Me.pnlAccent.BackColor = System.Drawing.Color.FromArgb(230, 110, 0)
        Me.pnlAccent.Font = New System.Drawing.Font("Segoe UI", 10!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnlAccent.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41)
        Me.pnlAccent.Location = New System.Drawing.Point(0, 105)
        Me.pnlAccent.Name = "pnlAccent"
        Me.pnlAccent.Size = New System.Drawing.Size(560, 6)
        Me.pnlAccent.TabIndex = 3
        ' lblStaffLogin
        '
        Me.lblStaffLogin.AutoSize = False
        Me.lblStaffLogin.Font = New System.Drawing.Font("Segoe UI", 16!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblStaffLogin.ForeColor = System.Drawing.Color.FromArgb(15, 42, 68)
        Me.lblStaffLogin.Location = New System.Drawing.Point(40, 135)
        Me.lblStaffLogin.Name = "lblStaffLogin"
        Me.lblStaffLogin.Size = New System.Drawing.Size(480, 35)
        Me.lblStaffLogin.TabIndex = 4
        Me.lblStaffLogin.Text = "Staff Login"
        ' lblUsername
        '
        Me.lblUsername.AutoSize = False
        Me.lblUsername.Font = New System.Drawing.Font("Segoe UI", 10!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblUsername.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41)
        Me.lblUsername.Location = New System.Drawing.Point(40, 195)
        Me.lblUsername.Name = "lblUsername"
        Me.lblUsername.Size = New System.Drawing.Size(120, 28)
        Me.lblUsername.TabIndex = 5
        Me.lblUsername.Text = "Username:"
        ' txtUsername
        '
        Me.txtUsername.Font = New System.Drawing.Font("Segoe UI", 10!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtUsername.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41)
        Me.txtUsername.Location = New System.Drawing.Point(170, 192)
        Me.txtUsername.Name = "txtUsername"
        Me.txtUsername.Size = New System.Drawing.Size(330, 30)
        Me.txtUsername.TabIndex = 6
        Me.txtUsername.Text = ""
        Me.txtUsername.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        ' lblPassword
        '
        Me.lblPassword.AutoSize = False
        Me.lblPassword.Font = New System.Drawing.Font("Segoe UI", 10!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPassword.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41)
        Me.lblPassword.Location = New System.Drawing.Point(40, 245)
        Me.lblPassword.Name = "lblPassword"
        Me.lblPassword.Size = New System.Drawing.Size(120, 28)
        Me.lblPassword.TabIndex = 7
        Me.lblPassword.Text = "Password:"
        ' txtPassword
        '
        Me.txtPassword.Font = New System.Drawing.Font("Segoe UI", 10!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPassword.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41)
        Me.txtPassword.Location = New System.Drawing.Point(170, 242)
        Me.txtPassword.Name = "txtPassword"
        Me.txtPassword.Size = New System.Drawing.Size(330, 30)
        Me.txtPassword.TabIndex = 8
        Me.txtPassword.Text = ""
        Me.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPassword.PasswordChar = "*"c
        ' btnLogin
        '
        Me.btnLogin.BackColor = System.Drawing.Color.FromArgb(2, 119, 182)
        Me.btnLogin.Font = New System.Drawing.Font("Segoe UI", 11!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnLogin.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.btnLogin.Location = New System.Drawing.Point(170, 300)
        Me.btnLogin.Name = "btnLogin"
        Me.btnLogin.Size = New System.Drawing.Size(160, 45)
        Me.btnLogin.TabIndex = 9
        Me.btnLogin.Text = "Login"
        Me.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLogin.FlatAppearance.BorderSize = 0
        Me.btnLogin.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(3, 140, 210)
        Me.btnLogin.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnLogin.UseVisualStyleBackColor = False
        ' btnExit
        '
        Me.btnExit.BackColor = System.Drawing.Color.FromArgb(90, 105, 120)
        Me.btnExit.Font = New System.Drawing.Font("Segoe UI", 11!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExit.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.btnExit.Location = New System.Drawing.Point(340, 300)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(160, 45)
        Me.btnExit.TabIndex = 10
        Me.btnExit.Text = "Exit"
        Me.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnExit.FlatAppearance.BorderSize = 0
        Me.btnExit.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(3, 140, 210)
        Me.btnExit.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnExit.UseVisualStyleBackColor = False
        ' lblHint
        '
        Me.lblHint.AutoSize = False
        Me.lblHint.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblHint.ForeColor = System.Drawing.Color.FromArgb(108, 117, 125)
        Me.lblHint.Location = New System.Drawing.Point(40, 365)
        Me.lblHint.Name = "lblHint"
        Me.lblHint.Size = New System.Drawing.Size(480, 25)
        Me.lblHint.TabIndex = 11
        Me.lblHint.Text = "Authorised staff only."
        Me.lblHint.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        ' lblStudent
        '
        Me.lblStudent.AutoSize = False
        Me.lblStudent.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblStudent.ForeColor = System.Drawing.Color.FromArgb(108, 117, 125)
        Me.lblStudent.Location = New System.Drawing.Point(40, 405)
        Me.lblStudent.Name = "lblStudent"
        Me.lblStudent.Size = New System.Drawing.Size(480, 25)
        Me.lblStudent.TabIndex = 12
        Me.lblStudent.Text = "Agyeman David Oti  |  UEB3219224  |  Level 300"
        Me.lblStudent.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        ' frmLogin
        '
        Me.AcceptButton = Me.btnLogin
        Me.CancelButton = Me.btnExit
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(244, 247, 250)
        Me.BackgroundImage = Global.AirlineTravelLoanSystem.My.Resources.bg_login
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(560, 460)
        Me.Controls.Add(Me.pnlHeader)
        Me.Controls.Add(Me.pnlAccent)
        Me.Controls.Add(Me.lblStaffLogin)
        Me.Controls.Add(Me.lblUsername)
        Me.Controls.Add(Me.txtUsername)
        Me.Controls.Add(Me.lblPassword)
        Me.Controls.Add(Me.txtPassword)
        Me.Controls.Add(Me.btnLogin)
        Me.Controls.Add(Me.btnExit)
        Me.Controls.Add(Me.lblHint)
        Me.Controls.Add(Me.lblStudent)
        Me.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "frmLogin"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Airline Travel Loan System - Login"
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlAccent.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlHeader As System.Windows.Forms.Panel
    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents lblSubtitle As System.Windows.Forms.Label
    Friend WithEvents pnlAccent As System.Windows.Forms.Panel
    Friend WithEvents lblStaffLogin As System.Windows.Forms.Label
    Friend WithEvents lblUsername As System.Windows.Forms.Label
    Friend WithEvents txtUsername As System.Windows.Forms.TextBox
    Friend WithEvents lblPassword As System.Windows.Forms.Label
    Friend WithEvents txtPassword As System.Windows.Forms.TextBox
    Friend WithEvents btnLogin As System.Windows.Forms.Button
    Friend WithEvents btnExit As System.Windows.Forms.Button
    Friend WithEvents lblHint As System.Windows.Forms.Label
    Friend WithEvents lblStudent As System.Windows.Forms.Label

    #End Region

End Class
