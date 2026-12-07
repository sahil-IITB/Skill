
try
{
    Console.WriteLine("Enter a number : ");
    double a = Convert.ToDouble(Console.ReadLine());

    Console.WriteLine("Enter a number : ");
    double b = Convert.ToDouble(Console.ReadLine());

    double result;

    result = a / b;
    Console.WriteLine(result);
}
catch(Exception e)
{
    Console.WriteLine($"Error {e} occured");
}
finally
{
    Console.WriteLine("This is finally block!");
}

Console.WriteLine("asdsad");