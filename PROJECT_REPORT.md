# Integrated Airline Ticket Billing and Travel Loan Management System

**INFT 365 - Programming with VB.Net**
**Individual Assignment - Question 8**

| | |
|---|---|
| Student | Agyeman David Oti |
| Index Number | UEB3219224 |
| Level | 300 |
| Lecturer | Dr. Kwabena Adu |
| Project Name | AirlineTravelLoanSystem |
| GitHub | https://github.com/agyemandavidoti2024/AirlineTravelLoanSystem |

## 1. Introduction

An airline ticketing company and a travel financing institution
commissioned a single desktop application with secure access and two
operational modules. The airline company was calculating ticket bills
manually, which caused frequent billing errors. The travel financing
institution was processing loan applications manually, which caused
delays and inconsistencies in eligibility assessment and repayment
calculations.

This project solves both problems with one VB.NET Windows Forms
application containing a Login system, a Dashboard, an Airline Ticket
Billing module and a Travel Loan Management module.

## 2. Objectives

1. Restrict access to authorised personnel only through a login system.
2. Calculate accurate airline ticket bills, including additional
   services and 15% VAT.
3. Identify premium bookings above GH₵10,000 automatically.
4. Assess travel loan eligibility consistently using fixed criteria.
5. Calculate monthly and total loan repayment using the amortization
   formula.
6. Provide simple navigation between all modules through a Dashboard.

## 3. Tools and Technology

- **Language:** Visual Basic .NET (VB.NET)
- **Framework:** .NET Framework 4.7.2, Windows Forms
- **IDE:** Microsoft Visual Studio
- **Version control:** Git and GitHub

## 4. System Design

The system has four forms, each with one clear responsibility:

```
Program.vb  ->  frmLogin  ->  frmDashboard  ->  frmAirlineBilling
                                            ->  frmTravelLoan
                              Logout returns to frmLogin
```

![Form designs](docs/form-previews.png)

### 4.1 Login Form (frmLogin)
Accepts a username and a masked password. The hardcoded credentials
are username `airlineadmin` and password `travel300`. Correct
credentials open the Dashboard; wrong credentials display
"Invalid Login Credentials".

### 4.2 Dashboard (frmDashboard)
The main menu. It provides buttons to the Airline Ticket Billing
module, the Travel Loan Management module and Logout. Logout returns
the user to the Login form. Modules open with `ShowDialog`, so
closing a module returns the user to the Dashboard.

### 4.3 Airline Ticket Billing (frmAirlineBilling)
Collects the passenger name, travel class, number of passengers and
optional additional services. Radio buttons are used for travel class
because a passenger chooses exactly one class. Check boxes are used
for services because any combination can be selected.

| Travel Class | Price per Passenger |
|---|---|
| Economy Class | GH₵500 |
| Business Class | GH₵900 |
| First Class | GH₵1,500 |

| Additional Service | Charge per Passenger |
|---|---|
| Extra Baggage | GH₵100 |
| In-flight Meal | GH₵80 |
| Priority Boarding | GH₵120 |

Business logic:

- Ticket Charges = Ticket Price x Number of Passengers
- Additional Service Charges = Sum of Selected Services x Number of Passengers
- Subtotal = Ticket Charges + Additional Service Charges
- VAT = 15% of Subtotal
- Final Bill = Subtotal + VAT
- Final Bill above GH₵10,000 displays "Premium Airline Booking Category"

### 4.4 Travel Loan Management (frmTravelLoan)
Collects the applicant name, monthly income, years employed and loan
amount requested. An applicant is eligible only when both conditions
are met:

- Monthly Income >= GH₵3,500, AND
- Years Employed >= 2

If either condition fails, the system displays
"Loan Application Rejected" and disables the Calculate Repayment
button. For eligible applicants, repayment is calculated at 14%
annual interest over 2 years using the amortization formula:

```
        P x r x (1 + r)^n
  M = ---------------------
          (1 + r)^n - 1
```

where P is the loan amount, r = 0.14 / 12 (monthly interest rate)
and n = 24 monthly payments. The system displays the Monthly
Repayment and the Total Repayment (monthly repayment x 24).

## 5. Input Validation

The system does not crash on wrong input:

- Empty names are rejected with a warning message.
- `Integer.TryParse` and `Decimal.TryParse` check numeric input.
- Number of passengers and loan amount must be greater than zero.
- Changing income or years employed after approval disables repayment
  until eligibility is checked again, so an old approval cannot be
  reused for different details.

Money values use the `Decimal` data type, which avoids the rounding
errors that binary floating-point types can cause in financial
calculations. Prices and rates are stored as named constants at the
top of each form, so they are easy to find and update.

## 6. Testing

| # | Test Case | Expected Result | Status |
|---|---|---|---|
| 1 | Wrong username or password | "Invalid Login Credentials" | Pass |
| 2 | Correct login (airlineadmin / travel300) | Dashboard opens | Pass |
| 3 | Economy, 2 passengers, Baggage + Meal | Ticket GH₵1,000, Services GH₵360, Subtotal GH₵1,360, VAT GH₵204, Final GH₵1,564.00 | Pass |
| 4 | First Class, 7 passengers, all services | Final GH₵14,490.00 and "Premium Airline Booking Category" | Pass |
| 5 | Income GH₵4,000, 3 years, loan GH₵20,000 | Eligible; Monthly GH₵960.26, Total GH₵23,046.18 | Pass |
| 6 | Income GH₵3,500 exactly, 2 years exactly | Eligible (boundary values) | Pass |
| 7 | Income GH₵3,000, 5 years | "Loan Application Rejected", repayment disabled | Pass |
| 8 | Income GH₵5,000, 1 year | "Loan Application Rejected", repayment disabled | Pass |
| 9 | Empty passenger name | Warning message, no calculation | Pass |
| 10 | Letters typed for number of passengers | Warning message, no crash | Pass |
| 11 | Logout from Dashboard | Returns to Login form | Pass |
| 12 | Back to Dashboard from each module | Returns to Dashboard | Pass |

The project was opened and run in Visual Studio, and all four forms
displayed and worked correctly.

## 7. How to Run

1. Open `AirlineTravelLoanSystem.sln` in Visual Studio.
2. If Visual Studio shows "This project was downloaded from the web",
   click **Trust and Continue**. This is Visual Studio's normal
   security check for downloaded or pendrive projects.
3. Press **F5** or click **Start**.
4. Log in with username `airlineadmin` and password `travel300`.

## 8. Conclusion

The AirlineTravelLoanSystem meets every requirement of Question 8:
secure login with hardcoded credentials, a Dashboard with navigation
and logout, airline ticket billing with classes, per-passenger
services, 15% VAT and premium booking detection, and travel loan
eligibility with amortization-based repayment calculation. Input
validation, clear summaries and commented code make the system
reliable and easy to maintain. Possible future improvements include
a database for storing bookings and loan records, user account
management, and printed receipts.
