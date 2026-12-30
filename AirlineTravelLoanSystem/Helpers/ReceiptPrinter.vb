' =====================================================================
' ReceiptPrinter - builds the airline billing receipt text and
' prints it with the built-in .NET printing classes, so no extra
' library is needed. Users can print to paper or to PDF through
' the standard Windows print dialog.
' =====================================================================

Imports System
Imports System.Drawing
Imports System.Drawing.Printing
Imports System.Text

Public Class ReceiptPrinter

    ' Builds the full receipt as formatted plain text.
    Public Shared Function BuildReceiptText(transaction As BillingTransaction) As String
        Dim sb As New StringBuilder()
        sb.AppendLine("========================================")
        sb.AppendLine("   AIRLINE TRAVEL LOAN SYSTEM")
        sb.AppendLine("   Airline Ticket Billing Receipt")
        sb.AppendLine("========================================")
        sb.AppendLine("Receipt No : " & transaction.ReceiptNumber)
        sb.AppendLine("Date       : " & transaction.TransactionDate.ToString("dd MMM yyyy  HH:mm"))
        sb.AppendLine("----------------------------------------")
        sb.AppendLine("Passenger  : " & transaction.PassengerName)
        sb.AppendLine("Travel Class: " & transaction.TravelClass)
        sb.AppendLine("Passengers : " & transaction.NumberOfPassengers.ToString())
        Dim services As String = If(transaction.SelectedServices.Count = 0,
                                    "None",
                                    String.Join(", ", transaction.SelectedServices))
        sb.AppendLine("Services   : " & services)
        sb.AppendLine("----------------------------------------")
        sb.AppendLine("Ticket Charges      : " & ThemeManager.Money(transaction.TicketCharges))
        sb.AppendLine("Additional Services : " & ThemeManager.Money(transaction.AdditionalServiceCharges))
        sb.AppendLine("Subtotal            : " & ThemeManager.Money(transaction.Subtotal))
        sb.AppendLine("VAT (15%)           : " & ThemeManager.Money(transaction.Vat))
        sb.AppendLine("----------------------------------------")
        sb.AppendLine("FINAL BILL          : " & ThemeManager.Money(transaction.FinalBill))
        sb.AppendLine("Category            : " & transaction.Classification)
        sb.AppendLine("========================================")
        sb.AppendLine("   Thank you for flying with us!")
        sb.AppendLine("   Agyeman David Oti - UEB3219224")
        sb.AppendLine("========================================")
        Return sb.ToString()
    End Function

    ' Creates a printable document containing the receipt.
    Public Shared Function CreatePrintDocument(transaction As BillingTransaction) As PrintDocument
        Dim document As New PrintDocument()
        document.DocumentName = "Receipt " & transaction.ReceiptNumber
        Dim receiptText As String = BuildReceiptText(transaction)

        AddHandler document.PrintPage,
            Sub(sender As Object, e As PrintPageEventArgs)
                Using font As New Font("Consolas", 12)
                    e.Graphics.DrawString(receiptText, font, Brushes.Black,
                                          e.MarginBounds.Left, e.MarginBounds.Top)
                End Using
                e.HasMorePages = False
            End Sub

        Return document
    End Function

End Class
