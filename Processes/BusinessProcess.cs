namespace SmartMedicine.Processes;

public abstract class BusinessProcess : IBusinessProcess
{
    protected BusinessProcess(string name)
    {
        Name = name;
    }

    public string Name { get; }

    public bool IsCompleted { get; protected set; }

    public abstract string Execute();

    public bool CanBeClosed() => IsCompleted;
}
