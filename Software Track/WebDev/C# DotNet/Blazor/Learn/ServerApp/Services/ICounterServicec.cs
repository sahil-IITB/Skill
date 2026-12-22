namespace ServerApp.Services
{
    public interface ICounterService
    {
        int Count {get;}

        void Increment();
    }
}