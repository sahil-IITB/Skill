#include<iostream>
using std::cout;
using std::cin;
using std::endl;
using std::string;

class Animal{
    public:
        bool alive = true;

    void eat(){
        cout << "Animal is eating" << endl;
    }
};

class Dog : public Animal{
    public:

        void bark(){
            cout << "Dog is barking" << endl;
        }
};

class Cat : public Animal{
    public:
        void meow(){
            cout << "Cat is meowing" << endl;
        }
};


class Shape{
    public:
        double area;
        double volume;
};

class Cube : public Shape{
    public:
        double side;

    Cube(double side){
        this->side = side;
        this->area = side * side * 6;
        this->volume = side * side * side;
    }
};

class Sphere : public Shape{
    public:
        double radius;

    Sphere(double radius){
        this->radius = radius;
        this->area = 4 * 3.14159 * radius * radius;
        this->volume = 4/3.0 * 3.14159 * radius * radius * radius;
    }
};

int main() {
    Dog dog;
    dog.eat(); // Animal is eating
    dog.bark(); // Dog is barking

    Cat cat;
    cat.eat(); // Animal is eating
    cat.meow(); // Cat is meowing

    Cube cube(10);

    cout << "Area : " << cube.area << "cm\n";
    cout << "Volume : " << cube.volume << "cm\n";

    Sphere sphere(10);

    cout << "Area : " << sphere.area << "cm\n";
    cout << "Volume : " << sphere.volume << "cm\n";

    return 0;
}