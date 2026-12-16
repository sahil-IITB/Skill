Rectangle rectangle = new Rectangle(4,5);
Circle circle = new Circle(4);

rectangle.CalculateArea();
circle.CalculateArea();

class Shape
{
    public virtual void CalculateArea(){}
}

class Rectangle : Shape
{
    public double length {get; set;}
    public double width {get; set;}

    public Rectangle(double length, double width)
    {
        this.length = length;
        this.width = width;
    }

    public override void CalculateArea()
    {
        Console.WriteLine($"Area : {this.length * this.width}");
    }
}

class Circle : Shape
{
    public double radius {get; set;}
    
    public Circle(double radius)
    {
        this.radius = radius;
    }
    public override void CalculateArea()
    {
        Console.WriteLine($"Area : {Math.PI * radius * radius}");
    }
}