using System.Data.SqlTypes;

Animal animal = new Animal("Alex");
Animal animal2 = new Animal("jhon");
Dog dog = new Dog("Pup");

dog.bark();

Console.WriteLine(animal.name);
Console.WriteLine(Animal.AnimalCount);


Car car = new Car("Maruti", "Swift Desire", "red");
car.display();

// Vehicle v = new Vehicle("ABC", "ABC");



class Animal
{
    public static int AnimalCount = 0;
    public string name = "";

    public Animal(string name)
    {
        this.name = name;
        AnimalCount++;
    } 
}

class Dog : Animal
{
    public Dog (string name) : base(name){}
    public void bark()
    {
        Console.WriteLine("Woof");
    }
}


abstract class Vehicle
{
    public string company = "";
    public string model = "";
    public Vehicle(string company, string model)
    {
        this.company = company;
        this.model = model;
    }
    public abstract void display();
}

class Car : Vehicle
{
    public string color;
    public int wheels;
    public Car(string company, string model, string color) : base(company, model)
    {
        this.wheels = 4;
        this.color = color;
    }

    public override void display()
    {
        Console.WriteLine($"This is a car of {this.company} and its model is {this.model} and it has {this.color} color with {this.wheels} wheels");
    }
}