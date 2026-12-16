public class OrderService
{
    private readonly EmailService _emailService;
    private readonly SmsService _smsService;

    public OrderService(EmailService emailService, SmsService smsService)
    {
        _emailService = emailService;
        _smsService = smsService;
    }

    public void PlaceOrder()
    {
        Console.WriteLine("Order Placed Successfully");
        _emailService.SendEmail();
        _smsService.sendSms();
    }
}