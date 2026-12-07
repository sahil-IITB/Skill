name = input("Enter your name: ")

result = len(name)
print("The length of your name is:", result)

result = name.find(" ")
print("The index of the first space in your name is:", result)

result = name.rfind(" ")
print("The index of the last space in your name is:", result)

result = name.capitalize()
print("Your name with the first letter capitalized is:", result)

result = name.upper()
print("Your name in uppercase is:", result)

result = name.lower()
print("Your name in lowercase is:", result)

result = name.isdigit()
if result:
    print("Your name contains only digits.")
else:
    print("Your name does not contain only digits.")

result = name.isalpha()
if result:
    print("Your name contains only alphabetic characters.")
else:
    print("Your name does not contain only alphabetic characters.")
    
phone_number = input("Enter your phone number: ")

result = phone_number.count("-")
print("The number of hyphens in your phone number is:", result)