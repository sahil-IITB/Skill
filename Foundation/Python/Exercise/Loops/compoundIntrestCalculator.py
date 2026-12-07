principal = 0
rate = 0
time = 0

while principal <= 0:
    principal = float(input("Enter the principal amount (greater than 0): "))
    if principal <= 0:
        print("Principal amount must be greater than 0. Please try again.")

while rate <= 0:
    rate = float(input("Enter the annual interest rate (greater than 0): "))
    if rate <= 0:
        print("Interest rate must be greater than 0. Please try again.")

while time <= 0:
    time = int(input("Enter the number of years (greater than 0): "))
    if time <= 0:
        print("Time must be greater than 0. Please try again.")

compound_interest = principal * (1 + rate / 100) ** time
print(f"The compound interest after {time} years is: $100{compound_interest:.2f}")