' =====================================================================
' LoanApplication - model holding one travel loan application and,
' when eligible, its repayment calculation.
' =====================================================================

Imports System

Public Class LoanApplication

    Public Property ApplicantName As String = ""
    Public Property MonthlyIncome As Decimal
    Public Property YearsEmployed As Integer
    Public Property LoanAmount As Decimal
    Public Property IsEligible As Boolean
    Public Property MonthlyRepayment As Decimal
    Public Property TotalRepayment As Decimal
    Public Property ApplicationDate As DateTime = DateTime.Now

    Public ReadOnly Property EligibilityStatus As String
        Get
            If IsEligible Then
                Return "Loan Application Approved"
            End If
            Return "Loan Application Rejected"
        End Get
    End Property

End Class
