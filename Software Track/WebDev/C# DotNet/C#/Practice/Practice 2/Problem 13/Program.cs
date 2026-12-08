List<string> names = new List<string>()
{
    "Aarav",
    "Vivaan",
    "Aditya",
    "Arjun",
    "Rohan",
    "Vihaan",
    "Ishaan",
    "Kabir",
    "Reyansh",
    "Siddharth"
};

foreach(string name in names){
    Console.WriteLine(name);
}

var alphabeticalNames = names.OrderBy(n => n);
foreach(string name in alphabeticalNames){
    Console.WriteLine(name);
}

var startsWith = names.Where(n => n.StartsWith('A'));
foreach(string name in startsWith){
    Console.WriteLine(name);
}

var contains = names.Where(n => n.Contains('o'));
foreach(string name in contains){
    Console.WriteLine(name);
}

var upper = names.Select(n => n.ToUpper());
foreach(string name in upper){
    Console.WriteLine(name);
}