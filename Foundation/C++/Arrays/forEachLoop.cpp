#include<iostream>
using std::string;
using std::cout;
using std::endl;

int main() {
    string students[] = {"Sahil", "Sneha", "Bhavya", "Sushant"};

    for(string student : students) {
        cout << student << endl;
    }

    int grades [] = {92, 89, 68, 73};
    for(int grade : grades) {
        cout << grade << endl;
    }

    return 0;
}