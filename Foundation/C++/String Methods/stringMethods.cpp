#include<iostream>

int main() {
    using std::cout;
    using std::cin;
    using std::endl;
    using std::string;
    using std::getline;

    string name;
    cout << "Enter your name: ";
    getline(cin, name);

    if(name.empty()){
        cout << "You must enter a name." << endl;
    }
    else if(name.length() > 12){
        cout << "Your name cannot be longer than 12 characters." << endl;
    }
    else {
        cout << "Welcome, " << name << "!" << endl;
    }

    name.append("@gmail.com");
    cout << "Your email is: " << name << endl;

    cout << "The first character of your name is: " << name.at(0) << endl;

    name.insert(0, "User: ");
    cout << "Your name with prefix is: " << name << endl;

    return 0;
}