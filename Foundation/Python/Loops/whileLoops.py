name = input("Enter your name: ")

while name == "":
    print("Name cannot be empty. Please enter a valid name.")
    name = input("Enter your name: ")
print("Hello,", name)

age = int(input("Enter your age: "))

while age < 0:
    print("Age cannot be negative. Please enter a valid age.")
    age = int(input("Enter your age: "))
print("You are", age, "years old.")