#include<iostream>
using std::cout;
using std::cin;
using std::endl;
using std::string;

struct Student{
    string name;
    double gpa;
    bool enrolled;
};

int main() {
    Student student1;
    student1.name = "Sahil Patil";
    student1.gpa = 9.5;
    student1.enrolled = true;

    Student student2;
    student2.name = "John Doe";
    student2.gpa = 8.5;
    student2.enrolled = false;

    cout << "Student 1: " << student1.name << ", GPA: " << student1.gpa << ", Enrolled: " << (student1.enrolled ? "Yes" : "No") << endl;
    cout << "Student 2: " << student2.name << ", GPA: " << student2.gpa << ", Enrolled: " << (student2.enrolled ? "Yes" : "No") << endl;

    return 0;
}