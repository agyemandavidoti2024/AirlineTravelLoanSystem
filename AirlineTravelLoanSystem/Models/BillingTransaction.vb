' =====================================================================
' BillingTransaction - model holding one completed airline ticket bill.
' =====================================================================

Imports System
Imports System.Collections.Generic

Public Class BillingTransaction

    Public Property ReceiptNumber As String = ""
    Public Property PassengerName As String = ""
    Public Property TravelClass As String = ""
    Public Property TicketPrice As Decimal
    Public Property NumberOfPassengers As Integer
    Public Property SelectedServices As New List(Of String)
    Public Property TicketCharges As Decimal
    Public Property AdditionalServiceCharges As Decimal
    Public Property Subtotal As Decimal
    Public Property Vat As Decimal
    Public Property FinalBill As Decimal
    Public Property IsPremium As Boolean
    Public Property TransactionDate As DateTime = DateTime.Now

    ' Booking classification shown on the form and the receipt.
    Public ReadOnly Property Classification As String
        Get
            If IsPremium Then
                Return "Premium Airline Booking Category"
            End If
            Return "Standard Airline Booking Category"
        End Get
    End Property

End Class
