var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.Configure<PaymentSettings>(
    builder.Configuration.GetSection("PaymentSettings")
);

builder.Services.AddSingleton<PaymentService>();


var app = builder.Build();

// Configure the HTTP request pipeline.

var paymentService = app.Services.GetRequiredService<PaymentService>();
paymentService.Display();

app.UseHttpsRedirection();

app.Run();
