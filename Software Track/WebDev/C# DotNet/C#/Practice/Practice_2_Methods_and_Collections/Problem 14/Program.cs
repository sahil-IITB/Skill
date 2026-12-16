Dictionary<string, int> stocks = new Dictionary<string, int>()
{
    {"Apple", 50},
    {"Banana", 100},
    {"Mango", 75},
    {"Orange", 60},
    {"Grapes", 40},
    {"Pineapple", 30},
    {"Watermelon", 25},
    {"Papaya", 45},
    {"Strawberry", 80},
    {"Kiwi", 35}
};

foreach(var item in stocks){
    Console.WriteLine($"{item.Key} | {item.Value}");
}
Console.WriteLine("===========================");
foreach(var item in stocks.Where(s => s.Value < 10)){
    Console.WriteLine($"{item.Key} | {item.Value}");
}
Console.WriteLine("===========================");
foreach(var item in stocks.Where(s => s.Value > 50)){
    Console.WriteLine($"{item.Key} | {item.Value}");
}
Console.WriteLine("===========================");
foreach(var item in stocks.OrderBy(s => s.Value)){
    Console.WriteLine($"{item.Key} | {item.Value}");
}
