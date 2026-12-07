# Python credit card validator program

# 1. Remove any '-' or ' '
# 2. Add all digits in the odd places from right to left
# 3. Double every second digit from right to left.
# (If result is a two-digit number,
# add the two-digit number together to get a single digit.)
# 4. Sum the totals of steps 2 & 3
# 5. If sum is divisible by 10, the credit card # is valid

def sumDigits(num):
    sum = 0
    while num:
        sum += num % 10
        num //= 10
    return sum


def creditCardValidator(cardNumber):
    cardNumber = cardNumber.replace('-', '')
    cardNumber = cardNumber.replace(' ', '')
    
    oddSum = 0
    evenSum = 0
    for x in reversed(range(len(cardNumber))):
        if x % 2 == 1:
            oddSum += int(cardNumber[x])
        else:
            num = int(cardNumber[x]) * 2
            if not num // 10 == 0:
                num = sumDigits(num)
            evenSum += num
    
    sumTotal = oddSum + evenSum
    if not sumTotal % 10:
        print('Card is valid')
    else:
        print('Card not valid')
    
creditCardValidator("5127 8809 9999 9990")