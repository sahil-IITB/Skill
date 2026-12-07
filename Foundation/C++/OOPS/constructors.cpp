#include<iostream>
using std::cout;
using std::cin;
using std::endl;
using std::string;

class Student{
    public:
        string name;
        int age;
        double gpa;

    Student(string name, int age, double gpa){
        this->name = name;
        this->age = age;
        this->gpa = gpa;
    }
};

int main() {
    Student student1("John", 20, 3.5);

    cout << "Name: " << student1.name << endl;
    cout << "Age: " << student1.age << endl;
    cout << "GPA: " << student1.gpa << endl;
    return 0;
}