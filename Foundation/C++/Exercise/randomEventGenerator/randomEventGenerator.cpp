#include<iostream>
#include<ctime>

int main() {
    using std::cout;
    using std::cin;
    using std::endl;

    srand(time(0));
    
    int randNum = rand() % 5 + 1;

    switch(randNum) {
        case 1:
            cout << "You rolled a 1!" << endl;
            break;
        case 2:
            cout << "You rolled a 2!" << endl;
            break;
        case 3:
            cout << "You rolled a 3!" << endl;
            break;
        case 4:
            cout << "You rolled a 4!" << endl;
            break;
        case 5:
            cout << "You rolled a 5!" << endl;
            break;
        default:
            cout << "Invalid roll." << endl;
    }

    return 0;
}