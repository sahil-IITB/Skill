username = input("Enter a username: ")

if len(username) > 12 or username.find(" ") != -1 or not username.isalpha():
    print("Invalid username. It must be 12 characters or less, contain no spaces, and only alphabetic characters.")
else:
    print("Valid username.")