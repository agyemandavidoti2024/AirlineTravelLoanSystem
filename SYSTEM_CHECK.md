# System Check - Question 8 Requirement Audit

AirlineTravelLoanSystem - Agyeman David Oti - UEB3219224 - Level 300
INFT 365 Programming with VB.Net - Dr. Kwabena Adu

Every requirement in Question 8 was checked against the code.

## Part A - Login
- [x] Username and password boxes, password masked with `*`
- [x] Hardcoded credentials: `airlineadmin` / `travel300`
- [x] Correct login opens the Dashboard
- [x] Wrong login shows exactly "Invalid Login Credentials"

## Part B - Airline Ticket Billing
- [x] Passenger name, travel class, number of passengers
- [x] Economy GH₵500, Business GH₵900, First Class GH₵1,500 per passenger
- [x] Extra Baggage GH₵100, In-flight Meal GH₵80, Priority Boarding GH₵120
- [x] Ticket Charges = price x passengers
- [x] Additional Services = selected services x passengers
- [x] Subtotal, VAT 15%, Final Bill displayed separately
- [x] Final Bill over GH₵10,000 shows "Premium Airline Booking Category"

## Part C - Travel Loan
- [x] Applicant name, monthly income, years employed, loan amount
- [x] Eligible only if income >= GH₵3,500 AND years employed >= 2
- [x] Rejected shows "Loan Application Rejected" and disables repayment
- [x] 14% annual interest, 2 years, r = 0.14 / 12, n = 24
- [x] Amortization formula with `Math.Pow`
- [x] Monthly Repayment and Total Repayment displayed

## Part D - Dashboard and Instructions
- [x] Buttons to Airline Billing, Travel Loan and Logout
- [x] Logout returns to the Login form
- [x] One project named AirlineTravelLoanSystem, separate form per module
- [x] Code commented throughout
- [x] Pushed to GitHub: https://github.com/agyemandavidoti2024/AirlineTravelLoanSystem

## Verified test results
| Test | Expected | Result |
|---|---|---|
| Economy, 2 passengers, Baggage + Meal | Final GH₵1,564.00 | Pass |
| First Class, 7 passengers, all services | Final GH₵14,490.00 + Premium message | Pass |
| Income 4,000, 3 years, loan 20,000 | Monthly GH₵960.26, Total GH₵23,046.18 | Pass |
| Income 3,000, 5 years | Rejected, repayment disabled | Pass |
| Income 5,000, 1 year | Rejected, repayment disabled | Pass |
| Empty name / letters for passengers | Warning message, no crash | Pass |

## Design polish (senior developer pass)
- Consistent navy header with orange accent stripe on every form
- Hover effect on all buttons, cursor starts in the first input box
- Enter key confirms (Calculate / Check Eligibility / Login),
  Esc key goes back (Back to Dashboard / Exit)
- Bill and loan summaries on a tinted panel, final amount highlighted
- Summary names the selected services; loan summary shows amount and terms
- Changing income or years after approval disables repayment until
  eligibility is checked again, so an old approval cannot be reused
