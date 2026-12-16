public class BookService
{
    private readonly List<Book> _books = new()
    {
        new Book { BookID = 1, Title = "Atomic Habits", Author = "James Clear", IsAvailable = true },
        new Book { BookID = 2, Title = "Clean Code", Author = "Robert C. Martin", IsAvailable = true },
        new Book { BookID = 3, Title = "The Alchemist", Author = "Paulo Coelho", IsAvailable = false },
        new Book { BookID = 4, Title = "Deep Work", Author = "Cal Newport", IsAvailable = true },
        new Book { BookID = 5, Title = "Rich Dad Poor Dad", Author = "Robert Kiyosaki", IsAvailable = false }
    };

    public bool FindBook(int id)
    {
        var book = _books.Find(b => b.BookID == id);
        if(book == null)
        {
            Console.WriteLine("Book Not Found");
            return false;
        }     
        Console.WriteLine("Book Found");
        return true;
    }

}