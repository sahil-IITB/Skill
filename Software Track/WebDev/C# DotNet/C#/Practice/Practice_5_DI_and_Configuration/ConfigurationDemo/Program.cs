var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

var app = builder.Build();

var appName = builder.Configuration["ApplicationSettings:ApplicationName"];
var maxUsers = builder.Configuration["ApplicationSettings:MaxUsers"];
var enableRegistration = builder.Configuration["ApplicationSettings:EnableRegistration"];

var appName1 = builder.Configuration.GetValue<string>("AppSettings:ApplicationName");
var maxUsers1 = builder.Configuration.GetValue<int>("ApplicationSettings:MaxUsers");
var enableRegistration1 = builder.Configuration.GetValue<bool>("ApplicationSettings:EnableRegistration");

Console.WriteLine($"Application Name : {appName}\nMaximum Users : {maxUsers}\nRegistration Enabled : {enableRegistration}");
Console.WriteLine($"Application Name : {appName1}\nMaximum Users : {maxUsers1}\nRegistration Enabled : {enableRegistration1}");
// Configure the HTTP request pipeline.

app.UseHttpsRedirection();


app.Run();
