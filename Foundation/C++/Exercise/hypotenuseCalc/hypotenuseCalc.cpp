#include <iostream>
#include <cmath>

int main() {
    using std::cout;
    using std::cin;

    double a, b, c;
    cout << "Enter the length of side a: ";
    cin >> a;
    cout << "Enter the length of side b: ";
    cin >> b;
    
    c = std::sqrt(std::pow(a, 2) + std::pow(b, 2));
    cout << "The length of the hypotenuse c is: " << c << std::endl;

    return 0;
}