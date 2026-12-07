double balance = 10000;

Console.WriteLine("Enter Withdrawal Amount : ");
double withdrawalAmount = Convert.ToDouble(Console.ReadLine());

if(withdrawalAmount <= 0) Console.WriteLine("Enter a Positive amount");
else if(withdrawalAmount > balance) Console.WriteLine("Insufficient Balance");
else
{
    balance -= withdrawalAmount;
    Console.WriteLine($"Withdrawal successful. \nRemaining balance : {balance}");
}