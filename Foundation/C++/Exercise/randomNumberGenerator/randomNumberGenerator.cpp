#include<iostream>

int main() {
    using std::cout;
    using std::cin;
    using std::endl;

    srand(time(NULL));

    int num = rand() % 6 + 1; // Generate a random number between 1 and 6

    cout << num << endl;

    return 0;
}