#include <iostream>

int main(){
    using std::cout;
    using std::cin;
    using std::endl;
    using std::string;
    using std::getline;

    string name;

    cout << "Enter Your Name : ";
    // cin >> name;
    getline(cin >> std::ws, name);

    cout << "Your name is " << name << endl;

    return 0;
}