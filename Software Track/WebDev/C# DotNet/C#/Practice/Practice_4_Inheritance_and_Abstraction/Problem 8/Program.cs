RazorpayPayment razorpayPayment = new RazorpayPayment();
StripePayment stripePayment = new StripePayment();

razorpayPayment.Pay(4000);
razorpayPayment.Refund(4000);

stripePayment.Pay(4000);
stripePayment.Refund(4000);

interface IPayment
{
    public void Pay(double amount);
}

interface IRefund
{
    public void Refund(double amount);
}

class RazorpayPayment : IPayment, IRefund
{
    public void Pay(double amount)
    {
        Console.WriteLine($"{amount} paid via razorpay");
    }

    public void Refund(double amount)
    {
        Console.WriteLine($"{amount} refunded from razorpay");
    }
}

class StripePayment : IPayment, IRefund
{
    public void Pay(double amount)
    {
        Console.WriteLine($"{amount} paid via stripe");
    }

    public void Refund(double amount)
    {
        Console.WriteLine($"{amount} refunded from stripe");
    }
}