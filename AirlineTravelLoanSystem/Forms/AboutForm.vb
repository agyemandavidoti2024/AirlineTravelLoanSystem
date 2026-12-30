' =====================================================================
' AboutForm - project and student information.
' =====================================================================

Imports System
Imports System.Drawing
Imports System.Windows.Forms

Public Class AboutForm
    Inherits Form

    Public Sub New()
        ThemeManager.StyleForm(Me, "About - Airline Travel Loan System",
                               560, 470, "bg_dashboard")
        ThemeManager.AddHeader(Me, "About This System",
                               "Integrated Airline Ticket Billing and Travel Loan Management")

        Dim card As RoundedPanel = ThemeManager.Card(Me, 32, 132, 496, 248)
        Dim lines As String() = {
            "Course: INFT 365 - Programming with VB.NET",
            "Assignment: Individual Question 8",
            "Student: Agyeman David Oti",
            "Index Number: UEB3219224",
            "Level: 300",
            "Lecturer: Dr. Kwabena Adu",
            "Technology: VB.NET Windows Forms on .NET 10",
            "Modules: Airline Ticket Billing, Travel Loan Management"
        }
        Dim y As Integer = 24
        For Each line As String In lines
            ThemeManager.MakeLabel(card, line, 28, y, False, 11)
            y += 27
        Next

        Dim btnClose As Button = ThemeManager.MakeButton(
            Me, "Close", 196, 402, 168, 46, ThemeManager.Navy)
        AddHandler btnClose.Click, Sub() Close()
        AcceptButton = btnClose
        CancelButton = btnClose
    End Sub

End Class
