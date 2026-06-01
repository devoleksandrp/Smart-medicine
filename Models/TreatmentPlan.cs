namespace SmartMedicine.Models;

public sealed class TreatmentPlan : IIdentifiable
{
    private readonly List<string> _steps = new();

    public TreatmentPlan()
        : this("TP-000", new Patient(), new Doctor(), "Базовий план")
    {
    }

    public TreatmentPlan(string id, Patient patient, Doctor doctor, string title)
    {
        Id = id;
        Patient = patient;
        Doctor = doctor;
        Title = title;
    }

    public TreatmentPlan(TreatmentPlan source)
        : this(source.Id + "-COPY", source.Patient, source.Doctor, source.Title)
    {
        _steps.AddRange(source._steps);
    }

    public string Id { get; }

    public Patient Patient { get; }

    public Doctor Doctor { get; }

    public string Title { get; set; }

    public IReadOnlyList<string> Steps => _steps;

    public void AddStep(string step)
    {
        if (string.IsNullOrWhiteSpace(step))
        {
            throw new ArgumentException("Крок плану не може бути порожнім.");
        }

        _steps.Add(step);
    }

    public bool IsReady() => _steps.Count > 0;
}
