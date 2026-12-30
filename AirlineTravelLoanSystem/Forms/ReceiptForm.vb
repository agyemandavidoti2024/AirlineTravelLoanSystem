' =====================================================================
' ReceiptForm - previews the billing receipt and can print it
' (paper or PDF through the Windows print dialog) or save it as text.
' =====================================================================

Imports System
Imports System.Drawing
Imports System.Drawing.Printing
Imports System.IO
Imports System.Windows.Forms

Public Class ReceiptForm
    Inherits Form

    Private ReadOnly _transaction As BillingTransaction

    Public Sub New(transaction As BillingTransaction)
        _transaction = transaction
        ThemeManager.StyleForm(Me, "Billing Receipt " & transaction.ReceiptNumber,
                               520, 640, "bg_billing")
        ThemeManager.AddHeader(Me, "Billing Receipt",
                               "Preview, print or save this receipt")

        Dim card As RoundedPanel = ThemeManager.Card(Me, 32, 132, 456, 400)
        Dim txtReceipt As New TextBox With {
            .Location = New Point(20, 18),
            .Size = New Size(416, 364),
            .Multiline = True,
            .ReadOnly = True,
            .ScrollBars = ScrollBars.Vertical,
            .Font = New Font("Consolas", 10),
            .Text = ReceiptPrinter.BuildReceiptText(transaction)
        }
        card.Controls.Add(txtReceipt)

        Dim btnPrint As Button = ThemeManager.MakeButton(
            Me, "Print Receipt", 32, 556, 140, 48, ThemeManager.SkyBlue)
        AddHandler btnPrint.Click, AddressOf PrintClicked

        Dim btnPreview As Button = ThemeManager.MakeButton(
            Me, "Print Preview", 188, 556, 140, 48, ThemeManager.Teal)
        AddHandler btnPreview.Click, AddressOf PreviewClicked

        Dim btnSave As Button = ThemeManager.MakeButton(
            Me, "Save Receipt", 344, 556, 144, 48, ThemeManager.GreyText)
        AddHandler btnSave.Click, AddressOf SaveClicked
    End Sub

    Private Sub PrintClicked(sender As Object, e As EventArgs)
        Using document As PrintDocument = ReceiptPrinter.CreatePrintDocument(_transaction)
            Using dialog As New PrintDialog With {.Document = document}
                If dialog.ShowDialog() = DialogResult.OK Then
                    document.Print()
                End If
            End Using
        End Using
    End Sub

    Private Sub PreviewClicked(sender As Object, e As EventArgs)
        Using document As PrintDocument = ReceiptPrinter.CreatePrintDocument(_transaction)
            Using preview As New PrintPreviewDialog With {
                .Document = document,
                .Width = 800,
                .Height = 600
            }
                preview.ShowDialog()
            End Using
        End Using
    End Sub

    Private Sub SaveClicked(sender As Object, e As EventArgs)
        Using dialog As New SaveFileDialog With {
            .Title = "Save Receipt",
            .Filter = "Text file (*.txt)|*.txt",
            .FileName = "Receipt-" & _transaction.ReceiptNumber & ".txt"
        }
            If dialog.ShowDialog() = DialogResult.OK Then
                File.WriteAllText(dialog.FileName,
                                  ReceiptPrinter.BuildReceiptText(_transaction))
                MessageBox.Show("Receipt saved successfully.", "Saved",
                                MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        End Using
    End Sub

End Class
