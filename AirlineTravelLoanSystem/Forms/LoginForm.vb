' =====================================================================
' LoginForm - Part A of Question 8.
' Hardcoded credentials: username "airlineadmin", password "travel300".
' Correct credentials open the Dashboard; wrong credentials display
' exactly "Invalid Login Credentials".
' =====================================================================

Imports System
Imports System.Drawing
Imports System.Windows.Forms

Public Class LoginForm
    Inherits Form

    Private Const CorrectUsername As String = "airlineadmin"
    Private Const CorrectPassword As String = "travel300"

    Private txtUsername As TextBox
    Private txtPassword As TextBox
    Private chkShowPassword As CheckBox

    Public Sub New()
        ThemeManager.StyleForm(Me, "Airline Travel Loan System - Login",
                               920, 560, "bg_login")
        BuildBrandingPanel()
        BuildLoginCard()
        txtUsername.Focus()
    End Sub

    ' Left navy branding panel.
    Private Sub BuildBrandingPanel()
        Dim panel As New Panel With {
            .Location = New Point(0, 0),
            .Size = New Size(360, 560),
            .BackColor = ThemeManager.Navy
        }
        Dim accent As New Panel With {
            .Location = New Point(360, 0),
            .Size = New Size(6, 560),
            .BackColor = ThemeManager.Orange
        }
        ThemeManager.MakeLabel(panel, "✈", 36, 70, True, 44, Color.White)
        ThemeManager.MakeLabel(panel, "Airline Travel", 36, 150, True, 26, Color.White)
        ThemeManager.MakeLabel(panel, "Loan System", 36, 190, True, 26, Color.White)
        ThemeManager.MakeLabel(panel, "Ticket billing and travel loan", 38, 245, False, 11,
                               Color.FromArgb(190, 215, 235))
        ThemeManager.MakeLabel(panel, "management in one platform.", 38, 268, False, 11,
                               Color.FromArgb(190, 215, 235))
        ThemeManager.MakeLabel(panel, "INFT 365 - Programming with VB.NET", 38, 470, False, 9.5,
                               Color.FromArgb(190, 215, 235))
        ThemeManager.MakeLabel(panel, "Agyeman David Oti  |  UEB3219224", 38, 495, True, 9.5,
                               Color.White)
        Controls.Add(panel)
        Controls.Add(accent)
    End Sub

    ' Right white login card.
    Private Sub BuildLoginCard()
        Dim card As RoundedPanel = ThemeManager.Card(Me, 430, 80, 420, 400)
        ThemeManager.MakeLabel(card, "Staff Login", 36, 30, True, 18)
        ThemeManager.MakeLabel(card, "Sign in to access the dashboard", 36, 66, False, 10,
                               ThemeManager.GreyText)

        ThemeManager.MakeLabel(card, "Username", 36, 112, True, 10.5)
        txtUsername = ThemeManager.MakeTextBox(card, 36, 138, 348)

        ThemeManager.MakeLabel(card, "Password", 36, 188, True, 10.5)
        txtPassword = ThemeManager.MakeTextBox(card, 36, 214, 348)
        txtPassword.PasswordChar = "*"c

        chkShowPassword = New CheckBox With {
            .Text = "Show password",
            .Location = New Point(36, 256),
            .AutoSize = True,
            .Font = ThemeManager.SmallFont,
            .ForeColor = ThemeManager.Navy,
            .BackColor = Color.Transparent
        }
        AddHandler chkShowPassword.CheckedChanged, AddressOf ShowPasswordChanged
        card.Controls.Add(chkShowPassword)

        Dim btnLogin As Button = ThemeManager.MakeButton(
            card, "Login", 36, 300, 168, 48, ThemeManager.SkyBlue)
        AddHandler btnLogin.Click, AddressOf LoginClicked
        AcceptButton = btnLogin

        Dim btnClear As Button = ThemeManager.MakeButton(
            card, "Clear", 216, 300, 168, 48, ThemeManager.GreyText)
        AddHandler btnClear.Click, AddressOf ClearClicked
    End Sub

    Private Sub ShowPasswordChanged(sender As Object, e As EventArgs)
        ' Toggle between masked and visible password characters.
        txtPassword.PasswordChar = If(chkShowPassword.Checked, ChrW(0), "*"c)
    End Sub

    Private Sub ClearClicked(sender As Object, e As EventArgs)
        txtUsername.Clear()
        txtPassword.Clear()
        chkShowPassword.Checked = False
        txtUsername.Focus()
    End Sub

    Private Sub LoginClicked(sender As Object, e As EventArgs)
        If ValidationService.IsBlank(txtUsername.Text) OrElse
           ValidationService.IsBlank(txtPassword.Text) Then
            ValidationService.ShowWarning("Please enter both username and password.")
            Return
        End If

        If txtUsername.Text.Trim() = CorrectUsername AndAlso
           txtPassword.Text = CorrectPassword Then
            ' Correct credentials: open the Dashboard.
            Hide()
            Using dashboard As New DashboardForm()
                dashboard.ShowDialog()
            End Using
            ' After logout, return here with the password cleared.
            txtPassword.Clear()
            Show()
            txtUsername.Focus()
        Else
            MessageBox.Show("Invalid Login Credentials", "Login Failed",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtPassword.Clear()
            txtPassword.Focus()
        End If
    End Sub

End Class
