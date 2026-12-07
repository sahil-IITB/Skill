#include<iostream>

int main() {
    using std::cout;
    using std::endl;
    using std::cin;
    using std::string;

    for(int i = 0; i < 3; i++) {
        for(int x = 1; x < 10; x++) {
            cout << x;
        }
        cout << endl; // Move to the next line after each inner loop iteration
    }
    return 0;
}