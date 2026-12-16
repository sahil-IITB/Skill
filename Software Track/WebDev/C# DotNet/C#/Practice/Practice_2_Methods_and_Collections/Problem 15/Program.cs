List<double> expenses = new List<double>
{
    250.50,
    1200.00,
    450.75,
    899.99,
    150.00,
    3200.50,
    75.25,
    600.00,
    1500.75,
    999.00
};

expenses.Clear();

List<double> expenses2 = new List<double>
{
    250.50,
    1200.00,
    450.75,
    899.99,
    150.00,
    3200.50,
    75.25,
    600.00,
    1500.75,
    999.00
};

double TotalExpenses(List<double> t)
{
    double sum = 0;
    foreach(var item in t)
    {
        sum += item;
    }

    return sum;
}

Console.WriteLine($"Number of expenses {expenses2.Count()}");
Console.WriteLine($"Total expenses {TotalExpenses(expenses2)}");
Console.WriteLine($"Max expense {expenses2.Max()}");
Console.WriteLine($"Min expenses {expenses2.Min()}");
Console.WriteLine($"Average expenses {expenses2.Average()}");
foreach(double expense in expenses2.Where(e => e > 500)){
    Console.Write($"{expense}\t");
}
Console.WriteLine();
foreach(double expense in expenses2.OrderBy(e => e)){
    Console.Write($"{expense}\t");
}