# AirlineTravelLoanSystem

**INFT 365 – Programming with VB.NET**
**Individual Assignment – Question 8: Integrated Airline Ticket Billing and Travel Loan Management System**

| | |
|---|---|
| Student | Agyeman David Oti |
| Index Number | UEB3219224 |
| Level | 300 |
| Lecturer | Dr. Kwabena Adu |
| Technology | VB.NET Windows Forms on **.NET 10.0** (`net10.0-windows`) |

## Login

- Username: `airlineadmin`
- Password: `travel300`
- Wrong credentials display **"Invalid Login Credentials"**

## Modules

### Dashboard
Sidebar navigation (Dashboard, Airline Ticket Billing, Travel Loan
Management, About, Logout), session summary cards, quick actions and
recent transactions from the current session.

### Airline Ticket Billing
- Economy GH₵500, Business GH₵900, First Class GH₵1,500 per passenger
- Extra Baggage GH₵100, In-flight Meal GH₵80, Priority Boarding GH₵120
  (each multiplied by the number of passengers)
- Subtotal, 15% VAT, Final Bill
- Final Bill above GH₵10,000 → **"Premium Airline Booking Category"**
- Printable receipt with receipt number (print, preview, or save)

### Travel Loan Management
- Eligible only if Monthly Income ≥ GH₵3,500 **and** Years Employed ≥ 2
- Otherwise **"Loan Application Rejected"** and repayment is disabled
- 14% annual interest over 2 years, amortization formula
  `M = P × r × (1 + r)^n / ((1 + r)^n − 1)`, r = 0.14/12, n = 24

## Form previews

![AirlineTravelLoanSystem forms](docs/form-previews.png)

## Project structure

```text
AirlineTravelLoanSystem/
├── Forms/        LoginForm, DashboardForm, AirlineBillingForm,
│                 TravelLoanForm, ReceiptForm, AboutForm
├── Models/       BillingTransaction, LoanApplication
├── Services/     BillingService, LoanService, ValidationService,
│                 SessionData
├── Helpers/      ThemeManager, ReceiptPrinter
├── Resources/    Background artwork (embedded)
├── Program.vb
└── AirlineTravelLoanSystem.vbproj
```

Business logic lives in the Services classes; forms only collect
input and display results. `ThemeManager` provides one design system
(colours, fonts, buttons, cards) for every form.

## How to open and run

Requirements: Visual Studio with the **.NET 10 SDK** and the
".NET desktop development" workload.

1. Open `AirlineTravelLoanSystem.sln` in Visual Studio.
2. If Visual Studio shows "This project was downloaded from the web",
   click **Trust and Continue** — its normal security check for
   downloaded or pendrive projects.
3. Press **F5** or click **Start**.
4. Log in with `airlineadmin` / `travel300`.

## Test cases

| Test | Expected |
|---|---|
| Wrong password | "Invalid Login Credentials" |
| Economy, 2 passengers, Baggage + Meal | Final Bill **GH₵1,564.00** |
| First Class, 7 passengers, all services | Final Bill **GH₵14,490.00** + Premium message |
| Income 4,000, 3 years, loan 20,000 | Monthly **GH₵960.26**, Total **GH₵23,046.18** |
| Income 3,500, 2 years (boundary) | Approved |
| Income 3,000, 5 years | "Loan Application Rejected", repayment disabled |
| Income 5,000, 1 year | "Loan Application Rejected", repayment disabled |

## Documentation

- `PROJECT_REPORT.md` / `PROJECT_REPORT.pdf` – full project report
- `SYSTEM_CHECK.md` – requirement-by-requirement audit
- `VIVA_GUIDE.md` – presentation and defence guide

## Submission checklist

- [x] One VB.NET Windows Forms project named AirlineTravelLoanSystem
- [x] Separate form for each module, with navigation
- [x] Commented code
- [x] Committed and pushed to GitHub:
      https://github.com/agyemandavidoti2024/AirlineTravelLoanSystem
- [ ] Complete project folder on a labelled pendrive:
      `UEB3219224_AgyemanDavidOti_Level300_Project`

Landing page photo: Max Chen on Pexels (free licence).
