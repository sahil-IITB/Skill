#include<iostream>
using std::cout;
using std::cin;
using std::endl;
using std::string;

void walk(int steps);

int main() {
    walk(10);

    return 0;
}

void walk(int steps){
    // for(int i = 0; i < steps; i++){
    //     cout << "Step !!"<< endl;
    // }

    if(steps > 0){
        cout << "Step !!" << endl;
        walk(steps - 1);
    }
}