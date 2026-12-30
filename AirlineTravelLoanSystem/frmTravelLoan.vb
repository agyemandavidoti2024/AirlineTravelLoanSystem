' =====================================================================
' INFT 365 - Programming with VB.Net
' Individual Assignment - Question 8
' Integrated Airline Ticket Billing and Travel Loan Management System
'
' Student      : Agyeman David Oti
' Index Number : UEB3219224
' Level        : 300
' =====================================================================

Imports System
Imports System.Drawing
Imports System.Windows.Forms

' PART C: TRAVEL LOAN MANAGEMENT MODULE
' Checks whether an applicant qualifies for a travel loan and, if the
' applicant qualifies, calculates the monthly and total repayment
' using the amortization formula given in the question.
Public Class frmTravelLoan

    ' Eligibility requirements.
    Private Const MinimumMonthlyIncome As Decimal = 3500D
    Private Const MinimumYearsEmployed As Integer = 2

    ' Loan terms: 14% annual interest over 2 years.
    Private Const AnnualInterestRate As Decimal = 0.14D
    Private Const NumberOfPayments As Integer = 24

    Private Sub frmTravelLoan_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtApplicantName.Focus()
    End Sub

    Private Sub btnCheckEligibility_Click(sender As Object, e As EventArgs) Handles btnCheckEligibility.Click
        ' 1. Validate the applicant name.
        Dim applicantName As String = txtApplicantName.Text.Trim()
        If applicantName = "" Then
            MessageBox.Show("Please enter the applicant name.", "Input Required",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtApplicantName.Focus()
            Return
        End If

        ' 2. Validate the monthly income and years employed.
        Dim monthlyIncome As Decimal
        Dim yearsEmployed As Integer
        If Not ReadIncomeAndYears(monthlyIncome, yearsEmployed) Then
            Return
        End If

        ' 3. Apply the eligibility criteria from the question.
        If IsEligible(monthlyIncome, yearsEmployed) Then
            lblEligibility.Text = "Eligible"
            lblEligibility.ForeColor = Color.FromArgb(25, 135, 84)
            lblLoanMessage.Text = "Loan Application Approved"
            lblLoanMessage.ForeColor = Color.FromArgb(25, 135, 84)
            ' Only an eligible applicant can calculate repayment.
            btnCalculateRepayment.Enabled = True
        Else
            lblEligibility.Text = "Not Eligible"
            lblEligibility.ForeColor = Color.FromArgb(200, 35, 51)
            lblLoanMessage.Text = "Loan Application Rejected"
            lblLoanMessage.ForeColor = Color.FromArgb(200, 35, 51)
            ' The repayment button must be disabled when rejected.
            btnCalculateRepayment.Enabled = False
            lblMonthlyRepayment.Text = FormatMoney(0D)
            lblTotalRepayment.Text = FormatMoney(0D)
        End If

        lblApplicantSummary.Text = "Applicant: " & applicantName &
                                   "  |  Monthly Income: " & FormatMoney(monthlyIncome) &
                                   "  |  Years Employed: " & yearsEmployed.ToString()
    End Sub

    Private Sub btnCalculateRepayment_Click(sender As Object, e As EventArgs) Handles btnCalculateRepayment.Click
        ' 1. Validate the loan amount requested.
        Dim loanAmount As Decimal
        If Not Decimal.TryParse(txtLoanAmount.Text.Trim(), loanAmount) _
                OrElse loanAmount <= 0 Then
            MessageBox.Show("Please enter a valid loan amount greater than zero.",
                            "Invalid Input", MessageBoxButtons.OK,
                            MessageBoxIcon.Warning)
            txtLoanAmount.Focus()
            txtLoanAmount.SelectAll()
            Return
        End If

        ' 2. Confirm the applicant is still eligible before calculating.
        Dim monthlyIncome As Decimal
        Dim yearsEmployed As Integer
        If Not ReadIncomeAndYears(monthlyIncome, yearsEmployed) Then
            Return
        End If
        If Not IsEligible(monthlyIncome, yearsEmployed) Then
            lblLoanMessage.Text = "Loan Application Rejected"
            lblLoanMessage.ForeColor = Color.FromArgb(200, 35, 51)
            btnCalculateRepayment.Enabled = False
            Return
        End If

        ' 3. Amortization formula from the question:
        '        P x r x (1 + r)^n
        '    M = -----------------
        '            (1 + r)^n - 1
        '    where P = loan amount, r = 0.14 / 12 and n = 24 months.
        Dim monthlyRepayment As Decimal
        Dim totalRepayment As Decimal
        Try
            Dim monthlyRate As Double = CDbl(AnnualInterestRate) / 12.0
            Dim factor As Double = Math.Pow(1.0 + monthlyRate, NumberOfPayments)
            monthlyRepayment =
                CDec(CDbl(loanAmount) * monthlyRate * factor / (factor - 1.0))
            totalRepayment = monthlyRepayment * NumberOfPayments
        Catch ex As OverflowException
            ' Extremely large amounts cannot be processed.
            MessageBox.Show("The loan amount is too large to process.",
                            "Invalid Input", MessageBoxButtons.OK,
                            MessageBoxIcon.Warning)
            Return
        End Try

        ' 4. Display the monthly and total repayment.
        lblMonthlyRepayment.Text = FormatMoney(monthlyRepayment)
        lblTotalRepayment.Text = FormatMoney(totalRepayment)
        lblApplicantSummary.Text = "Applicant: " & txtApplicantName.Text.Trim() &
                                   "  |  Loan: " & FormatMoney(loanAmount) &
                                   vbCrLf & "14% annual interest, 24 monthly payments"
    End Sub

    ' An applicant is eligible only when BOTH conditions are met:
    ' monthly income of at least GH₵3,500 AND at least 2 years employed.
    Private Function IsEligible(monthlyIncome As Decimal,
                                yearsEmployed As Integer) As Boolean
        Return monthlyIncome >= MinimumMonthlyIncome AndAlso
               yearsEmployed >= MinimumYearsEmployed
    End Function

    ' Reads and validates the monthly income and years employed boxes.
    ' Returns False (and warns the user) when either value is invalid.
    Private Function ReadIncomeAndYears(ByRef monthlyIncome As Decimal,
                                        ByRef yearsEmployed As Integer) As Boolean
        If Not Decimal.TryParse(txtMonthlyIncome.Text.Trim(), monthlyIncome) _
                OrElse monthlyIncome < 0 Then
            MessageBox.Show("Please enter a valid monthly income.",
                            "Invalid Input", MessageBoxButtons.OK,
                            MessageBoxIcon.Warning)
            txtMonthlyIncome.Focus()
            txtMonthlyIncome.SelectAll()
            Return False
        End If

        If Not Integer.TryParse(txtYearsEmployed.Text.Trim(), yearsEmployed) _
                OrElse yearsEmployed < 0 Then
            MessageBox.Show("Please enter a valid number of years employed.",
                            "Invalid Input", MessageBoxButtons.OK,
                            MessageBoxIcon.Warning)
            txtYearsEmployed.Focus()
            txtYearsEmployed.SelectAll()
            Return False
        End If

        Return True
    End Function

    ' If the income or years employed change after a check, the old
    ' result no longer applies, so repayment is disabled until the
    ' eligibility is checked again.
    Private Sub EligibilityInputsChanged(sender As Object, e As EventArgs) _
            Handles txtMonthlyIncome.TextChanged, txtYearsEmployed.TextChanged
        btnCalculateRepayment.Enabled = False
        lblEligibility.Text = "Not checked"
        lblEligibility.ForeColor = Color.FromArgb(108, 117, 125)
        lblLoanMessage.Text = ""
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ' Reset every input and result for a new applicant.
        txtApplicantName.Clear()
        txtMonthlyIncome.Clear()
        txtYearsEmployed.Clear()
        txtLoanAmount.Clear()
        lblEligibility.Text = "Not checked"
        lblEligibility.ForeColor = Color.FromArgb(108, 117, 125)
        lblMonthlyRepayment.Text = FormatMoney(0D)
        lblTotalRepayment.Text = FormatMoney(0D)
        lblApplicantSummary.Text = ""
        lblLoanMessage.Text = ""
        btnCalculateRepayment.Enabled = False
        txtApplicantName.Focus()
    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        ' Close this form and return to the Dashboard.
        Me.Close()
    End Sub

    ' Formats a Decimal value as a Ghana cedi amount, e.g. GH₵960.26.
    Private Function FormatMoney(amount As Decimal) As String
        Return amount.ToString("GH₵#,##0.00")
    End Function

End Class
