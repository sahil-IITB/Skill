var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

var app = builder.Build();

// Configure the HTTP request pipeline.

List<Book> books = new();


app.MapGet("/books", () => 
{
    return books;
});

app.MapGet("/books/{id:int}", (int id) =>
{
    var book = books.FirstOrDefault(b => b.ID == id);
    if(book == null) return Results.NotFound("Book Not found");
    return Results.Ok(book);
});

app.MapGet("/books/available", () =>
{
    var payload = books.Where(b => b.IsAvailable).ToList();
    if(payload.Count() == 0) return Results.NotFound("No available books");
    return Results.Ok(payload);
});

app.MapPost("/books", (Book book) =>
{
    book.ID = books.Count + 1;
    if(string.IsNullOrWhiteSpace(book.Title)) return Results.BadRequest("Title Cannot be empty");
    if(string.IsNullOrWhiteSpace(book.Title)) return Results.BadRequest("Title Cannot be empty");
    books.Add(book);

    return Results.Created($"/books/{book.ID}", book);
});


app.UseHttpsRedirection();

app.Run();

