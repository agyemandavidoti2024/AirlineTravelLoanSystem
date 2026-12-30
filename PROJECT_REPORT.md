# Project Report

## Integrated Airline Ticket Billing and Travel Loan Management System

| | |
|---|---|
| Student | Agyeman David Oti |
| Index Number | UEB3219224 |
| Level | 300 |
| Course | INFT 365 — Programming with VB.Net |
| Lecturer | Dr. Kwabena Adu |
| Assignment | Individual Assignment — Question 8 |
| Submission Date | 11 January 2027 |

---

## 1. Introduction

An airline ticketing company calculates customers' ticket bills manually,
which causes frequent billing errors. A travel financing institution
processes loan applications with spreadsheets, which causes delays and
inconsistent repayment figures. This project is a single desktop
application that solves both problems: secure login, a dashboard, an
airline ticket billing module, and a travel loan management module,
built with VB.NET Windows Forms.

## 2. Objectives

1. Restrict access to authorised personnel through a login system.
2. Calculate airline ticket bills accurately from travel class, number
   of passengers and optional services, including 15% VAT.
3. Identify premium bookings above GH₵10,000.
4. Assess travel loan eligibility from monthly income and years employed.
5. Compute monthly and total loan repayment at 14% over 2 years using
   the amortization formula.
6. Provide clear navigation between all modules through a dashboard.

## 3. System design

The application is organised in layers so that each part has one job:

- **Forms (presentation)** — LoginForm, DashboardForm,
  AirlineBillingForm, TravelLoanForm, AboutForm and ReceiptForm. Forms
  only collect input and display results; they contain no business rules.
- **Models (data)** — `BillingTransaction` holds one calculated bill;
  `LoanApplication` holds one loan application and its result.
- **Services (business logic)** — `BillingService` holds all ticket and
  service prices, the VAT rate and the premium rule. `LoanService` holds
  the eligibility conditions and the amortization formula.
  `ValidationService` checks input safely. `SessionData` records real
  figures from the current session for the dashboard summaries.
- **Helpers (utilities)** — `ThemeManager` provides the consistent
  colours, fonts and controls used by every form. `ReceiptPrinter`
  builds and prints the billing receipt.

This separation means every rule from the assignment lives in exactly
one place, which makes the system easy to test and to explain.

## 4. How the system works

**Login.** The user enters a username and password (masked). The
hardcoded credentials `airlineadmin` / `travel300` open the dashboard;
anything else displays "Invalid Login Credentials".

**Dashboard.** A sidebar navigates to Airline Ticket Billing, Travel
Loan Management, About and Logout. Summary cards show bills calculated,
loans approved/rejected, and the last bill and repayment from this
session only — no figures are invented.

**Airline Ticket Billing.** The user enters the passenger name, selects
a travel class (Economy GH₵500, Business GH₵900, First Class GH₵1,500
per passenger), enters the number of passengers, and ticks any optional
services (Extra Baggage GH₵100, In-flight Meal GH₵80, Priority Boarding
GH₵120, each per passenger). The system computes ticket charges, service
charges, subtotal, 15% VAT and the final bill, and displays "Premium
Airline Booking Category" when the final bill exceeds GH₵10,000. The
bill can be viewed as a receipt, printed, or saved.

**Travel Loan Management.** The user enters the applicant name, monthly
income, years employed and loan amount. The applicant is eligible only
with income of at least GH₵3,500 and at least 2 years employed;
otherwise "Loan Application Rejected" is displayed and the repayment
button is disabled. For eligible applicants, monthly repayment is
computed with M = P·r·(1+r)ⁿ/((1+r)ⁿ−1), r = 0.14/12, n = 24, and both
monthly and total repayment are displayed.

## 5. Testing

The project was compiled and the calculation logic was tested with the
following cases (all passed):

| Test | Expected | Result |
|---|---|---|
| 2 Economy + Extra Baggage + Meal | Final Bill GH₵1,564.00 | Pass |
| 7 First Class + all services | GH₵14,490.00, premium message | Pass |
| 1 Business, no services | GH₵1,035.00 | Pass |
| Loan GH₵20,000, income GH₵5,000, 3 years | GH₵960.26/month, GH₵23,046.18 total | Pass |
| Income exactly GH₵3,500, exactly 2 years | Eligible | Pass |
| Income GH₵3,000 | Rejected, repayment disabled | Pass |
| 1 year employed | Rejected | Pass |
| Letters / zero / negative / empty inputs | Clear message, no crash | Pass |

## 6. Conclusion

The system meets every requirement of Question 8: secure login with the
specified credentials and message, accurate ticket billing with VAT and
the premium category, loan eligibility with rejection handling, and
amortization-based repayment, all navigated from one dashboard in a
single VB.NET Windows Forms project.
