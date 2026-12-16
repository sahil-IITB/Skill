Book book1 = new Book();
Book book2 = new Book("Book 2", "ABC");
Book book3 = new Book("Book 3", "PSD", 2384.1);

book1.DisplayInfo();
book2.DisplayInfo();
book3.DisplayInfo();

class Book
{
    public string Title {get;set;} = string.Empty;
    public string Author {get;set;} = string.Empty;
    public double Price {get;set;}

    public Book()
    {
        this.Title = "Dummy";
        this.Author = "XYZ";
        this.Price = 0;
    }

    public Book(string Title, string Author)
    {
        this.Title = Title;
        this.Author = Author;
        this.Price = 0;
    }

    public Book(string Title, string Author, double Price)
    {
        this.Title = Title;
        this.Author = Author;
        this.Price = Price;
    }

    public void DisplayInfo()
    {
        Console.WriteLine($"Title : {this.Title}\nAuthor : {this.Author}\nPrice : {this.Price}");
    }
}