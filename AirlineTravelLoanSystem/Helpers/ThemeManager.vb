Imports System.Drawing
Imports System.Windows.Forms

' One shared theme for the whole system, so every form looks consistent:
' navy headings, a blue accent for main actions, orange for highlights,
' and a light grey background with white cards.
Public Module ThemeManager

    Public ReadOnly Navy As Color = Color.FromArgb(15, 42, 68)
    Public ReadOnly NavyLight As Color = Color.FromArgb(27, 65, 101)
    Public ReadOnly Accent As Color = Color.FromArgb(0, 120, 180)
    Public ReadOnly AccentDark As Color = Color.FromArgb(0, 95, 145)
    Public ReadOnly Highlight As Color = Color.FromArgb(232, 126, 34)
    Public ReadOnly PageBackground As Color = Color.FromArgb(242, 245, 249)
    Public ReadOnly CardBackground As Color = Color.White
    Public ReadOnly TextDark As Color = Color.FromArgb(33, 43, 54)
    Public ReadOnly TextMuted As Color = Color.FromArgb(100, 113, 128)
    Public ReadOnly BorderColour As Color = Color.FromArgb(214, 222, 232)
    Public ReadOnly SuccessGreen As Color = Color.FromArgb(22, 128, 74)
    Public ReadOnly ErrorRed As Color = Color.FromArgb(192, 42, 42)

    Public Function TitleFont() As Font
        Return New Font("Segoe UI", 20.0F, FontStyle.Bold)
    End Function

    Public Function HeadingFont() As Font
        Return New Font("Segoe UI", 13.0F, FontStyle.Bold)
    End Function

    Public Function BodyFont() As Font
        Return New Font("Segoe UI", 10.5F, FontStyle.Regular)
    End Function

    Public Function SmallFont() As Font
        Return New Font("Segoe UI", 9.5F, FontStyle.Regular)
    End Function

    Public Function BoldFont() As Font
        Return New Font("Segoe UI", 10.5F, FontStyle.Bold)
    End Function

    ' Creates a label with the standard look. Width/height are set by the caller.
    Public Function MakeLabel(text As String, font As Font, colour As Color,
                              x As Integer, y As Integer, width As Integer, height As Integer) As Label
        Dim label As New Label()
        label.Text = text
        label.Font = font
        label.ForeColor = colour
        label.Location = New Point(x, y)
        label.Size = New Size(width, height)
        label.BackColor = Color.Transparent
        Return label
    End Function

    ' Creates a white card panel with a thin border.
    Public Function MakeCard(x As Integer, y As Integer, width As Integer, height As Integer) As Panel
        Dim card As New Panel()
        card.Location = New Point(x, y)
        card.Size = New Size(width, height)
        card.BackColor = CardBackground
        card.BorderStyle = BorderStyle.FixedSingle
        Return card
    End Function

    ' Styles a button. Primary buttons are blue; secondary buttons are white.
    Public Sub StyleButton(button As Button, isPrimary As Boolean)
        button.Font = BoldFont()
        button.FlatStyle = FlatStyle.Flat
        button.Cursor = Cursors.Hand
        If isPrimary Then
            button.BackColor = Accent
            button.ForeColor = Color.White
            button.FlatAppearance.BorderColor = AccentDark
        Else
            button.BackColor = Color.White
            button.ForeColor = Navy
            button.FlatAppearance.BorderColor = BorderColour
        End If
        button.FlatAppearance.BorderSize = 1
        button.FlatAppearance.MouseOverBackColor = If(isPrimary, AccentDark, PageBackground)
    End Sub

    Public Function MakeButton(text As String, x As Integer, y As Integer,
                               width As Integer, height As Integer, isPrimary As Boolean) As Button
        Dim button As New Button()
        button.Text = text
        button.Location = New Point(x, y)
        button.Size = New Size(width, height)
        StyleButton(button, isPrimary)
        Return button
    End Function

    Public Sub StyleTextBox(textBox As TextBox)
        textBox.Font = BodyFont()
        textBox.ForeColor = TextDark
        textBox.BorderStyle = BorderStyle.FixedSingle
        textBox.BackColor = Color.White
    End Sub

    Public Function MakeTextBox(x As Integer, y As Integer, width As Integer) As TextBox
        Dim textBox As New TextBox()
        textBox.Location = New Point(x, y)
        textBox.Size = New Size(width, 32)
        StyleTextBox(textBox)
        Return textBox
    End Function

    ' The navy header band used at the top of the module forms.
    Public Function MakeHeader(width As Integer, title As String, subtitle As String) As Panel
        Dim header As New Panel()
        header.Location = New Point(0, 0)
        header.Size = New Size(width, 86)
        header.BackColor = Navy

        Dim titleLabel As Label = MakeLabel(title, New Font("Segoe UI", 17.0F, FontStyle.Bold),
                                            Color.White, 36, 14, width - 72, 34)
        Dim subtitleLabel As Label = MakeLabel(subtitle, SmallFont(),
                                               Color.FromArgb(190, 208, 226), 38, 50, width - 72, 24)
        Dim stripe As New Panel()
        stripe.Location = New Point(0, 82)
        stripe.Size = New Size(width, 4)
        stripe.BackColor = Highlight

        header.Controls.Add(titleLabel)
        header.Controls.Add(subtitleLabel)
        header.Controls.Add(stripe)
        Return header
    End Function

    ' Formats an amount as Ghana cedis with two decimal places, e.g. GH₵1,564.00
    Public Function Money(amount As Decimal) As String
        Return "GH₵" & amount.ToString("N2")
    End Function

    ' Common settings for every form in the system.
    Public Sub PrepareForm(form As Form, title As String, width As Integer, height As Integer)
        form.Text = title
        form.ClientSize = New Size(width, height)
        form.BackColor = PageBackground
        form.Font = BodyFont()
        form.StartPosition = FormStartPosition.CenterScreen
        form.FormBorderStyle = FormBorderStyle.FixedSingle
        form.MaximizeBox = False
    End Sub

End Module
