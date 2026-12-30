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
Imports System.Windows.Forms

' PART D: DASHBOARD
' The Dashboard is the main menu. It provides navigation buttons to
' the Airline Ticket Billing module, the Travel Loan module and Logout.
Public Class frmDashboard

    Private Sub frmDashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Show today's date on the Dashboard.
        lblDate.Text = DateTime.Today.ToString("dddd, dd MMMM yyyy")
    End Sub

    Private Sub btnAirlineBilling_Click(sender As Object, e As EventArgs) Handles btnAirlineBilling.Click
        ' Open the Airline Ticket Billing form. When it is closed,
        ' the user returns to this Dashboard.
        Dim billingForm As New frmAirlineBilling()
        billingForm.ShowDialog(Me)
        billingForm.Dispose()
    End Sub

    Private Sub btnTravelLoan_Click(sender As Object, e As EventArgs) Handles btnTravelLoan.Click
        ' Open the Travel Loan Management form. When it is closed,
        ' the user returns to this Dashboard.
        Dim loanForm As New frmTravelLoan()
        loanForm.ShowDialog(Me)
        loanForm.Dispose()
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        ' Closing the Dashboard returns the user to the Login form,
        ' because the Login form is waiting behind it.
        Me.Close()
    End Sub

End Class
