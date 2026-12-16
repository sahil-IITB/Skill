List<int> scores = new List<int>
{
    85,
    92,
    76,
    88,
    95,
    67,
    73,
    90,
    81,
    100
};

foreach(int score in scores)
{
    Console.WriteLine(score);
}
Console.WriteLine("================");

Console.WriteLine(scores.Max());
Console.WriteLine(scores.Min());
Console.WriteLine(scores.Average());
var highScorers = scores.Where(s => s > scores.Average());
foreach(int score in highScorers)
{
    Console.WriteLine(score);
}
Console.WriteLine("================");

foreach(int score in scores.OrderBy(s => s))
{
    Console.WriteLine(score);
}
Console.WriteLine("================");

foreach(int score in scores.Select(s => 2*s))
{
    Console.WriteLine(score);
}
Console.WriteLine("================");
