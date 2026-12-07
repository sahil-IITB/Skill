item = input('Enter item : ')
price = float(input("Enter Price : Rs."))
quantity = int(input('Enter Quantity : '))

total = price * quantity

print(f"{quantity} x {price}")
print(f"Total Bill : Rs.{total}")