Console.WriteLine("Enter First Number : ");
double a = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("Enter Second Number : ");
double b = Convert.ToDouble(Console.ReadLine());

string op;
while(true)
{
    Console.WriteLine("Enter Operator (+, -, *, /) : ");
    op = Console.ReadLine();
    if(op != "+" && op != "-" && op != "*" && op != "/")
    {
        Console.WriteLine("Enter Allowed operators");
        continue;
    }
    break;
}


switch (op)
{
    case "+" : Console.WriteLine($"a + b = {a+b}");
                break;
    case "-" : Console.WriteLine($"a - b = {a-b}");
                break;
    case "*" : Console.WriteLine($"a * b = {a*b}");
                break;
    case "/" : Console.WriteLine($"a / b = {a/b}");
                break;
    default: break;
}
