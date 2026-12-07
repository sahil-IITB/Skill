Dictionary<string,int> library = new Dictionary<string, int>();

library["Book 1"] = 10;
library["Book 2"] = 20;
library["Book 3"] = 15;

foreach(var book in library)
{
    Console.WriteLine(book);
}

string title = "Book 1";

if(library.TryGetValue(title, out int quantity))
{
    Console.WriteLine($"Title : {title} | Quantity : {quantity}");
}
else
{
    Console.WriteLine("Book not found");
}

library.Remove("Book 1");

foreach(var book in library)
{
    Console.WriteLine(book);
}

if (library.ContainsKey(title))
{
    Console.WriteLine("Book Found");
}
else
{
    Console.WriteLine("Book Not found");
}