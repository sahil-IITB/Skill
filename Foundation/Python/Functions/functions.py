def greet(age, name=""):
    print(f'Hello {name}! You are {age} years old')
    
# greet()

greet(name='Sahil', age=24)
greet(name='Tom', age= 20)


def add(x, y):
    return x + y

print(add(1,2))


def createName(first, last):
    return first + ' ' + last;

first = input('Enter your first name : ')
last = input('Enter your last name : ')

print(f'Your full name is {createName(first, last)}')


