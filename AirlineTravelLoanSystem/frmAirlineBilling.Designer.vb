<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAirlineBilling
    Inherits System.Windows.Forms.Form

    ' Form overrides Dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    #Region "Windows Form Designer generated code"

    ' Required by the Windows Form Designer.
    Private components As System.ComponentModel.IContainer

    ' NOTE: The following procedure is required by the Windows Form Designer.
    ' It can be modified using the Windows Form Designer.
    ' Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.lblSubtitle = New System.Windows.Forms.Label()
        Me.pnlAccent = New System.Windows.Forms.Panel()
        Me.grpPassenger = New System.Windows.Forms.GroupBox()
        Me.lblPassengerName = New System.Windows.Forms.Label()
        Me.txtPassengerName = New System.Windows.Forms.TextBox()
        Me.lblTravelClass = New System.Windows.Forms.Label()
        Me.rdoEconomy = New System.Windows.Forms.RadioButton()
        Me.rdoBusiness = New System.Windows.Forms.RadioButton()
        Me.rdoFirst = New System.Windows.Forms.RadioButton()
        Me.lblPassengers = New System.Windows.Forms.Label()
        Me.txtPassengers = New System.Windows.Forms.TextBox()
        Me.lblServices = New System.Windows.Forms.Label()
        Me.chkExtraBaggage = New System.Windows.Forms.CheckBox()
        Me.chkInFlightMeal = New System.Windows.Forms.CheckBox()
        Me.chkPriorityBoarding = New System.Windows.Forms.CheckBox()
        Me.lblServiceNote = New System.Windows.Forms.Label()
        Me.grpBillSummary = New System.Windows.Forms.GroupBox()
        Me.lblTicketChargesText = New System.Windows.Forms.Label()
        Me.lblTicketCharges = New System.Windows.Forms.Label()
        Me.lblAdditionalChargesText = New System.Windows.Forms.Label()
        Me.lblAdditionalCharges = New System.Windows.Forms.Label()
        Me.lblSubtotalText = New System.Windows.Forms.Label()
        Me.lblSubtotal = New System.Windows.Forms.Label()
        Me.lblVatText = New System.Windows.Forms.Label()
        Me.lblVat = New System.Windows.Forms.Label()
        Me.lblFinalBillText = New System.Windows.Forms.Label()
        Me.lblFinalBill = New System.Windows.Forms.Label()
        Me.lblPassengerSummary = New System.Windows.Forms.Label()
        Me.lblCategory = New System.Windows.Forms.Label()
        Me.btnCalculateBill = New System.Windows.Forms.Button()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.btnBack = New System.Windows.Forms.Button()
        Me.pnlHeader.SuspendLayout()
        Me.pnlAccent.SuspendLayout()
        Me.grpPassenger.SuspendLayout()
        Me.grpBillSummary.SuspendLayout()
        Me.SuspendLayout()
        '
        ' pnlHeader
        '
        Me.pnlHeader.Controls.Add(Me.lblTitle)
        Me.pnlHeader.Controls.Add(Me.lblSubtitle)
        Me.pnlHeader.BackColor = System.Drawing.Color.FromArgb(15, 42, 68)
        Me.pnlHeader.Font = New System.Drawing.Font("Segoe UI", 10!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnlHeader.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41)
        Me.pnlHeader.Location = New System.Drawing.Point(0, 0)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(920, 105)
        Me.pnlHeader.TabIndex = 0
        ' lblTitle
        '
        Me.lblTitle.AutoSize = False
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 20!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTitle.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.lblTitle.Location = New System.Drawing.Point(35, 18)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(850, 38)
        Me.lblTitle.TabIndex = 1
        Me.lblTitle.Text = "Airline Ticket Billing"
        ' lblSubtitle
        '
        Me.lblSubtitle.AutoSize = False
        Me.lblSubtitle.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(190, 215, 235)
        Me.lblSubtitle.Location = New System.Drawing.Point(35, 60)
        Me.lblSubtitle.Name = "lblSubtitle"
        Me.lblSubtitle.Size = New System.Drawing.Size(850, 28)
        Me.lblSubtitle.TabIndex = 2
        Me.lblSubtitle.Text = "Calculate passenger ticket bills including 15% VAT"
        ' pnlAccent
        '
        Me.pnlAccent.BackColor = System.Drawing.Color.FromArgb(230, 110, 0)
        Me.pnlAccent.Font = New System.Drawing.Font("Segoe UI", 10!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnlAccent.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41)
        Me.pnlAccent.Location = New System.Drawing.Point(0, 105)
        Me.pnlAccent.Name = "pnlAccent"
        Me.pnlAccent.Size = New System.Drawing.Size(920, 6)
        Me.pnlAccent.TabIndex = 3
        ' grpPassenger
        '
        Me.grpPassenger.Controls.Add(Me.lblPassengerName)
        Me.grpPassenger.Controls.Add(Me.txtPassengerName)
        Me.grpPassenger.Controls.Add(Me.lblTravelClass)
        Me.grpPassenger.Controls.Add(Me.rdoEconomy)
        Me.grpPassenger.Controls.Add(Me.rdoBusiness)
        Me.grpPassenger.Controls.Add(Me.rdoFirst)
        Me.grpPassenger.Controls.Add(Me.lblPassengers)
        Me.grpPassenger.Controls.Add(Me.txtPassengers)
        Me.grpPassenger.Controls.Add(Me.lblServices)
        Me.grpPassenger.Controls.Add(Me.chkExtraBaggage)
        Me.grpPassenger.Controls.Add(Me.chkInFlightMeal)
        Me.grpPassenger.Controls.Add(Me.chkPriorityBoarding)
        Me.grpPassenger.Controls.Add(Me.lblServiceNote)
        Me.grpPassenger.BackColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.grpPassenger.Font = New System.Drawing.Font("Segoe UI", 11!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grpPassenger.ForeColor = System.Drawing.Color.FromArgb(15, 42, 68)
        Me.grpPassenger.Location = New System.Drawing.Point(30, 130)
        Me.grpPassenger.Name = "grpPassenger"
        Me.grpPassenger.Size = New System.Drawing.Size(420, 445)
        Me.grpPassenger.TabIndex = 4
        Me.grpPassenger.Text = "Passenger Details"
        ' lblPassengerName
        '
        Me.lblPassengerName.AutoSize = False
        Me.lblPassengerName.Font = New System.Drawing.Font("Segoe UI", 10!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPassengerName.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41)
        Me.lblPassengerName.Location = New System.Drawing.Point(20, 32)
        Me.lblPassengerName.Name = "lblPassengerName"
        Me.lblPassengerName.Size = New System.Drawing.Size(375, 25)
        Me.lblPassengerName.TabIndex = 5
        Me.lblPassengerName.Text = "Passenger Name:"
        ' txtPassengerName
        '
        Me.txtPassengerName.Font = New System.Drawing.Font("Segoe UI", 10!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPassengerName.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41)
        Me.txtPassengerName.Location = New System.Drawing.Point(20, 58)
        Me.txtPassengerName.Name = "txtPassengerName"
        Me.txtPassengerName.Size = New System.Drawing.Size(375, 30)
        Me.txtPassengerName.TabIndex = 6
        Me.txtPassengerName.Text = ""
        Me.txtPassengerName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        ' lblTravelClass
        '
        Me.lblTravelClass.AutoSize = False
        Me.lblTravelClass.Font = New System.Drawing.Font("Segoe UI", 10!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTravelClass.ForeColor = System.Drawing.Color.FromArgb(15, 42, 68)
        Me.lblTravelClass.Location = New System.Drawing.Point(20, 100)
        Me.lblTravelClass.Name = "lblTravelClass"
        Me.lblTravelClass.Size = New System.Drawing.Size(375, 25)
        Me.lblTravelClass.TabIndex = 7
        Me.lblTravelClass.Text = "Travel Class:"
        ' rdoEconomy
        '
        Me.rdoEconomy.AutoSize = False
        Me.rdoEconomy.Font = New System.Drawing.Font("Segoe UI", 10!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rdoEconomy.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41)
        Me.rdoEconomy.Location = New System.Drawing.Point(20, 128)
        Me.rdoEconomy.Name = "rdoEconomy"
        Me.rdoEconomy.Size = New System.Drawing.Size(375, 28)
        Me.rdoEconomy.TabIndex = 8
        Me.rdoEconomy.Text = "Economy Class - GH₵500 per passenger"
        Me.rdoEconomy.Checked = True
        ' rdoBusiness
        '
        Me.rdoBusiness.AutoSize = False
        Me.rdoBusiness.Font = New System.Drawing.Font("Segoe UI", 10!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rdoBusiness.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41)
        Me.rdoBusiness.Location = New System.Drawing.Point(20, 158)
        Me.rdoBusiness.Name = "rdoBusiness"
        Me.rdoBusiness.Size = New System.Drawing.Size(375, 28)
        Me.rdoBusiness.TabIndex = 9
        Me.rdoBusiness.Text = "Business Class - GH₵900 per passenger"
        ' rdoFirst
        '
        Me.rdoFirst.AutoSize = False
        Me.rdoFirst.Font = New System.Drawing.Font("Segoe UI", 10!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rdoFirst.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41)
        Me.rdoFirst.Location = New System.Drawing.Point(20, 188)
        Me.rdoFirst.Name = "rdoFirst"
        Me.rdoFirst.Size = New System.Drawing.Size(375, 28)
        Me.rdoFirst.TabIndex = 10
        Me.rdoFirst.Text = "First Class - GH₵1,500 per passenger"
        ' lblPassengers
        '
        Me.lblPassengers.AutoSize = False
        Me.lblPassengers.Font = New System.Drawing.Font("Segoe UI", 10!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPassengers.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41)
        Me.lblPassengers.Location = New System.Drawing.Point(20, 226)
        Me.lblPassengers.Name = "lblPassengers"
        Me.lblPassengers.Size = New System.Drawing.Size(375, 25)
        Me.lblPassengers.TabIndex = 11
        Me.lblPassengers.Text = "Number of Passengers:"
        ' txtPassengers
        '
        Me.txtPassengers.Font = New System.Drawing.Font("Segoe UI", 10!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPassengers.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41)
        Me.txtPassengers.Location = New System.Drawing.Point(20, 252)
        Me.txtPassengers.Name = "txtPassengers"
        Me.txtPassengers.Size = New System.Drawing.Size(375, 30)
        Me.txtPassengers.TabIndex = 12
        Me.txtPassengers.Text = ""
        Me.txtPassengers.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        ' lblServices
        '
        Me.lblServices.AutoSize = False
        Me.lblServices.Font = New System.Drawing.Font("Segoe UI", 10!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblServices.ForeColor = System.Drawing.Color.FromArgb(15, 42, 68)
        Me.lblServices.Location = New System.Drawing.Point(20, 298)
        Me.lblServices.Name = "lblServices"
        Me.lblServices.Size = New System.Drawing.Size(375, 25)
        Me.lblServices.TabIndex = 13
        Me.lblServices.Text = "Additional Services (optional):"
        ' chkExtraBaggage
        '
        Me.chkExtraBaggage.AutoSize = False
        Me.chkExtraBaggage.Font = New System.Drawing.Font("Segoe UI", 10!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkExtraBaggage.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41)
        Me.chkExtraBaggage.Location = New System.Drawing.Point(20, 324)
        Me.chkExtraBaggage.Name = "chkExtraBaggage"
        Me.chkExtraBaggage.Size = New System.Drawing.Size(375, 28)
        Me.chkExtraBaggage.TabIndex = 14
        Me.chkExtraBaggage.Text = "Extra Baggage - GH₵100"
        ' chkInFlightMeal
        '
        Me.chkInFlightMeal.AutoSize = False
        Me.chkInFlightMeal.Font = New System.Drawing.Font("Segoe UI", 10!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkInFlightMeal.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41)
        Me.chkInFlightMeal.Location = New System.Drawing.Point(20, 352)
        Me.chkInFlightMeal.Name = "chkInFlightMeal"
        Me.chkInFlightMeal.Size = New System.Drawing.Size(375, 28)
        Me.chkInFlightMeal.TabIndex = 15
        Me.chkInFlightMeal.Text = "In-flight Meal - GH₵80"
        ' chkPriorityBoarding
        '
        Me.chkPriorityBoarding.AutoSize = False
        Me.chkPriorityBoarding.Font = New System.Drawing.Font("Segoe UI", 10!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkPriorityBoarding.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41)
        Me.chkPriorityBoarding.Location = New System.Drawing.Point(20, 380)
        Me.chkPriorityBoarding.Name = "chkPriorityBoarding"
        Me.chkPriorityBoarding.Size = New System.Drawing.Size(375, 28)
        Me.chkPriorityBoarding.TabIndex = 16
        Me.chkPriorityBoarding.Text = "Priority Boarding - GH₵120"
        ' lblServiceNote
        '
        Me.lblServiceNote.AutoSize = False
        Me.lblServiceNote.Font = New System.Drawing.Font("Segoe UI", 9!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblServiceNote.ForeColor = System.Drawing.Color.FromArgb(108, 117, 125)
        Me.lblServiceNote.Location = New System.Drawing.Point(20, 412)
        Me.lblServiceNote.Name = "lblServiceNote"
        Me.lblServiceNote.Size = New System.Drawing.Size(375, 25)
        Me.lblServiceNote.TabIndex = 17
        Me.lblServiceNote.Text = "Additional services are charged per passenger."
        ' grpBillSummary
        '
        Me.grpBillSummary.Controls.Add(Me.lblTicketChargesText)
        Me.grpBillSummary.Controls.Add(Me.lblTicketCharges)
        Me.grpBillSummary.Controls.Add(Me.lblAdditionalChargesText)
        Me.grpBillSummary.Controls.Add(Me.lblAdditionalCharges)
        Me.grpBillSummary.Controls.Add(Me.lblSubtotalText)
        Me.grpBillSummary.Controls.Add(Me.lblSubtotal)
        Me.grpBillSummary.Controls.Add(Me.lblVatText)
        Me.grpBillSummary.Controls.Add(Me.lblVat)
        Me.grpBillSummary.Controls.Add(Me.lblFinalBillText)
        Me.grpBillSummary.Controls.Add(Me.lblFinalBill)
        Me.grpBillSummary.Controls.Add(Me.lblPassengerSummary)
        Me.grpBillSummary.Controls.Add(Me.lblCategory)
        Me.grpBillSummary.BackColor = System.Drawing.Color.FromArgb(232, 242, 250)
        Me.grpBillSummary.Font = New System.Drawing.Font("Segoe UI", 11!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grpBillSummary.ForeColor = System.Drawing.Color.FromArgb(15, 42, 68)
        Me.grpBillSummary.Location = New System.Drawing.Point(480, 130)
        Me.grpBillSummary.Name = "grpBillSummary"
        Me.grpBillSummary.Size = New System.Drawing.Size(410, 445)
        Me.grpBillSummary.TabIndex = 18
        Me.grpBillSummary.Text = "Bill Summary"
        ' lblTicketChargesText
        '
        Me.lblTicketChargesText.AutoSize = False
        Me.lblTicketChargesText.Font = New System.Drawing.Font("Segoe UI", 10!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTicketChargesText.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41)
        Me.lblTicketChargesText.Location = New System.Drawing.Point(20, 45)
        Me.lblTicketChargesText.Name = "lblTicketChargesText"
        Me.lblTicketChargesText.Size = New System.Drawing.Size(190, 28)
        Me.lblTicketChargesText.TabIndex = 19
        Me.lblTicketChargesText.Text = "Ticket Charges:"
        ' lblTicketCharges
        '
        Me.lblTicketCharges.AutoSize = False
        Me.lblTicketCharges.Font = New System.Drawing.Font("Segoe UI", 10!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTicketCharges.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41)
        Me.lblTicketCharges.Location = New System.Drawing.Point(205, 45)
        Me.lblTicketCharges.Name = "lblTicketCharges"
        Me.lblTicketCharges.Size = New System.Drawing.Size(180, 28)
        Me.lblTicketCharges.TabIndex = 20
        Me.lblTicketCharges.Text = "GH₵0.00"
        Me.lblTicketCharges.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        ' lblAdditionalChargesText
        '
        Me.lblAdditionalChargesText.AutoSize = False
        Me.lblAdditionalChargesText.Font = New System.Drawing.Font("Segoe UI", 10!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblAdditionalChargesText.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41)
        Me.lblAdditionalChargesText.Location = New System.Drawing.Point(20, 90)
        Me.lblAdditionalChargesText.Name = "lblAdditionalChargesText"
        Me.lblAdditionalChargesText.Size = New System.Drawing.Size(190, 28)
        Me.lblAdditionalChargesText.TabIndex = 21
        Me.lblAdditionalChargesText.Text = "Additional Services:"
        ' lblAdditionalCharges
        '
        Me.lblAdditionalCharges.AutoSize = False
        Me.lblAdditionalCharges.Font = New System.Drawing.Font("Segoe UI", 10!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblAdditionalCharges.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41)
        Me.lblAdditionalCharges.Location = New System.Drawing.Point(205, 90)
        Me.lblAdditionalCharges.Name = "lblAdditionalCharges"
        Me.lblAdditionalCharges.Size = New System.Drawing.Size(180, 28)
        Me.lblAdditionalCharges.TabIndex = 22
        Me.lblAdditionalCharges.Text = "GH₵0.00"
        Me.lblAdditionalCharges.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        ' lblSubtotalText
        '
        Me.lblSubtotalText.AutoSize = False
        Me.lblSubtotalText.Font = New System.Drawing.Font("Segoe UI", 10!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSubtotalText.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41)
        Me.lblSubtotalText.Location = New System.Drawing.Point(20, 135)
        Me.lblSubtotalText.Name = "lblSubtotalText"
        Me.lblSubtotalText.Size = New System.Drawing.Size(190, 28)
        Me.lblSubtotalText.TabIndex = 23
        Me.lblSubtotalText.Text = "Subtotal:"
        ' lblSubtotal
        '
        Me.lblSubtotal.AutoSize = False
        Me.lblSubtotal.Font = New System.Drawing.Font("Segoe UI", 10!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSubtotal.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41)
        Me.lblSubtotal.Location = New System.Drawing.Point(205, 135)
        Me.lblSubtotal.Name = "lblSubtotal"
        Me.lblSubtotal.Size = New System.Drawing.Size(180, 28)
        Me.lblSubtotal.TabIndex = 24
        Me.lblSubtotal.Text = "GH₵0.00"
        Me.lblSubtotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        ' lblVatText
        '
        Me.lblVatText.AutoSize = False
        Me.lblVatText.Font = New System.Drawing.Font("Segoe UI", 10!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblVatText.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41)
        Me.lblVatText.Location = New System.Drawing.Point(20, 180)
        Me.lblVatText.Name = "lblVatText"
        Me.lblVatText.Size = New System.Drawing.Size(190, 28)
        Me.lblVatText.TabIndex = 25
        Me.lblVatText.Text = "VAT (15%):"
        ' lblVat
        '
        Me.lblVat.AutoSize = False
        Me.lblVat.Font = New System.Drawing.Font("Segoe UI", 10!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblVat.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41)
        Me.lblVat.Location = New System.Drawing.Point(205, 180)
        Me.lblVat.Name = "lblVat"
        Me.lblVat.Size = New System.Drawing.Size(180, 28)
        Me.lblVat.TabIndex = 26
        Me.lblVat.Text = "GH₵0.00"
        Me.lblVat.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        ' lblFinalBillText
        '
        Me.lblFinalBillText.AutoSize = False
        Me.lblFinalBillText.Font = New System.Drawing.Font("Segoe UI", 13!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblFinalBillText.ForeColor = System.Drawing.Color.FromArgb(15, 42, 68)
        Me.lblFinalBillText.Location = New System.Drawing.Point(20, 232)
        Me.lblFinalBillText.Name = "lblFinalBillText"
        Me.lblFinalBillText.Size = New System.Drawing.Size(190, 35)
        Me.lblFinalBillText.TabIndex = 27
        Me.lblFinalBillText.Text = "Final Bill:"
        ' lblFinalBill
        '
        Me.lblFinalBill.BackColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.lblFinalBill.AutoSize = False
        Me.lblFinalBill.Font = New System.Drawing.Font("Segoe UI", 13!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblFinalBill.ForeColor = System.Drawing.Color.FromArgb(230, 110, 0)
        Me.lblFinalBill.Location = New System.Drawing.Point(205, 232)
        Me.lblFinalBill.Name = "lblFinalBill"
        Me.lblFinalBill.Size = New System.Drawing.Size(180, 35)
        Me.lblFinalBill.TabIndex = 28
        Me.lblFinalBill.Text = "GH₵0.00"
        Me.lblFinalBill.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        ' lblPassengerSummary
        '
        Me.lblPassengerSummary.AutoSize = False
        Me.lblPassengerSummary.Font = New System.Drawing.Font("Segoe UI", 10!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPassengerSummary.ForeColor = System.Drawing.Color.FromArgb(108, 117, 125)
        Me.lblPassengerSummary.Location = New System.Drawing.Point(20, 290)
        Me.lblPassengerSummary.Name = "lblPassengerSummary"
        Me.lblPassengerSummary.Size = New System.Drawing.Size(370, 60)
        Me.lblPassengerSummary.TabIndex = 29
        Me.lblPassengerSummary.Text = ""
        ' lblCategory
        '
        Me.lblCategory.BackColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.lblCategory.AutoSize = False
        Me.lblCategory.Font = New System.Drawing.Font("Segoe UI", 12!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCategory.ForeColor = System.Drawing.Color.FromArgb(25, 135, 84)
        Me.lblCategory.Location = New System.Drawing.Point(20, 355)
        Me.lblCategory.Name = "lblCategory"
        Me.lblCategory.Size = New System.Drawing.Size(370, 60)
        Me.lblCategory.TabIndex = 30
        Me.lblCategory.Text = ""
        Me.lblCategory.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        ' btnCalculateBill
        '
        Me.btnCalculateBill.BackColor = System.Drawing.Color.FromArgb(2, 119, 182)
        Me.btnCalculateBill.Font = New System.Drawing.Font("Segoe UI", 11!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCalculateBill.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.btnCalculateBill.Location = New System.Drawing.Point(30, 590)
        Me.btnCalculateBill.Name = "btnCalculateBill"
        Me.btnCalculateBill.Size = New System.Drawing.Size(200, 45)
        Me.btnCalculateBill.TabIndex = 31
        Me.btnCalculateBill.Text = "Calculate Bill"
        Me.btnCalculateBill.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCalculateBill.FlatAppearance.BorderSize = 0
        Me.btnCalculateBill.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(3, 140, 210)
        Me.btnCalculateBill.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCalculateBill.UseVisualStyleBackColor = False
        ' btnClear
        '
        Me.btnClear.BackColor = System.Drawing.Color.FromArgb(90, 105, 120)
        Me.btnClear.Font = New System.Drawing.Font("Segoe UI", 11!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClear.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.btnClear.Location = New System.Drawing.Point(250, 590)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(200, 45)
        Me.btnClear.TabIndex = 32
        Me.btnClear.Text = "Clear"
        Me.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnClear.FlatAppearance.BorderSize = 0
        Me.btnClear.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(3, 140, 210)
        Me.btnClear.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnClear.UseVisualStyleBackColor = False
        ' btnBack
        '
        Me.btnBack.BackColor = System.Drawing.Color.FromArgb(15, 42, 68)
        Me.btnBack.Font = New System.Drawing.Font("Segoe UI", 11!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnBack.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.btnBack.Location = New System.Drawing.Point(690, 590)
        Me.btnBack.Name = "btnBack"
        Me.btnBack.Size = New System.Drawing.Size(200, 45)
        Me.btnBack.TabIndex = 33
        Me.btnBack.Text = "Back to Dashboard"
        Me.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBack.FlatAppearance.BorderSize = 0
        Me.btnBack.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(3, 140, 210)
        Me.btnBack.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnBack.UseVisualStyleBackColor = False
        '
        ' frmAirlineBilling
        '
        Me.AcceptButton = Me.btnCalculateBill
        Me.CancelButton = Me.btnBack
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(244, 247, 250)
        Me.BackgroundImage = Global.AirlineTravelLoanSystem.My.Resources.bg_billing
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(920, 650)
        Me.Controls.Add(Me.pnlHeader)
        Me.Controls.Add(Me.pnlAccent)
        Me.Controls.Add(Me.grpPassenger)
        Me.Controls.Add(Me.grpBillSummary)
        Me.Controls.Add(Me.btnCalculateBill)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.btnBack)
        Me.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "frmAirlineBilling"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Airline Ticket Billing"
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlAccent.ResumeLayout(False)
        Me.grpPassenger.ResumeLayout(False)
        Me.grpBillSummary.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlHeader As System.Windows.Forms.Panel
    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents lblSubtitle As System.Windows.Forms.Label
    Friend WithEvents pnlAccent As System.Windows.Forms.Panel
    Friend WithEvents grpPassenger As System.Windows.Forms.GroupBox
    Friend WithEvents lblPassengerName As System.Windows.Forms.Label
    Friend WithEvents txtPassengerName As System.Windows.Forms.TextBox
    Friend WithEvents lblTravelClass As System.Windows.Forms.Label
    Friend WithEvents rdoEconomy As System.Windows.Forms.RadioButton
    Friend WithEvents rdoBusiness As System.Windows.Forms.RadioButton
    Friend WithEvents rdoFirst As System.Windows.Forms.RadioButton
    Friend WithEvents lblPassengers As System.Windows.Forms.Label
    Friend WithEvents txtPassengers As System.Windows.Forms.TextBox
    Friend WithEvents lblServices As System.Windows.Forms.Label
    Friend WithEvents chkExtraBaggage As System.Windows.Forms.CheckBox
    Friend WithEvents chkInFlightMeal As System.Windows.Forms.CheckBox
    Friend WithEvents chkPriorityBoarding As System.Windows.Forms.CheckBox
    Friend WithEvents lblServiceNote As System.Windows.Forms.Label
    Friend WithEvents grpBillSummary As System.Windows.Forms.GroupBox
    Friend WithEvents lblTicketChargesText As System.Windows.Forms.Label
    Friend WithEvents lblTicketCharges As System.Windows.Forms.Label
    Friend WithEvents lblAdditionalChargesText As System.Windows.Forms.Label
    Friend WithEvents lblAdditionalCharges As System.Windows.Forms.Label
    Friend WithEvents lblSubtotalText As System.Windows.Forms.Label
    Friend WithEvents lblSubtotal As System.Windows.Forms.Label
    Friend WithEvents lblVatText As System.Windows.Forms.Label
    Friend WithEvents lblVat As System.Windows.Forms.Label
    Friend WithEvents lblFinalBillText As System.Windows.Forms.Label
    Friend WithEvents lblFinalBill As System.Windows.Forms.Label
    Friend WithEvents lblPassengerSummary As System.Windows.Forms.Label
    Friend WithEvents lblCategory As System.Windows.Forms.Label
    Friend WithEvents btnCalculateBill As System.Windows.Forms.Button
    Friend WithEvents btnClear As System.Windows.Forms.Button
    Friend WithEvents btnBack As System.Windows.Forms.Button

    #End Region

End Class
