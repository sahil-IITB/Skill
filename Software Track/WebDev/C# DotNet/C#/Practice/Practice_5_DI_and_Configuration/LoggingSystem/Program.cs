var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.Configure<LoggingSettings>(
    builder.Configuration.GetSection("LoggingSettings")
);

builder.Services.AddSingleton<LoggingService>();

var app = builder.Build();

var loggingService = app.Services.GetRequiredService<LoggingService>();
loggingService.LogApplicationStartup();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();


app.Run();
