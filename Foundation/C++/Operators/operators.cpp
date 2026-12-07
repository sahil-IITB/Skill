#include <iostream>

int main(){
    using std::cout;
    using std::endl;

    int students = 5;

    // Addition
    students = students + 3;
    cout << students << endl;
    students += 3;
    cout << students << endl;
    students++;
    cout << students << endl;

    // Subtraction
    students = students - 4;
    cout << students << endl;
    students -= 4;
    cout << students << endl;
    students--;
    cout << students << endl;

    // Multiplication
    students = students*2;
    cout << students << endl;
    students *= 2;
    cout << students << endl;

    // Division
    students = students / 2;
    cout << students << endl;
    students /= 2;
    cout << students << endl;

    // Moduolo
    students %= 5;
    cout << students << endl;

    return 0;
}