#include<iostream>

int main() {
    using std::cout;
    using std::cin;
    using std::endl;

    float temperature;
    cout << "Enter the temperature in Celsius: ";
    cin >> temperature;

    if(temperature > 0 && temperature < 30) {
        cout << "The temperature is moderate." << endl;
    }
    else if(temperature <= 0 || temperature >= 30) {
        cout << "The temperature is extreme." << endl;
    }

    bool isRaining = true;
    
    cout << bool(!isRaining) << endl; // Output: 0 (false)
    return 0;
}