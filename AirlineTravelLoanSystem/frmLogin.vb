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

' PART A: USER AUTHENTICATION SYSTEM
' Only the authorised administrator can log in. The username and
' password are hardcoded, as required by the assignment question.
Public Class frmLogin

    ' Hardcoded system credentials.
    Private Const CorrectUsername As String = "airlineadmin"
    Private Const CorrectPassword As String = "travel300"

    Private Sub frmLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Put the cursor in the username box, ready for typing.
        txtUsername.Focus()
    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        ' Remove any spaces the user may have typed by mistake.
        Dim username As String = txtUsername.Text.Trim()
        Dim password As String = txtPassword.Text.Trim()

        If username = CorrectUsername AndAlso password = CorrectPassword Then
            ' Correct credentials: open the Dashboard.
            ' ShowDialog keeps this Login form hidden until the user
            ' logs out of the Dashboard, then the Login form returns.
            Dim dashboard As New frmDashboard()
            Me.Hide()
            dashboard.ShowDialog()
            dashboard.Dispose()

            ' Clear the boxes so the next login starts fresh.
            txtUsername.Clear()
            txtPassword.Clear()
            Me.Show()
            txtUsername.Focus()
        Else
            ' Incorrect credentials: show the required message.
            MessageBox.Show("Invalid Login Credentials", "Login Failed",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtPassword.Clear()
            txtPassword.Focus()
        End If
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        ' Close the whole application.
        Application.Exit()
    End Sub

End Class
