#include<iostream>
using std::cout;
using std::cin;
using std::endl;
using std::string;

int main() {
    string foods[5];
    string temp;
    int size = sizeof(foods) / sizeof(foods[0]);

    for(int i = 0; i < size; i++){
        cout << "Enter a food you like or q to exit #" << i + 1 << " : ";
        getline(cin, temp);
        if(temp == "q"){
            break;
        }
        else {
            foods[i] = temp;
        }
    }

    cout << "You Like the following food" << endl;
    for(int i = 0; !foods[i].empty(); i++) {
        cout << foods[i] << endl;
    }

    return 0;
}