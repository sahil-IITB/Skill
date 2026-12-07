#include<iostream>
using std::cout;
using std::cin;
using std::endl;
using std::string;

int main() {
    string name = "Sahil";
    int age = 21;
    bool student = true;

    cout << &name << endl;
    cout << &age << endl;
    cout << &student << endl;

    return 0;
}