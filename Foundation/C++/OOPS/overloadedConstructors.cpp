#include<iostream>
using std::cout;
using std::cin;
using std::endl;
using std::string;

class Pizza{
    public:
        string topping1;
        string topping2;

    Pizza(){}
    
    Pizza(string topping1){
        this->topping1 = topping1;
    }

    Pizza(string topping1, string topping2){
        this->topping1 = topping1;
        this->topping2 = topping2;
    }
};

int main() {
    Pizza pizza1("Pepperoni");

    cout << "Pizza 1 Topping 1: " << pizza1.topping1 << endl;

    Pizza pizza2("Mushroom", "Onion");
    cout << "Pizza 2 Topping 1: " << pizza2.topping1 << endl;
    cout << "Pizza 2 Topping 2: " << pizza2.topping2 << endl;

    Pizza pizza3;

    return 0;
}