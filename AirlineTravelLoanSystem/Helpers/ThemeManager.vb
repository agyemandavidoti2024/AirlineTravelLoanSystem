' Shared colours, fonts and control styles
' so all forms have the same look.

Imports System
Imports System.ComponentModel
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.IO
Imports System.Reflection
Imports System.Windows.Forms

Public Class ThemeManager

    ' Brand colours
    Public Shared ReadOnly Navy As Color = Color.FromArgb(15, 42, 68)
    Public Shared ReadOnly NavyDark As Color = Color.FromArgb(10, 30, 50)
    Public Shared ReadOnly SkyBlue As Color = Color.FromArgb(2, 119, 182)
    Public Shared ReadOnly SkyHover As Color = Color.FromArgb(3, 140, 210)
    Public Shared ReadOnly Teal As Color = Color.FromArgb(0, 128, 128)
    Public Shared ReadOnly Orange As Color = Color.FromArgb(230, 110, 0)
    Public Shared ReadOnly Green As Color = Color.FromArgb(22, 140, 60)
    Public Shared ReadOnly Red As Color = Color.FromArgb(200, 40, 40)
    Public Shared ReadOnly GreyText As Color = Color.FromArgb(95, 110, 125)
    Public Shared ReadOnly LightBackground As Color = Color.FromArgb(244, 246, 248)
    Public Shared ReadOnly SummaryBackground As Color = Color.FromArgb(255, 255, 255)
    Public Shared ReadOnly BorderGrey As Color = Color.FromArgb(200, 212, 222)

    ' Fonts
    Public Shared ReadOnly TitleFont As New Font("Segoe UI", 20, FontStyle.Bold)
    Public Shared ReadOnly HeadingFont As New Font("Segoe UI", 14, FontStyle.Bold)
    Public Shared ReadOnly SubHeadingFont As New Font("Segoe UI", 11, FontStyle.Bold)
    Public Shared ReadOnly BodyFont As New Font("Segoe UI", 10.5)
    Public Shared ReadOnly SmallFont As New Font("Segoe UI", 9.5)
    Public Shared ReadOnly ButtonFont As New Font("Segoe UI", 11, FontStyle.Bold)

    ' Formats money the Ghana cedi way, e.g. GH₵1,564.00.
    Public Shared Function Money(amount As Decimal) As String
        Return "GH₵" & amount.ToString("N2")
    End Function

    ' Loads an embedded image by name, e.g. "bg_hero".
    Public Shared Function BackgroundImage(name As String) As Image
        Dim assembly As Assembly = Assembly.GetExecutingAssembly()
        For Each ext As String In {".jpg", ".png"}
            Dim stream As Stream = assembly.GetManifestResourceStream(
                "AirlineTravelLoanSystem.Resources." & name & ext)
            If stream IsNot Nothing Then
                Return Image.FromStream(stream)
            End If
        Next
        Return Nothing
    End Function

    ' Applies the standard window settings to a form.
    Public Shared Sub StyleForm(form As Form, title As String,
                                width As Integer, height As Integer,
                                backgroundName As String)
        form.Text = title
        form.ClientSize = New Size(width, height)
        form.FormBorderStyle = FormBorderStyle.FixedSingle
        form.MaximizeBox = False
        form.StartPosition = FormStartPosition.CenterScreen
        form.Font = BodyFont
        form.BackColor = LightBackground
    End Sub

    ' Navy header band with title and subtitle, like an airline masthead.
    Public Shared Sub AddHeader(form As Form, title As String, subtitle As String)
        Dim header As New Panel With {
            .Location = New Point(0, 0),
            .Size = New Size(form.ClientSize.Width, 96),
            .BackColor = Navy
        }
        Dim lblTitle As New Label With {
            .Text = title,
            .Font = New Font("Segoe UI", 18, FontStyle.Bold),
            .ForeColor = Color.White,
            .Location = New Point(32, 14),
            .AutoSize = True
        }
        Dim lblSubtitle As New Label With {
            .Text = subtitle,
            .Font = SmallFont,
            .ForeColor = Color.FromArgb(190, 215, 235),
            .Location = New Point(35, 56),
            .AutoSize = True
        }
        Dim accent As New Panel With {
            .Location = New Point(0, 96),
            .Size = New Size(form.ClientSize.Width, 6),
            .BackColor = Orange
        }
        Dim lblPlane As New Label With {
            .Text = "✈",
            .Font = New Font("Segoe UI", 30, FontStyle.Bold),
            .ForeColor = Color.FromArgb(120, 180, 220),
            .Location = New Point(form.ClientSize.Width - 84, 22),
            .AutoSize = True
        }
        header.Controls.Add(lblTitle)
        header.Controls.Add(lblSubtitle)
        header.Controls.Add(lblPlane)
        form.Controls.Add(header)
        form.Controls.Add(accent)
    End Sub

    ' White rounded card panel.
    Public Shared Function Card(parent As Control, x As Integer, y As Integer,
                                width As Integer, height As Integer,
                                Optional fill As Color? = Nothing) As RoundedPanel
        Dim panel As New RoundedPanel With {
            .Location = New Point(x, y),
            .Size = New Size(width, height),
            .FillColor = If(fill.HasValue, fill.Value, Color.White),
            .BorderColor = BorderGrey,
            .CornerRadius = 14
        }
        parent.Controls.Add(panel)
        Return panel
    End Function

    Public Shared Function MakeLabel(parent As Control, text As String,
                                     x As Integer, y As Integer,
                                     Optional bold As Boolean = False,
                                     Optional size As Single = 10.5,
                                     Optional foreColor As Color? = Nothing) As Label
        Dim label As New Label With {
            .Text = text,
            .Location = New Point(x, y),
            .AutoSize = True,
            .Font = New Font("Segoe UI", size, If(bold, FontStyle.Bold, FontStyle.Regular)),
            .ForeColor = If(foreColor.HasValue, foreColor.Value, Navy),
            .BackColor = Color.Transparent
        }
        parent.Controls.Add(label)
        Return label
    End Function

    Public Shared Function MakeTextBox(parent As Control, x As Integer, y As Integer,
                                       width As Integer) As TextBox
        Dim box As New TextBox With {
            .Location = New Point(x, y),
            .Size = New Size(width, 32),
            .Font = BodyFont,
            .BorderStyle = BorderStyle.FixedSingle
        }
        parent.Controls.Add(box)
        Return box
    End Function

    ' Flat modern button with hover effect.
    Public Shared Function MakeButton(parent As Control, text As String,
                                      x As Integer, y As Integer,
                                      width As Integer, height As Integer,
                                      backColor As Color) As Button
        Dim button As New Button With {
            .Text = text,
            .Location = New Point(x, y),
            .Size = New Size(width, height),
            .Font = ButtonFont,
            .ForeColor = Color.White,
            .BackColor = backColor,
            .FlatStyle = FlatStyle.Flat,
            .Cursor = Cursors.Hand
        }
        button.FlatAppearance.BorderSize = 0
        button.FlatAppearance.MouseOverBackColor = Color.FromArgb(
            Math.Min(255, backColor.R + 28),
            Math.Min(255, backColor.G + 28),
            Math.Min(255, backColor.B + 28))
        parent.Controls.Add(button)
        Return button
    End Function

    ' Sidebar navigation button (left aligned, navy theme).
    Public Shared Function SidebarButton(parent As Control, text As String,
                                         y As Integer, active As Boolean) As Button
        Dim button As New Button With {
            .Text = "   " & text,
            .Location = New Point(14, y),
            .Size = New Size(202, 48),
            .Font = New Font("Segoe UI", 10.5, FontStyle.Bold),
            .ForeColor = Color.White,
            .BackColor = If(active, SkyBlue, Navy),
            .FlatStyle = FlatStyle.Flat,
            .TextAlign = ContentAlignment.MiddleLeft,
            .Cursor = Cursors.Hand
        }
        button.FlatAppearance.BorderSize = 0
        button.FlatAppearance.MouseOverBackColor = SkyHover
        parent.Controls.Add(button)
        Return button
    End Function

End Class

' Panel with rounded corners and a soft border, used for cards.
Public Class RoundedPanel
    Inherits Panel

    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property FillColor As Color = Color.White
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property BorderColor As Color = Color.FromArgb(200, 212, 222)
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property CornerRadius As Integer = 14

    Public Sub New()
        DoubleBuffered = True
        BackColor = Color.Transparent
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
        Dim rect As New Rectangle(1, 1, Width - 3, Height - 3)
        Using path As GraphicsPath = RoundedPath(rect, CornerRadius)
            Using brush As New SolidBrush(FillColor)
                e.Graphics.FillPath(brush, path)
            End Using
            Using pen As New Pen(BorderColor, 1.2F)
                e.Graphics.DrawPath(pen, path)
            End Using
        End Using
        MyBase.OnPaint(e)
    End Sub

    Private Shared Function RoundedPath(rect As Rectangle, radius As Integer) As GraphicsPath
        Dim path As New GraphicsPath()
        Dim d As Integer = radius * 2
        path.AddArc(rect.X, rect.Y, d, d, 180, 90)
        path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90)
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90)
        path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90)
        path.CloseFigure()
        Return path
    End Function

End Class
