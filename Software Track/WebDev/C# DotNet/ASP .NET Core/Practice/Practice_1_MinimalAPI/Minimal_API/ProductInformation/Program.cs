var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

var app = builder.Build();
// Configure the HTTP request pipeline.
app.UseHttpsRedirection();

var products = new List<Product>
{
    new Product { ID = 1, Name = "Wireless Mouse", Category = "Electronics", Price = 799.99m, StockQuantity = 25 },
    new Product { ID = 2, Name = "Keyboard", Category = "Electronics", Price = 1499.00m, StockQuantity = 0 },
    new Product { ID = 3, Name = "Notebook", Category = "Stationery", Price = 89.50m, StockQuantity = 100 },
    new Product { ID = 4, Name = "Ballpoint Pen", Category = "Stationery", Price = 10.00m, StockQuantity = 200 },
    new Product { ID = 5, Name = "Desk Chair", Category = "Furniture", Price = 3499.00m, StockQuantity = 3 }
};


app.MapGet("/products", () =>
{
    return Results.Ok(products);
});

app.MapGet("/products/{id}", (int id) =>
{
    var payload = products.FirstOrDefault(p => p.ID == id);
    if(payload == null) return Results.NotFound("Product Not Found");
    return Results.Ok(payload);
});

app.MapGet("/products/category/{category}", (string category) =>
{
    var payload = products.Where(p => p.Category == category).ToList();
    if(payload.Count == 0) return Results.NotFound("Category Not available");
    return Results.Ok(payload);
});


app.Run();

