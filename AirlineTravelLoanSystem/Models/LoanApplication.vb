' Holds the details and results of one travel loan application.
' The Travel Loan form fills this in through LoanService.
Public Class LoanApplication

    Public Property ApplicantName As String = ""
    Public Property MonthlyIncome As Decimal
    Public Property YearsEmployed As Integer
    Public Property LoanAmount As Decimal

    ' True only when the income and employment conditions are both met.
    Public Property IsEligible As Boolean

    Public Property MonthlyRepayment As Decimal
    Public Property TotalRepayment As Decimal

    ' Fixed by the assignment: 14% per year for 2 years (24 months).
    Public Property AnnualInterestRate As Decimal = 0.14D
    Public Property DurationMonths As Integer = 24

    Public Property ApplicationDate As DateTime = DateTime.Now

End Class
