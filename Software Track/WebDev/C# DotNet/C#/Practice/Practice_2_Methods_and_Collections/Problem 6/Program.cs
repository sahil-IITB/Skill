double[] times = new double[10];

for(int i = 0; i < 10; i++)
{
    times[i] = Convert.ToDouble(Console.ReadLine());
}

foreach(double time in times)
{
    Console.WriteLine(time);
}

Console.WriteLine(times.Min());
Console.WriteLine(times.Max());
Console.WriteLine(times.Average());