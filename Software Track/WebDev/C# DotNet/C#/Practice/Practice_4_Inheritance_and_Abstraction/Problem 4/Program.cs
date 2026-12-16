ElectronicProduct electronicProduct = new ElectronicProduct(101, "Cards", 10, "OnePlus", "2");
const double discount = 0.1;
electronicProduct.CalculateDiscount(discount);
electronicProduct.DisplayDetails();

class Product
{
    public int ProductID {get; set;}
    public string ProductName {get; set;} = string.Empty;
    public double Price {get;set;}

    public Product(int ProductID, string ProductName, double Price)
    {
        this.ProductID = ProductID;
        this.ProductName = ProductName;
        this.Price = Price;
    }
}

class ElectronicProduct : Product
{
    public string Brand {get; set;} = string.Empty;
    public string WarrantyInYears {get; set;} = string.Empty;

    public ElectronicProduct(int ProductID, string ProductName, double Price, string Brand, string WarrantyInYears) : base(ProductID, ProductName, Price)
    {
        this.Brand = Brand;
        this.WarrantyInYears = WarrantyInYears;
    }

    public void CalculateDiscount(double percentage)
    {
        this.Price = this.Price * (1 - percentage);
    }

    public void DisplayDetails()
    {
        Console.WriteLine($"ID  : {this.ProductID}\nName : {this.ProductName}\nPrice : {this.Price}\nBrand : {this.Brand}\nWarranty : {this.WarrantyInYears}");
    }
}