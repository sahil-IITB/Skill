doubles = []

for x in range(1, 11):
    doubles.append(x * 2)

print(doubles)

triples = [x * 3 for x in range(1, 11)]
print(triples)

fruits = ['apple', 'orange', 'banana', 'coconut']

fruits = [fruit.upper() for fruit in fruits]
print(fruits)

fruitChars = [fruit[0] for fruit in fruits]
print(fruitChars)

import random

numbers = [random.randint(-10, 10) for _ in range(10)]
print(numbers)

positiveNumbers = [number for number in numbers if number >= 0]
print(positiveNumbers)

negativeNumbers = [number for number in numbers if number < 0]
print(negativeNumbers)

evenNumbers = [number for number in numbers if number % 2 == 0]
print(evenNumbers)

oddNumbers = [number for number in numbers if number % 2 == 1]
print(oddNumbers)