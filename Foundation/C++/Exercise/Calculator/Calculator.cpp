#include<iostream>

int main() {
    using std::cout;
    using std::cin;
    using std::endl;

    float a, b, result;
    char op;
    cout << "Enter first number: ";
    cin >> a;
    cout << "Enter second number: ";
    cin >> b;
    cout << "Enter operator (+, -, *, /): ";
    cin >> op;

    switch (op) {
        case '+':
            result = a + b;
            cout << "Result: " << result << endl;
            break;
        case '-':
            result = a - b;
            cout << "Result: " << result << endl;
            break;
        case '*':
            result = a * b;
            cout << "Result: " << result << endl;
            break;
        case '/':
            if (b != 0) {
                result = a / b;
                cout << "Result: " << result << endl;
            } else {
                cout << "Error: Division by zero" << endl;
            }
            break;
        default:
            cout << "Invalid operator" << endl;
    }

}