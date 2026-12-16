var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.Configure<PingSettings>(
    builder.Configuration.GetSection("PingSettings")
);
builder.Services.AddSingleton<PingService>();


var app = builder.Build();

var pingService = app.Services.GetRequiredService<PingService>();

pingService.LogPingInterval();
// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.Run();
