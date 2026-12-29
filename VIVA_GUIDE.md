# How to Explain This Project (Viva Guide)

INFT 365 - Question 8 - AirlineTravelLoanSystem
Agyeman David Oti - UEB3219224 - Level 300

Read this before your presentation. If you can say these points in your
own words, you can defend the project.

## 30-second introduction

"My project is an Integrated Airline Ticket Billing and Travel Loan
Management System built with VB.NET Windows Forms. It has four forms:
a Login form for security, a Dashboard for navigation, an Airline
Ticket Billing module, and a Travel Loan module. The billing module
calculates ticket bills with 15% VAT, and the loan module checks
eligibility and calculates monthly repayment using the amortization
formula."

## Form by form

### 1. frmLogin (Part A)
- Two text boxes: username and password. The password box has its
  `PasswordChar` property set to `*`, so the password is masked.
- The correct username (`airlineadmin`) and password (`travel300`)
  are stored as constants in the code - hardcoded, as the question asks.
- `btnLogin_Click` compares what the user typed with the constants
  using `AndAlso`. If both match, the Dashboard opens. If not, a
  `MessageBox` shows "Invalid Login Credentials".
- `Trim()` removes accidental spaces before comparing.

### 2. frmDashboard (Part D)
- Three buttons: Airline Ticket Billing, Travel Loan Management, Logout.
- Each module button creates the form with `New` and opens it with
  `ShowDialog(Me)`. ShowDialog means the Dashboard waits behind it,
  so closing the module brings the user back to the Dashboard.
- Logout closes the Dashboard, which returns the user to the Login
  form that was hidden behind it.

### 3. frmAirlineBilling (Part B)
- Radio buttons for travel class - only one can be selected at a time,
  which is correct because a passenger flies in one class.
- Check boxes for additional services - any combination can be selected.
- Prices are stored as `Decimal` constants at the top of the form,
  for example `EconomyPrice = 500D`. Decimal is used for money
  because it does not have rounding errors like Double.
- Calculation order: ticket charges, additional services
  (per passenger, so multiplied by number of passengers), subtotal,
  VAT at 15%, then final bill.
- `If finalBill > 10000` displays "Premium Airline Booking Category".
- Validation: empty passenger name is rejected, and
  `Integer.TryParse` checks the number of passengers is a whole
  number above zero, so typing letters does not crash the program.

### 4. frmTravelLoan (Part C)
- Collects applicant name, monthly income, years employed and loan amount.
- Eligibility uses `AndAlso`: income must be at least GH₵3,500
  **and** years employed at least 2. Failing either one rejects the loan.
- When rejected, "Loan Application Rejected" is shown and
  `btnCalculateRepayment.Enabled = False` disables the repayment button,
  exactly as the question requires.
- Repayment uses the amortization formula:
  M = P x r x (1 + r)^n / ((1 + r)^n - 1), with r = 0.14 / 12
  (monthly rate) and n = 24 (months in 2 years).
  `Math.Pow` calculates (1 + r)^n.
- Total repayment = monthly repayment x 24.
- Example: a GH₵20,000 loan gives monthly repayment of about
  GH₵960.26 and total repayment of about GH₵23,046.18.

## Likely lecturer questions

**Why Decimal and not Double for money?**
Decimal stores base-10 numbers exactly, so amounts like GH₵1,564.00
do not get small rounding errors. Double is binary floating point.

**Why radio buttons for class but check boxes for services?**
A passenger chooses exactly one class, so radio buttons enforce one
choice. Services are optional and can be combined, so check boxes
allow any combination.

**What is AndAlso and why use it?**
It is a logical AND that stops checking as soon as one condition is
false (short-circuit). Both eligibility conditions must be true.

**How does navigation work?**
Login hides itself and shows the Dashboard with ShowDialog. The
Dashboard opens each module with ShowDialog, so closing a module
returns to the Dashboard. Logout closes the Dashboard and the Login
form reappears.

**What happens if the user types letters instead of numbers?**
`TryParse` returns False instead of crashing, and the program shows
a warning message and puts the cursor back in the box.

**Why is the repayment button disabled at the start?**
Nobody should calculate repayment before eligibility is confirmed.
It is only enabled after the applicant passes the eligibility check,
and it is disabled again if the income or years are changed.

**Where does the program start?**
`Program.vb`, in `Sub Main`, which runs the Login form first with
`Application.Run(New frmLogin())`.

## Demo script (2 minutes)

1. Run the project. Type a wrong password - show the error message.
2. Log in with `airlineadmin` / `travel300`.
3. Open Airline Ticket Billing. Economy, 2 passengers, Extra Baggage
   and In-flight Meal - final bill GH₵1,564.00.
4. Change to First Class, 7 passengers, all services - final bill
   GH₵14,490.00 and the Premium message appears.
5. Back to Dashboard, open Travel Loan. Income 3,000, years 5 -
   rejected, repayment button disabled.
6. Change income to 4,000, years 3, check eligibility - approved.
   Loan 20,000, calculate repayment - monthly about
   GH₵960.26.
7. Back to Dashboard and Logout - back at the Login form.
