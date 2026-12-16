using Microsoft.Extensions.Options;

public class PaymentService
{
    private readonly PaymentSettings _paymentSettings;
    public decimal TaxAmount {get; set;} = 0.0m;
    public decimal FinalAmount {get; set;} = 0.0m;

    public PaymentService(IOptions<PaymentSettings> options)
    {
        _paymentSettings = options.Value;
    }

    public void CalculateFinalAmount()
    {
        if (!_paymentSettings.EnablePayment)
        {
            Console.WriteLine("Payment Disabled");
            return;
        }
        TaxAmount = _paymentSettings.MinimumPaymentAmount * _paymentSettings.TaxPercentage / 100;
        FinalAmount = _paymentSettings.MinimumPaymentAmount + TaxAmount;
    }

    public void Display()
    {
        Console.WriteLine($"Currency : {_paymentSettings.Currency}");
        Console.WriteLine($"Original Amount : {_paymentSettings.MinimumPaymentAmount}");
        Console.WriteLine($"Tax Percentage : {_paymentSettings.TaxPercentage}%");
        Console.WriteLine($"Payment Enabled : {_paymentSettings.EnablePayment}");
        CalculateFinalAmount();
        Console.WriteLine($"Tax Amount : {TaxAmount}");
        Console.WriteLine($"Final Amount : {FinalAmount}");
    }
}