import random

number = random.randint(1, 100)
print(number)

number = random.random()
print(number)

options = ('Rock', 'Paper', 'Scissor')
print(random.choice(options))

cards = ['2', '3', '4', '5', '6', '7', '8', '9', '10', 'J', 'Q', 'K', 'A']
print(cards)
random.shuffle(cards)
print(cards)