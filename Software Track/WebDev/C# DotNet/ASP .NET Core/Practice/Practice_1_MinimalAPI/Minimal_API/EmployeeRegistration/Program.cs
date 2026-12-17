var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

List<Employee> employees = new();

app.MapPost("/employees", (Employee employee) =>
{
    employee.ID = employees.Count + 1;
    if(string.IsNullOrWhiteSpace(employee.Name)) return Results.BadRequest("Name Cannot be Empty");
    if(string.IsNullOrWhiteSpace(employee.Email)) return Results.BadRequest("Email Cannot be Empty");
    if(string.IsNullOrWhiteSpace(employee.Department)) return Results.BadRequest("Department Cannot be Empty");
    if(employee.Salary < 0) return Results.BadRequest("Salary Cannot be Negative");

    employees.Add(employee);

    return Results.Created("/employee/{id}", employee);
});

app.MapGet("/employees/{id}", (int id) =>
{
    var employee = employees.FirstOrDefault(e => e.ID == id);
    if(employee == null) return Results.NotFound("Employee Not found");
    return Results.Ok(employee);
});

app.MapGet("/employees", () =>
{
    return Results.Ok(employees);
});



app.Run();
