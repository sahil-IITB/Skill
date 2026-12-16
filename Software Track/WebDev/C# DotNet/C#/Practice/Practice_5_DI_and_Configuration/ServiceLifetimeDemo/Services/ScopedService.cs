public class ScopedService
{
    public Guid InstanceID {get;}

    public ScopedService()
    {
        InstanceID = Guid.NewGuid();
    }
}