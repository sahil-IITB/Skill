age = int(input("Enter your age: "))

if age >= 18:
    print("You are signed up!!")
elif age < 0:
    print("You are not born yet.")
elif age > 100:
    print("You are too old.")
else:
    print("You are not eligible to sign up.")
    
    

response = input("Do you want some food? (Y/N): ")

if response == "Y":
    print("Have some food.")
elif response == "N":
    print("No food for you.")
else:
    print("Invalid response. Please enter Y or N.")
    
name = input("Enter your name: ")

if name == "":
    print("You did not enter a name.")
else:
    print(f"Hello, {name}!")
    
    
for_sale = True

if for_sale:
    print("This item is for sale.")
else:
    print("This item is not for sale.")