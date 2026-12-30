Imports System.Drawing
Imports System.Windows.Forms

' Part D: Dashboard.
' A sidebar for navigation, plus summary cards that only show figures
' from calculations actually done in this session.
Partial Public Class DashboardForm
    Inherits Form

    Private ReadOnly loginForm As LoginForm
    Private lblBillsValue As Label
    Private lblLoansValue As Label
    Private lblLastBillValue As Label
    Private lblLastLoanValue As Label

    ' Parameterless constructor so the form also opens cleanly
    ' in the Visual Studio designer.
    Public Sub New()
        InitializeComponent()
        ThemeManager.PrepareForm(Me, "Airline Travel Loan System - Dashboard", 1120, 720)
        BuildLayout()
        RefreshSummaries()
    End Sub

    Public Sub New(login As LoginForm)
        loginForm = login
        InitializeComponent()
        ThemeManager.PrepareForm(Me, "Airline Travel Loan System - Dashboard", 1120, 720)
        BuildLayout()
        RefreshSummaries()
    End Sub

    Private Sub BuildLayout()
        ' Sidebar navigation.
        Dim sidebar As New Panel()
        sidebar.Location = New Point(0, 0)
        sidebar.Size = New Size(272, 720)
        sidebar.BackColor = ThemeManager.Navy

        sidebar.Controls.Add(ThemeManager.MakeLabel("✈  Airline Travel",
                                                    New Font("Segoe UI", 15.0F, FontStyle.Bold),
                                                    Color.White, 26, 30, 230, 30))
        sidebar.Controls.Add(ThemeManager.MakeLabel("Loan System",
                                                    New Font("Segoe UI", 15.0F, FontStyle.Bold),
                                                    Color.White, 26, 62, 230, 30))
        sidebar.Controls.Add(ThemeManager.MakeLabel("INFT 365  •  Question 8",
                                                    ThemeManager.SmallFont(),
                                                    Color.FromArgb(170, 193, 216), 26, 100, 230, 22))

        Dim btnDashboard As Button = MakeSidebarButton("▦   Dashboard", 150, True)
        Dim btnBilling As Button = MakeSidebarButton("🎫   Airline Ticket Billing", 208, False)
        Dim btnLoan As Button = MakeSidebarButton("💳   Travel Loan Management", 266, False)
        Dim btnAbout As Button = MakeSidebarButton("ℹ   About", 324, False)
        Dim btnLogout As Button = MakeSidebarButton("⏻   Logout", 624, False)

        AddHandler btnBilling.Click, AddressOf OpenBilling
        AddHandler btnLoan.Click, AddressOf OpenLoan
        AddHandler btnAbout.Click, AddressOf OpenAbout
        AddHandler btnLogout.Click, AddressOf LogoutClicked

        sidebar.Controls.Add(btnDashboard)
        sidebar.Controls.Add(btnBilling)
        sidebar.Controls.Add(btnLoan)
        sidebar.Controls.Add(btnAbout)
        sidebar.Controls.Add(btnLogout)
        Me.Controls.Add(sidebar)

        ' Main content area.
        Me.Controls.Add(ThemeManager.MakeLabel("Dashboard", ThemeManager.TitleFont(),
                                               ThemeManager.Navy, 316, 34, 400, 40))
        Me.Controls.Add(ThemeManager.MakeLabel(
            "Welcome, airlineadmin. Choose a module from the sidebar to begin.",
            ThemeManager.BodyFont(), ThemeManager.TextMuted, 316, 78, 720, 26))

        ' Student details, shown tastefully here and on the About page.
        Dim studentCard As Panel = ThemeManager.MakeCard(316, 122, 760, 92)
        studentCard.Controls.Add(ThemeManager.MakeLabel("Agyeman David Oti  •  UEB3219224  •  Level 300",
                                                        ThemeManager.HeadingFont(), ThemeManager.Navy,
                                                        28, 18, 700, 28))
        studentCard.Controls.Add(ThemeManager.MakeLabel(
            "INFT 365 Programming with VB.Net  •  Lecturer: Dr. Kwabena Adu  •  Question 8",
            ThemeManager.BodyFont(), ThemeManager.TextMuted, 28, 52, 700, 24))
        Me.Controls.Add(studentCard)

        ' Session summary cards.
        Me.Controls.Add(ThemeManager.MakeLabel("This session", ThemeManager.HeadingFont(),
                                               ThemeManager.Navy, 316, 242, 300, 28))
        lblBillsValue = AddSummaryCard(316, 282, "Bills calculated")
        lblLoansValue = AddSummaryCard(706, 282, "Loans approved / rejected")
        lblLastBillValue = AddSummaryCard(316, 432, "Last final bill")
        lblLastLoanValue = AddSummaryCard(706, 432, "Last monthly repayment")

        ' Module shortcuts under the summaries.
        Dim btnOpenBilling As Button = ThemeManager.MakeButton("Open Airline Ticket Billing",
                                                               316, 592, 370, 50, True)
        Dim btnOpenLoan As Button = ThemeManager.MakeButton("Open Travel Loan Management",
                                                            706, 592, 370, 50, False)
        AddHandler btnOpenBilling.Click, AddressOf OpenBilling
        AddHandler btnOpenLoan.Click, AddressOf OpenLoan
        Me.Controls.Add(btnOpenBilling)
        Me.Controls.Add(btnOpenLoan)
    End Sub

    Private Function MakeSidebarButton(text As String, y As Integer, isActive As Boolean) As Button
        Dim button As New Button()
        button.Text = text
        button.Font = New Font("Segoe UI", 11.0F, If(isActive, FontStyle.Bold, FontStyle.Regular))
        button.TextAlign = ContentAlignment.MiddleLeft
        button.Location = New Point(18, y)
        button.Size = New Size(236, 48)
        button.FlatStyle = FlatStyle.Flat
        button.Cursor = Cursors.Hand
        button.ForeColor = Color.White
        button.BackColor = If(isActive, ThemeManager.Accent, ThemeManager.Navy)
        button.FlatAppearance.BorderSize = 0
        button.FlatAppearance.MouseOverBackColor = ThemeManager.NavyLight
        Return button
    End Function

    Private Function AddSummaryCard(x As Integer, y As Integer, caption As String) As Label
        Dim card As Panel = ThemeManager.MakeCard(x, y, 370, 128)
        Dim stripe As New Panel()
        stripe.Location = New Point(0, 0)
        stripe.Size = New Size(370, 5)
        stripe.BackColor = ThemeManager.Highlight
        card.Controls.Add(stripe)
        card.Controls.Add(ThemeManager.MakeLabel(caption.ToUpper(),
                                                 New Font("Segoe UI", 9.0F, FontStyle.Bold),
                                                 ThemeManager.TextMuted, 26, 22, 320, 22))
        Dim valueLabel As Label = ThemeManager.MakeLabel("-",
                                                         New Font("Segoe UI", 21.0F, FontStyle.Bold),
                                                         ThemeManager.Navy, 26, 52, 320, 42)
        card.Controls.Add(valueLabel)
        Me.Controls.Add(card)
        Return valueLabel
    End Function

    ' Reads the real session figures - nothing here is made up.
    Private Sub RefreshSummaries()
        lblBillsValue.Text = SessionData.BillsCalculated.ToString()
        lblLoansValue.Text = SessionData.LoansApproved.ToString() & " / " &
                             SessionData.LoansRejected.ToString()
        lblLastBillValue.Text = If(SessionData.HasLastBill,
                                   ThemeManager.Money(SessionData.LastFinalBill), "No bill yet")
        lblLastLoanValue.Text = If(SessionData.HasLastLoan,
                                   ThemeManager.Money(SessionData.LastMonthlyRepayment), "No loan yet")
    End Sub

    Private Sub OpenBilling(sender As Object, e As EventArgs)
        Using billingForm As New AirlineBillingForm()
            billingForm.ShowDialog(Me)
        End Using
        RefreshSummaries()
    End Sub

    Private Sub OpenLoan(sender As Object, e As EventArgs)
        Using loanForm As New TravelLoanForm()
            loanForm.ShowDialog(Me)
        End Using
        RefreshSummaries()
    End Sub

    Private Sub OpenAbout(sender As Object, e As EventArgs)
        Using aboutForm As New AboutForm()
            aboutForm.ShowDialog(Me)
        End Using
    End Sub

    Private Sub LogoutClicked(sender As Object, e As EventArgs)
        Dim answer As DialogResult = MessageBox.Show("Are you sure you want to log out?",
                                                     "Logout", MessageBoxButtons.YesNo,
                                                     MessageBoxIcon.Question)
        If answer = DialogResult.Yes Then
            SessionData.Reset()
            Me.Close()
        End If
    End Sub

    ' However the dashboard is closed, control returns to the Login form.
    Protected Overrides Sub OnFormClosed(e As FormClosedEventArgs)
        MyBase.OnFormClosed(e)
        If loginForm IsNot Nothing Then
            loginForm.PrepareForNextLogin()
        End If
    End Sub

End Class
