Console.WriteLine("1. Regular Rs 150");
Console.WriteLine("2. Premium Rs 250");
Console.WriteLine("3. VIP Rs 400");
Console.WriteLine("Select Seat Category : ");

int choice = Convert.ToInt32(Console.ReadLine());

Tickets tickets = choice switch
{
    1 => Tickets.Regular,
    2 => Tickets.Premium,
    3 => Tickets.VIP,
    _ => throw new ArgumentException("Invalid ticket choice")
};

Console.WriteLine("Enter Number of tickets : ");
int numberOfTickets = Convert.ToInt32(Console.ReadLine());

Console.WriteLine($"Booking Summary\nCategory : {tickets} No. of Seats : {numberOfTickets}\nTotal Price : {numberOfTickets * (int)tickets}");

enum Tickets
{
    Regular = 150,
    Premium = 250,
    VIP = 400
}