var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddSingleton<OrderService>();
builder.Services.AddSingleton<EmailService>();
builder.Services.AddSingleton<SmsService>();

var app = builder.Build();

var orderService = app.Services.GetRequiredService<OrderService>();
orderService.PlaceOrder();
// Configure the HTTP request pipeline.

app.UseHttpsRedirection();


app.Run();

