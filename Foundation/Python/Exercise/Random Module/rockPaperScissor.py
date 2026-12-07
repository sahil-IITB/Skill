#                  Computer  
# User      Rock    Paper   Scissor
# Rock        0      -1         1
# Paper       1       0        -1
# Scissor    -1       1         0

import random

choices = ('Rock', 'Paper', 'Scissors')
scores = (
    (0, -1, 1),
    (1, 0, -1),
    (-1, 1, 0)
)


userScore = 0
compScore = 0


while True:
    print('~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~')
    print('Rock\t\t\tPaper\t\t\tScissor')
    print('~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~')
    
    userChoice = int(input('1.Rock\n2.Paper\n3.Scissor\nEnter Your Choice : '))
    userChoice -= 1
    
    if userChoice < 0 or userChoice > 2:
        print('Enter a valid Choice!!')
        continue
    
    compChoice = random.randint(0, 2)
    
    print()
    print('Comp Choice\t\t\t\tYour Choice')
    print(f'{choices[compChoice]}\t\t\t\t{choices[userChoice]}')
    
    if scores[userChoice][compChoice] == 1:
        print(f'You Won !!')
        userScore += scores[userChoice][compChoice]
    elif scores[userChoice][compChoice] == -1:
        print(f'You Lost!')
        compScore -= scores[userChoice][compChoice]
    else:
        print('Its a Draw!')
        
    print('~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~')
    print('Scores')
    print(f'Computer : {compScore}\t\tYou : {userScore}')
    print('~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~')

    play = input('Press Q to quit. Any other key to continue playing : ')
    if play.lower() == 'q':
        break
    
print('~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~')
print('\t\t\t\tThank you For Playing')
print('~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~')