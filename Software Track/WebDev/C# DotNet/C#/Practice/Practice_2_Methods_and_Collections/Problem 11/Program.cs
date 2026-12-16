List<int> numbers = new List<int>{};

for(int i = 0; i < 20; i++){
    numbers.Add(i+1);
}

Console.WriteLine("Even Numbers : ");
var even = numbers.Where(num => num % 2 == 0);
foreach(int num in even){
    Console.WriteLine($"{num} ");
}

Console.WriteLine("Odd Numbers : ");
var odd = numbers.Where(num => num % 2 == 1);
foreach(int num in odd){
    Console.WriteLine($"{num} ");
}

Console.WriteLine("Numbers > 10 : ");
var gt10 = numbers.Where(num => num > 10);
foreach(int num in gt10){
    Console.WriteLine($"{num} ");
}

Console.WriteLine("Numbers between 5 and 15: ");
var bt = numbers.Where(num => num >= 5 && num <= 15);
foreach(int num in bt){
    Console.WriteLine($"{num} ");
}

Console.WriteLine("Sorted Numbers : ");
var sort = numbers.OrderBy(num => num);
foreach(int num in sort){
    Console.WriteLine($"{num} ");
}