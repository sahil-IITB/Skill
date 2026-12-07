def showBalance(balance):
    print(f'Your Account Balance is Rs. {balance}')

def withdraw(balance, withdrawAmount):
    if withdrawAmount > balance:
        return balance, False
    balance -= withdrawAmount
    return balance, True

def deposit(balance, depositAmount):
    balance += depositAmount

balance = 0
isRunning = True

while isRunning:
    
    print('~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~')
    print('             Banking Program')
    print('1. Show Balance')
    print('2. Withdraw')
    print('3. Deposit')
    print('4. Exit')
    choice = int(input('Enter your choice (1-4) : '))
    
    match choice:
        case 1 : showBalance(balance)
        case 2 : 
            amount = int(input('Enter amount to withdraw : Rs. '))
            status = withdraw(balance, amount)
            
            if status:
                print('Transaction Successful')
                showBalance(balance)
            else:
                print(f'Transaction Unsuccessful! Insufficient Balance!')
        case 3 : 
            amount = int(input('Enter amount to deopsit : Rs. '))
            deposit(balance, amount)
            print('Transaction Successful.')
            showBalance(balance)
        case 4 : isRunning = False
        case _ : print('Invalid choice! Enter a valid choice')
        
print('Thank You!')