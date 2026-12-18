using LibraryManagement.DTOs;
using LibraryManagement.Models;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Controllers;

[ApiController]
[Route("/api/[controller]")]
public class BookController : ControllerBase
{
    private static readonly List<Book> books = new()
    {
        new Book { ID = 1, Title = "Clean Code", Author = "Robert C. Martin", Price = 599.99m, IsAvailable = true },
        new Book { ID = 2, Title = "Atomic Habits", Author = "James Clear", Price = 399.00m, IsAvailable = true },
        new Book { ID = 3, Title = "The Alchemist", Author = "Paulo Coelho", Price = 299.00m, IsAvailable = false },
        new Book { ID = 4, Title = "Clean Architecture", Author = "Robert C. Martin", Price = 699.00m, IsAvailable = true },
        new Book { ID = 5, Title = "The Psychology of Money", Author = "Morgan Housel", Price = 349.00m, IsAvailable = false },
        new Book { ID = 6, Title = "Deep Work", Author = "Cal Newport", Price = 450.00m, IsAvailable = true },
        new Book { ID = 7, Title = "Digital Minimalism", Author = "Cal Newport", Price = 499.00m, IsAvailable = false },
        new Book { ID = 8, Title = "Rich Dad Poor Dad", Author = "Robert Kiyosaki", Price = 320.00m, IsAvailable = true },
        new Book { ID = 9, Title = "The Pragmatic Programmer", Author = "Andrew Hunt", Price = 899.00m, IsAvailable = true },
        new Book { ID = 10, Title = "The Clean Coder", Author = "Robert C. Martin", Price = 549.00m, IsAvailable = false }
    };

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(books);
    }

    [HttpGet("{id:int}")]
    public IActionResult GetBook(int id)
    {
        var book = books.FirstOrDefault(b => b.ID == id);
        if(book == null) return NotFound("Book Not Found");
        return Ok(book);
    }

    [HttpPost]
    public IActionResult AddBook([FromBody]Book book)
    {
        if(string.IsNullOrWhiteSpace(book.Title)) return BadRequest("Title Cannot be empty");
        if(string.IsNullOrWhiteSpace(book.Author)) return BadRequest("Author Cannot be empty");
        book.ID = books.Max(b => b.ID) + 1;

        books.Add(book);

        return CreatedAtAction(nameof(GetBook), new {id = book.ID}, book);
    }

    [HttpPut("{id:int}/availability")]
    public IActionResult UpdateAvailability([FromRoute]int id, [FromBody]UpdateBookAvailabilityDto availability)
    {
        var book = books.FirstOrDefault(b => b.ID == id);
        if(book == null) return NotFound("Book not found");
        book.IsAvailable = availability.IsAvailable;

        return Ok("Successfully updated availability");
    }

    [HttpDelete("{id:int}")]
    public IActionResult DeleteBook(int id)
    {
        var book = books.FirstOrDefault(b => b.ID == id);
        if(book == null) return NotFound("Book Not Found");
        
        books.Remove(book);
        return NoContent();
    }
}