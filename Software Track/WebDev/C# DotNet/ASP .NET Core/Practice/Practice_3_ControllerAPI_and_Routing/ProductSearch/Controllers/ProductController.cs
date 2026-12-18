using Microsoft.AspNetCore.Mvc;
using ProductSearch.Model;

namespace ProductSearch.Controllers;

[ApiController]
[Route("/api/[controller]")]
public class ProductController : ControllerBase
{
    private static readonly List<Product> products = new()
    {
        new Product { ID = 1, Name = "Wireless Mouse", Category = "Electronics", Price = 799.99m },
        new Product { ID = 2, Name = "Mechanical Keyboard", Category = "Electronics", Price = 2499.00m },
        new Product { ID = 3, Name = "Bluetooth Headphones", Category = "Electronics", Price = 1999.99m },
        new Product { ID = 4, Name = "Notebook", Category = "Stationery", Price = 89.50m },
        new Product { ID = 5, Name = "Ballpoint Pen", Category = "Stationery", Price = 15.00m },
        new Product { ID = 6, Name = "Office Chair", Category = "Furniture", Price = 5499.00m },
        new Product { ID = 7, Name = "Study Table", Category = "Furniture", Price = 7999.00m },
        new Product { ID = 8, Name = "Running Shoes", Category = "Footwear", Price = 2999.00m },
        new Product { ID = 9, Name = "Casual Sneakers", Category = "Footwear", Price = 1599.00m },
        new Product { ID = 10, Name = "USB Cable", Category = "Electronics", Price = 299.00m }
    };

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(products);
    }

    [HttpGet("{id:int}")]
    public IActionResult GetProduct([FromRoute] int id)
    {
        var product = products.FirstOrDefault(p => p.ID == id);
        if(product == null) return NotFound("Product Not Found");
        return Ok(product);
    }

    [HttpGet("search")]
    public IActionResult GetCategory([FromQuery]string category)
    {
        if(
            !products.Any(
                p => string.Equals(p.Category, category, StringComparison.OrdinalIgnoreCase)
            )
        ) return BadRequest("Category not valid");
        var payload = products.Where(p => string.Equals(p.Category, category, StringComparison.OrdinalIgnoreCase)).ToList();
        if(payload.Count() == 0) return NotFound($"No Products in the following Category : {category}");
        return Ok(payload);
    }


}