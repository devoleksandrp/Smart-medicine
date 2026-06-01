namespace SmartMedicine.Processes;

public interface IBusinessProcess
{
    string Name { get; }

    bool IsCompleted { get; }

    string Execute();
}
