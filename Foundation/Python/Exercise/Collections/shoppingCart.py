foods = []
prices = []
total = 0

while True:
    food = input('Enter a food to buy. (\'Q\' to quit) : ')
    if food.lower() == 'q':
        break
    foods.append(food)
    price = float(input(f"Enter price of {food} : $ "))
    prices.append(price)

print('-----Cart-----')
for food in foods:
    print(food)
    
for price in prices:
    total += price
    print(f"Your Total $ {total}")