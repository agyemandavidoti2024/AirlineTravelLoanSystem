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

' The program starts here. It opens the Login form first, so no user
' can reach the Dashboard or the modules without logging in.
Module Program

    <STAThread()>
    Public Sub Main()
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)
        Application.Run(New frmLogin())
    End Sub

End Module
