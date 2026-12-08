List<string> registrations = new List<string>
{
    "REG002",
    "REG001",
    "REG004",
    "REG003",
    "REG006",
    "REG005",
    "REG009",
    "REG007",
    "REG008",
    "REG010"
};


foreach(string reg in registrations)
{
    Console.WriteLine(reg);
}

Console.WriteLine(registrations.Count());

var sort = registrations.OrderBy(r => r);
foreach(string reg in sort)
{
    Console.WriteLine(reg);
}