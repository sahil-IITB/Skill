namespace ServerApp.Services
{
    public class CounterService : ICounterService
    {
        public int Count {get; private set;}

        public void Increment()
        {
            Count ++;
        }
    }
}