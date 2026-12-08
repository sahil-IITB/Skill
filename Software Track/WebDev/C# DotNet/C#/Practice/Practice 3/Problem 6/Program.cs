Product p1 = new Product();
Product p2 = new Product("Product 2", 22.22);
Product p3 = new Product("Product 3", 49.99, 20);

p1.DisplayInfo();
p2.DisplayInfo();
p3.DisplayInfo();

class Product
{
    public string Name {get; set;} = string.Empty;
    public double Price {get; set;}
    public int Stock {get; set;}

    public Product()
    {
        this.Name = "Dummy";
        this.Price = 0.0;
        this.Stock = 0;
    }

    public Product(string Name, double Price)
    {
        this.Name = Name;
        this.Price = Price;
        this.Stock = 0;
    }

    public Product(string Name, double Price, int Stock)
    {
        this.Name = Name;
        this.Price = Price;
        this.Stock = Stock;
    }

    public void DisplayInfo()
    {
        Console.WriteLine($"Name : {this.Name}\nPrice : {this.Price}\nStock : {this.Stock}");
    }
}