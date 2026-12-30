Imports System.Drawing
Imports System.Windows.Forms

' Part C: Travel Loan Management Module.
' Checks eligibility first; a rejected applicant sees the rejection
' message and the repayment button is disabled, as required.
Partial Public Class TravelLoanForm
    Inherits Form

    Private txtApplicantName As TextBox
    Private txtMonthlyIncome As TextBox
    Private txtYearsEmployed As TextBox
    Private txtLoanAmount As TextBox

    Private lblStatus As Label
    Private lblMonthlyRepayment As Label
    Private lblTotalRepayment As Label
    Private lblMessage As Label
    Private btnCalculate As Button

    ' True once the current inputs have been recorded in the session,
    ' so checking twice does not count the same application twice.
    Private recordedForCurrentInputs As Boolean

    Public Sub New()
        InitializeComponent()
        ThemeManager.PrepareForm(Me, "Travel Loan Management", 1120, 740)
        BuildLayout()
    End Sub

    Private Sub BuildLayout()
        Me.Controls.Add(ThemeManager.MakeHeader(1120, "💳  Travel Loan Management",
                                                "Eligible: monthly income GH₵3,500 or more and at least 2 years employed  •  14% interest over 2 years"))

        ' ---- Input card (left) ----
        Dim inputCard As Panel = ThemeManager.MakeCard(36, 112, 524, 592)
        inputCard.Controls.Add(ThemeManager.MakeLabel("Loan application", ThemeManager.HeadingFont(),
                                                      ThemeManager.Navy, 32, 24, 400, 28))

        inputCard.Controls.Add(ThemeManager.MakeLabel("Applicant Name", ThemeManager.BoldFont(),
                                                      ThemeManager.TextDark, 32, 68, 300, 24))
        txtApplicantName = ThemeManager.MakeTextBox(32, 96, 460)
        inputCard.Controls.Add(txtApplicantName)

        inputCard.Controls.Add(ThemeManager.MakeLabel("Monthly Income (GH₵)", ThemeManager.BoldFont(),
                                                      ThemeManager.TextDark, 32, 146, 340, 24))
        txtMonthlyIncome = ThemeManager.MakeTextBox(32, 174, 460)
        inputCard.Controls.Add(txtMonthlyIncome)

        inputCard.Controls.Add(ThemeManager.MakeLabel("Number of Years Employed", ThemeManager.BoldFont(),
                                                      ThemeManager.TextDark, 32, 224, 340, 24))
        txtYearsEmployed = ThemeManager.MakeTextBox(32, 252, 460)
        inputCard.Controls.Add(txtYearsEmployed)

        inputCard.Controls.Add(ThemeManager.MakeLabel("Loan Amount Requested (GH₵)", ThemeManager.BoldFont(),
                                                      ThemeManager.TextDark, 32, 302, 380, 24))
        txtLoanAmount = ThemeManager.MakeTextBox(32, 330, 460)
        inputCard.Controls.Add(txtLoanAmount)

        ' Changing any input resets the result, so the repayment button
        ' is re-enabled and the new details are checked afresh.
        AddHandler txtApplicantName.TextChanged, AddressOf InputsChanged
        AddHandler txtMonthlyIncome.TextChanged, AddressOf InputsChanged
        AddHandler txtYearsEmployed.TextChanged, AddressOf InputsChanged
        AddHandler txtLoanAmount.TextChanged, AddressOf InputsChanged

        Dim btnCheck As Button = ThemeManager.MakeButton("Check Eligibility", 32, 392, 460, 48, False)
        AddHandler btnCheck.Click, AddressOf CheckClicked
        inputCard.Controls.Add(btnCheck)

        btnCalculate = ThemeManager.MakeButton("Calculate Repayment", 32, 452, 460, 48, True)
        AddHandler btnCalculate.Click, AddressOf CalculateClicked
        inputCard.Controls.Add(btnCalculate)

        Dim btnClear As Button = ThemeManager.MakeButton("Clear", 32, 514, 460, 48, False)
        AddHandler btnClear.Click, AddressOf ClearClicked
        inputCard.Controls.Add(btnClear)
        Me.Controls.Add(inputCard)

        ' ---- Result card (right) ----
        Dim resultCard As Panel = ThemeManager.MakeCard(584, 112, 500, 592)
        resultCard.Controls.Add(ThemeManager.MakeLabel("Loan result", ThemeManager.HeadingFont(),
                                                       ThemeManager.Navy, 32, 24, 400, 28))

        lblStatus = ThemeManager.MakeLabel("Enter the applicant details, then check eligibility.",
                                           New Font("Segoe UI", 12.0F, FontStyle.Bold),
                                           ThemeManager.TextMuted, 32, 70, 436, 58)
        resultCard.Controls.Add(lblStatus)

        resultCard.Controls.Add(ThemeManager.MakeLabel(
            "Interest rate: 14% per year" & vbCrLf & "Loan duration: 2 years (24 monthly payments)",
            ThemeManager.BodyFont(), ThemeManager.TextMuted, 32, 140, 436, 52))

        ' Monthly repayment band.
        Dim monthlyBand As New Panel()
        monthlyBand.Location = New Point(32, 214)
        monthlyBand.Size = New Size(436, 84)
        monthlyBand.BackColor = ThemeManager.Navy
        monthlyBand.Controls.Add(ThemeManager.MakeLabel("MONTHLY REPAYMENT",
                                                        New Font("Segoe UI", 10.0F, FontStyle.Bold),
                                                        Color.FromArgb(170, 193, 216), 22, 12, 260, 22))
        lblMonthlyRepayment = ThemeManager.MakeLabel("GH₵0.00",
                                                     New Font("Segoe UI", 21.0F, FontStyle.Bold),
                                                     Color.White, 22, 38, 390, 40)
        monthlyBand.Controls.Add(lblMonthlyRepayment)
        resultCard.Controls.Add(monthlyBand)

        resultCard.Controls.Add(ThemeManager.MakeLabel("Total Repayment (24 months)",
                                                       ThemeManager.BodyFont(), ThemeManager.TextMuted,
                                                       32, 324, 300, 26))
        lblTotalRepayment = ThemeManager.MakeLabel("GH₵0.00",
                                                   New Font("Segoe UI", 15.0F, FontStyle.Bold),
                                                   ThemeManager.Navy, 32, 352, 436, 34)
        resultCard.Controls.Add(lblTotalRepayment)

        lblMessage = ThemeManager.MakeLabel("", ThemeManager.BoldFont(),
                                            ThemeManager.ErrorRed, 32, 404, 436, 52)
        resultCard.Controls.Add(lblMessage)

        Dim btnBack As Button = ThemeManager.MakeButton("Back to Dashboard", 32, 514, 436, 48, False)
        AddHandler btnBack.Click, Sub(sender As Object, e As EventArgs) Me.Close()
        resultCard.Controls.Add(btnBack)
        Me.Controls.Add(resultCard)

        txtApplicantName.Focus()
    End Sub

    Private Sub InputsChanged(sender As Object, e As EventArgs)
        recordedForCurrentInputs = False
        btnCalculate.Enabled = True
    End Sub

    ' Reads and validates all four inputs. Returns False and shows a
    ' clear message when anything is missing or not a valid number.
    Private Function TryReadInputs(ByRef applicantName As String, ByRef monthlyIncome As Decimal,
                                   ByRef yearsEmployed As Integer, ByRef loanAmount As Decimal) As Boolean
        applicantName = txtApplicantName.Text.Trim()
        monthlyIncome = 0D
        yearsEmployed = 0
        loanAmount = 0D

        If ValidationService.IsBlank(applicantName) Then
            lblMessage.Text = "Please enter the applicant name."
            txtApplicantName.Focus()
            Return False
        End If
        If Not ValidationService.TryReadMoney(txtMonthlyIncome.Text, monthlyIncome) Then
            lblMessage.Text = "Monthly income must be a number greater than zero."
            txtMonthlyIncome.Focus()
            txtMonthlyIncome.SelectAll()
            Return False
        End If
        If Not ValidationService.TryReadWholeNumber(txtYearsEmployed.Text, 0, 80, yearsEmployed) Then
            lblMessage.Text = "Years employed must be a whole number (0 or more)."
            txtYearsEmployed.Focus()
            txtYearsEmployed.SelectAll()
            Return False
        End If
        If Not ValidationService.TryReadMoney(txtLoanAmount.Text, loanAmount) Then
            lblMessage.Text = "Loan amount must be a number greater than zero."
            txtLoanAmount.Focus()
            txtLoanAmount.SelectAll()
            Return False
        End If

        lblMessage.Text = ""
        Return True
    End Function

    Private Sub CheckClicked(sender As Object, e As EventArgs)
        Dim applicantName As String = ""
        Dim monthlyIncome As Decimal
        Dim yearsEmployed As Integer
        Dim loanAmount As Decimal
        If Not TryReadInputs(applicantName, monthlyIncome, yearsEmployed, loanAmount) Then Return

        Dim application As LoanApplication = LoanService.ProcessApplication(
            applicantName, monthlyIncome, yearsEmployed, loanAmount)
        ShowResult(application, calculateRepayment:=False)
    End Sub

    Private Sub CalculateClicked(sender As Object, e As EventArgs)
        Dim applicantName As String = ""
        Dim monthlyIncome As Decimal
        Dim yearsEmployed As Integer
        Dim loanAmount As Decimal
        If Not TryReadInputs(applicantName, monthlyIncome, yearsEmployed, loanAmount) Then Return

        Dim application As LoanApplication = LoanService.ProcessApplication(
            applicantName, monthlyIncome, yearsEmployed, loanAmount)
        ShowResult(application, calculateRepayment:=True)
    End Sub

    Private Sub ShowResult(application As LoanApplication, calculateRepayment As Boolean)
        If application.IsEligible Then
            lblStatus.Text = "✓ Loan Application Approved"
            lblStatus.ForeColor = ThemeManager.SuccessGreen
            btnCalculate.Enabled = True
            If calculateRepayment Then
                lblMonthlyRepayment.Text = ThemeManager.Money(application.MonthlyRepayment)
                lblTotalRepayment.Text = ThemeManager.Money(application.TotalRepayment)
                RecordOnce(application)
            Else
                lblMonthlyRepayment.Text = "GH₵0.00"
                lblTotalRepayment.Text = "GH₵0.00"
            End If
        Else
            ' Exact message from the assignment, and repayment is disabled.
            lblStatus.Text = "Loan Application Rejected"
            lblStatus.ForeColor = ThemeManager.ErrorRed
            lblMonthlyRepayment.Text = "GH₵0.00"
            lblTotalRepayment.Text = "GH₵0.00"
            btnCalculate.Enabled = False
            RecordOnce(application)
        End If
    End Sub

    Private Sub RecordOnce(application As LoanApplication)
        If recordedForCurrentInputs Then Return
        SessionData.RecordLoan(application)
        recordedForCurrentInputs = True
    End Sub

    Private Sub ClearClicked(sender As Object, e As EventArgs)
        txtApplicantName.Clear()
        txtMonthlyIncome.Clear()
        txtYearsEmployed.Clear()
        txtLoanAmount.Clear()
        lblStatus.Text = "Enter the applicant details, then check eligibility."
        lblStatus.ForeColor = ThemeManager.TextMuted
        lblMonthlyRepayment.Text = "GH₵0.00"
        lblTotalRepayment.Text = "GH₵0.00"
        lblMessage.Text = ""
        btnCalculate.Enabled = True
        recordedForCurrentInputs = False
        txtApplicantName.Focus()
    End Sub

End Class
