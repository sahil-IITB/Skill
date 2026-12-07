Console.Write("Enter side 1 : ");
double a = Convert.ToDouble(Console.ReadLine());

Console.Write("Enter side 2 : ");
double b = Convert.ToDouble(Console.ReadLine());

decimal hypotenuse = Convert.ToDecimal(Math.Sqrt(Math.Pow(a,2) + Math.Pow(b,2)));
Console.WriteLine($"Hypotenuse = {hypotenuse}cm");
