#include<iostream>
using std::cout;
using std::cin;
using std::endl;
using std::string;

template<typename T, typename U>
auto max(T a, U b){
    return (a > b) ? a : b;
}

int main() {
    cout << max(10, 20) << endl;
    cout << max(10.5, 20.5) << endl;
    cout << max(10, 20.5) << endl;
    return 0;
}