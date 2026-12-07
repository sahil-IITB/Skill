#include<iostream>
using std::cout;
using std::endl;
using std::string;

void bakePizza();
void bakePizza(string topping1);
void bakePizza(string topping1, string topping2);

int main() {
    bakePizza();
    bakePizza("Onion");
    bakePizza("Corn", "Olive");

    return 0;
}

void bakePizza() {
    cout << "Here is your Pizza!" << endl;
}

void bakePizza(string topping1) {
    cout << "Here is your " << topping1 << " pizza!" << endl;
}

void bakePizza(string topping1, string topping2) {
    cout << "Here is your " << topping1 << " and " << topping2 << " pizza!" << endl;
}