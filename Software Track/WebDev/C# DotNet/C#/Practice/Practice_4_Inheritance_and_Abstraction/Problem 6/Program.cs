CreditCardPayment creditCardPayment = new CreditCardPayment(400);
UPIPayment upiPayment = new UPIPayment(400);
CashPayment cashPayment = new CashPayment(400);

creditCardPayment.ProcessPayment();
upiPayment.ProcessPayment();
cashPayment.ProcessPayment();


class Payment
{
    public double Amount {get; set;}

    public Payment(double Amount)
    {
        this.Amount = Amount;
    }

    public virtual void ProcessPayment(){}
}

class CreditCardPayment : Payment
{
    public CreditCardPayment(double Amount) : base(Amount){}
    public override void ProcessPayment()
    {
        Console.WriteLine("Credit Card Payment Successful");
    }
}

class UPIPayment : Payment
{
    public UPIPayment(double Amount) : base(Amount){}
    public override void ProcessPayment()
    {
        Console.WriteLine("UPI Payment Successful");
    }
}

class CashPayment : Payment
{
    public CashPayment(double Amount) : base(Amount){}
    public override void ProcessPayment()
    {
        Console.WriteLine("Cash Payment Successful");
    }
}