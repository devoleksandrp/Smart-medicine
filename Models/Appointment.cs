namespace SmartMedicine.Models;

public sealed class Appointment : IIdentifiable
{
    public Appointment()
        : this("A-000", new Patient(), new Doctor(), DateTime.Now.AddHours(1), AppointmentKind.OfficeVisit, "Первинний прийом")
    {
    }

    public Appointment(string id, Patient patient, Doctor doctor, DateTime scheduledAt, AppointmentKind kind, string reason)
    {
        Id = id;
        Patient = patient;
        Doctor = doctor;
        ScheduledAt = scheduledAt;
        Kind = kind;
        Reason = reason;
    }

    public Appointment(Appointment source)
        : this(source.Id + "-COPY", source.Patient, source.Doctor, source.ScheduledAt, source.Kind, source.Reason)
    {
    }

    public string Id { get; }

    public Patient Patient { get; }

    public Doctor Doctor { get; }

    public DateTime ScheduledAt { get; }

    public AppointmentKind Kind { get; }

    public string Reason { get; set; }

    public bool IsRemote() => Kind == AppointmentKind.RemoteConsultation;

    public bool IsUrgent() => Kind == AppointmentKind.Emergency || Reason.Contains("термін", StringComparison.OrdinalIgnoreCase);
}
