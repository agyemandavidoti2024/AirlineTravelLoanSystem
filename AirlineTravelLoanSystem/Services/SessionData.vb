' =====================================================================
' SessionData - real figures collected during the current session.
' The dashboard summary cards read from here, so every number shown
' comes from work actually done in the application.
' =====================================================================

Imports System
Imports System.Collections.Generic

Public Module SessionData

    Public Property TicketsProcessed As Integer
    Public Property TotalBillingAmount As Decimal
    Public Property LoanApplicationsProcessed As Integer
    Public Property EligibleLoanApplications As Integer
    Public ReadOnly Property RecentTransactions As New List(Of String)

    Private _receiptCounter As Integer = 0

    ' Generates the next receipt number, e.g. ATL-20261230-001.
    Public Function NextReceiptNumber() As String
        _receiptCounter += 1
        Return "ATL-" & DateTime.Now.ToString("yyyyMMdd") &
               "-" & _receiptCounter.ToString("000")
    End Function

    Public Sub RecordBill(transaction As BillingTransaction)
        TicketsProcessed += 1
        TotalBillingAmount += transaction.FinalBill
        AddRecent("Ticket bill - " & transaction.PassengerName & " - " &
                  ThemeManager.Money(transaction.FinalBill))
    End Sub

    Public Sub RecordLoan(application As LoanApplication)
        LoanApplicationsProcessed += 1
        If application.IsEligible Then
            EligibleLoanApplications += 1
        End If
        AddRecent("Loan application - " & application.ApplicantName & " - " &
                  application.EligibilityStatus)
    End Sub

    Private Sub AddRecent(entry As String)
        RecentTransactions.Insert(0, DateTime.Now.ToString("HH:mm") & "  " & entry)
        If RecentTransactions.Count > 8 Then
            RecentTransactions.RemoveAt(RecentTransactions.Count - 1)
        End If
    End Sub

End Module
