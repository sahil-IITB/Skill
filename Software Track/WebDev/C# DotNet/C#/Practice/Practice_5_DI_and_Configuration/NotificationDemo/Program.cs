var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddSingleton<UserService>();
builder.Services.AddSingleton<NotificationService>();

var app = builder.Build();

// Configure the HTTP request pipeline.

var userService = app.Services.GetRequiredService<UserService>();

userService.NotifyUser();
app.UseHttpsRedirection();

app.Run();
