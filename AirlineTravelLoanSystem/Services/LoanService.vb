' =====================================================================
' LoanService - travel loan eligibility and repayment business rules
' from Question 8, kept separate from the user interface.
' =====================================================================

Imports System

Public Class LoanService

    ' Eligibility conditions (Question 8): BOTH must be satisfied.
    Public Const MinimumMonthlyIncome As Decimal = 3500D
    Public Const MinimumYearsEmployed As Integer = 2

    ' Loan terms (Question 8): 14% annual interest over 2 years.
    Public Const AnnualInterestRate As Decimal = 0.14D
    Public Const LoanDurationYears As Integer = 2
    Public Const NumberOfPayments As Integer = 24   ' 2 years x 12 months

    ' An applicant is eligible only when income and years employed
    ' both meet the minimum requirements.
    Public Shared Function IsEligible(monthlyIncome As Decimal,
                                      yearsEmployed As Integer) As Boolean
        Return monthlyIncome >= MinimumMonthlyIncome AndAlso
               yearsEmployed >= MinimumYearsEmployed
    End Function

    ' Calculates monthly and total repayment with the amortization
    ' formula:  M = P x r x (1 + r)^n / ((1 + r)^n - 1)
    ' where r = 0.14 / 12 and n = 24.
    Public Shared Function CalculateRepayment(application As LoanApplication) As LoanApplication
        Dim monthlyRate As Double = CDbl(AnnualInterestRate) / 12.0
        Dim factor As Double = Math.Pow(1.0 + monthlyRate, NumberOfPayments)
        Dim monthly As Decimal =
            CDec(CDbl(application.LoanAmount) * monthlyRate * factor / (factor - 1.0))

        application.MonthlyRepayment = monthly
        application.TotalRepayment = monthly * NumberOfPayments
        Return application
    End Function

End Class
