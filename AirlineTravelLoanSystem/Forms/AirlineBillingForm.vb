' =====================================================================
' AirlineBillingForm - Part B of Question 8.
' Collects passenger details, asks BillingService to calculate the
' bill, displays the summary and can generate a printable receipt.
' =====================================================================

Imports System
Imports System.Drawing
Imports System.Windows.Forms

Public Class AirlineBillingForm
    Inherits Form

    Private txtPassengerName As TextBox
    Private rdoEconomy As RadioButton
    Private rdoBusiness As RadioButton
    Private rdoFirstClass As RadioButton
    Private txtPassengers As TextBox
    Private chkExtraBaggage As CheckBox
    Private chkInFlightMeal As CheckBox
    Private chkPriorityBoarding As CheckBox

    Private lblPassengerSummary As Label
    Private lblTicketCharges As Label
    Private lblServiceCharges As Label
    Private lblSubtotal As Label
    Private lblVat As Label
    Private lblFinalBill As Label
    Private lblClassification As Label
    Private btnReceipt As Button

    Private _lastTransaction As BillingTransaction

    Public Sub New()
        ThemeManager.StyleForm(Me, "Airline Ticket Billing", 1040, 660, "bg_billing")
        ThemeManager.AddHeader(Me, "Airline Ticket Billing",
                               "Passenger details, travel class and additional services")
        BuildInputCard()
        BuildSummaryCard()
        BuildButtons()
        txtPassengerName.Focus()
    End Sub

    Private Sub BuildInputCard()
        Dim card As RoundedPanel = ThemeManager.Card(Me, 32, 132, 470, 420)
        ThemeManager.MakeLabel(card, "Passenger Details", 28, 22, True, 13)

        ThemeManager.MakeLabel(card, "Passenger Name", 28, 62, True, 10.5)
        txtPassengerName = ThemeManager.MakeTextBox(card, 28, 88, 414)

        ThemeManager.MakeLabel(card, "Travel Class", 28, 136, True, 10.5)
        rdoEconomy = MakeRadio(card, "Economy Class - GH₵500 per passenger", 28, 164, True)
        rdoBusiness = MakeRadio(card, "Business Class - GH₵900 per passenger", 28, 194, False)
        rdoFirstClass = MakeRadio(card, "First Class - GH₵1,500 per passenger", 28, 224, False)

        ThemeManager.MakeLabel(card, "Number of Passengers", 28, 264, True, 10.5)
        txtPassengers = ThemeManager.MakeTextBox(card, 28, 290, 414)

        ThemeManager.MakeLabel(card, "Additional Services (charged per passenger)",
                               28, 336, True, 10.5)
        chkExtraBaggage = MakeCheck(card, "Extra Baggage - GH₵100", 28, 362)
        chkInFlightMeal = MakeCheck(card, "In-flight Meal - GH₵80", 28, 388)
        ' Third check box sits beside the first to save vertical space.
        chkPriorityBoarding = MakeCheck(card, "Priority Boarding - GH₵120", 240, 362)
    End Sub

    Private Function MakeRadio(parent As Control, text As String,
                               x As Integer, y As Integer, checked As Boolean) As RadioButton
        Dim radio As New RadioButton With {
            .Text = text,
            .Location = New Point(x, y),
            .AutoSize = True,
            .Checked = checked,
            .Font = ThemeManager.BodyFont,
            .ForeColor = ThemeManager.Navy,
            .BackColor = Color.Transparent
        }
        parent.Controls.Add(radio)
        Return radio
    End Function

    Private Function MakeCheck(parent As Control, text As String,
                               x As Integer, y As Integer) As CheckBox
        Dim check As New CheckBox With {
            .Text = text,
            .Location = New Point(x, y),
            .AutoSize = True,
            .Font = ThemeManager.BodyFont,
            .ForeColor = ThemeManager.Navy,
            .BackColor = Color.Transparent
        }
        parent.Controls.Add(check)
        Return check
    End Function

    Private Sub BuildSummaryCard()
        Dim card As RoundedPanel = ThemeManager.Card(
            Me, 530, 132, 478, 420, ThemeManager.SummaryBackground)
        ThemeManager.MakeLabel(card, "Bill Summary", 28, 22, True, 13)
        lblPassengerSummary = ThemeManager.MakeLabel(card, "", 28, 56, False, 10,
                                                     ThemeManager.GreyText)

        lblTicketCharges = SummaryRow(card, "Ticket Charges:", 104)
        lblServiceCharges = SummaryRow(card, "Additional Services:", 148)
        lblSubtotal = SummaryRow(card, "Subtotal:", 192)
        lblVat = SummaryRow(card, "VAT (15%):", 236)

        ThemeManager.MakeLabel(card, "Final Bill:", 28, 292, True, 13)
        lblFinalBill = ThemeManager.MakeLabel(card, "GH₵0.00", 300, 288, True, 16,
                                              ThemeManager.Orange)
        lblClassification = ThemeManager.MakeLabel(card, "", 28, 348, True, 12,
                                                   ThemeManager.Green)
    End Sub

    ' One label/value row in the summary; returns the value label.
    Private Function SummaryRow(parent As Control, caption As String, y As Integer) As Label
        ThemeManager.MakeLabel(parent, caption, 28, y, False, 11)
        Return ThemeManager.MakeLabel(parent, "GH₵0.00", 320, y, True, 11)
    End Function

    Private Sub BuildButtons()
        Dim btnCalculate As Button = ThemeManager.MakeButton(
            Me, "Calculate Bill", 32, 576, 220, 50, ThemeManager.SkyBlue)
        AddHandler btnCalculate.Click, AddressOf CalculateClicked
        AcceptButton = btnCalculate

        btnReceipt = ThemeManager.MakeButton(
            Me, "Generate Receipt", 272, 576, 220, 50, ThemeManager.Teal)
        btnReceipt.Enabled = False
        AddHandler btnReceipt.Click, AddressOf ReceiptClicked

        Dim btnClear As Button = ThemeManager.MakeButton(
            Me, "Clear Form", 512, 576, 220, 50, ThemeManager.GreyText)
        AddHandler btnClear.Click, AddressOf ClearClicked

        Dim btnBack As Button = ThemeManager.MakeButton(
            Me, "Back to Dashboard", 752, 576, 256, 50, ThemeManager.Navy)
        AddHandler btnBack.Click, Sub() Close()
        CancelButton = btnBack
    End Sub

    Private Function SelectedTravelClass() As String
        If rdoBusiness.Checked Then Return "Business Class"
        If rdoFirstClass.Checked Then Return "First Class"
        Return "Economy Class"
    End Function

    Private Sub CalculateClicked(sender As Object, e As EventArgs)
        ' Validation first: friendly messages, never a crash.
        If ValidationService.IsBlank(txtPassengerName.Text) Then
            ValidationService.ShowWarning("Please enter the passenger name.")
            txtPassengerName.Focus()
            Return
        End If

        Dim passengers As Integer
        If Not ValidationService.TryPositiveWholeNumber(txtPassengers.Text, passengers) Then
            ValidationService.ShowWarning(
                "Number of passengers must be a positive whole number.")
            txtPassengers.Focus()
            Return
        End If

        Try
            _lastTransaction = BillingService.CalculateBill(
                txtPassengerName.Text.Trim(), SelectedTravelClass(), passengers,
                chkExtraBaggage.Checked, chkInFlightMeal.Checked,
                chkPriorityBoarding.Checked)
            _lastTransaction.ReceiptNumber = SessionData.NextReceiptNumber()
            SessionData.RecordBill(_lastTransaction)
            DisplayBill(_lastTransaction)
            btnReceipt.Enabled = True
        Catch ex As Exception
            ValidationService.ShowWarning("The bill could not be calculated: " & ex.Message)
        End Try
    End Sub

    Private Sub DisplayBill(transaction As BillingTransaction)
        lblPassengerSummary.Text =
            transaction.PassengerName & "  |  " & transaction.TravelClass &
            "  |  Passengers: " & transaction.NumberOfPassengers.ToString()
        lblTicketCharges.Text = ThemeManager.Money(transaction.TicketCharges)
        lblServiceCharges.Text = ThemeManager.Money(transaction.AdditionalServiceCharges)
        lblSubtotal.Text = ThemeManager.Money(transaction.Subtotal)
        lblVat.Text = ThemeManager.Money(transaction.Vat)
        lblFinalBill.Text = ThemeManager.Money(transaction.FinalBill)
        lblClassification.Text = transaction.Classification
        lblClassification.ForeColor =
            If(transaction.IsPremium, ThemeManager.Green, ThemeManager.GreyText)
    End Sub

    Private Sub ReceiptClicked(sender As Object, e As EventArgs)
        If _lastTransaction Is Nothing Then
            ValidationService.ShowWarning("Calculate a bill first, then generate the receipt.")
            Return
        End If
        Using receipt As New ReceiptForm(_lastTransaction)
            receipt.ShowDialog()
        End Using
    End Sub

    Private Sub ClearClicked(sender As Object, e As EventArgs)
        txtPassengerName.Clear()
        txtPassengers.Clear()
        rdoEconomy.Checked = True
        chkExtraBaggage.Checked = False
        chkInFlightMeal.Checked = False
        chkPriorityBoarding.Checked = False
        _lastTransaction = Nothing
        btnReceipt.Enabled = False
        lblPassengerSummary.Text = ""
        lblTicketCharges.Text = "GH₵0.00"
        lblServiceCharges.Text = "GH₵0.00"
        lblSubtotal.Text = "GH₵0.00"
        lblVat.Text = "GH₵0.00"
        lblFinalBill.Text = "GH₵0.00"
        lblClassification.Text = ""
        txtPassengerName.Focus()
    End Sub

End Class
