Dictionary<string, int> inventory = new Dictionary<string, int>
{
    {"Laptop", 15},
    {"Keyboard", 30},
    {"Mouse", 45},
    {"Monitor", 20},
    {"Headphones", 25},
    {"Printer", 10},
    {"Webcam", 18},
    {"USB Drive", 50},
    {"Speaker", 12},
    {"External HDD", 8}
};


inventory["Wires"] = 23;

inventory["Mouse"] = 0;

Console.WriteLine($"Element Laptop : {inventory.Keys.Contains("Laptop")}");

foreach(System.Collections.Generic.KeyValuePair<string, int> item in inventory){
    Console.WriteLine($"{item}");
}

foreach(System.Collections.Generic.KeyValuePair<string, int> item in inventory.Where(q => q.Value == 0)){
    Console.WriteLine($"{item}");
}

foreach(System.Collections.Generic.KeyValuePair<string, int> item in inventory.Where(q => q.Value < 5)){
    Console.WriteLine($"{item}");
}

Console.WriteLine($"{inventory.ContainsKey("Mouse")}");