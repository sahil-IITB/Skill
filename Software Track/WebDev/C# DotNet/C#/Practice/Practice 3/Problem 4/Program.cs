Console.WriteLine(Calculator.Add(1,2));
Console.WriteLine(Calculator.Sub(1,2));
Console.WriteLine(Calculator.Multiply(1,2));
Console.WriteLine(Calculator.Divide(1,2));


class Calculator
{
    public static int Add(int a, int b)
    {
        return a + b;
    }
    public static int Sub(int a, int b)
    {
        return a - b;
    }
    public static int Multiply(int a, int b)
    {
        return a * b;
    }
    public static double Divide(double a, double b)
    {
        return a / b;
    }
}