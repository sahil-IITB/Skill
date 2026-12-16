public class SingletonService
{
    public Guid InstanceID {get;}

    public SingletonService()
    {
        InstanceID = Guid.NewGuid();
    }
}