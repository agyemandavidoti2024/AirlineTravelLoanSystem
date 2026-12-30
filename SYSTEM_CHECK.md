# System Check — Question 8 Requirements

Every requirement in the lecturer's Question 8 paper, and where it is
implemented in this project.

## General instructions

| # | Requirement | Where it is implemented | Status |
|---|---|---|---|
| 1 | One VB.NET Windows Forms project | `AirlineTravelLoanSystem.vbproj` (net10.0-windows, Windows Forms) | ✔ |
| 2 | Project named `AirlineTravelLoanSystem` | Project file, root namespace and assembly name | ✔ |
| 3 | Separate forms for each module | `Forms\LoginForm.vb`, `DashboardForm.vb`, `AirlineBillingForm.vb`, `TravelLoanForm.vb` (+ About, Receipt) | ✔ |
| 4 | Proper navigation between forms | Login → Dashboard; sidebar opens Billing/Loan/About; Back buttons return; Logout → Login | ✔ |
| 5 | Code commented appropriately | Comments throughout every file | ✔ |
| 6 | Commit and push to GitHub | Pushed to https://github.com/agyemandavidoti2024/AirlineTravelLoanSystem | ✅ |
| 7 | Complete project folder on a labelled pendrive | Folder named `UEB3219224_AgyemanDavidOti_Level300_Project` | ⏳ |
| 8 | Folder format IndexNumber_FullName_Level300_Project | `UEB3219224_AgyemanDavidOti_Level300_Project` | ✔ |

## Part A — User Authentication

| # | Requirement | Where it is implemented | Status |
|---|---|---|---|
| 9 | Login form accepts Username and Password | `LoginForm` text boxes | ✔ |
| 10 | Password characters masked | `txtPassword.UseSystemPasswordChar = True` (show/hide option included) | ✔ |
| 11 | Hardcoded credentials `airlineadmin` / `travel300` | Constants at the top of `LoginForm.vb` | ✔ |
| 12 | Correct credentials open the Dashboard | `LoginClicked` shows `DashboardForm` | ✔ |
| 13 | Incorrect credentials show "Invalid Login Credentials" | Message label + message box with the exact text | ✔ |

## Part B — Airline Ticket Billing

| # | Requirement | Where it is implemented | Status |
|---|---|---|---|
| 14 | Accept Passenger Name | `txtPassengerName` on `AirlineBillingForm` | ✔ |
| 15 | Travel Class: Economy 500 / Business 900 / First 1,500 per passenger | Radio buttons; prices in `BillingService` constants | ✔ |
| 16 | Accept Number of Passengers | `txtPassengers`, validated as a whole number ≥ 1 | ✔ |
| 17 | Optional services: Extra Baggage 100, In-flight Meal 80, Priority Boarding 120 | Checkboxes; prices in `BillingService` constants | ✔ |
| 18 | Ticket Charges = Ticket Price × Passengers | `BillingService.CalculateBill` | ✔ |
| 19 | Service Charges = Sum of selected services × Passengers | `BillingService.CalculateBill` | ✔ |
| 20 | Subtotal = Ticket Charges + Service Charges | `BillingService.CalculateBill` | ✔ |
| 21 | VAT = 15% of Subtotal | `VatRate = 0.15` in `BillingService` | ✔ |
| 22 | Final Bill = Subtotal + VAT | `BillingService.CalculateBill` | ✔ |
| 23 | Final Bill above 10,000 shows "Premium Airline Booking Category" | `IsPremium` flag; label on the billing form and receipt | ✔ |

## Part C — Travel Loan Management

| # | Requirement | Where it is implemented | Status |
|---|---|---|---|
| 24 | Collect Applicant Name, Monthly Income, Years Employed, Loan Amount | Four text boxes on `TravelLoanForm` | ✔ |
| 25 | Eligible if income ≥ 3,500 AND years employed ≥ 2 | `LoanService.IsEligible` | ✔ |
| 26 | Otherwise display "Loan Application Rejected" | Status label with the exact text | ✔ |
| 27 | Loan Repayment button disabled when rejected | `btnCalculate.Enabled = False` in `ShowResult` | ✔ |
| 28 | Annual interest 14%, duration 2 years | Constants in `LoanService` | ✔ |
| 29 | Amortization formula M = P·r·(1+r)ⁿ/((1+r)ⁿ−1), r = 0.14/12, n = 24 | `LoanService.MonthlyRepayment` | ✔ |
| 30 | Display Monthly Repayment and Total Repayment | Navy repayment band + total label, GH₵ with 2 decimals | ✔ |

## Part D — Dashboard

| # | Requirement | Where it is implemented | Status |
|---|---|---|---|
| 31 | Navigation to Airline Ticket Billing module | Sidebar button + shortcut button | ✔ |
| 32 | Navigation to Travel Loan Management module | Sidebar button + shortcut button | ✔ |
| 33 | Logout returns to the Login form | `LogoutClicked` closes dashboard; login form is shown again | ✔ |

## Extras beyond the paper

- Show/hide password and Clear button on the login form.
- Input validation with clear messages on every form (no crashes).
- Billing receipt with print preview, printing and save-to-file.
- Dashboard session summaries using only real calculated figures.
- About page with student, course and system details.
