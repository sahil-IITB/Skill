List<double> water = new List<double>();
Random random = new Random();

for(int i = 0; i < 7; i++)
{
    water.Add(Math.Round(random.NextDouble() * 100 + 20, 2));
}

foreach(double day in water)
{
    Console.WriteLine(day);
}
Console.WriteLine("======================");

Console.WriteLine(water.Max());
Console.WriteLine(water.Min());
Console.WriteLine(water.Average());
water.Add(55.3);
water.Remove(55.3);