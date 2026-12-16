Console.Write("Enter a Number : ");
int a = Convert.ToInt32(Console.ReadLine());

Console.Write("Enter another Number : ");
int b = Convert.ToInt32(Console.ReadLine());


Console.WriteLine(Math.Abs(a-b));
Console.WriteLine(Math.Max(a,b));
Console.WriteLine(Math.Min(a,b));
Console.WriteLine(Math.Sqrt(a));
Console.WriteLine(Math.Pow(a,b));

Console.Write("Enter another Number : ");
double num = Convert.ToDouble(Console.ReadLine());

Console.WriteLine(Math.Round(num,2));