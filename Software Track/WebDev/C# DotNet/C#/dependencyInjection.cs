OrderService orderService = new OrderService(new EmailService());

orderService.PlaceOrder();

public interface IEmailService
{
    void SendEmail();
}

public class EmailService : IEmailService
{
    public void SendEmail()
    {
        Console.WriteLine("Sent Email");
    }
}

public class OrderService{
    private readonly IEmailService _emailService;

    public OrderService(IEmailService emailService)
    {
        _emailService = emailService;
    }

    public void PlaceOrder()
    {
        Console.WriteLine("Order Placed");
        _emailService.SendEmail();
    }
}