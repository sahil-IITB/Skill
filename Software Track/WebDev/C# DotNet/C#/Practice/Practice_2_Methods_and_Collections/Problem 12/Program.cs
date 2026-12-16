List<double> prices = new List<double>
{100, 200, 300, 400, 500 , 600, 700, 800, 900, 1000};


var expensive = prices.Where(p => p > 500);
foreach(double price in expensive)
{
    Console.Write(price);
    Console.Write(" ");
}
Console.WriteLine();
var cheap = prices.Where(p => p < 100);
foreach(double price in cheap)
{
    Console.Write(price);
    Console.Write(" ");
}
Console.WriteLine();
var ordered = prices.OrderBy(p => p);
foreach(double price in ordered)
{
    Console.Write(price);
    Console.Write(" ");
}
Console.WriteLine();
var discounted = prices.Select(p => p*0.9);
foreach(double price in discounted)
{
    Console.Write(price);
    Console.Write(" ");
}
Console.WriteLine();