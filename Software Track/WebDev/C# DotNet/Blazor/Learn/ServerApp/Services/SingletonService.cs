namespace ServerApp.Services
{
    public class SingletonService
    {
        private int  _count;

        public int GetCount()
        {
            return _count;
        }

        public int Increment()
        {
            return _count++;
        }
    }
}