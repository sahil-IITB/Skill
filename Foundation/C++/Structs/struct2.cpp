#include<iostream>
using std::cout;
using std::cin;
using std::endl;
using std::string;

struct car{
    string model;
    int year;
    string color;
};

void printCar(car &c);
void paintCar(car &c, string newColor);

int main() {
    car car1;
    car car2;

    car1.model = "Toyota";
    car1.year = 2020;
    car1.color = "Red";

    car2.model = "Honda";
    car2.year = 2019;
    car2.color = "Blue";

    printCar(car1);
    printCar(car2);

    paintCar(car1, "Black");
    printCar(car1);

    return 0;
}

void printCar(car &c){
    cout << "Model: " << c.model << endl;
    cout << "Year: " << c.year << endl;
    cout << "Color: " << c.color << endl;
}

void paintCar(car &c, string newColor){
    c.color = newColor;
}