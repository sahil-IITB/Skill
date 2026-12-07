#include<iostream>
using std::cout;
using std::endl;
using std::string;

int main() {
    string car[] = {"Toyota", "Mercedes", "Suzuki"};

    car[0] = "Honda";
    cout << car[0] << endl;
    cout << car[1] << endl;
    cout << car[2] << endl;

    for(int i = 0; i < sizeof(car)/sizeof(string); i++) {
        cout << car[i] << endl;
    }

    return 0;
}