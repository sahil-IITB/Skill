#include<iostream>

int main() {
    using std::cout;
    using std::endl;
    using std::cin;
    using std::string;

    int number;

    do {
        cout << "Enter a positive number : ";
        cin >> number;
    }while(number <= 0);

    cout << "You entered : " << number << endl;

}