' Holds the details and results of one airline ticket bill.
' The Billing form fills this in through BillingService, and the
' receipt is printed from these same values.
Public Class BillingTransaction

    Public Property PassengerName As String = ""
    Public Property TravelClass As String = ""
    Public Property TicketPrice As Decimal
    Public Property NumberOfPassengers As Integer

    ' Names of the optional services the passenger selected.
    Public Property SelectedServices As New List(Of String)

    ' Total cost of the selected services for ONE passenger.
    Public Property ServicesPerPassenger As Decimal

    Public Property TicketCharges As Decimal
    Public Property ServiceCharges As Decimal
    Public Property Subtotal As Decimal
    Public Property VatAmount As Decimal
    Public Property FinalBill As Decimal

    ' True when the final bill is more than GH₵10,000.
    Public Property IsPremium As Boolean

    Public Property TransactionDate As DateTime = DateTime.Now

End Class
