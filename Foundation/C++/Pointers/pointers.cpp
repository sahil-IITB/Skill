#include<iostream>
using std::cout;
using std::cin;
using std::endl;
using std::string;

int main() {
    string name = "Sahil";

    string *pName = &name;

    cout << "Address : " << pName << endl;
    cout << "Value : " << *pName << endl;

    int age = 24;
    int *pAge = &age;

    cout << "Address : " << pAge << "\nValue : " << *pAge << endl;

    string freePizza[5] = {"pizza1", "pizza2", "pizza3", "pizza4", "pizza5"};
    string *pPizza = freePizza;

    cout << *pPizza << endl;
    
    return 0;
}