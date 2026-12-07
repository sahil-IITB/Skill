#include<iostream>
using std::string;
using std::cout;
using std::endl;

string concatString(string firstName, string lastName) {
    return firstName + " " + lastName;
}

int main() {
    string firstName = "Sahil";
    string lastName = "Patil";

    string fullName = concatString(firstName, lastName);
    cout << "Your full name is " << fullName << endl;

    return 0;
}