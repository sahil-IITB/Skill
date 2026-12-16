var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.Configure<DatabaseSettings>(
    builder.Configuration.GetSection("DatabaseSettings")
);

var app = builder.Build();

var dbSection = builder.Configuration.GetSection("DatabaseSettings").Get<DatabaseSettings>();


Console.WriteLine($"Database Name : {dbSection?.DatabaseName}");
Console.WriteLine($"Server Name : {dbSection?.ServerName}");
Console.WriteLine($"Port : {dbSection?.Port}");
Console.WriteLine($"Enable Encryption : {dbSection?.EnableEncryption}");
// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.Run();

