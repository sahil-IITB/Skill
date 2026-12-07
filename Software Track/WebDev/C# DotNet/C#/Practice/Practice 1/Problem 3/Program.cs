Console.Write("Enter Product Name : ");
string productName = Console.ReadLine();

Console.Write("Enter Product Price : ");
double productPrice = Convert.ToDouble(Console.ReadLine());

Console.Write("Enter Quantity : ");
int quantity = Convert.ToInt32(Console.ReadLine());

double totalAmount = productPrice * quantity;
const double discount = 0.1;

if(totalAmount >= 5000) totalAmount = totalAmount * (1 - discount);

Console.WriteLine($"Total Bill : {totalAmount}");