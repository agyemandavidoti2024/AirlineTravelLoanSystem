Imports System.Drawing
Imports System.Drawing.Printing
Imports System.IO
Imports System.Windows.Forms

' Shows the receipt for a calculated bill, with options to
' preview/print it or save it as a text file.
Partial Public Class ReceiptForm
    Inherits Form

    Private ReadOnly currentBill As BillingTransaction
    Private txtReceipt As TextBox

    ' Parameterless constructor so the form also opens cleanly
    ' in the Visual Studio designer.
    Public Sub New()
        Me.New(Nothing)
    End Sub

    Public Sub New(bill As BillingTransaction)
        currentBill = bill
        InitializeComponent()
        ThemeManager.PrepareForm(Me, "Billing Receipt", 680, 780)
        BuildLayout()
    End Sub

    Private Sub BuildLayout()
        Me.Controls.Add(ThemeManager.MakeHeader(680, "🧾  Billing Receipt",
                                                "Preview, print or save this receipt"))

        txtReceipt = New TextBox()
        txtReceipt.Location = New Point(36, 112)
        txtReceipt.Size = New Size(608, 552)
        txtReceipt.Multiline = True
        txtReceipt.ReadOnly = True
        txtReceipt.ScrollBars = ScrollBars.Vertical
        txtReceipt.Font = New Font("Consolas", 11.0F)
        txtReceipt.BackColor = Color.White
        txtReceipt.BorderStyle = BorderStyle.FixedSingle
        If currentBill IsNot Nothing Then
            txtReceipt.Text = ReceiptPrinter.BuildReceiptText(currentBill)
        End If
        Me.Controls.Add(txtReceipt)

        Dim btnPrint As Button = ThemeManager.MakeButton("Print Preview", 36, 688, 190, 48, True)
        Dim btnSave As Button = ThemeManager.MakeButton("Save Receipt", 242, 688, 190, 48, False)
        Dim btnClose As Button = ThemeManager.MakeButton("Close", 448, 688, 196, 48, False)
        AddHandler btnPrint.Click, AddressOf PrintClicked
        AddHandler btnSave.Click, AddressOf SaveClicked
        AddHandler btnClose.Click, Sub(sender As Object, e As EventArgs) Me.Close()
        Me.Controls.Add(btnPrint)
        Me.Controls.Add(btnSave)
        Me.Controls.Add(btnClose)
    End Sub

    Private Sub PrintClicked(sender As Object, e As EventArgs)
        If currentBill Is Nothing Then Return
        Using document As PrintDocument = ReceiptPrinter.CreatePrintDocument(txtReceipt.Text)
            Using preview As New PrintPreviewDialog()
                preview.Document = document
                preview.Width = 900
                preview.Height = 700
                preview.ShowDialog(Me)
            End Using
        End Using
    End Sub

    Private Sub SaveClicked(sender As Object, e As EventArgs)
        If currentBill Is Nothing Then Return
        Using dialog As New SaveFileDialog()
            dialog.Title = "Save Receipt"
            dialog.Filter = "Text File (*.txt)|*.txt"
            dialog.FileName = "Receipt_" & currentBill.PassengerName.Replace(" ", "_") & ".txt"
            If dialog.ShowDialog(Me) = DialogResult.OK Then
                File.WriteAllText(dialog.FileName, txtReceipt.Text)
                MessageBox.Show("Receipt saved successfully.", "Save Receipt",
                                MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        End Using
    End Sub

End Class
