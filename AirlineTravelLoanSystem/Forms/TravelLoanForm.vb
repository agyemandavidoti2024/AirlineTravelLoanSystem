' Travel loan form (Question 8, Part C).
' Eligibility and repayment are handled in LoanService.

Imports System
Imports System.Drawing
Imports System.Windows.Forms

Public Class TravelLoanForm
    Inherits Form

    Private txtApplicantName As TextBox
    Private txtMonthlyIncome As TextBox
    Private txtYearsEmployed As TextBox
    Private txtLoanAmount As TextBox

    Private lblApplicantSummary As Label
    Private lblEligibility As Label
    Private lblMonthlyRepayment As Label
    Private lblTotalRepayment As Label
    Private lblMessage As Label
    Private btnRepayment As Button

    Private _application As LoanApplication

    Public Sub New()
        ThemeManager.StyleForm(Me, "Travel Loan Management", 1040, 660, "bg_loan")
        ThemeManager.AddHeader(Me, "Travel Loan Management",
                               "Eligibility: income at least GH₵3,500 and at least 2 years employed")
        BuildInputCard()
        BuildSummaryCard()
        BuildButtons()
        txtApplicantName.Focus()
    End Sub

    Private Sub BuildInputCard()
        Dim card As RoundedPanel = ThemeManager.Card(Me, 32, 132, 470, 420)
        ThemeManager.MakeLabel(card, "Applicant Details", 28, 22, True, 13)

        ThemeManager.MakeLabel(card, "Applicant Name", 28, 60, True, 10.5)
        txtApplicantName = ThemeManager.MakeTextBox(card, 28, 86, 414)

        ThemeManager.MakeLabel(card, "Monthly Income (GH₵)", 28, 132, True, 10.5)
        txtMonthlyIncome = ThemeManager.MakeTextBox(card, 28, 158, 414)

        ThemeManager.MakeLabel(card, "Number of Years Employed", 28, 204, True, 10.5)
        txtYearsEmployed = ThemeManager.MakeTextBox(card, 28, 230, 414)

        ThemeManager.MakeLabel(card, "Loan Amount Requested (GH₵)", 28, 276, True, 10.5)
        txtLoanAmount = ThemeManager.MakeTextBox(card, 28, 302, 414)

        ThemeManager.MakeLabel(card, "Loan terms: 14% annual interest, 2 years",
                               28, 356, False, 10, ThemeManager.GreyText)
        ThemeManager.MakeLabel(card, "(24 monthly repayments)",
                               28, 380, False, 10, ThemeManager.GreyText)

        ' Changing eligibility inputs cancels any earlier approval.
        AddHandler txtMonthlyIncome.TextChanged, AddressOf EligibilityInputsChanged
        AddHandler txtYearsEmployed.TextChanged, AddressOf EligibilityInputsChanged
    End Sub

    Private Sub BuildSummaryCard()
        Dim card As RoundedPanel = ThemeManager.Card(
            Me, 530, 132, 478, 420, ThemeManager.SummaryBackground)
        ThemeManager.MakeLabel(card, "Loan Summary", 28, 22, True, 13)
        lblApplicantSummary = ThemeManager.MakeLabel(card, "", 28, 56, False, 10,
                                                     ThemeManager.GreyText)

        ThemeManager.MakeLabel(card, "Eligibility:", 28, 104, False, 11)
        lblEligibility = ThemeManager.MakeLabel(card, "Not checked", 300, 104, True, 11)

        ThemeManager.MakeLabel(card, "Annual Interest Rate:", 28, 148, False, 11)
        ThemeManager.MakeLabel(card, "14%", 300, 148, True, 11)

        ThemeManager.MakeLabel(card, "Loan Duration:", 28, 192, False, 11)
        ThemeManager.MakeLabel(card, "2 years (24 months)", 300, 192, True, 11)

        Dim band As New Panel With {
            .Location = New Point(0, 238),
            .Size = New Size(478, 92),
            .BackColor = ThemeManager.Navy
        }
        card.Controls.Add(band)
        ThemeManager.MakeLabel(band, "MONTHLY REPAYMENT", 28, 14, True, 11, Color.White)
        lblMonthlyRepayment = ThemeManager.MakeLabel(band, "GH₵0.00", 300, 10, True, 15,
                                                     Color.White)
        ThemeManager.MakeLabel(band, "TOTAL REPAYMENT", 28, 54, True, 11,
                               Color.FromArgb(190, 215, 235))
        lblTotalRepayment = ThemeManager.MakeLabel(band, "GH₵0.00", 300, 50, True, 15,
                                                   Color.FromArgb(190, 215, 235))

        lblMessage = ThemeManager.MakeLabel(card, "", 28, 356, True, 12)
    End Sub

    Private Sub BuildButtons()
        Dim btnCheck As Button = ThemeManager.MakeButton(
            Me, "Check Eligibility", 32, 576, 240, 50, ThemeManager.SkyBlue)
        AddHandler btnCheck.Click, AddressOf CheckEligibilityClicked
        AcceptButton = btnCheck

        btnRepayment = ThemeManager.MakeButton(
            Me, "Calculate Loan Repayment", 292, 576, 280, 50, ThemeManager.Teal)
        btnRepayment.Enabled = False
        AddHandler btnRepayment.Click, AddressOf RepaymentClicked

        Dim btnClear As Button = ThemeManager.MakeButton(
            Me, "Clear Form", 592, 576, 190, 50, ThemeManager.GreyText)
        AddHandler btnClear.Click, AddressOf ClearClicked

        Dim btnBack As Button = ThemeManager.MakeButton(
            Me, "Back to Dashboard", 802, 576, 206, 50, ThemeManager.Navy)
        AddHandler btnBack.Click, Sub() Close()
        CancelButton = btnBack
    End Sub

    Private Sub EligibilityInputsChanged(sender As Object, e As EventArgs)
        ' Stale approvals must not be reused for changed details.
        If _application IsNot Nothing Then
            _application = Nothing
            btnRepayment.Enabled = False
            lblEligibility.Text = "Not checked"
            lblMessage.Text = ""
        End If
    End Sub

    Private Sub CheckEligibilityClicked(sender As Object, e As EventArgs)
        If ValidationService.IsBlank(txtApplicantName.Text) Then
            ValidationService.ShowWarning("Please enter the applicant name.")
            txtApplicantName.Focus()
            Return
        End If

        Dim income As Decimal
        If Not ValidationService.TryPositiveAmount(txtMonthlyIncome.Text, income) Then
            ValidationService.ShowWarning("Monthly income must be a valid positive number.")
            txtMonthlyIncome.Focus()
            Return
        End If

        Dim years As Integer
        If Not ValidationService.TryNonNegativeWholeNumber(txtYearsEmployed.Text, years) Then
            ValidationService.ShowWarning(
                "Years employed must be a valid whole number (0 or more).")
            txtYearsEmployed.Focus()
            Return
        End If

        Dim loanAmount As Decimal
        If Not ValidationService.TryPositiveAmount(txtLoanAmount.Text, loanAmount) Then
            ValidationService.ShowWarning("Loan amount must be greater than zero.")
            txtLoanAmount.Focus()
            Return
        End If

        _application = New LoanApplication With {
            .ApplicantName = txtApplicantName.Text.Trim(),
            .MonthlyIncome = income,
            .YearsEmployed = years,
            .LoanAmount = loanAmount,
            .IsEligible = LoanService.IsEligible(income, years)
        }
        SessionData.RecordLoan(_application)

        lblApplicantSummary.Text =
            _application.ApplicantName & "  |  Income " & ThemeManager.Money(income) &
            "  |  " & years.ToString() & " years  |  Loan " & ThemeManager.Money(loanAmount)
        lblMonthlyRepayment.Text = "GH₵0.00"
        lblTotalRepayment.Text = "GH₵0.00"

        If _application.IsEligible Then
            lblEligibility.Text = "Eligible"
            lblEligibility.ForeColor = ThemeManager.Green
            lblMessage.Text = "Loan Application Approved"
            lblMessage.ForeColor = ThemeManager.Green
            btnRepayment.Enabled = True
        Else
            lblEligibility.Text = "Not eligible"
            lblEligibility.ForeColor = ThemeManager.Red
            lblMessage.Text = "Loan Application Rejected"
            lblMessage.ForeColor = ThemeManager.Red
            btnRepayment.Enabled = False
        End If
    End Sub

    Private Sub RepaymentClicked(sender As Object, e As EventArgs)
        If _application Is Nothing OrElse Not _application.IsEligible Then
            ValidationService.ShowWarning(
                "Check eligibility first. Repayment is only for approved applications.")
            Return
        End If

        Try
            LoanService.CalculateRepayment(_application)
            lblMonthlyRepayment.Text = ThemeManager.Money(_application.MonthlyRepayment)
            lblTotalRepayment.Text = ThemeManager.Money(_application.TotalRepayment)
        Catch ex As OverflowException
            ValidationService.ShowWarning("The loan amount is too large to process.")
        End Try
    End Sub

    Private Sub ClearClicked(sender As Object, e As EventArgs)
        txtApplicantName.Clear()
        txtMonthlyIncome.Clear()
        txtYearsEmployed.Clear()
        txtLoanAmount.Clear()
        _application = Nothing
        btnRepayment.Enabled = False
        lblApplicantSummary.Text = ""
        lblEligibility.Text = "Not checked"
        lblEligibility.ForeColor = ThemeManager.Navy
        lblMonthlyRepayment.Text = "GH₵0.00"
        lblTotalRepayment.Text = "GH₵0.00"
        lblMessage.Text = ""
        txtApplicantName.Focus()
    End Sub

End Class
