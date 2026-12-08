AreaCalculator.CalculateArea(2,4);
AreaCalculator.CalculateArea(4);
AreaCalculator.CalculateArea(4.0);


class AreaCalculator
{
    public static void CalculateArea(int breadth, int length)
    {
        Console.WriteLine($"{breadth * length}");
    }

    public static void CalculateArea(int side)
    {
        Console.WriteLine($"{side * side}");
    }

    public static void CalculateArea(double radius)
    {
        Console.WriteLine($"{Math.PI * radius * radius}");
    }
}