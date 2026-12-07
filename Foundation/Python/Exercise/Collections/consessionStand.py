menu = {
    "Pizza" : 5.99,
    "Nachos" : 2.99,
    "Pop-Corn" : 4.99,
    "Fries" : 2.49,
    "Chips" : 3.99,
    "Soda" : 1.99,
    "Lemonade": 2.39
}

cart = []
total = 0

print('~~~~~~~~~~~~~Menu~~~~~~~~~~~~~')
print('Items\t\t\tPrice')
print('~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~')

for key, value in menu.items():
    print(f"{key:11}\t\t${value:.2f}")

print('~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~')

while True:
    food = input("Select an Item. (q to quit) : ")
    if food.lower() == 'q':
        break
    elif food in menu.keys():
        cart.append(food)
        total += menu[food]
    else:
        print('Not in Menu')

print('~~~~~~~~~~~~~Cart~~~~~~~~~~~~~')
print('Items\t\t\tPrice')
print('~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~')

for food in cart:
    print(f'{food:10}\t\t${menu[food]:.2f}')

print('~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~')
print(f'Total Amount is \t${total:.2f}')
print('~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~')
