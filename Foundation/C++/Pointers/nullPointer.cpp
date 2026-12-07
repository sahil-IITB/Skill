#include<iostream>
using std::cout;
using std::cin;
using std::endl;
using std::string;

int main() {
    
    int *ptr = nullptr;
    int x = 23;

    ptr = &x;

    if(ptr != nullptr){
        cout << *ptr << endl;
    }

    return 0;
}