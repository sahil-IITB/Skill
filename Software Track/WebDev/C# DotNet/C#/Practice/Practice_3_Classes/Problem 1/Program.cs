Car car1 = new Car("Hundai", "Blue", "2022");
Car car2 = new Car("Suzuki", "Olive", "2026");

car1.DisplayDetails();
car2.DisplayDetails();


class Car
{
    private string _model = string.Empty;
    public string color {get; set;} = string.Empty;
    public string year {get; set;} = string.Empty;

    public Car(string model, string color, string year)
    {
        this.model = model;
        this.color = color;
        this.year = year;
    }
    public string model{
        get{return _model;}
        set{_model = value;}       
    }

    public void DisplayDetails()
    {
        Console.WriteLine($"Model : {this.model}\nColor : {this.color}\nYear : {this.year}");
    }
}

