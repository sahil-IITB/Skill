EmailNotification emailNotification = new EmailNotification();
SMSNotification smsNotification = new SMSNotification();
PushNotification pushNotification = new PushNotification();

emailNotification.SendNotification("Email Sent");
smsNotification.SendNotification("Sms Sent");
pushNotification.SendNotification("pushed Notification");

interface INotification
{
    public void SendNotification(string message);
}

class EmailNotification : INotification
{
    public void SendNotification(string message)
    {
        Console.WriteLine(message);
    }
}
class SMSNotification : INotification
{
    public void SendNotification(string message)
    {
        Console.WriteLine(message);
    }
}

class PushNotification : INotification
{
    public void SendNotification(string message)
    {
        Console.WriteLine(message);
    }
}