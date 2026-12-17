var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

var products = new List<Product>
{
    new Product { ID = 1, Name = "Wireless Mouse", Category = "Electronics", Price = 799.99m, Stock = 25 },
    new Product { ID = 2, Name = "Keyboard", Category = "Electronics", Price = 1499m, Stock = 0 },
    new Product { ID = 3, Name = "Notebook", Category = "Stationery", Price = 89.50m, Stock = 100 },
    new Product { ID = 4, Name = "Ballpoint Pen", Category = "Stationery", Price = 10m, Stock = 200 },
    new Product { ID = 5, Name = "Desk Chair", Category = "Furniture", Price = 3499m, Stock = 3 }
};

app.MapGet("/products", () =>
{
    return Results.Ok(products);
});

app.MapGet("/products/{id:int}", (int id) =>
{
    var product = products.FirstOrDefault(p => p.ID == id);
    if(product == null) return Results.NotFound("Product not Found");
    return Results.Ok(product);
});

app.MapGet("/products/category/{category}", (string category) =>
{
    var payload = products.Where(p => p.Category == category).ToList();
    if(payload.Count() == 0) return Results.NotFound("No products in this category");
    return Results.Ok(payload);
});

app.MapPost("/products", (Product product) =>
{
    product.ID = products.Count() + 1;
    if(string.IsNullOrWhiteSpace(product.Name)) return Results.BadRequest("Name Cannot be empty");
    if(string.IsNullOrWhiteSpace(product.Category)) return Results.BadRequest("Category Cannot be empty");

    products.Add(product);
    return Results.Created($"/products/{product.ID}", product);
});

app.MapGet("/products/stock", () =>
{
    var payload = products.Where(p => p.Stock > 0).ToList();
    if(payload.Count() == 0) return Results.NotFound("No products available");
    return Results.Ok(products);
});

app.Run();
