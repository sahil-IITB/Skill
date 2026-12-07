#include <iostream>

int main(){
    int age; // Declaration

    age = 24; // Assignment

    std::cout << age << std::endl;

    // Integer
    int days = 13;
    int year = 2023;

    std::cout << days << '\t' << year << std::endl;

    // Double
    double price = 12.99;
    double gpa = 8.21;

    std::cout << price << '\t' << gpa << std::endl;
    
    // Char
    char grade = 'A';
    char currency = '$';

    std::cout << grade << '\t' << currency << std::endl;
    
    // Boolean
    bool on = true;
    bool sale = false;

    std::cout << on << '\t' << sale << std::endl;

    // String
    std::string name = "Sahil";
    std::cout << name << std::endl;

    // Const keyword
    const double pi = 3.141;
    // pi = pi + 1; // Error

    std::cout << pi << std::endl;
    return 0;
}