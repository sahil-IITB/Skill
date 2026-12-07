fruits = ['apple', 'pineapple', 'orange', 'banana']
vegetables = ['celery', 'tomato', 'carrots', 'potato']
meats = ['chicken', 'fish', 'pork']

groceries = [fruits, vegetables, meats]

print(groceries)

print(groceries[1])

print(groceries[0][2])

for collection in groceries:
    print(collection)
    
for collection in groceries:
    for food in collection:
        print(food, end=" ")
    print()
