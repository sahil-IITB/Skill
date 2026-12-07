#include<iostream>
using std::cout;
using std::cin;
using std::endl;
using std::string;

int factorial(int n);

int main() {
    cout << factorial(5) << endl;

    return 0;
}

int factorial(int n){
    if(n == 0 || n == 1){
        return 1;
    }
    else{
        return n * factorial(n - 1);
    }
}