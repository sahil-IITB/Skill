// C++ credit card validator program

// 1. Add all digits in the odd places from right to left
// 2. Double every second digit from right to left.
// (If result is a two-digit number,
// add the two-digit number together to get a single digit.)
// 3. Sum the totals of steps 2 & 3
// 4. If sum is divisible by 10, the credit card # is valid

#include<iostream>
using std::cout;
using std::cin;
using std::endl;
using std::string;

int main() {
    string cardNumber = "5127880999999990";
    int oddSum = 0;
    int evenSum = 0;
    int temp;

    for(int i = cardNumber.length() - 1; i >= 0; i -= 2) {
        oddSum += (cardNumber[i] - '0');
    }

    for(int i = cardNumber.length() - 2; i >= 0; i -= 2) {
        temp = (cardNumber[i] - '0') * 2;
        if(temp < 10){
            evenSum += temp;
        }
        else {
            evenSum += (1 + temp % 10);
        }
    }

    int totalSum = oddSum + evenSum;
    if(totalSum % 10 == 0){
        cout << "Valid Card" << endl;
    }
    else{
        cout << "Invalid Card" << endl;
    }

    return 0;
}