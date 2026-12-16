public class TransientService
{
    public Guid InstanceID {get;}

    public TransientService()
    {
        InstanceID = Guid.NewGuid();
    }
}