Imports System.Drawing
Imports System.Drawing.Printing
Imports System.Text

' Builds the text of a billing receipt and sends it to the printer.
' The receipt uses the exact values stored in the BillingTransaction,
' so it always matches what was shown on the Billing form.
Public Module ReceiptPrinter

    Public Function BuildReceiptText(bill As BillingTransaction) As String
        Dim text As New StringBuilder()
        text.AppendLine("========================================")
        text.AppendLine("      AIRLINE TICKET BILLING RECEIPT")
        text.AppendLine("   Airline Travel Loan System")
        text.AppendLine("========================================")
        text.AppendLine("Date:            " & bill.TransactionDate.ToString("dd MMM yyyy, hh:mm tt"))
        text.AppendLine("Passenger Name:  " & bill.PassengerName)
        text.AppendLine("Travel Class:    " & bill.TravelClass)
        text.AppendLine("Passengers:      " & bill.NumberOfPassengers.ToString())
        text.AppendLine("----------------------------------------")
        text.AppendLine("Ticket Price:    " & ThemeManager.Money(bill.TicketPrice) & " per passenger")
        text.AppendLine("Ticket Charges:  " & ThemeManager.Money(bill.TicketCharges))

        If bill.SelectedServices.Count > 0 Then
            text.AppendLine("Additional Services:")
            For Each serviceName As String In bill.SelectedServices
                text.AppendLine("   - " & serviceName)
            Next
        Else
            text.AppendLine("Additional Services: None")
        End If

        text.AppendLine("Service Charges: " & ThemeManager.Money(bill.ServiceCharges))
        text.AppendLine("----------------------------------------")
        text.AppendLine("Subtotal:        " & ThemeManager.Money(bill.Subtotal))
        text.AppendLine("VAT (15%):       " & ThemeManager.Money(bill.VatAmount))
        text.AppendLine("FINAL BILL:      " & ThemeManager.Money(bill.FinalBill))
        text.AppendLine("----------------------------------------")

        If bill.IsPremium Then
            text.AppendLine("Premium Airline Booking Category")
        End If

        text.AppendLine("Thank you for travelling with us.")
        text.AppendLine("========================================")
        Return text.ToString()
    End Function

    ' Prints the receipt text using the standard Windows print dialog flow.
    Public Function CreatePrintDocument(receiptText As String) As PrintDocument
        Dim document As New PrintDocument()
        document.DocumentName = "Airline Ticket Billing Receipt"
        AddHandler document.PrintPage,
            Sub(sender As Object, e As PrintPageEventArgs)
                Using printFont As New Font("Consolas", 11.0F)
                    e.Graphics.DrawString(receiptText, printFont, Brushes.Black, 60.0F, 60.0F)
                End Using
            End Sub
        Return document
    End Function

End Module
