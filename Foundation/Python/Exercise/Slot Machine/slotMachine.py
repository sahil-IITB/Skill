import random

def spin():
    symbols = ['🍒', '🍉', '🍋', '🔔', '🌟']
    
    return [random.choice(symbols) for _ in range(3)]

def printRow(row):
    print('*************')
    print(" | ".join(row))
    print('*************')
    print()

def getPayout(row, bet):
    if row[0] == row[1] == row[2]:
        if row[0] == '🍒':
            return bet * 5
        elif row[0] == '🍉':
            return bet * 10
        elif row[0] == '🍋':
            return bet * 25
        elif row[0] == '🔔':
            return bet * 50
        elif row[0] == '🌟':
            return bet * 100
    elif row[0] == row[1] or row[0] == row[2]:
        if row[0] == '🍒':
            return bet * 1
        elif row[0] == '🍉':
            return bet * 2
        elif row[0] == '🍋':
            return bet * 3
        elif row[0] == '🔔':
            return bet * 5
        elif row[0] == '🌟':
            return bet * 10
    elif row[1] == row[2]:
        if row[1] == '🍒':
            return bet * 1
        elif row[1] == '🍉':
            return bet * 2
        elif row[1] == '🍋':
            return bet * 3
        elif row[1] == '🔔':
            return bet * 5
        elif row[1] == '🌟':
            return bet * 10
    else:
        return 0

def main():
    balance = 100
    
    print('~~~~~~~~~~~~~~~~~~~~~~~~~~')
    print('Welcome to Py-Slot')
    print('Symbols : 🍒 🍉 🍋 🔔 🌟') 
    print('~~~~~~~~~~~~~~~~~~~~~~~~~~')
    
    while balance > 0:
        print(f'Current balance : Rs. {balance}')
        
        bet = input('Place your bet : Rs. ')
        
        if not bet.isdigit():
            print('Please enter a valid number!')
            continue
        
        bet = int(bet)
        if bet > balance:
            print(f'Insufficient balance!')
            continue
        
        if bet <= 0:
            print('Bet must be greater than 0!')
            continue
        
        balance -= bet
        
        row = spin()
        print('Spinning....\n')
        printRow(row)
        
        payout = getPayout(row, bet)
        if payout > 0:
            print(f'You won Rs. {payout}')
        else:
            print('You lost the round')
        
        balance += payout
        
        playAgain = input('Do you want to spin again (Y/N) : ').upper()
        if playAgain != 'Y':
            break
    
    print(f'Game Over! Your final balance Rs .{balance}')

if __name__ == '__main__':
    main()