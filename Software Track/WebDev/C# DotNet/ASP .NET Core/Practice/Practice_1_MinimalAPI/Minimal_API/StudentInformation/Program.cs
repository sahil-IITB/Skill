var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();


var students = new List<Student>
{
    new Student { ID = 1, Name = "Aarav", Course = "Computer Science", Age = 20 },
    new Student { ID = 2, Name = "Priya", Course = "Mathematics", Age = 21 },
    new Student { ID = 3, Name = "Rohan", Course = "Physics", Age = 19 }
};

app.MapGet("/students", () =>
{
    return students;
});

app.MapGet("/students/{id}", (int id) =>
{
    var payload = students.FirstOrDefault(s => s.ID == id);
    if(payload == null) return Results.NotFound("User Not Found");
    return Results.Ok(payload);
});

app.Run();
