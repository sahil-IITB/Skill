fruits = ['apple', 'pineapple', 'banana', 'coconut']

print(fruits)

print(fruits[0])
print(fruits[:2])
print(fruits[::2])

for fruit in fruits:
    print(fruit)
    
# print(dir(fruits))
# print(help(fruits))

print(len(fruits))

fruits[0] = 'mango'

print(fruits)

fruits.append('apple')
print(fruits)

fruits.remove('apple')
print(fruits)

fruits.insert(2, 'lichi')
print(fruits)

fruits.sort()
print(fruits)

fruits.reverse()
print(fruits)

print(fruits.index('mango'))

print(fruits.count('mango'))

fruits.clear()
print(fruits)