namespace SmartMedicine.Models;

public sealed class MedicalRecord : IIdentifiable
{
    private readonly List<string> _observations = new();

    public MedicalRecord()
        : this(new Patient())
    {
    }

    public MedicalRecord(Patient patient)
    {
        Id = $"MR-{patient.Id}";
        Patient = patient;
        patient.AttachMedicalRecord(this);
    }

    public MedicalRecord(MedicalRecord source)
        : this(source.Patient)
    {
        _observations.AddRange(source._observations);
    }

    public string Id { get; }

    public Patient Patient { get; }

    public IReadOnlyList<string> Observations => _observations;

    public void AddObservation(string observation)
    {
        if (string.IsNullOrWhiteSpace(observation))
        {
            throw new ArgumentException("Спостереження не може бути порожнім.");
        }

        _observations.Add($"{DateTime.Now:g}: {observation}");
    }

    public bool HasObservations() => _observations.Count > 0;
}
