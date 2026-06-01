namespace SmartMedicine.Models;

public sealed class Patient : Person
{
    static Patient()
    {
        CreatedCount = 0;
    }

    public Patient()
        : this("P-000", "Новий пацієнт", "невідомо", DateTime.Today.AddYears(-18), RiskGroup.Low)
    {
    }

    public Patient(string id, string fullName, string phone, DateTime birthDate, RiskGroup riskGroup)
        : base(id, fullName, phone)
    {
        BirthDate = birthDate;
        RiskGroup = riskGroup;
        CreatedCount++;
    }

    public Patient(Patient source)
        : this(source.Id + "-COPY", source.FullName, source.Phone, source.BirthDate, source.RiskGroup)
    {
    }

    private Patient(string id, string fullName, string phone, DateTime birthDate)
        : this(id, fullName, phone, birthDate, RiskGroup.Low)
    {
    }

    public static int CreatedCount { get; private set; }

    public DateTime BirthDate { get; }

    public RiskGroup RiskGroup { get; set; }

    public MedicalRecord? MedicalRecord { get; private set; }

    public int Age => (int)((DateTime.Today - BirthDate).TotalDays / 365.25);

    public static Patient CreateRegistered(string id, string fullName, string phone, DateTime birthDate, RiskGroup riskGroup)
    {
        return new Patient(id, fullName, phone, birthDate) { RiskGroup = riskGroup };
    }

    public void AttachMedicalRecord(MedicalRecord record)
    {
        MedicalRecord = record ?? throw new ArgumentNullException(nameof(record));
    }

    public bool IsAdult() => Age >= 18;

    public bool IsHighRisk() => RiskGroup == RiskGroup.High;

    public bool NeedsDoctorAttention(VitalSigns vitalSigns)
    {
        return IsHighRisk() || vitalSigns.IsCritical() || vitalSigns.SystolicPressure >= 135;
    }

    public override string Describe()
    {
        return $"Пацієнт {FullName}, вік {Age}, група ризику: {RiskGroup}";
    }
}
