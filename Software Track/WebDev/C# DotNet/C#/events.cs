Order order = new();

order.OrderPlaced += () =>
    Console.WriteLine("Notification sent");

order.PlaceOrder();

public class Order
{
    public event Action? OrderPlaced;

    public void PlaceOrder()
    {
        Console.WriteLine("Order placed");

        OrderPlaced?.Invoke();
    }
}

