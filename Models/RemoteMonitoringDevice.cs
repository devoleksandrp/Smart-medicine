namespace SmartMedicine.Models;

public sealed class RemoteMonitoringDevice : IIdentifiable
{
    private readonly List<VitalSigns> _measurements = new();

    public RemoteMonitoringDevice()
        : this("DEV-000", "Smart Sensor", new Patient())
    {
    }

    public RemoteMonitoringDevice(string id, string model, Patient owner)
    {
        Id = id;
        Model = model;
        Owner = owner;
        ConnectedAt = DateTime.Now;
    }

    public RemoteMonitoringDevice(RemoteMonitoringDevice source)
        : this(source.Id + "-COPY", source.Model, source.Owner)
    {
        _measurements.AddRange(source._measurements);
    }

    public string Id { get; }

    public string Model { get; set; }

    public Patient Owner { get; }

    public DateTime ConnectedAt { get; }

    public IReadOnlyList<VitalSigns> Measurements => _measurements;

    public void Record(VitalSigns vitalSigns)
    {
        _measurements.Add(vitalSigns);
    }

    public bool IsActive() => (DateTime.Now - ConnectedAt).TotalDays < 365;

    public bool HasCriticalMeasurements() => _measurements.Any(m => m.IsCritical());
}
