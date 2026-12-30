' All the travel loan rules from Question 8, Part C:
' eligibility, then the amortization repayment calculation.
Public Module LoanService

    Public Const MinimumMonthlyIncome As Decimal = 3500D
    Public Const MinimumYearsEmployed As Integer = 2
    Public Const AnnualInterestRate As Decimal = 0.14D  ' 14% per year
    Public Const DurationYears As Integer = 2
    Public Const DurationMonths As Integer = 24

    ' An applicant is eligible only when BOTH conditions are met:
    ' monthly income of at least GH₵3,500 and at least 2 years employed.
    Public Function IsEligible(monthlyIncome As Decimal, yearsEmployed As Integer) As Boolean
        Return monthlyIncome >= MinimumMonthlyIncome AndAlso yearsEmployed >= MinimumYearsEmployed
    End Function

    ' Monthly repayment using the amortization formula:
    '   M = P * r * (1 + r)^n / ((1 + r)^n - 1)
    ' where P = loan amount, r = 0.14 / 12 and n = 24 months.
    Public Function MonthlyRepayment(loanAmount As Decimal) As Decimal
        Dim r As Double = CDbl(AnnualInterestRate) / 12.0
        Dim n As Integer = DurationMonths
        Dim factor As Double = Math.Pow(1.0 + r, n)
        Dim monthly As Double = CDbl(loanAmount) * r * factor / (factor - 1.0)
        Return CDec(monthly)
    End Function

    ' Builds a complete loan application with its result.
    ' Repayment figures are only filled in for eligible applicants.
    Public Function ProcessApplication(applicantName As String, monthlyIncome As Decimal,
                                       yearsEmployed As Integer, loanAmount As Decimal) As LoanApplication
        Dim application As New LoanApplication()
        application.ApplicantName = applicantName
        application.MonthlyIncome = monthlyIncome
        application.YearsEmployed = yearsEmployed
        application.LoanAmount = loanAmount
        application.IsEligible = IsEligible(monthlyIncome, yearsEmployed)

        If application.IsEligible Then
            application.MonthlyRepayment = MonthlyRepayment(loanAmount)
            application.TotalRepayment = application.MonthlyRepayment * DurationMonths
        End If

        Return application
    End Function

End Module
