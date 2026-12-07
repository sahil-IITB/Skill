import random

limit = 0
guess = 0
tries = 0

print('~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~')
print('\t\tNumber Guessing Game')
print('~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~')


while True:
    print('~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~')
    print('\t\tSelect Difficulty')
    print('~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~')
    print('1. Easy = Range(1-100)')
    print('2. Medium = Range(1-1000)')
    print('3. Hard = Range(1-10000)')
    print()
    difficulty = int(input('Select Difficulty (1, 2, 3): '))
    
    if difficulty == 1:
        limit = 100
        break
    elif difficulty == 2:
        limit = 1000
        break
    elif difficulty == 3:
        limit = 10000
        break
    else:
        print('Enter Valid Difficulty!!')
        
number = random.randint(0, limit)

while True:
    print()
    guess = input('Enter your guess : ')
    tries += 1
    if not guess.isdigit() or int(guess) > limit or int(guess) < 0:
        print(f'Enter Number between 0-{limit}')
        continue
    else:
        guess = int(guess)
    
    if guess == number:
        print(f'You guessed {number} number correctly in {tries} tries.')
        break
    elif guess < number:
        print('Number is higher')
    else:
        print('Number is lesser')
    