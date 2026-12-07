#include<iostream>
using std::cout;
using std::cin;
using std::endl;
using std::string;

int main() {
    int *pNum = nullptr;

    pNum = new int;

    *pNum = 21;

    cout << "Address : " << pNum << endl;
    cout << "Value : " << *pNum << endl;

    delete pNum;



    char *pGrades = nullptr;
    int size;

    cout << "HOw many grades to enter in ? : ";
    cin >> size;
    pGrades = new char[size];

    for(int i = 0; i < size; i++){
        cout << "Enter grade #" << i + 1 << ": ";
        cin >> pGrades[i];
    }

    for(int i = 0; i < size; i++){
        cout << pGrades[i] << "  ";
    }

    delete[] pGrades;
    cout << endl;

    return 0;
}