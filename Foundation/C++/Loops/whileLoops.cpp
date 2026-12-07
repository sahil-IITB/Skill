#include<iostream>

int main() {
    using std::cout;
    using std::endl;
    using std::cin;
    using std::string;
    
    string name;

    while(name.empty()) {
        cout << "Enter Your Name : ";
        getline(cin, name);
    }

    cout << "Hello " << name << endl;

    return 0;
}