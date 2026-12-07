#include<iostream>
using std::cout;
using std::cin;
using std::endl;
using std::string;

int main() {
    const int SIZE = 100;
    string foods[SIZE];

    fill(foods, foods+SIZE, "Pizza");

    for(string food : foods){
        cout << food << endl;
    }

    return 0;
}