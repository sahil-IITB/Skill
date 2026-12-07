#include<iostream>

int main() {
    using std::cout;
    using std::cin;
    using std::endl;

    int temperature;
    
    cout << "Enter the temperature : ";
    cin >> temperature;

    char unit;
    cout << "Enter the unit (C for Celsius, F for Fahrenheit) : ";
    cin >> unit;

    if(unit == 'C' || unit == 'c') {
        float fahrenheit  = (temperature * 9.0 / 5.0) + 32;
        cout << temperature << "°C is equal to " << fahrenheit << "°F" << endl; 
    }
    else if(unit == 'F' || unit == 'f') {
        float celsius = (temperature - 32) * 5.0 / 9.0;
        cout << temperature << "°F is equal to " << celsius << "°C" << endl; 
    }
    else {
        cout << "Invalid unit entered." << endl;
    }

    return 0;

}