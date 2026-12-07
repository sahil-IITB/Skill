#include<iostream>
using std::cout;
using std::cin;
using std::endl;
using std::string;

enum Day {
    sunday = 0,
    monday = 1,
    tuesday = 2,
    wednesday = 3,
    thursday = 4,
    friday = 5,
    saturday = 6
};

int main() {
    Day today = sunday;

    switch (today)
    {
    case sunday:
        cout << "It is Sunday" << endl;
        break;
    case monday:
        cout << "It is Monday" << endl;
        break;
    case tuesday:
        cout << "It is Tuesday" << endl;
        break;
    case wednesday:
        cout << "It is Wednesday" << endl;
        break;
    case thursday:
        cout << "It is Thursday" << endl;
        break;
    case friday:
        cout << "It is Friday" << endl;
        break;
    case saturday:
        cout << "It is Saturday" << endl;
        break;
    default:
        break;
    }

    return 0;
}