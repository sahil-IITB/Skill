public class PaymentSettings
{
    public string? Currency {get; set;}
    public decimal TaxPercentage {get; set;}
    public bool EnablePayment {get; set;}
    public decimal MinimumPaymentAmount{get; set;}
}