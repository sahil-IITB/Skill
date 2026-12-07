#include<iostream>
using std::cout;
using std::cin;
using std::endl;

void happyBirthday(std::string name, int age) {
    cout << "Happy Birthday to " << name << "!!" << endl;
    cout << "Happy Birthday to " << name << "!!" << endl;
    cout << "Happy Birthday dear " << name << "!!" << endl;
    cout << "Happy Birthday to  " << name << "!!" << endl << endl;
    
    cout << "You are " << age << " years old" << endl;
}

int main() {

    std::string name = "Sahil";
    int age = 24;
    happyBirthday(name, age);
    happyBirthday(name, age);
    return 0;
}