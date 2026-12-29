<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmDashboard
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
        Me.lblWelcome = New System.Windows.Forms.Label()
        Me.lblInstruction = New System.Windows.Forms.Label()
        Me.btnAirlineBilling = New System.Windows.Forms.Button()
        Me.btnTravelLoan = New System.Windows.Forms.Button()
        Me.btnLogout = New System.Windows.Forms.Button()
        Me.lblStudent = New System.Windows.Forms.Label()
        Me.pnlHeader.SuspendLayout()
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
        Me.pnlHeader.Size = New System.Drawing.Size(820, 105)
        Me.pnlHeader.TabIndex = 0
        ' lblTitle
        '
        Me.lblTitle.AutoSize = False
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 20!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTitle.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.lblTitle.Location = New System.Drawing.Point(35, 18)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(750, 38)
        Me.lblTitle.TabIndex = 1
        Me.lblTitle.Text = "Dashboard"
        ' lblSubtitle
        '
        Me.lblSubtitle.AutoSize = False
        Me.lblSubtitle.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(190, 215, 235)
        Me.lblSubtitle.Location = New System.Drawing.Point(35, 60)
        Me.lblSubtitle.Name = "lblSubtitle"
        Me.lblSubtitle.Size = New System.Drawing.Size(750, 28)
        Me.lblSubtitle.TabIndex = 2
        Me.lblSubtitle.Text = "Airline Ticket Billing and Travel Loan Management System"
        ' lblWelcome
        '
        Me.lblWelcome.AutoSize = False
        Me.lblWelcome.Font = New System.Drawing.Font("Segoe UI", 16!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblWelcome.ForeColor = System.Drawing.Color.FromArgb(15, 42, 68)
        Me.lblWelcome.Location = New System.Drawing.Point(40, 140)
        Me.lblWelcome.Name = "lblWelcome"
        Me.lblWelcome.Size = New System.Drawing.Size(740, 35)
        Me.lblWelcome.TabIndex = 3
        Me.lblWelcome.Text = "Welcome, Airline Administrator"
        ' lblInstruction
        '
        Me.lblInstruction.AutoSize = False
        Me.lblInstruction.Font = New System.Drawing.Font("Segoe UI", 10!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblInstruction.ForeColor = System.Drawing.Color.FromArgb(108, 117, 125)
        Me.lblInstruction.Location = New System.Drawing.Point(40, 182)
        Me.lblInstruction.Name = "lblInstruction"
        Me.lblInstruction.Size = New System.Drawing.Size(740, 28)
        Me.lblInstruction.TabIndex = 4
        Me.lblInstruction.Text = "Select a module to continue."
        ' btnAirlineBilling
        '
        Me.btnAirlineBilling.BackColor = System.Drawing.Color.FromArgb(2, 119, 182)
        Me.btnAirlineBilling.Font = New System.Drawing.Font("Segoe UI", 15!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAirlineBilling.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.btnAirlineBilling.Location = New System.Drawing.Point(40, 240)
        Me.btnAirlineBilling.Name = "btnAirlineBilling"
        Me.btnAirlineBilling.Size = New System.Drawing.Size(350, 110)
        Me.btnAirlineBilling.TabIndex = 5
        Me.btnAirlineBilling.Text = "Airline Ticket Billing"
        Me.btnAirlineBilling.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnAirlineBilling.FlatAppearance.BorderSize = 0
        Me.btnAirlineBilling.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnAirlineBilling.UseVisualStyleBackColor = False
        ' btnTravelLoan
        '
        Me.btnTravelLoan.BackColor = System.Drawing.Color.FromArgb(0, 128, 128)
        Me.btnTravelLoan.Font = New System.Drawing.Font("Segoe UI", 15!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnTravelLoan.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.btnTravelLoan.Location = New System.Drawing.Point(430, 240)
        Me.btnTravelLoan.Name = "btnTravelLoan"
        Me.btnTravelLoan.Size = New System.Drawing.Size(350, 110)
        Me.btnTravelLoan.TabIndex = 6
        Me.btnTravelLoan.Text = "Travel Loan Management"
        Me.btnTravelLoan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnTravelLoan.FlatAppearance.BorderSize = 0
        Me.btnTravelLoan.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnTravelLoan.UseVisualStyleBackColor = False
        ' btnLogout
        '
        Me.btnLogout.BackColor = System.Drawing.Color.FromArgb(15, 42, 68)
        Me.btnLogout.Font = New System.Drawing.Font("Segoe UI", 11!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnLogout.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.btnLogout.Location = New System.Drawing.Point(300, 395)
        Me.btnLogout.Name = "btnLogout"
        Me.btnLogout.Size = New System.Drawing.Size(220, 48)
        Me.btnLogout.TabIndex = 7
        Me.btnLogout.Text = "Logout"
        Me.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLogout.FlatAppearance.BorderSize = 0
        Me.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnLogout.UseVisualStyleBackColor = False
        ' lblStudent
        '
        Me.lblStudent.AutoSize = False
        Me.lblStudent.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblStudent.ForeColor = System.Drawing.Color.FromArgb(108, 117, 125)
        Me.lblStudent.Location = New System.Drawing.Point(40, 480)
        Me.lblStudent.Name = "lblStudent"
        Me.lblStudent.Size = New System.Drawing.Size(740, 25)
        Me.lblStudent.TabIndex = 8
        Me.lblStudent.Text = "Agyeman David Oti  |  UEB3219224  |  Level 300"
        Me.lblStudent.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        ' frmDashboard
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(244, 247, 250)
        Me.ClientSize = New System.Drawing.Size(820, 540)
        Me.Controls.Add(Me.pnlHeader)
        Me.Controls.Add(Me.lblWelcome)
        Me.Controls.Add(Me.lblInstruction)
        Me.Controls.Add(Me.btnAirlineBilling)
        Me.Controls.Add(Me.btnTravelLoan)
        Me.Controls.Add(Me.btnLogout)
        Me.Controls.Add(Me.lblStudent)
        Me.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "frmDashboard"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Airline Travel Loan System - Dashboard"
        Me.pnlHeader.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlHeader As System.Windows.Forms.Panel
    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents lblSubtitle As System.Windows.Forms.Label
    Friend WithEvents lblWelcome As System.Windows.Forms.Label
    Friend WithEvents lblInstruction As System.Windows.Forms.Label
    Friend WithEvents btnAirlineBilling As System.Windows.Forms.Button
    Friend WithEvents btnTravelLoan As System.Windows.Forms.Button
    Friend WithEvents btnLogout As System.Windows.Forms.Button
    Friend WithEvents lblStudent As System.Windows.Forms.Label

    #End Region

End Class
