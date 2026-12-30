' =====================================================================
' BillingService - all airline ticket billing business rules from
' Question 8, kept separate from the user interface so the form only
' collects input and displays results.
' =====================================================================

Imports System.Collections.Generic

Public Class BillingService

    ' Ticket prices per passenger (Question 8).
    Public Const EconomyPrice As Decimal = 500D
    Public Const BusinessPrice As Decimal = 900D
    Public Const FirstClassPrice As Decimal = 1500D

    ' Additional service charges per passenger (Question 8).
    Public Const ExtraBaggageCharge As Decimal = 100D
    Public Const InFlightMealCharge As Decimal = 80D
    Public Const PriorityBoardingCharge As Decimal = 120D

    Public Const VatRate As Decimal = 0.15D          ' 15% VAT
    Public Const PremiumLimit As Decimal = 10000D    ' Premium above GH₵10,000

    ' Returns the ticket price for a travel class name.
    Public Shared Function GetTicketPrice(travelClass As String) As Decimal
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
    Public Shared Function CalculateBill(passengerName As String,
                                         travelClass As String,
                                         numberOfPassengers As Integer,
                                         extraBaggage As Boolean,
                                         inFlightMeal As Boolean,
                                         priorityBoarding As Boolean) As BillingTransaction
        Dim ticketPrice As Decimal = GetTicketPrice(travelClass)

        ' Additional services are charged per passenger.
        Dim servicePerPassenger As Decimal = 0D
        Dim services As New List(Of String)
        If extraBaggage Then
            servicePerPassenger += ExtraBaggageCharge
            services.Add("Extra Baggage")
        End If
        If inFlightMeal Then
            servicePerPassenger += InFlightMealCharge
            services.Add("In-flight Meal")
        End If
        If priorityBoarding Then
            servicePerPassenger += PriorityBoardingCharge
            services.Add("Priority Boarding")
        End If

        Dim ticketCharges As Decimal = ticketPrice * numberOfPassengers
        Dim serviceCharges As Decimal = servicePerPassenger * numberOfPassengers
        Dim subtotal As Decimal = ticketCharges + serviceCharges
        Dim vat As Decimal = subtotal * VatRate
        Dim finalBill As Decimal = subtotal + vat

        Return New BillingTransaction With {
            .PassengerName = passengerName,
            .TravelClass = travelClass,
            .TicketPrice = ticketPrice,
            .NumberOfPassengers = numberOfPassengers,
            .SelectedServices = services,
            .TicketCharges = ticketCharges,
            .AdditionalServiceCharges = serviceCharges,
            .Subtotal = subtotal,
            .Vat = vat,
            .FinalBill = finalBill,
            .IsPremium = finalBill > PremiumLimit
        }
    End Function

End Class
