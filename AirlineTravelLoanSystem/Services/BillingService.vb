' All the airline ticket billing rules from Question 8, Part B.
' Keeping the calculation here (instead of inside the form) makes it
' easy to test and easy to explain.
Public Module BillingService

    ' Ticket prices per passenger.
    Public Const EconomyPrice As Decimal = 500D
    Public Const BusinessPrice As Decimal = 900D
    Public Const FirstClassPrice As Decimal = 1500D

    ' Optional additional services, charged per passenger.
    Public Const ExtraBaggagePrice As Decimal = 100D
    Public Const InFlightMealPrice As Decimal = 80D
    Public Const PriorityBoardingPrice As Decimal = 120D

    Public Const VatRate As Decimal = 0.15D          ' 15% VAT
    Public Const PremiumThreshold As Decimal = 10000D ' above this = premium

    ' Returns the ticket price for the selected travel class.
    Public Function TicketPriceFor(travelClass As String) As Decimal
        Select Case travelClass
            Case "Business Class"
                Return BusinessPrice
            Case "First Class"
                Return FirstClassPrice
            Case Else
                Return EconomyPrice
        End Select
    End Function

    ' Calculates a complete bill and returns it as a BillingTransaction.
    Public Function CalculateBill(passengerName As String, travelClass As String,
                                  numberOfPassengers As Integer,
                                  extraBaggage As Boolean, inFlightMeal As Boolean,
                                  priorityBoarding As Boolean) As BillingTransaction
        Dim bill As New BillingTransaction()
        bill.PassengerName = passengerName
        bill.TravelClass = travelClass
        bill.TicketPrice = TicketPriceFor(travelClass)
        bill.NumberOfPassengers = numberOfPassengers

        ' Add up the optional services selected for one passenger.
        Dim servicesPerPassenger As Decimal = 0D
        If extraBaggage Then
            servicesPerPassenger += ExtraBaggagePrice
            bill.SelectedServices.Add("Extra Baggage")
        End If
        If inFlightMeal Then
            servicesPerPassenger += InFlightMealPrice
            bill.SelectedServices.Add("In-flight Meal")
        End If
        If priorityBoarding Then
            servicesPerPassenger += PriorityBoardingPrice
            bill.SelectedServices.Add("Priority Boarding")
        End If
        bill.ServicesPerPassenger = servicesPerPassenger

        ' Business logic exactly as stated in the assignment.
        bill.TicketCharges = bill.TicketPrice * numberOfPassengers
        bill.ServiceCharges = servicesPerPassenger * numberOfPassengers
        bill.Subtotal = bill.TicketCharges + bill.ServiceCharges
        bill.VatAmount = bill.Subtotal * VatRate
        bill.FinalBill = bill.Subtotal + bill.VatAmount
        bill.IsPremium = bill.FinalBill > PremiumThreshold

        Return bill
    End Function

End Module
