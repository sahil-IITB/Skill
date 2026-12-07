Console.WriteLine("Enter Units Consumed : ");
int units = Convert.ToInt32(Console.ReadLine());

double totalBill;
if(units <= 100)
{
    totalBill = units * 2;
} 
else if(units <= 200)
{
    totalBill = 100 * 2 + (units - 100) * 3;
}
else
{
    totalBill = 100 * 2 + 100 * 3 + (units - 200) * 5;
}

Console.WriteLine($"Total Bill : {totalBill}");