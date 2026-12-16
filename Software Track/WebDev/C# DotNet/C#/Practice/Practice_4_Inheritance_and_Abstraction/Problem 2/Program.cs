Car car = new Car("Lambo", "Urus", "2002", 2);
Bike bike = new Bike("TVS", "RTR300", "2026", 400);

car.Start();
car.Stop();

bike.Start();
bike.Stop();

class Vehicle
{
    public string Brand{get;set;} = string.Empty;
    public string Model{get;set;} = string.Empty;
    public string Year {get;set;} = string.Empty;

    public Vehicle(string Brand, string Model, string Year)
    {
        this.Brand = Brand;
        this.Model = Model;
        this.Year = Year;
    }

    public void Start()
    {
        Console.WriteLine("Vehicle Started");
    }

    public void Stop()
    {
        Console.WriteLine("Vehicle Stopped");
    }
}


class Car : Vehicle
{
    public int NumberOfDoors{get;set;}
    
    public Car(string Brand, string Model, string Year, int NumberOfDoors) : base(Brand, Model, Year)
    {
        this.NumberOfDoors = NumberOfDoors;
    }

    public void DisplayCarDetails()
    {
        Console.WriteLine($"Brand : {this.Brand}\nModel : {this.Model}\nYear : {this.Year}\nNumber of Doors : {this.NumberOfDoors}");
    }
}

class Bike : Vehicle
{
    public int EngineCapacity{get;set;}

    public Bike(string Brand, string Model, string Year, int EngineCapacity) : base(Brand, Model, Year)
    {
        this.EngineCapacity = EngineCapacity;
    }

    public void DisplayBikeDetails()
    {
        Console.WriteLine($"Brand : {this.Brand}\nModel : {this.Model}\nYear : {this.Year}\nEngine Capacity : {this.EngineCapacity}");
    }
}