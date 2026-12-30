Imports System.Drawing
Imports System.Windows.Forms

' About page: student, course and system details in one place.
Partial Public Class AboutForm
    Inherits Form

    Public Sub New()
        InitializeComponent()
        ThemeManager.PrepareForm(Me, "About - Airline Travel Loan System", 760, 600)
        BuildLayout()
    End Sub

    Private Sub BuildLayout()
        Me.Controls.Add(ThemeManager.MakeHeader(760, "ℹ  About this system",
                                                "Integrated Airline Ticket Billing and Travel Loan Management System"))

        Dim card As Panel = ThemeManager.MakeCard(36, 112, 688, 396)
        Dim y As Integer = 28
        y = AddRow(card, y, "Student", "Agyeman David Oti")
        y = AddRow(card, y, "Index Number", "UEB3219224")
        y = AddRow(card, y, "Level", "300")
        y = AddRow(card, y, "Course", "INFT 365 - Programming with VB.Net")
        y = AddRow(card, y, "Lecturer", "Dr. Kwabena Adu")
        y = AddRow(card, y, "Assignment", "Individual Assignment - Question 8")
        y = AddRow(card, y, "Project", "AirlineTravelLoanSystem")

        card.Controls.Add(ThemeManager.MakeLabel(
            "This system has four parts: a Login form, a Dashboard, an Airline Ticket " &
            "Billing module (travel classes, optional services, 15% VAT and a premium " &
            "booking category above GH₵10,000) and a Travel Loan module (eligibility " &
            "checks with repayment at 14% over 2 years using the amortization formula).",
            ThemeManager.BodyFont(), ThemeManager.TextMuted, 32, y + 8, 624, 76))
        Me.Controls.Add(card)

        Dim btnClose As Button = ThemeManager.MakeButton("Close", 268, 528, 224, 46, True)
        AddHandler btnClose.Click, Sub(sender As Object, e As EventArgs) Me.Close()
        Me.Controls.Add(btnClose)
        Me.AcceptButton = btnClose
    End Sub

    Private Function AddRow(card As Panel, y As Integer, caption As String, value As String) As Integer
        card.Controls.Add(ThemeManager.MakeLabel(caption, ThemeManager.BoldFont(),
                                                 ThemeManager.TextMuted, 32, y, 180, 26))
        card.Controls.Add(ThemeManager.MakeLabel(value, ThemeManager.BodyFont(),
                                                 ThemeManager.TextDark, 220, y, 436, 26))
        Return y + 34
    End Function

End Class
