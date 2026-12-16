var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddSingleton<BookService>();
builder.Services.AddSingleton<NotificationService>();
builder.Services.AddSingleton<MemberService>();
builder.Services.AddSingleton<LibraryService>();

var app = builder.Build();

// Configure the HTTP request pipeline.

var libraryService = app.Services.GetRequiredService<LibraryService>();

libraryService.BorrowBook(bookID:1, memberID:101);

app.UseHttpsRedirection();

app.Run();

