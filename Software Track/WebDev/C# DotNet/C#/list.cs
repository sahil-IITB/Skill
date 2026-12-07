void printList(List<int> y)
{
    foreach(int el in y)
    {
        Console.Write($"{el}\t");
    }
    Console.WriteLine();
}


List<int> x = new List<int>();


for(int i = 1; i <=10 ; i++)
{
    x.Add(i);
}

printList(x);

x.Remove(4);
printList(x);


x.Insert(5, 122);
printList(x);

Console.WriteLine(x.Count);

Console.WriteLine(x.IndexOf(122));
Console.WriteLine(x.IndexOf(12));

Console.WriteLine(x.LastIndexOf(122));

Console.WriteLine(x.Contains(122));
Console.WriteLine(x.Contains(12));

x.Sort();
printList(x);

x.Reverse();
printList(x);

// x.Clear();
// printList(x);


x.ToArray();
printList(x);
