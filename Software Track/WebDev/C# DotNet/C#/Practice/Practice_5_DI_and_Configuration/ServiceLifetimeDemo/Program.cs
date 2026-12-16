var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<SingletonService>();
builder.Services.AddScoped<ScopedService>();
builder.Services.AddTransient<TransientService>();

// Add services to the container.

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();


var transient1 = app.Services.GetRequiredService<TransientService>();
var transient2 = app.Services.GetRequiredService<TransientService>();

Console.WriteLine($"Transient 1 ID : {transient1.InstanceID}");
Console.WriteLine($"Transient 2 ID : {transient2.InstanceID}");

var singleton1 = app.Services.GetRequiredService<SingletonService>();
var singleton2 = app.Services.GetRequiredService<SingletonService>();

Console.WriteLine($"Singleton 1 ID : {singleton1.InstanceID}");
Console.WriteLine($"Singleton 2 ID : {singleton2.InstanceID}");

var scope1 = app.Services.CreateScope();
var transient3 = scope1.ServiceProvider.GetRequiredService<TransientService>();
var transient4 = scope1.ServiceProvider.GetRequiredService<TransientService>();

Console.WriteLine($"Scope : 1 Transient 3 ID : {transient3.InstanceID}");
Console.WriteLine($"Scope : 1 Transient 4 ID : {transient4.InstanceID}");

var scoped1 = scope1.ServiceProvider.GetRequiredService<ScopedService>();
var scoped2 = scope1.ServiceProvider.GetRequiredService<ScopedService>();

Console.WriteLine($"Scope : 1 Scoped 1 ID : {scoped1.InstanceID}");
Console.WriteLine($"Scope : 1 Scoped 2 ID : {scoped2.InstanceID}");

var singleton3 = scope1.ServiceProvider.GetRequiredService<SingletonService>();
var singleton4 = scope1.ServiceProvider.GetRequiredService<SingletonService>();

Console.WriteLine($"Scope : 1 Singleton 3 ID : {singleton3.InstanceID}");
Console.WriteLine($"Scope : 1 Singleton 4 ID : {singleton4.InstanceID}");


var scope2 = app.Services.CreateScope();
var transient5 = scope2.ServiceProvider.GetRequiredService<TransientService>();
var transient6 = scope2.ServiceProvider.GetRequiredService<TransientService>();

Console.WriteLine($"Scope : 2 Transient 5 ID : {transient5.InstanceID}");
Console.WriteLine($"Scope : 2 Transient 6 ID : {transient6.InstanceID}");

var scoped3 = scope2.ServiceProvider.GetRequiredService<ScopedService>();
var scoped4 = scope2.ServiceProvider.GetRequiredService<ScopedService>();

Console.WriteLine($"Scope : 2 Scoped 3 ID : {scoped3.InstanceID}");
Console.WriteLine($"Scope : 2 Scoped 4 ID : {scoped4.InstanceID}");

var singleton5 = scope2.ServiceProvider.GetRequiredService<SingletonService>();
var singleton6 = scope2.ServiceProvider.GetRequiredService<SingletonService>();

Console.WriteLine($"Scope : 2 Singleton 5 ID : {singleton5.InstanceID}");
Console.WriteLine($"Scope : 2 Singleton 6 ID : {singleton6.InstanceID}");

app.Run();
