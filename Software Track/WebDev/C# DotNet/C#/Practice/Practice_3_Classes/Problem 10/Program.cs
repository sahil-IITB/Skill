BankAccount p1 = new BankAccount("Sahil", 10202381, 1000.0);

p1.Deposit(-1);
p1.Deposit(2000.0);
p1.Withdraw(500);
p1.Withdraw(1000000);
p1.DisplayAccountDetails();

class BankAccount
{
    private double _balance;
    public double balance => _balance;
    public string AccountHolder; 
    public int AccountNumber{get; private set;}


    public BankAccount(string AccountHolder, int AccountNumber, double balance)
    {
        this.AccountHolder = AccountHolder;
        this.AccountNumber = AccountNumber;
        this._balance = balance;
    }

    public void Deposit(double amount)
    {
        if(amount <= 0)
        {
            Console.WriteLine("Invalid Amount !");
            return;
        }
        this._balance += amount;
        Console.WriteLine($"Deposit Successfull. Balance {this.balance}");
    }

    public void Withdraw(double amount)
    {
        if(amount > this.balance)
        {
            Console.WriteLine("Insufficient Balance !");
            return;
        }
        this._balance -= amount;
        Console.WriteLine($"Withdraw Successfull. Balance {this.balance}");
    }

    public void DisplayAccountDetails()
    {
        Console.WriteLine($"Account Holder : {this.AccountHolder}\nAccount Number : {this.AccountNumber}\nBalance : {this.balance}");
    }
}