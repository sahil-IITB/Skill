var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

var employees = new List<Employee>
{
    new Employee { ID = 1, Name = "Aarav Sharma", Department = "IT", BasicSalary = 60000m, Bonus = 5000m },
    new Employee { ID = 2, Name = "Priya Patel", Department = "HR", BasicSalary = 45000m, Bonus = 2500m },
    new Employee { ID = 3, Name = "Rohan Das", Department = "Finance", BasicSalary = 55000m, Bonus = 4000m },
    new Employee { ID = 4, Name = "Ananya Rao", Department = "IT", BasicSalary = 75000m, Bonus = 8000m },
    new Employee { ID = 5, Name = "Kabir Singh", Department = "HR", BasicSalary = 40000m, Bonus = 0m }
};

app.MapGet("/employees", () =>
{
    return Results.Ok(employees);
});


app.MapGet("/employees/{id:int}/salary", (int id) =>
{
    var employee = employees.FirstOrDefault(e => e.ID == id);
    if(employee == null) return Results.NotFound("Employee not found");
    return Results.Ok($"Salary : {employee.BasicSalary + employee.Bonus}");
});

app.MapGet("/employees/department/{department}", (string department) =>
{
    var payload = employees.Where(e => string.Equals(e.Department, department, StringComparison.OrdinalIgnoreCase)).ToList();
    if(payload.Count() == 0) return Results.NotFound("No Employees in Department");
    return Results.Ok(payload);
});

app.Run();