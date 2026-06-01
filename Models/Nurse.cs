namespace SmartMedicine.Models;

public sealed class Nurse : MedicalWorker
{
    public Nurse()
        : this("N-000", "Медична сестра", "невідомо", "Загальний догляд")
    {
    }

    public Nurse(string id, string fullName, string phone, string careArea)
        : base(id, fullName, phone, "Медична сестра")
    {
        CareArea = careArea;
    }

    public string CareArea { get; set; }

    public bool CanMonitor(RemoteMonitoringDevice device) => device.IsActive();

    public override string Describe()
    {
        return $"{Role} {FullName}, напрям: {CareArea}";
    }
}
