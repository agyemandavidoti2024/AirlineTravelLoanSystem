<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmTravelLoan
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
        Me.grpApplicant = New System.Windows.Forms.GroupBox()
        Me.lblApplicantName = New System.Windows.Forms.Label()
        Me.txtApplicantName = New System.Windows.Forms.TextBox()
        Me.lblMonthlyIncome = New System.Windows.Forms.Label()
        Me.txtMonthlyIncome = New System.Windows.Forms.TextBox()
        Me.lblYearsEmployed = New System.Windows.Forms.Label()
        Me.txtYearsEmployed = New System.Windows.Forms.TextBox()
        Me.lblLoanAmount = New System.Windows.Forms.Label()
        Me.txtLoanAmount = New System.Windows.Forms.TextBox()
        Me.lblLoanTerms = New System.Windows.Forms.Label()
        Me.grpLoanSummary = New System.Windows.Forms.GroupBox()
        Me.lblEligibilityText = New System.Windows.Forms.Label()
        Me.lblEligibility = New System.Windows.Forms.Label()
        Me.lblMonthlyRepaymentText = New System.Windows.Forms.Label()
        Me.lblMonthlyRepayment = New System.Windows.Forms.Label()
        Me.lblTotalRepaymentText = New System.Windows.Forms.Label()
        Me.lblTotalRepayment = New System.Windows.Forms.Label()
        Me.lblApplicantSummary = New System.Windows.Forms.Label()
        Me.lblLoanMessage = New System.Windows.Forms.Label()
        Me.btnCheckEligibility = New System.Windows.Forms.Button()
        Me.btnCalculateRepayment = New System.Windows.Forms.Button()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.btnBack = New System.Windows.Forms.Button()
        Me.pnlHeader.SuspendLayout()
        Me.pnlAccent.SuspendLayout()
        Me.grpApplicant.SuspendLayout()
        Me.grpLoanSummary.SuspendLayout()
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
        Me.pnlHeader.Size = New System.Drawing.Size(920, 105)
        Me.pnlHeader.TabIndex = 0
        ' lblTitle
        '
        Me.lblTitle.AutoSize = False
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 20!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTitle.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.lblTitle.Location = New System.Drawing.Point(35, 18)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(850, 38)
        Me.lblTitle.TabIndex = 1
        Me.lblTitle.Text = "Travel Loan Management"
        ' lblSubtitle
        '
        Me.lblSubtitle.AutoSize = False
        Me.lblSubtitle.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(190, 215, 235)
        Me.lblSubtitle.Location = New System.Drawing.Point(35, 60)
        Me.lblSubtitle.Name = "lblSubtitle"
        Me.lblSubtitle.Size = New System.Drawing.Size(850, 28)
        Me.lblSubtitle.TabIndex = 2
        Me.lblSubtitle.Text = "Check eligibility and calculate the monthly repayment"
        ' pnlAccent
        '
        Me.pnlAccent.BackColor = System.Drawing.Color.FromArgb(230, 110, 0)
        Me.pnlAccent.Font = New System.Drawing.Font("Segoe UI", 10!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnlAccent.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41)
        Me.pnlAccent.Location = New System.Drawing.Point(0, 105)
        Me.pnlAccent.Name = "pnlAccent"
        Me.pnlAccent.Size = New System.Drawing.Size(920, 6)
        Me.pnlAccent.TabIndex = 3
        ' grpApplicant
        '
        Me.grpApplicant.Controls.Add(Me.lblApplicantName)
        Me.grpApplicant.Controls.Add(Me.txtApplicantName)
        Me.grpApplicant.Controls.Add(Me.lblMonthlyIncome)
        Me.grpApplicant.Controls.Add(Me.txtMonthlyIncome)
        Me.grpApplicant.Controls.Add(Me.lblYearsEmployed)
        Me.grpApplicant.Controls.Add(Me.txtYearsEmployed)
        Me.grpApplicant.Controls.Add(Me.lblLoanAmount)
        Me.grpApplicant.Controls.Add(Me.txtLoanAmount)
        Me.grpApplicant.Controls.Add(Me.lblLoanTerms)
        Me.grpApplicant.BackColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.grpApplicant.Font = New System.Drawing.Font("Segoe UI", 11!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grpApplicant.ForeColor = System.Drawing.Color.FromArgb(15, 42, 68)
        Me.grpApplicant.Location = New System.Drawing.Point(30, 130)
        Me.grpApplicant.Name = "grpApplicant"
        Me.grpApplicant.Size = New System.Drawing.Size(420, 430)
        Me.grpApplicant.TabIndex = 4
        Me.grpApplicant.Text = "Applicant Details"
        ' lblApplicantName
        '
        Me.lblApplicantName.AutoSize = False
        Me.lblApplicantName.Font = New System.Drawing.Font("Segoe UI", 10!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblApplicantName.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41)
        Me.lblApplicantName.Location = New System.Drawing.Point(20, 32)
        Me.lblApplicantName.Name = "lblApplicantName"
        Me.lblApplicantName.Size = New System.Drawing.Size(375, 25)
        Me.lblApplicantName.TabIndex = 5
        Me.lblApplicantName.Text = "Applicant Name:"
        ' txtApplicantName
        '
        Me.txtApplicantName.Font = New System.Drawing.Font("Segoe UI", 10!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtApplicantName.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41)
        Me.txtApplicantName.Location = New System.Drawing.Point(20, 59)
        Me.txtApplicantName.Name = "txtApplicantName"
        Me.txtApplicantName.Size = New System.Drawing.Size(375, 30)
        Me.txtApplicantName.TabIndex = 6
        Me.txtApplicantName.Text = ""
        Me.txtApplicantName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        ' lblMonthlyIncome
        '
        Me.lblMonthlyIncome.AutoSize = False
        Me.lblMonthlyIncome.Font = New System.Drawing.Font("Segoe UI", 10!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblMonthlyIncome.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41)
        Me.lblMonthlyIncome.Location = New System.Drawing.Point(20, 104)
        Me.lblMonthlyIncome.Name = "lblMonthlyIncome"
        Me.lblMonthlyIncome.Size = New System.Drawing.Size(375, 25)
        Me.lblMonthlyIncome.TabIndex = 7
        Me.lblMonthlyIncome.Text = "Monthly Income (GH₵):"
        ' txtMonthlyIncome
        '
        Me.txtMonthlyIncome.Font = New System.Drawing.Font("Segoe UI", 10!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtMonthlyIncome.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41)
        Me.txtMonthlyIncome.Location = New System.Drawing.Point(20, 131)
        Me.txtMonthlyIncome.Name = "txtMonthlyIncome"
        Me.txtMonthlyIncome.Size = New System.Drawing.Size(375, 30)
        Me.txtMonthlyIncome.TabIndex = 8
        Me.txtMonthlyIncome.Text = ""
        Me.txtMonthlyIncome.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        ' lblYearsEmployed
        '
        Me.lblYearsEmployed.AutoSize = False
        Me.lblYearsEmployed.Font = New System.Drawing.Font("Segoe UI", 10!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblYearsEmployed.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41)
        Me.lblYearsEmployed.Location = New System.Drawing.Point(20, 176)
        Me.lblYearsEmployed.Name = "lblYearsEmployed"
        Me.lblYearsEmployed.Size = New System.Drawing.Size(375, 25)
        Me.lblYearsEmployed.TabIndex = 9
        Me.lblYearsEmployed.Text = "Number of Years Employed:"
        ' txtYearsEmployed
        '
        Me.txtYearsEmployed.Font = New System.Drawing.Font("Segoe UI", 10!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtYearsEmployed.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41)
        Me.txtYearsEmployed.Location = New System.Drawing.Point(20, 203)
        Me.txtYearsEmployed.Name = "txtYearsEmployed"
        Me.txtYearsEmployed.Size = New System.Drawing.Size(375, 30)
        Me.txtYearsEmployed.TabIndex = 10
        Me.txtYearsEmployed.Text = ""
        Me.txtYearsEmployed.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        ' lblLoanAmount
        '
        Me.lblLoanAmount.AutoSize = False
        Me.lblLoanAmount.Font = New System.Drawing.Font("Segoe UI", 10!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblLoanAmount.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41)
        Me.lblLoanAmount.Location = New System.Drawing.Point(20, 248)
        Me.lblLoanAmount.Name = "lblLoanAmount"
        Me.lblLoanAmount.Size = New System.Drawing.Size(375, 25)
        Me.lblLoanAmount.TabIndex = 11
        Me.lblLoanAmount.Text = "Loan Amount Requested (GH₵):"
        ' txtLoanAmount
        '
        Me.txtLoanAmount.Font = New System.Drawing.Font("Segoe UI", 10!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtLoanAmount.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41)
        Me.txtLoanAmount.Location = New System.Drawing.Point(20, 275)
        Me.txtLoanAmount.Name = "txtLoanAmount"
        Me.txtLoanAmount.Size = New System.Drawing.Size(375, 30)
        Me.txtLoanAmount.TabIndex = 12
        Me.txtLoanAmount.Text = ""
        Me.txtLoanAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        ' lblLoanTerms
        '
        Me.lblLoanTerms.AutoSize = False
        Me.lblLoanTerms.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblLoanTerms.ForeColor = System.Drawing.Color.FromArgb(108, 117, 125)
        Me.lblLoanTerms.Location = New System.Drawing.Point(20, 335)
        Me.lblLoanTerms.Name = "lblLoanTerms"
        Me.lblLoanTerms.Size = New System.Drawing.Size(375, 55)
        Me.lblLoanTerms.TabIndex = 13
        Me.lblLoanTerms.Text = "Loan terms: 14% annual interest over 2 years (24 monthly payments)."
        ' grpLoanSummary
        '
        Me.grpLoanSummary.Controls.Add(Me.lblEligibilityText)
        Me.grpLoanSummary.Controls.Add(Me.lblEligibility)
        Me.grpLoanSummary.Controls.Add(Me.lblMonthlyRepaymentText)
        Me.grpLoanSummary.Controls.Add(Me.lblMonthlyRepayment)
        Me.grpLoanSummary.Controls.Add(Me.lblTotalRepaymentText)
        Me.grpLoanSummary.Controls.Add(Me.lblTotalRepayment)
        Me.grpLoanSummary.Controls.Add(Me.lblApplicantSummary)
        Me.grpLoanSummary.Controls.Add(Me.lblLoanMessage)
        Me.grpLoanSummary.BackColor = System.Drawing.Color.FromArgb(232, 242, 250)
        Me.grpLoanSummary.Font = New System.Drawing.Font("Segoe UI", 11!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grpLoanSummary.ForeColor = System.Drawing.Color.FromArgb(15, 42, 68)
        Me.grpLoanSummary.Location = New System.Drawing.Point(480, 130)
        Me.grpLoanSummary.Name = "grpLoanSummary"
        Me.grpLoanSummary.Size = New System.Drawing.Size(410, 430)
        Me.grpLoanSummary.TabIndex = 14
        Me.grpLoanSummary.Text = "Loan Summary"
        ' lblEligibilityText
        '
        Me.lblEligibilityText.AutoSize = False
        Me.lblEligibilityText.Font = New System.Drawing.Font("Segoe UI", 10!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblEligibilityText.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41)
        Me.lblEligibilityText.Location = New System.Drawing.Point(20, 45)
        Me.lblEligibilityText.Name = "lblEligibilityText"
        Me.lblEligibilityText.Size = New System.Drawing.Size(190, 28)
        Me.lblEligibilityText.TabIndex = 15
        Me.lblEligibilityText.Text = "Eligibility:"
        ' lblEligibility
        '
        Me.lblEligibility.AutoSize = False
        Me.lblEligibility.Font = New System.Drawing.Font("Segoe UI", 10!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblEligibility.ForeColor = System.Drawing.Color.FromArgb(108, 117, 125)
        Me.lblEligibility.Location = New System.Drawing.Point(205, 45)
        Me.lblEligibility.Name = "lblEligibility"
        Me.lblEligibility.Size = New System.Drawing.Size(180, 28)
        Me.lblEligibility.TabIndex = 16
        Me.lblEligibility.Text = "Not checked"
        Me.lblEligibility.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        ' lblMonthlyRepaymentText
        '
        Me.lblMonthlyRepaymentText.AutoSize = False
        Me.lblMonthlyRepaymentText.Font = New System.Drawing.Font("Segoe UI", 10!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblMonthlyRepaymentText.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41)
        Me.lblMonthlyRepaymentText.Location = New System.Drawing.Point(20, 100)
        Me.lblMonthlyRepaymentText.Name = "lblMonthlyRepaymentText"
        Me.lblMonthlyRepaymentText.Size = New System.Drawing.Size(190, 28)
        Me.lblMonthlyRepaymentText.TabIndex = 17
        Me.lblMonthlyRepaymentText.Text = "Monthly Repayment:"
        ' lblMonthlyRepayment
        '
        Me.lblMonthlyRepayment.AutoSize = False
        Me.lblMonthlyRepayment.Font = New System.Drawing.Font("Segoe UI", 10!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblMonthlyRepayment.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41)
        Me.lblMonthlyRepayment.Location = New System.Drawing.Point(205, 100)
        Me.lblMonthlyRepayment.Name = "lblMonthlyRepayment"
        Me.lblMonthlyRepayment.Size = New System.Drawing.Size(180, 28)
        Me.lblMonthlyRepayment.TabIndex = 18
        Me.lblMonthlyRepayment.Text = "GH₵0.00"
        Me.lblMonthlyRepayment.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        ' lblTotalRepaymentText
        '
        Me.lblTotalRepaymentText.AutoSize = False
        Me.lblTotalRepaymentText.Font = New System.Drawing.Font("Segoe UI", 10!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalRepaymentText.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41)
        Me.lblTotalRepaymentText.Location = New System.Drawing.Point(20, 155)
        Me.lblTotalRepaymentText.Name = "lblTotalRepaymentText"
        Me.lblTotalRepaymentText.Size = New System.Drawing.Size(190, 28)
        Me.lblTotalRepaymentText.TabIndex = 19
        Me.lblTotalRepaymentText.Text = "Total Repayment:"
        ' lblTotalRepayment
        '
        Me.lblTotalRepayment.AutoSize = False
        Me.lblTotalRepayment.Font = New System.Drawing.Font("Segoe UI", 12!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalRepayment.ForeColor = System.Drawing.Color.FromArgb(230, 110, 0)
        Me.lblTotalRepayment.Location = New System.Drawing.Point(205, 155)
        Me.lblTotalRepayment.Name = "lblTotalRepayment"
        Me.lblTotalRepayment.Size = New System.Drawing.Size(180, 28)
        Me.lblTotalRepayment.TabIndex = 20
        Me.lblTotalRepayment.Text = "GH₵0.00"
        Me.lblTotalRepayment.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        ' lblApplicantSummary
        '
        Me.lblApplicantSummary.AutoSize = False
        Me.lblApplicantSummary.Font = New System.Drawing.Font("Segoe UI", 10!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblApplicantSummary.ForeColor = System.Drawing.Color.FromArgb(108, 117, 125)
        Me.lblApplicantSummary.Location = New System.Drawing.Point(20, 215)
        Me.lblApplicantSummary.Name = "lblApplicantSummary"
        Me.lblApplicantSummary.Size = New System.Drawing.Size(370, 60)
        Me.lblApplicantSummary.TabIndex = 21
        Me.lblApplicantSummary.Text = ""
        ' lblLoanMessage
        '
        Me.lblLoanMessage.BackColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.lblLoanMessage.AutoSize = False
        Me.lblLoanMessage.Font = New System.Drawing.Font("Segoe UI", 12!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblLoanMessage.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41)
        Me.lblLoanMessage.Location = New System.Drawing.Point(20, 295)
        Me.lblLoanMessage.Name = "lblLoanMessage"
        Me.lblLoanMessage.Size = New System.Drawing.Size(370, 65)
        Me.lblLoanMessage.TabIndex = 22
        Me.lblLoanMessage.Text = ""
        Me.lblLoanMessage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        ' btnCheckEligibility
        '
        Me.btnCheckEligibility.BackColor = System.Drawing.Color.FromArgb(2, 119, 182)
        Me.btnCheckEligibility.Font = New System.Drawing.Font("Segoe UI", 11!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCheckEligibility.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.btnCheckEligibility.Location = New System.Drawing.Point(30, 575)
        Me.btnCheckEligibility.Name = "btnCheckEligibility"
        Me.btnCheckEligibility.Size = New System.Drawing.Size(210, 45)
        Me.btnCheckEligibility.TabIndex = 23
        Me.btnCheckEligibility.Text = "Check Eligibility"
        Me.btnCheckEligibility.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCheckEligibility.FlatAppearance.BorderSize = 0
        Me.btnCheckEligibility.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(3, 140, 210)
        Me.btnCheckEligibility.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCheckEligibility.UseVisualStyleBackColor = False
        ' btnCalculateRepayment
        '
        Me.btnCalculateRepayment.BackColor = System.Drawing.Color.FromArgb(0, 128, 128)
        Me.btnCalculateRepayment.Font = New System.Drawing.Font("Segoe UI", 11!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCalculateRepayment.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.btnCalculateRepayment.Location = New System.Drawing.Point(255, 575)
        Me.btnCalculateRepayment.Name = "btnCalculateRepayment"
        Me.btnCalculateRepayment.Size = New System.Drawing.Size(230, 45)
        Me.btnCalculateRepayment.TabIndex = 24
        Me.btnCalculateRepayment.Text = "Calculate Repayment"
        Me.btnCalculateRepayment.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCalculateRepayment.FlatAppearance.BorderSize = 0
        Me.btnCalculateRepayment.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(3, 140, 210)
        Me.btnCalculateRepayment.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCalculateRepayment.UseVisualStyleBackColor = False
        Me.btnCalculateRepayment.Enabled = False
        ' btnClear
        '
        Me.btnClear.BackColor = System.Drawing.Color.FromArgb(90, 105, 120)
        Me.btnClear.Font = New System.Drawing.Font("Segoe UI", 11!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClear.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.btnClear.Location = New System.Drawing.Point(500, 575)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(170, 45)
        Me.btnClear.TabIndex = 25
        Me.btnClear.Text = "Clear"
        Me.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnClear.FlatAppearance.BorderSize = 0
        Me.btnClear.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(3, 140, 210)
        Me.btnClear.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnClear.UseVisualStyleBackColor = False
        ' btnBack
        '
        Me.btnBack.BackColor = System.Drawing.Color.FromArgb(15, 42, 68)
        Me.btnBack.Font = New System.Drawing.Font("Segoe UI", 11!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnBack.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.btnBack.Location = New System.Drawing.Point(700, 575)
        Me.btnBack.Name = "btnBack"
        Me.btnBack.Size = New System.Drawing.Size(190, 45)
        Me.btnBack.TabIndex = 26
        Me.btnBack.Text = "Back to Dashboard"
        Me.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBack.FlatAppearance.BorderSize = 0
        Me.btnBack.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(3, 140, 210)
        Me.btnBack.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnBack.UseVisualStyleBackColor = False
        '
        ' frmTravelLoan
        '
        Me.AcceptButton = Me.btnCheckEligibility
        Me.CancelButton = Me.btnBack
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(244, 247, 250)
        Me.BackgroundImage = Global.AirlineTravelLoanSystem.My.Resources.bg_loan
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(920, 635)
        Me.Controls.Add(Me.pnlHeader)
        Me.Controls.Add(Me.pnlAccent)
        Me.Controls.Add(Me.grpApplicant)
        Me.Controls.Add(Me.grpLoanSummary)
        Me.Controls.Add(Me.btnCheckEligibility)
        Me.Controls.Add(Me.btnCalculateRepayment)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.btnBack)
        Me.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "frmTravelLoan"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Travel Loan Management"
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlAccent.ResumeLayout(False)
        Me.grpApplicant.ResumeLayout(False)
        Me.grpLoanSummary.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlHeader As System.Windows.Forms.Panel
    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents lblSubtitle As System.Windows.Forms.Label
    Friend WithEvents pnlAccent As System.Windows.Forms.Panel
    Friend WithEvents grpApplicant As System.Windows.Forms.GroupBox
    Friend WithEvents lblApplicantName As System.Windows.Forms.Label
    Friend WithEvents txtApplicantName As System.Windows.Forms.TextBox
    Friend WithEvents lblMonthlyIncome As System.Windows.Forms.Label
    Friend WithEvents txtMonthlyIncome As System.Windows.Forms.TextBox
    Friend WithEvents lblYearsEmployed As System.Windows.Forms.Label
    Friend WithEvents txtYearsEmployed As System.Windows.Forms.TextBox
    Friend WithEvents lblLoanAmount As System.Windows.Forms.Label
    Friend WithEvents txtLoanAmount As System.Windows.Forms.TextBox
    Friend WithEvents lblLoanTerms As System.Windows.Forms.Label
    Friend WithEvents grpLoanSummary As System.Windows.Forms.GroupBox
    Friend WithEvents lblEligibilityText As System.Windows.Forms.Label
    Friend WithEvents lblEligibility As System.Windows.Forms.Label
    Friend WithEvents lblMonthlyRepaymentText As System.Windows.Forms.Label
    Friend WithEvents lblMonthlyRepayment As System.Windows.Forms.Label
    Friend WithEvents lblTotalRepaymentText As System.Windows.Forms.Label
    Friend WithEvents lblTotalRepayment As System.Windows.Forms.Label
    Friend WithEvents lblApplicantSummary As System.Windows.Forms.Label
    Friend WithEvents lblLoanMessage As System.Windows.Forms.Label
    Friend WithEvents btnCheckEligibility As System.Windows.Forms.Button
    Friend WithEvents btnCalculateRepayment As System.Windows.Forms.Button
    Friend WithEvents btnClear As System.Windows.Forms.Button
    Friend WithEvents btnBack As System.Windows.Forms.Button

    #End Region

End Class
