email = input("Enter your email address: ")

index = email.find("@")
if index == -1:
    print("Invalid email address. It must contain an '@' symbol.")
else:
    print(f"Domain : {email[index+1:]}  Name : {email[:index]}")