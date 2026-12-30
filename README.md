# AirlineTravelLoanSystem

**INFT 365 - Programming with VB.Net**
**Individual Assignment - Question 8: Integrated Airline Ticket Billing
and Travel Loan Management System**

| | |
|---|---|
| Student | Agyeman David Oti |
| Index Number | UEB3219224 |
| Level | 300 |
| Lecturer | Dr. Kwabena Adu |
| Project name | AirlineTravelLoanSystem |
| Technology | VB.NET Windows Forms (.NET Framework 4.7.2) |

## What the system does

The application has four forms in one Visual Studio project:

1. **frmLogin** - Staff login. Username `airlineadmin`, password
   `travel300` (masked while typing). Wrong details show
   "Invalid Login Credentials".
2. **frmDashboard** - Main menu with buttons to the two modules and Logout.
3. **frmAirlineBilling** - Airline ticket billing.
   - Economy GH₵500, Business GH₵900, First Class GH₵1,500 per passenger
   - Optional services per passenger: Extra Baggage GH₵100,
     In-flight Meal GH₵80, Priority Boarding GH₵120
   - Ticket Charges = Ticket Price x Number of Passengers
   - Additional Services = Sum of selected services x Number of Passengers
   - Subtotal = Ticket Charges + Additional Services
   - VAT = 15% of Subtotal, Final Bill = Subtotal + VAT
   - Final Bill above GH₵10,000 shows "Premium Airline Booking Category"
4. **frmTravelLoan** - Travel loan management.
   - Eligible only if Monthly Income >= GH₵3,500 AND Years Employed >= 2
   - Otherwise "Loan Application Rejected" and the Calculate Repayment
     button is disabled
   - 14% annual interest over 2 years (24 payments), using the
     amortization formula M = P x r x (1 + r)^n / ((1 + r)^n - 1),
     where r = 0.14 / 12 and n = 24
   - Shows Monthly Repayment and Total Repayment

## Form previews

![AirlineTravelLoanSystem forms](docs/form-previews.png)

## How to open and run

1. Open **AirlineTravelLoanSystem.sln** in Visual Studio (2019 or 2022).
2. Press **F5** (or click Start) to run.
3. Log in with username `airlineadmin` and password `travel300`.

## Test cases to try

| Test | Input | Expected result |
|---|---|---|
| Wrong login | any wrong username/password | "Invalid Login Credentials" |
| Normal bill | Economy, 2 passengers, Extra Baggage + In-flight Meal | Ticket GH₵1,000.00, Services GH₵360.00, Subtotal GH₵1,360.00, VAT GH₵204.00, **Final GH₵1,564.00** |
| Premium bill | First Class, 7 passengers, all three services | Ticket GH₵10,500.00, Services GH₵2,100.00, Subtotal GH₵12,600.00, VAT GH₵1,890.00, **Final GH₵14,490.00** + "Premium Airline Booking Category" |
| Loan approved | Income GH₵4,000, 3 years employed, loan GH₵20,000 | Eligible, Monthly **GH₵960.26**, Total **GH₵23,046.18** |
| Loan rejected (income) | Income GH₵3,000, 5 years employed | "Loan Application Rejected", repayment button disabled |
| Loan rejected (years) | Income GH₵5,000, 1 year employed | "Loan Application Rejected", repayment button disabled |
| Invalid input | Leave passenger name empty, or type letters for passengers | Warning message, no crash |

## Project structure

```
UEB3219224_AgyemanDavidOti_Level300_Project/
|-- AirlineTravelLoanSystem.sln          <- open this in Visual Studio
|-- README.md
|-- VIVA_GUIDE.md                        <- how to explain the project
|-- PROJECT_REPORT.md / .pdf              <- full project report
|-- SYSTEM_CHECK.md                      <- requirement-by-requirement audit
`-- AirlineTravelLoanSystem/
    |-- AirlineTravelLoanSystem.vbproj
    |-- Program.vb                       <- starts the app at the Login form
    |-- frmLogin.vb / .Designer.vb
    |-- frmDashboard.vb / .Designer.vb
    |-- frmAirlineBilling.vb / .Designer.vb
    |-- frmTravelLoan.vb / .Designer.vb
    `-- My Project/AssemblyInfo.vb
```

> **Note:** When opening the project, Visual Studio may show
> "This project was downloaded from the web". That is Visual Studio's
> normal security check for downloaded or pendrive projects, not an
> error. Click **Trust and Continue**.

## Submission checklist

- [ ] Run the project in Visual Studio once (F5) and test the cases above.
- [x] Commit and push the project to GitHub:
      https://github.com/agyemandavidoti2024/AirlineTravelLoanSystem
- [ ] Copy the complete folder
      `UEB3219224_AgyemanDavidOti_Level300_Project` onto a labelled pendrive.
- [ ] Submit before the deadline: **11 January 2027** (as printed on the
      question paper).
