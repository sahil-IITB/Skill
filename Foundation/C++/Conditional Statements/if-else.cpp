#include<iostream>

int main() {
    using std::cout;
    using std::cin;
    using std::endl;

    int age;

    cout << "Enter your age : ";
    cin >> age;

    if (age >= 100) {
        cout << "You are too old" << endl;
    }
    else if (age <= 0) {
        cout << "You havent been born yet" << endl;
    }
    else if (age >= 18) {
        cout << "You can enter the site" << endl;
    }
    else {
        cout << "You are under age" << endl;
    }

    return 0;
}