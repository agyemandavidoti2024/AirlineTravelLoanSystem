' =====================================================================
' INFT 365 - Programming with VB.Net
' Individual Assignment - Question 8
' Integrated Airline Ticket Billing and Travel Loan Management System
'
' Student      : Agyeman David Oti
' Index Number : UEB3219224
' Level        : 300
' =====================================================================

Imports System
Imports System.Drawing
Imports System.Windows.Forms

' PART B: AIRLINE TICKET BILLING MODULE
' Calculates a passenger's ticket bill from the travel class, the
' number of passengers and any additional services selected.
' VAT of 15% is added to the subtotal.
Public Class frmAirlineBilling

    ' Ticket prices per passenger.
    Private Const EconomyPrice As Decimal = 500D
    Private Const BusinessPrice As Decimal = 900D
    Private Const FirstClassPrice As Decimal = 1500D

    ' Additional service charges per passenger.
    Private Const ExtraBaggageCharge As Decimal = 100D
    Private Const InFlightMealCharge As Decimal = 80D
    Private Const PriorityBoardingCharge As Decimal = 120D

    ' VAT rate and the premium booking limit.
    Private Const VatRate As Decimal = 0.15D
    Private Const PremiumLimit As Decimal = 10000D

    Private Sub frmAirlineBilling_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtPassengerName.Focus()
    End Sub

    Private Sub btnCalculateBill_Click(sender As Object, e As EventArgs) Handles btnCalculateBill.Click
        ' 1. Validate the passenger name.
        Dim passengerName As String = txtPassengerName.Text.Trim()
        If passengerName = "" Then
            MessageBox.Show("Please enter the passenger name.", "Input Required",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtPassengerName.Focus()
            Return
        End If

        ' 2. Validate the number of passengers. It must be a whole
        '    number greater than zero.
        Dim numberOfPassengers As Integer
        If Not Integer.TryParse(txtPassengers.Text.Trim(), numberOfPassengers) _
                OrElse numberOfPassengers <= 0 Then
            MessageBox.Show("Please enter a valid number of passengers (1 or more).",
                            "Invalid Input", MessageBoxButtons.OK,
                            MessageBoxIcon.Warning)
            txtPassengers.Focus()
            txtPassengers.SelectAll()
            Return
        End If

        ' 3. Get the ticket price from the selected travel class.
        Dim ticketPrice As Decimal
        Dim travelClass As String
        If rdoEconomy.Checked Then
            ticketPrice = EconomyPrice
            travelClass = "Economy Class"
        ElseIf rdoBusiness.Checked Then
            ticketPrice = BusinessPrice
            travelClass = "Business Class"
        Else
            ticketPrice = FirstClassPrice
            travelClass = "First Class"
        End If

        ' 4. Add up the additional services the passenger selected.
        Dim servicePerPassenger As Decimal = 0D
        Dim selectedServices As String = ""
        If chkExtraBaggage.Checked Then
            servicePerPassenger += ExtraBaggageCharge
            selectedServices &= "Extra Baggage, "
        End If
        If chkInFlightMeal.Checked Then
            servicePerPassenger += InFlightMealCharge
            selectedServices &= "In-flight Meal, "
        End If
        If chkPriorityBoarding.Checked Then
            servicePerPassenger += PriorityBoardingCharge
            selectedServices &= "Priority Boarding, "
        End If
        If selectedServices = "" Then
            selectedServices = "None"
        Else
            ' Remove the trailing comma and space.
            selectedServices = selectedServices.TrimEnd(","c, " "c)
        End If

        ' 5. Apply the business logic from the question.
        Dim ticketCharges As Decimal = ticketPrice * numberOfPassengers
        Dim additionalCharges As Decimal = servicePerPassenger * numberOfPassengers
        Dim subtotal As Decimal = ticketCharges + additionalCharges
        Dim vat As Decimal = subtotal * VatRate
        Dim finalBill As Decimal = subtotal + vat

        ' 6. Display the results, formatted as Ghana cedi amounts.
        lblTicketCharges.Text = FormatMoney(ticketCharges)
        lblAdditionalCharges.Text = FormatMoney(additionalCharges)
        lblSubtotal.Text = FormatMoney(subtotal)
        lblVat.Text = FormatMoney(vat)
        lblFinalBill.Text = FormatMoney(finalBill)
        lblPassengerSummary.Text = "Passenger: " & passengerName &
                                   "  |  " & travelClass &
                                   "  |  Passengers: " & numberOfPassengers.ToString() &
                                   vbCrLf & "Services: " & selectedServices

        ' 7. A final bill above GH₵10,000 is a premium booking.
        If finalBill > PremiumLimit Then
            lblCategory.Text = "Premium Airline Booking Category"
        Else
            lblCategory.Text = ""
        End If
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ' Reset every input and result so a new bill can be calculated.
        txtPassengerName.Clear()
        txtPassengers.Clear()
        rdoEconomy.Checked = True
        chkExtraBaggage.Checked = False
        chkInFlightMeal.Checked = False
        chkPriorityBoarding.Checked = False
        lblTicketCharges.Text = FormatMoney(0D)
        lblAdditionalCharges.Text = FormatMoney(0D)
        lblSubtotal.Text = FormatMoney(0D)
        lblVat.Text = FormatMoney(0D)
        lblFinalBill.Text = FormatMoney(0D)
        lblPassengerSummary.Text = ""
        lblCategory.Text = ""
        txtPassengerName.Focus()
    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        ' Close this form and return to the Dashboard.
        Me.Close()
    End Sub

    ' Formats a Decimal value as a Ghana cedi amount, e.g. GH₵1,564.00.
    Private Function FormatMoney(amount As Decimal) As String
        Return amount.ToString("GH₵#,##0.00")
    End Function

End Class
