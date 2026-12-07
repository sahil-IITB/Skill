#include<iostream>
using std::cout;
using std::cin;
using std::endl;
using std::string;

int main() {
    string cars [][3] = {
        {"Mustang", "Escape", "F-150"},
        {"Corvette", "Equonix", "Silverado"},
        {"Challenger", "Durango", "Ram 1500"}
    };

    int rows = sizeof(cars) / sizeof(cars[0]);
    int cols = sizeof(cars[0]) / sizeof(cars[0][0]);

    for(int i = 0; i < rows; i++){
        for(int j = 0; j < cols; j++){
            cout << cars[i][j] << "  ";
        }
        cout << endl;
    }

    return 0;
}