' Keeps a simple record of what has actually been calculated since
' the user logged in. The Dashboard summary cards read from here,
' so the figures are always real - never invented.
Public Module SessionData

    Public Property BillsCalculated As Integer
    Public Property LoansApproved As Integer
    Public Property LoansRejected As Integer
    Public Property LastFinalBill As Decimal
    Public Property HasLastBill As Boolean
    Public Property LastMonthlyRepayment As Decimal
    Public Property HasLastLoan As Boolean

    Public Sub RecordBill(bill As BillingTransaction)
        BillsCalculated += 1
        LastFinalBill = bill.FinalBill
        HasLastBill = True
    End Sub

    Public Sub RecordLoan(application As LoanApplication)
        If application.IsEligible Then
            LoansApproved += 1
            LastMonthlyRepayment = application.MonthlyRepayment
            HasLastLoan = True
        Else
            LoansRejected += 1
        End If
    End Sub

    ' Called when the user logs out, so the next session starts clean.
    Public Sub Reset()
        BillsCalculated = 0
        LoansApproved = 0
        LoansRejected = 0
        LastFinalBill = 0D
        HasLastBill = False
        LastMonthlyRepayment = 0D
        HasLastLoan = False
    End Sub

End Module
