#include<iostream>

int main() {
    using std::cout;
    using std::cin;
    using std::endl;

    int num;

    cout << "Enter a number: ";
    cin >> num;

    num > 0 ? cout << "The number is positive" << endl : cout << "The number is negative or zero" << endl;

    num % 2 ? cout << "The number is odd" << endl : cout << "The number is even" << endl;

    bool hungry = true;
    hungry ? cout << "You are hungry" << endl : cout << "You are not hungry" << endl;
    cout << "You are " << (hungry ? "hungry" : "not hungry") << endl;

    return 0;
}