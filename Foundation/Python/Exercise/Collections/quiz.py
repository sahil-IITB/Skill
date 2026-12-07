questions = (
    ('What is the largest ocean on Earth?'),
    ('Which planet is known as the Red Planet?'),
    ('Who painted the Mona Lisa?'),
    ('Which is the tallest animal in the world?'),
    ('What is the currency of the United Kingdom?')
)

options = (
    ("A. Atlantic Ocean", "B. Indian Ocean", "C. Pacific Ocean", "D. Arctic Ocean"),
    ("A. Venus", "B. Mars", "C. Jupiter", "D. Saturn"),
    ("A. Vincent van Gogh", "B. Claude Monet", "C. Pablo Picasso", "D. Leonardo da Vinci"),
    ("A. Elephant", "B. Giraffe", "C. Hippopotamus", "D. Zebra"),
    ("A. Dollar", "B. Euro", "C. Yen", "D. Pound Sterling")
)

answers = ('C', 'B', 'D', 'B', 'D')

guesses = []
score = 0
questionNum = 0


for question in questions:
    print('--------------------------------------------------------------------')
    print(question)
    for option in options[questionNum]:
        print(option)
    
    guess = input("Enter (A, B, C, D) : ").upper()
    guesses.append(guess)
    if guess == answers[questionNum]:
        score += 1
        print('Correct!')
    else:
        print('Incorrect')
        print(f'{answers[questionNum]} is the correct answer')    
    
    questionNum += 1

print('~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~')
print('                     Results                         ')
print('~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~')

print('answers : ', end="\t")
for answer in answers:
    print(answer, end="\t")
print()

print('guesses : ', end="\t")
for guess in guesses:
    print(guess, end="\t")
print()

print(f'Final Score = {score} / {len(questions)}')