public class UserService
{
    private readonly NotificationService _notificationService;

    public UserService(NotificationService notificationService)
    {
        Console.WriteLine("User Service Initiated");
        _notificationService = notificationService;
    }

    public void NotifyUser()
    {
        _notificationService.SendNotification();
    }
}