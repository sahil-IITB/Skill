var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

var app = builder.Build();

var companyName = builder.Configuration.GetValue<string>("EmployeeDetails:CompanyName");
var maxEmployees = builder.Configuration.GetValue<int>("EmployeeDetails:MaxEmployees");
var enableEmployeeRegistration = builder.Configuration.GetValue<bool>("EmployeeDetails:EnableEmployeeRegistration");
var workingHours = builder.Configuration.GetValue<int>("EmployeeDetails:WorkingHours");
var minimumSalary = builder.Configuration.GetValue<decimal>("EmployeeDetails:MinimumSalary");


Console.WriteLine($"Company Name : {companyName}");
Console.WriteLine($"Max Employees : {maxEmployees}");
Console.WriteLine($"Enable Employee Registration : {enableEmployeeRegistration}");
Console.WriteLine($"Working Hours : {workingHours}");
Console.WriteLine($"Minimum Salary : {minimumSalary}");

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();


app.Run();

