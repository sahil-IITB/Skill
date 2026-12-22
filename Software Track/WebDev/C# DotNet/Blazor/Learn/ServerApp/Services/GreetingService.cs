namespace ServerApp.Services
{
    public class GreetingService : IGreetingService
    {
        public string GetGreeting(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return "Enter your name";
            }

            return $"Welcome {name}";
        }
    }
}