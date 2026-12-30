# Viva Guide — Question 8

Likely questions Dr. Adu may ask, with short answers in your own words.
Practise saying each answer out loud once or twice.

## About the system

**Q: What does your system do?**
It is an integrated desktop system with two modules behind one login:
airline ticket billing and travel loan management. The login protects the
financial records, the dashboard navigates to each module, and logout
returns to the login form.

**Q: Why is it one project with separate forms?**
The assignment requires all modules in a single VB.NET Windows Forms
project, with a separate form for each module. Each form is one class in
the Forms folder.

**Q: How is your code organised?**
In layers. Forms are only the screens — they collect input and display
results. Models are plain classes that hold data, like one bill or one
loan. Services contain all the business rules — prices, VAT, eligibility
and the repayment formula. Helpers hold shared things like colours and
receipt printing. So if a price changes, I change it in one place:
BillingService.

## Login (Part A)

**Q: How does the login work?**
The username and password are compared with the hardcoded values
`airlineadmin` and `travel300`. If they match, the dashboard opens. If
not, the system displays "Invalid Login Credentials". The password box
masks the characters using `UseSystemPasswordChar`.

**Q: Is hardcoded login secure?**
For this assignment it is what was required. In a real system the
credentials would be stored hashed in a database, never in code.

## Billing (Part B)

**Q: Walk me through a bill calculation.**
Ticket Charges = ticket price × number of passengers. The selected
services are added together and multiplied by the number of passengers,
because services are charged per passenger. Subtotal is the two added
together, VAT is 15% of the subtotal, and the final bill is subtotal
plus VAT. Example: 2 Economy passengers with Extra Baggage and In-flight
Meal — tickets GH₵1,000, services (100+80)×2 = GH₵360, subtotal
GH₵1,360, VAT GH₵204, final bill GH₵1,564.00.

**Q: When does the premium message appear?**
When the final bill is more than GH₵10,000. The service sets an
`IsPremium` flag, and the form displays "Premium Airline Booking
Category". Example: 7 First Class passengers with all services gives
GH₵14,490.00, so the message shows.

**Q: Why radio buttons for class and checkboxes for services?**
A passenger travels in exactly one class, so radio buttons allow only
one selection. Services are optional and can be combined, so checkboxes
fit.

## Travel loan (Part C)

**Q: Who is eligible for the loan?**
An applicant with monthly income of at least GH₵3,500 **and** at least
2 years employed. Both conditions must hold — I used `AndAlso`, so if
either fails, the application is rejected, "Loan Application Rejected"
is displayed, and the Calculate Repayment button is disabled.

**Q: Explain the repayment formula.**
It is the amortization formula M = P·r·(1+r)ⁿ / ((1+r)ⁿ − 1). P is the
loan amount, r is the monthly interest rate, 0.14 divided by 12, and n
is 24 monthly payments. For GH₵20,000 the monthly repayment is
GH₵960.26 and the total over 24 months is GH₵23,046.18. The difference
from GH₵20,000 is the interest.

**Q: Why do you convert to Double inside the formula?**
`Math.Pow` works with Double for the power (1+r)ⁿ. Money is kept as
Decimal everywhere else because Decimal avoids rounding errors with
currency; only the power calculation uses Double, then the result is
converted back to Decimal.

## General programming questions

**Q: How do you stop the program crashing on bad input?**
Every input is validated before any calculation. `ValidationService`
uses `Integer.TryParse` and `Decimal.TryParse`, which return False
instead of throwing an error, so I can show a clear message like
"Number of passengers must be a whole number of 1 or more."

**Q: What is Option Strict On for?**
It forces me to convert types explicitly, which catches mistakes at
compile time instead of at runtime — for example I cannot accidentally
put text into a number variable.

**Q: How does navigation work?**
The login form hides itself and shows the dashboard. The dashboard opens
each module with `ShowDialog`, so you finish with one module before
returning. Logout closes the dashboard, which brings the login form
back.

**Q: What would you improve with more time?**
Save bills and loan applications to a database, add user accounts
instead of hardcoded login, and add reports. The layered structure
makes that easier because the rules are already separate from the forms.
