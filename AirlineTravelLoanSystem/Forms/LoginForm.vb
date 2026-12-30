' Login form (Question 8, Part A).
' Username: airlineadmin, Password: travel300
' Split-screen layout: sign-in panel on the left, photo on the right.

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
        Text = "Airline Travel Loan System"
        ClientSize = New Size(980, 580)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        StartPosition = FormStartPosition.CenterScreen
        Font = ThemeManager.BodyFont
        BackColor = Color.White

        BuildSignInPanel()
        BuildArtworkPanel()
        txtUsername.Focus()
    End Sub

    ' Left panel: heading and sign-in fields, left aligned.
    Private Sub BuildSignInPanel()
        Dim panel As New Panel With {
            .Location = New Point(0, 0),
            .Size = New Size(460, 580),
            .BackColor = Color.White
        }
        Controls.Add(panel)

        ThemeManager.MakeLabel(panel, "INFT 365  •  QUESTION 8", 48, 44, True, 9,
                               ThemeManager.SkyBlue)
        ThemeManager.MakeLabel(panel, "Airline Travel", 46, 72, True, 27)
        ThemeManager.MakeLabel(panel, "Loan System", 46, 112, True, 27)
        ThemeManager.MakeLabel(panel, "Ticket billing and travel loan management",
                               48, 158, False, 10.5, ThemeManager.GreyText)

        ThemeManager.MakeLabel(panel, "Username", 48, 212, True, 10.5)
        txtUsername = ThemeManager.MakeTextBox(panel, 48, 238, 364)

        ThemeManager.MakeLabel(panel, "Password", 48, 290, True, 10.5)
        txtPassword = ThemeManager.MakeTextBox(panel, 48, 316, 364)
        txtPassword.PasswordChar = "*"c

        chkShowPassword = New CheckBox With {
            .Text = "Show password",
            .Location = New Point(48, 360),
            .AutoSize = True,
            .Font = ThemeManager.SmallFont,
            .ForeColor = ThemeManager.Navy,
            .BackColor = Color.Transparent
        }
        AddHandler chkShowPassword.CheckedChanged, AddressOf ShowPasswordChanged
        panel.Controls.Add(chkShowPassword)

        Dim btnLogin As Button = ThemeManager.MakeButton(
            panel, "Sign In", 48, 402, 364, 50, ThemeManager.Navy)
        AddHandler btnLogin.Click, AddressOf LoginClicked
        AcceptButton = btnLogin

        Dim btnClear As New Button With {
            .Text = "Clear",
            .Location = New Point(48, 462),
            .Size = New Size(80, 32),
            .Font = ThemeManager.SmallFont,
            .ForeColor = ThemeManager.GreyText,
            .BackColor = Color.White,
            .FlatStyle = FlatStyle.Flat,
            .Cursor = Cursors.Hand
        }
        btnClear.FlatAppearance.BorderSize = 0
        AddHandler btnClear.Click, AddressOf ClearClicked
        panel.Controls.Add(btnClear)

        ThemeManager.MakeLabel(panel, "Agyeman David Oti  |  UEB3219224  |  Level 300",
                               48, 528, False, 9, ThemeManager.GreyText)
    End Sub

    ' Right panel: aircraft photo.
    Private Sub BuildArtworkPanel()
        Dim picture As New PictureBox With {
            .Location = New Point(460, 0),
            .Size = New Size(520, 580),
            .SizeMode = PictureBoxSizeMode.StretchImage,
            .Image = ThemeManager.BackgroundImage("bg_hero")
        }
        Controls.Add(picture)

        Dim credit As New Label With {
            .Text = "Photo: Max Chen / Pexels",
            .Font = New Font("Segoe UI", 8),
            .ForeColor = Color.White,
            .BackColor = Color.Transparent,
            .Location = New Point(806, 552),
            .AutoSize = True
        }
        Controls.Add(credit)
        credit.BringToFront()
    End Sub

    Private Sub ShowPasswordChanged(sender As Object, e As EventArgs)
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
            Hide()
            Using dashboard As New DashboardForm()
                dashboard.ShowDialog()
            End Using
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
