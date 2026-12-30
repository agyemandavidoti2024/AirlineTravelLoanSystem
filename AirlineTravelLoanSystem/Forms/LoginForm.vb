Imports System.Drawing
Imports System.Windows.Forms

' Part A: User Authentication.
' Only the hardcoded credentials from the assignment can open the Dashboard.
Partial Public Class LoginForm
    Inherits Form

    ' Hardcoded system credentials (Question 8, Part A).
    Private Const CorrectUsername As String = "airlineadmin"
    Private Const CorrectPassword As String = "travel300"

    Private txtUsername As TextBox
    Private txtPassword As TextBox
    Private chkShowPassword As CheckBox
    Private lblMessage As Label

    Public Sub New()
        InitializeComponent()
        ThemeManager.PrepareForm(Me, "Airline Travel Loan System - Login", 1000, 640)
        BuildLayout()
    End Sub

    Private Sub BuildLayout()
        ' Left navy panel with the system name.
        Dim sidePanel As New Panel()
        sidePanel.Location = New Point(0, 0)
        sidePanel.Size = New Size(400, 640)
        sidePanel.BackColor = ThemeManager.Navy

        Dim planeLabel As Label = ThemeManager.MakeLabel("✈", New Font("Segoe UI", 44.0F),
                                                         ThemeManager.Highlight, 48, 92, 90, 70)
        Dim systemName As Label = ThemeManager.MakeLabel("Airline Travel" & vbCrLf & "Loan System",
                                                         New Font("Segoe UI", 27.0F, FontStyle.Bold),
                                                         Color.White, 48, 172, 320, 92)
        Dim systemInfo As Label = ThemeManager.MakeLabel(
            "Integrated Airline Ticket Billing and" & vbCrLf &
            "Travel Loan Management System" & vbCrLf & vbCrLf &
            "INFT 365 - Programming with VB.NET" & vbCrLf &
            "Individual Assignment - Question 8",
            ThemeManager.BodyFont(), Color.FromArgb(190, 208, 226), 48, 286, 330, 120)
        Dim stripe As New Panel()
        stripe.Location = New Point(48, 440)
        stripe.Size = New Size(64, 4)
        stripe.BackColor = ThemeManager.Highlight
        Dim studentLabel As Label = ThemeManager.MakeLabel(
            "Agyeman David Oti" & vbCrLf & "UEB3219224  •  Level 300",
            ThemeManager.BodyFont(), Color.White, 48, 462, 320, 52)

        sidePanel.Controls.Add(planeLabel)
        sidePanel.Controls.Add(systemName)
        sidePanel.Controls.Add(systemInfo)
        sidePanel.Controls.Add(stripe)
        sidePanel.Controls.Add(studentLabel)
        Me.Controls.Add(sidePanel)

        ' Right side: the login card.
        Dim card As Panel = ThemeManager.MakeCard(452, 96, 496, 448)
        card.Controls.Add(ThemeManager.MakeLabel("Welcome back", ThemeManager.TitleFont(),
                                                 ThemeManager.Navy, 40, 32, 400, 38))
        card.Controls.Add(ThemeManager.MakeLabel("Sign in to continue to the dashboard.",
                                                 ThemeManager.BodyFont(), ThemeManager.TextMuted,
                                                 40, 74, 400, 26))

        card.Controls.Add(ThemeManager.MakeLabel("Username", ThemeManager.BoldFont(),
                                                 ThemeManager.TextDark, 40, 122, 200, 24))
        txtUsername = ThemeManager.MakeTextBox(40, 150, 416)
        card.Controls.Add(txtUsername)

        card.Controls.Add(ThemeManager.MakeLabel("Password", ThemeManager.BoldFont(),
                                                 ThemeManager.TextDark, 40, 202, 200, 24))
        txtPassword = ThemeManager.MakeTextBox(40, 230, 416)
        txtPassword.UseSystemPasswordChar = True   ' mask the password characters
        card.Controls.Add(txtPassword)

        chkShowPassword = New CheckBox()
        chkShowPassword.Text = "Show password"
        chkShowPassword.Font = ThemeManager.SmallFont()
        chkShowPassword.ForeColor = ThemeManager.TextMuted
        chkShowPassword.Location = New Point(40, 272)
        chkShowPassword.Size = New Size(180, 24)
        AddHandler chkShowPassword.CheckedChanged, AddressOf ShowPasswordChanged
        card.Controls.Add(chkShowPassword)

        lblMessage = ThemeManager.MakeLabel("", ThemeManager.BoldFont(),
                                            ThemeManager.ErrorRed, 40, 304, 416, 26)
        card.Controls.Add(lblMessage)

        Dim btnLogin As Button = ThemeManager.MakeButton("Login", 40, 340, 416, 48, True)
        AddHandler btnLogin.Click, AddressOf LoginClicked
        card.Controls.Add(btnLogin)

        Dim btnClear As Button = ThemeManager.MakeButton("Clear", 40, 398, 416, 40, False)
        btnClear.Location = New Point(40, 394)
        btnClear.Size = New Size(416, 38)
        AddHandler btnClear.Click, AddressOf ClearClicked
        card.Controls.Add(btnClear)

        Me.Controls.Add(card)
        Me.AcceptButton = btnLogin   ' pressing Enter also logs in
        txtUsername.Focus()
    End Sub

    Private Sub ShowPasswordChanged(sender As Object, e As EventArgs)
        txtPassword.UseSystemPasswordChar = Not chkShowPassword.Checked
    End Sub

    Private Sub ClearClicked(sender As Object, e As EventArgs)
        txtUsername.Clear()
        txtPassword.Clear()
        chkShowPassword.Checked = False
        lblMessage.Text = ""
        txtUsername.Focus()
    End Sub

    Private Sub LoginClicked(sender As Object, e As EventArgs)
        ' First make sure both fields have been filled in.
        If ValidationService.IsBlank(txtUsername.Text) OrElse ValidationService.IsBlank(txtPassword.Text) Then
            lblMessage.Text = "Please enter both username and password."
            Return
        End If

        If txtUsername.Text.Trim() = CorrectUsername AndAlso txtPassword.Text = CorrectPassword Then
            lblMessage.Text = ""
            SessionData.Reset()
            Dim dashboard As New DashboardForm(Me)
            Me.Hide()
            dashboard.Show()
        Else
            lblMessage.Text = "Invalid Login Credentials"
            MessageBox.Show("Invalid Login Credentials", "Login Failed",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtPassword.Clear()
            txtPassword.Focus()
        End If
    End Sub

    ' Called by the Dashboard on logout, ready for the next sign-in.
    Public Sub PrepareForNextLogin()
        txtPassword.Clear()
        chkShowPassword.Checked = False
        lblMessage.Text = ""
        Me.Show()
        txtUsername.Focus()
    End Sub

End Class
