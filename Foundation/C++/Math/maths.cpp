#include <iostream>
#include <cmath>

int main() {

    using std::cout;
    using std::endl;

    double x = 4;
    double y = 5;
    double z;

    z = std::max(x, y);

    cout << "The maximum of " << x << " and " << y << " is: " << z << endl;

    z = std::min(x, y);
    cout << "The minimum of " << x << " and " << y << " is: " << z << endl;

    z = std::pow(x, y);
    cout << x << " raised to the power of " << y << " is: " << z << endl;

    z = std::sqrt(x);
    cout << "The square root of " << x << " is: " << z << endl;

    z = std::abs(-x);
    cout << "The absolute value of " << -x << " is: " << z << endl;

    z = std::round(3.6);
    cout << "The rounded value of 3.6 is: " << z << endl;

    z = std::floor(3.6);
    cout << "The floor value of 3.6 is: " << z << endl;

    z = std::ceil(3.2);
    cout << "The ceiling value of 3.2 is: " << z << endl;

    return 0;
}