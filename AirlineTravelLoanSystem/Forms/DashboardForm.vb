' Dashboard with sidebar navigation (Question 8, Part D).
' Summary cards show figures from the current session.

Imports System
Imports System.Drawing
Imports System.Windows.Forms

Public Class DashboardForm
    Inherits Form

    Private lblTickets As Label
    Private lblBillingTotal As Label
    Private lblLoans As Label
    Private lblEligible As Label
    Private lstRecent As ListBox

    Public Sub New()
        ThemeManager.StyleForm(Me, "Airline Travel Loan System - Dashboard",
                               1120, 680, "bg_dashboard")
        BuildSidebar()
        BuildContent()
        RefreshDashboard()
    End Sub

    Private Sub BuildSidebar()
        Dim sidebar As New Panel With {
            .Location = New Point(0, 0),
            .Size = New Size(230, 680),
            .BackColor = ThemeManager.Navy
        }
        ThemeManager.MakeLabel(sidebar, "✈  ATL System", 20, 24, True, 15, Color.White)
        ThemeManager.MakeLabel(sidebar, "Airline Travel Loan", 20, 56, False, 9.5,
                               Color.FromArgb(190, 215, 235))

        Dim btnDashboard As Button = ThemeManager.SidebarButton(sidebar, "▦   Dashboard", 110, True)
        AddHandler btnDashboard.Click, Sub() RefreshDashboard()

        Dim btnBilling As Button = ThemeManager.SidebarButton(
            sidebar, "✈   Airline Ticket Billing", 166, False)
        AddHandler btnBilling.Click, AddressOf OpenBilling

        Dim btnLoan As Button = ThemeManager.SidebarButton(
            sidebar, "◉   Travel Loan Management", 222, False)
        AddHandler btnLoan.Click, AddressOf OpenLoan

        Dim btnAbout As Button = ThemeManager.SidebarButton(sidebar, "ⓘ   About", 278, False)
        AddHandler btnAbout.Click, AddressOf OpenAbout

        Dim btnLogout As Button = ThemeManager.SidebarButton(sidebar, "⏻   Logout", 584, False)
        btnLogout.BackColor = ThemeManager.Orange
        AddHandler btnLogout.Click, Sub() Close()

        ThemeManager.MakeLabel(sidebar, "Agyeman David Oti", 20, 524, True, 9.5, Color.White)
        ThemeManager.MakeLabel(sidebar, "UEB3219224 - Level 300", 20, 546, False, 9,
                               Color.FromArgb(190, 215, 235))
        Controls.Add(sidebar)
    End Sub

    Private Sub BuildContent()
        ThemeManager.MakeLabel(Me, "Welcome, Airline Administrator", 262, 28, True, 18)
        ThemeManager.MakeLabel(Me, DateTime.Today.ToString("dddd, dd MMMM yyyy") &
                               "   •   Ticket billing and travel loan management",
                               262, 64, False, 10.5, ThemeManager.GreyText)
        Dim banner As New PictureBox With {
            .Location = New Point(912, 20),
            .Size = New Size(170, 68),
            .SizeMode = PictureBoxSizeMode.StretchImage,
            .Image = ThemeManager.BackgroundImage("bg_hero")
        }
        Controls.Add(banner)

        ' Session summary cards (real figures from SessionData).
        lblTickets = StatCard(262, 104, "TOTAL TICKETS", "✈", ThemeManager.SkyBlue)
        lblBillingTotal = StatCard(472, 104, "TOTAL BILLING", "₵", ThemeManager.Teal)
        lblLoans = StatCard(682, 104, "LOAN APPLICATIONS", "◉", ThemeManager.Orange)
        lblEligible = StatCard(892, 104, "ELIGIBLE LOANS", "✓", ThemeManager.Green)

        ' Quick actions.
        ThemeManager.MakeLabel(Me, "Quick Actions", 262, 238, True, 13)
        Dim btnBill As Button = ThemeManager.MakeButton(
            Me, "✈  New Ticket Bill", 262, 272, 400, 56, ThemeManager.SkyBlue)
        AddHandler btnBill.Click, AddressOf OpenBilling
        Dim btnLoan As Button = ThemeManager.MakeButton(
            Me, "◉  New Loan Application", 682, 272, 400, 56, ThemeManager.Teal)
        AddHandler btnLoan.Click, AddressOf OpenLoan

        ' Recent transactions from this session.
        ThemeManager.MakeLabel(Me, "Recent Transactions (this session)", 262, 356, True, 13)
        Dim card As RoundedPanel = ThemeManager.Card(Me, 262, 390, 820, 230)
        lstRecent = New ListBox With {
            .Location = New Point(18, 16),
            .Size = New Size(784, 198),
            .Font = ThemeManager.BodyFont,
            .BorderStyle = BorderStyle.None
        }
        card.Controls.Add(lstRecent)
    End Sub

    ' One summary card; returns its value label for refreshing.
    Private Function StatCard(x As Integer, y As Integer, title As String,
                              icon As String, accent As Color) As Label
        Dim card As RoundedPanel = ThemeManager.Card(Me, x, y, 190, 104)
        Dim stripe As New Panel With {
            .Location = New Point(0, 0),
            .Size = New Size(190, 6),
            .BackColor = accent
        }
        card.Controls.Add(stripe)
        ThemeManager.MakeLabel(card, title, 16, 20, True, 8.5, ThemeManager.GreyText)
        ThemeManager.MakeLabel(card, icon, 148, 14, True, 16, accent)
        Return ThemeManager.MakeLabel(card, "0", 16, 48, True, 20)
    End Function

    ' Updates cards and recent list from the session figures.
    Private Sub RefreshDashboard()
        lblTickets.Text = SessionData.TicketsProcessed.ToString()
        lblBillingTotal.Text = ThemeManager.Money(SessionData.TotalBillingAmount)
        lblLoans.Text = SessionData.LoanApplicationsProcessed.ToString()
        lblEligible.Text = SessionData.EligibleLoanApplications.ToString()

        lstRecent.Items.Clear()
        If SessionData.RecentTransactions.Count = 0 Then
            lstRecent.Items.Add("No transactions yet. Use a quick action above to begin.")
        Else
            For Each entry As String In SessionData.RecentTransactions
                lstRecent.Items.Add(entry)
            Next
        End If
    End Sub

    Private Sub OpenBilling(sender As Object, e As EventArgs)
        Using form As New AirlineBillingForm()
            form.ShowDialog()
        End Using
        RefreshDashboard()
    End Sub

    Private Sub OpenLoan(sender As Object, e As EventArgs)
        Using form As New TravelLoanForm()
            form.ShowDialog()
        End Using
        RefreshDashboard()
    End Sub

    Private Sub OpenAbout(sender As Object, e As EventArgs)
        Using form As New AboutForm()
            form.ShowDialog()
        End Using
    End Sub

End Class
