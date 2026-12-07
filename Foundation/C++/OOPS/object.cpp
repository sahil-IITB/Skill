#include<iostream>
using std::cout;
using std::cin;
using std::endl;
using std::string;

class Human{
    public:
        string name = "Test";
        string occupation = "Test";
        int age = 0;

        void eat(){
            cout << name << " is eating" << endl;
        }

        void drink(){
            cout << name << " is drinking" << endl;
        }

        void sleep(){
            cout << name << " is sleeping" << endl;
        }
};

int main() {
    Human person;
    person.name = "John";
    person.occupation = "Engineer";
    person.age = 30;

    person.eat();
    person.drink();
    person.sleep();

    Human person2;
    person2.eat();
    person2.drink();
    person2.sleep();

    return 0;
}