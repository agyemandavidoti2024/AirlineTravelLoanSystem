Imports System.Drawing
Imports System.Windows.Forms

' Part B: Airline Ticket Billing Module.
' Collects the passenger details, then asks BillingService to do
' the calculation and displays the full breakdown.
Partial Public Class AirlineBillingForm
    Inherits Form

    Private txtPassengerName As TextBox
    Private txtPassengers As TextBox
    Private rdoEconomy As RadioButton
    Private rdoBusiness As RadioButton
    Private rdoFirstClass As RadioButton
    Private chkExtraBaggage As CheckBox
    Private chkInFlightMeal As CheckBox
    Private chkPriorityBoarding As CheckBox

    Private lblTicketCharges As Label
    Private lblServiceCharges As Label
    Private lblSubtotal As Label
    Private lblVat As Label
    Private lblFinalBill As Label
    Private lblPremium As Label
    Private lblMessage As Label
    Private btnReceipt As Button

    ' The most recent bill, kept so the receipt uses the same values.
    Private currentBill As BillingTransaction

    Public Sub New()
        InitializeComponent()
        ThemeManager.PrepareForm(Me, "Airline Ticket Billing", 1120, 740)
        BuildLayout()
    End Sub

    Private Sub BuildLayout()
        Me.Controls.Add(ThemeManager.MakeHeader(1120, "🎫  Airline Ticket Billing",
                                                "Economy GH₵500  •  Business GH₵900  •  First Class GH₵1,500 per passenger  •  VAT 15%"))

        ' ---- Input card (left) ----
        Dim inputCard As Panel = ThemeManager.MakeCard(36, 112, 524, 592)
        inputCard.Controls.Add(ThemeManager.MakeLabel("Passenger details", ThemeManager.HeadingFont(),
                                                      ThemeManager.Navy, 32, 24, 400, 28))

        inputCard.Controls.Add(ThemeManager.MakeLabel("Passenger Name", ThemeManager.BoldFont(),
                                                      ThemeManager.TextDark, 32, 68, 300, 24))
        txtPassengerName = ThemeManager.MakeTextBox(32, 96, 460)
        inputCard.Controls.Add(txtPassengerName)

        inputCard.Controls.Add(ThemeManager.MakeLabel("Travel Class", ThemeManager.BoldFont(),
                                                      ThemeManager.TextDark, 32, 146, 300, 24))
        rdoEconomy = MakeRadio("Economy Class - GH₵500 per passenger", 32, 178, True)
        rdoBusiness = MakeRadio("Business Class - GH₵900 per passenger", 32, 210, False)
        rdoFirstClass = MakeRadio("First Class - GH₵1,500 per passenger", 32, 242, False)
        inputCard.Controls.Add(rdoEconomy)
        inputCard.Controls.Add(rdoBusiness)
        inputCard.Controls.Add(rdoFirstClass)

        inputCard.Controls.Add(ThemeManager.MakeLabel("Number of Passengers", ThemeManager.BoldFont(),
                                                      ThemeManager.TextDark, 32, 292, 300, 24))
        txtPassengers = ThemeManager.MakeTextBox(32, 320, 460)
        inputCard.Controls.Add(txtPassengers)

        inputCard.Controls.Add(ThemeManager.MakeLabel("Additional Services (per passenger)",
                                                      ThemeManager.BoldFont(), ThemeManager.TextDark,
                                                      32, 370, 400, 24))
        chkExtraBaggage = MakeCheckBox("Extra Baggage - GH₵100", 32, 402)
        chkInFlightMeal = MakeCheckBox("In-flight Meal - GH₵80", 32, 434)
        chkPriorityBoarding = MakeCheckBox("Priority Boarding - GH₵120", 32, 466)
        inputCard.Controls.Add(chkExtraBaggage)
        inputCard.Controls.Add(chkInFlightMeal)
        inputCard.Controls.Add(chkPriorityBoarding)

        Dim btnCalculate As Button = ThemeManager.MakeButton("Calculate Bill", 32, 514, 222, 48, True)
        Dim btnClear As Button = ThemeManager.MakeButton("Clear", 270, 514, 222, 48, False)
        AddHandler btnCalculate.Click, AddressOf CalculateClicked
        AddHandler btnClear.Click, AddressOf ClearClicked
        inputCard.Controls.Add(btnCalculate)
        inputCard.Controls.Add(btnClear)
        Me.Controls.Add(inputCard)
        Me.AcceptButton = btnCalculate

        ' ---- Summary card (right) ----
        Dim summaryCard As Panel = ThemeManager.MakeCard(584, 112, 500, 592)
        summaryCard.Controls.Add(ThemeManager.MakeLabel("Bill summary", ThemeManager.HeadingFont(),
                                                        ThemeManager.Navy, 32, 24, 400, 28))

        lblTicketCharges = AddSummaryRow(summaryCard, "Ticket Charges", 76)
        lblServiceCharges = AddSummaryRow(summaryCard, "Additional Service Charges", 122)
        lblSubtotal = AddSummaryRow(summaryCard, "Subtotal", 168)
        lblVat = AddSummaryRow(summaryCard, "VAT (15%)", 214)

        ' Final bill band.
        Dim finalBand As New Panel()
        finalBand.Location = New Point(32, 268)
        finalBand.Size = New Size(436, 74)
        finalBand.BackColor = ThemeManager.Navy
        finalBand.Controls.Add(ThemeManager.MakeLabel("FINAL BILL",
                                                      New Font("Segoe UI", 10.0F, FontStyle.Bold),
                                                      Color.FromArgb(170, 193, 216), 22, 10, 200, 22))
        lblFinalBill = ThemeManager.MakeLabel("GH₵0.00",
                                              New Font("Segoe UI", 20.0F, FontStyle.Bold),
                                              Color.White, 22, 32, 390, 36)
        finalBand.Controls.Add(lblFinalBill)
        summaryCard.Controls.Add(finalBand)

        lblPremium = ThemeManager.MakeLabel("", New Font("Segoe UI", 12.0F, FontStyle.Bold),
                                            ThemeManager.Highlight, 32, 356, 436, 30)
        summaryCard.Controls.Add(lblPremium)

        lblMessage = ThemeManager.MakeLabel("", ThemeManager.BoldFont(),
                                            ThemeManager.ErrorRed, 32, 392, 436, 52)
        summaryCard.Controls.Add(lblMessage)

        btnReceipt = ThemeManager.MakeButton("View Receipt", 32, 456, 436, 48, False)
        btnReceipt.Enabled = False   ' enabled after a successful calculation
        AddHandler btnReceipt.Click, AddressOf ReceiptClicked
        summaryCard.Controls.Add(btnReceipt)

        Dim btnBack As Button = ThemeManager.MakeButton("Back to Dashboard", 32, 514, 436, 48, False)
        AddHandler btnBack.Click, Sub(sender As Object, e As EventArgs) Me.Close()
        summaryCard.Controls.Add(btnBack)
        Me.Controls.Add(summaryCard)

        txtPassengerName.Focus()
    End Sub

    Private Function MakeRadio(text As String, x As Integer, y As Integer, isChecked As Boolean) As RadioButton
        Dim radio As New RadioButton()
        radio.Text = text
        radio.Font = ThemeManager.BodyFont()
        radio.ForeColor = ThemeManager.TextDark
        radio.Location = New Point(x, y)
        radio.Size = New Size(440, 26)
        radio.Checked = isChecked
        Return radio
    End Function

    Private Function MakeCheckBox(text As String, x As Integer, y As Integer) As CheckBox
        Dim checkBox As New CheckBox()
        checkBox.Text = text
        checkBox.Font = ThemeManager.BodyFont()
        checkBox.ForeColor = ThemeManager.TextDark
        checkBox.Location = New Point(x, y)
        checkBox.Size = New Size(440, 26)
        Return checkBox
    End Function

    Private Function AddSummaryRow(card As Panel, caption As String, y As Integer) As Label
        card.Controls.Add(ThemeManager.MakeLabel(caption, ThemeManager.BodyFont(),
                                                 ThemeManager.TextMuted, 32, y, 280, 26))
        Dim valueLabel As Label = ThemeManager.MakeLabel("GH₵0.00", ThemeManager.BoldFont(),
                                                         ThemeManager.TextDark, 312, y, 156, 26)
        valueLabel.TextAlign = ContentAlignment.TopRight
        card.Controls.Add(valueLabel)
        Return valueLabel
    End Function

    Private Function SelectedTravelClass() As String
        If rdoBusiness.Checked Then Return "Business Class"
        If rdoFirstClass.Checked Then Return "First Class"
        Return "Economy Class"
    End Function

    Private Sub CalculateClicked(sender As Object, e As EventArgs)
        ' Validate the inputs first so bad data never reaches the calculation.
        If ValidationService.IsBlank(txtPassengerName.Text) Then
            ShowMessage("Please enter the passenger name.")
            txtPassengerName.Focus()
            Return
        End If

        Dim passengers As Integer
        If Not ValidationService.TryReadWholeNumber(txtPassengers.Text, 1, 1000, passengers) Then
            ShowMessage("Number of passengers must be a whole number of 1 or more.")
            txtPassengers.Focus()
            txtPassengers.SelectAll()
            Return
        End If

        currentBill = BillingService.CalculateBill(
            txtPassengerName.Text.Trim(), SelectedTravelClass(), passengers,
            chkExtraBaggage.Checked, chkInFlightMeal.Checked, chkPriorityBoarding.Checked)

        lblTicketCharges.Text = ThemeManager.Money(currentBill.TicketCharges)
        lblServiceCharges.Text = ThemeManager.Money(currentBill.ServiceCharges)
        lblSubtotal.Text = ThemeManager.Money(currentBill.Subtotal)
        lblVat.Text = ThemeManager.Money(currentBill.VatAmount)
        lblFinalBill.Text = ThemeManager.Money(currentBill.FinalBill)
        lblPremium.Text = If(currentBill.IsPremium, "★ Premium Airline Booking Category", "")
        lblMessage.Text = ""
        btnReceipt.Enabled = True

        SessionData.RecordBill(currentBill)
    End Sub

    Private Sub ShowMessage(message As String)
        lblMessage.Text = message
    End Sub

    Private Sub ClearClicked(sender As Object, e As EventArgs)
        txtPassengerName.Clear()
        txtPassengers.Clear()
        rdoEconomy.Checked = True
        chkExtraBaggage.Checked = False
        chkInFlightMeal.Checked = False
        chkPriorityBoarding.Checked = False
        lblTicketCharges.Text = "GH₵0.00"
        lblServiceCharges.Text = "GH₵0.00"
        lblSubtotal.Text = "GH₵0.00"
        lblVat.Text = "GH₵0.00"
        lblFinalBill.Text = "GH₵0.00"
        lblPremium.Text = ""
        lblMessage.Text = ""
        currentBill = Nothing
        btnReceipt.Enabled = False
        txtPassengerName.Focus()
    End Sub

    Private Sub ReceiptClicked(sender As Object, e As EventArgs)
        If currentBill Is Nothing Then Return
        Using receiptForm As New ReceiptForm(currentBill)
            receiptForm.ShowDialog(Me)
        End Using
    End Sub

End Class
