#include<iostream>
#include<limits>
using std::cout;
using std::cin;
using std::endl;
using std::string;


void showBalance(double balance);
double deposit();
double withdraw(double balance);

int main(){
    double balance = 0;
    int choice;
    bool isRunning = true;

    while(isRunning) {
        cout << "~~~~~~~~~~~~~~~~" << endl;
        cout << "Banking Program" << endl;
        cout << "~~~~~~~~~~~~~~~~" << endl;
        cout << "1. Show Balance" << endl;
        cout << "2. Deposit Money" << endl;
        cout << "3. Withdraw Money" << endl;
        cout << "4. Exit" << endl;
        cout << "Enter Your Choice : ";
        cin >> choice;

        if (!(cin >> choice)) {
            cout << "Invalid input! Please enter a number.\n";

            cin.clear();
            cin.ignore(std::numeric_limits<std::streamsize>::max(), '\n');
            continue;
        }

        cin.ignore(std::numeric_limits<std::streamsize>::max(), '\n');

        switch(choice){
            case 1: showBalance(balance);
                    break;
            case 2: balance += deposit();
                    showBalance(balance);
                    break;
            case 3: balance -= withdraw(balance);
                    showBalance(balance);
                    break;
            case 4: cout << "Thank You!" << endl;
                    isRunning = false;
                    break;
            default: cout << "Enter a Valid Choice (1-4)" << endl;
        }
    }
    return 0;
}

void showBalance(double balance) {
    cout << "Your Current Available Balance is Rs. " << balance << endl;
}

double deposit() {
    double depositAmount;

    cout << "Enter your deposit amount Rs. ";
    cin >> depositAmount;

    if(depositAmount <= 0) {
        cout << "Transaction Failed !! Enter a Valid Amount!!";
        return 0;
    }

    return depositAmount;
}

double withdraw(double balance) {
    double withdrawAmount;

    cout << "Enter your withdraw amount Rs. ";
    cin >> withdrawAmount;

    if(withdrawAmount > balance) {
        cout << "Insufficient Balance !" << endl;
        return 0;
    }
    if(withdrawAmount <= 0) {
        cout << "Enter a valid amount!" << endl;
        return 0;
    }

    return withdrawAmount;
}