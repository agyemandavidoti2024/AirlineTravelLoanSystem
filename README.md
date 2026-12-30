# AirlineTravelLoanSystem

**Integrated Airline Ticket Billing and Travel Loan Management System**

| | |
|---|---|
| Student | Agyeman David Oti |
| Index Number | UEB3219224 |
| Level | 300 |
| Course | INFT 365 — Programming with VB.Net |
| Lecturer | Dr. Kwabena Adu |
| Assignment | Individual Assignment — Question 8 |
| Submission Date | 11 January 2027 |

A single VB.NET Windows Forms project with four parts: a Login form, a
Dashboard with sidebar navigation, an Airline Ticket Billing module, and a
Travel Loan Management module. An About page and a printable billing
receipt are included as extras.

---

## How to open and run in Microsoft Visual Studio (Windows)

You need Visual Studio 2022 (or newer) with the **.NET desktop development**
workload, and a .NET 10 or newer SDK installed (this PC has SDK 11.0.101,
which builds the project's `net10.0-windows` target without any changes).

1. Extract the ZIP file to a folder on your PC, for example your Desktop
   or Documents. Do not run the project from inside the ZIP.
2. Open the extracted folder `UEB3219224_AgyemanDavidOti_Level300_Project`.
3. Double-click **`AirlineTravelLoanSystem.sln`**. Visual Studio will open
   the solution. If Windows asks which program to use, choose Microsoft
   Visual Studio.
4. In Solution Explorer you should see one project,
   **AirlineTravelLoanSystem**, with the folders Forms, Models, Services,
   Helpers and Resources. If it is not already bold, right-click the project
   and choose **Set as Startup Project**.
5. Press **F5** (or click the green **Start** button) to build and run.
   The Login form appears first.
6. Log in with the credentials below, then use the sidebar to open the
   Airline Ticket Billing and Travel Loan modules.

> **About the form designer:** the controls on each form are created in
> code in a `BuildLayout` procedure, using the shared styles in
> `Helpers\ThemeManager.vb`. Double-clicking a form opens it in the
> designer without errors, but the designer canvas shows the empty form —
> press **F5** to run the program and see the finished layout. To read a
> form's layout code, right-click the form and choose **View Code**.

## Login details

| Username | Password |
|---|---|
| `airlineadmin` | `travel300` |

Wrong credentials display **"Invalid Login Credentials"**, as required.

## What each module does

### Airline Ticket Billing
- Passenger name, travel class (Economy GH₵500, Business GH₵900,
  First Class GH₵1,500 per passenger), number of passengers, and optional
  services per passenger (Extra Baggage GH₵100, In-flight Meal GH₵80,
  Priority Boarding GH₵120).
- Ticket Charges = Ticket Price × Passengers
- Service Charges = Sum of selected services × Passengers
- Subtotal = Ticket Charges + Service Charges; VAT = 15% of Subtotal;
  Final Bill = Subtotal + VAT.
- A final bill above GH₵10,000 displays **"Premium Airline Booking Category"**.
- **View Receipt** shows the bill as a receipt that can be printed
  (print preview) or saved as a text file.

### Travel Loan Management
- Applicant name, monthly income, years employed, loan amount requested.
- Eligible only if monthly income ≥ GH₵3,500 **and** years employed ≥ 2.
  Otherwise the system displays **"Loan Application Rejected"** and the
  Calculate Repayment button is disabled.
- Repayment at 14% annual interest over 2 years, using the amortization
  formula M = P·r·(1+r)ⁿ / ((1+r)ⁿ − 1), r = 0.14/12, n = 24.
  Monthly and total repayment are displayed.

### Dashboard
Sidebar navigation to both modules, About, and Logout (which returns to
the Login form). The summary cards show only figures from calculations
actually done in the current session.

## Architecture

The project uses a clean, layered structure that is easy to explain:

```
AirlineTravelLoanSystem/
├── Program.vb                  Entry point - starts at the Login form
├── Forms/                      Presentation layer (screens only)
│   ├── LoginForm.vb            Part A - authentication
│   ├── DashboardForm.vb        Part D - sidebar navigation + summaries
│   ├── AirlineBillingForm.vb   Part B - billing screen
│   ├── TravelLoanForm.vb       Part C - travel loan screen
│   ├── AboutForm.vb            Student / course / system details
│   └── ReceiptForm.vb          Receipt preview, print and save
│   (each form also has a .Designer.vb file for Visual Studio)
├── Models/                     Data layer (plain data classes)
│   ├── BillingTransaction.vb   One calculated bill
│   └── LoanApplication.vb      One loan application and its result
├── Services/                   Business logic layer (all the rules)
│   ├── BillingService.vb       Prices, VAT, premium rule, bill maths
│   ├── LoanService.vb          Eligibility + amortization formula
│   ├── ValidationService.vb    Shared input checks
│   └── SessionData.vb          Real figures for the dashboard cards
├── Helpers/                    Shared utilities
│   ├── ThemeManager.vb         Colours, fonts, buttons, money format
│   └── ReceiptPrinter.vb       Receipt text and printing
└── Resources/                  Kept for future images/icons
```

**Design rule:** forms only collect input and display results. Every price,
rate and formula lives in the Services layer, so a rule can be found,
tested and explained in exactly one place. Button-click handlers contain
no business logic — they validate, call a service, and show the result.

## Test cases

| # | Test | Expected result |
|---|---|---|
| 1 | Login `airlineadmin` / `travel300` | Dashboard opens |
| 2 | Login with a wrong password | "Invalid Login Credentials" |
| 3 | Billing: 2 passengers, Economy, Extra Baggage + In-flight Meal | Ticket GH₵1,000.00, Services GH₵360.00, Subtotal GH₵1,360.00, VAT GH₵204.00, **Final Bill GH₵1,564.00** |
| 4 | Billing: 7 passengers, First Class, all three services | **Final Bill GH₵14,490.00** and "Premium Airline Booking Category" |
| 5 | Loan: income GH₵5,000, 3 years employed, loan GH₵20,000 | Approved — **GH₵960.26/month**, **GH₵23,046.18 total** |
| 6 | Loan: income GH₵3,000, 5 years employed, loan GH₵20,000 | "Loan Application Rejected", repayment button disabled |
| 7 | Loan: income GH₵9,000, 1 year employed | "Loan Application Rejected" |
| 8 | Empty fields, letters in number fields, zero passengers | Clear message, program does not crash |
| 9 | Logout from the Dashboard | Returns to the Login form |

## Submission

- Folder name: `UEB3219224_AgyemanDavidOti_Level300_Project`
- Copy the complete folder to a labelled pendrive before 11 January 2027.
- GitHub: https://github.com/agyemandavidoti2024/AirlineTravelLoanSystem
