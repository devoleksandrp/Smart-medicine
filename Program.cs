Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("Версія 3: предикатні функції та бізнес-методи");
Console.WriteLine("Старт імітації");

var doctor = new Doctor("D-100", "Олена Коваль", "Кардіолог", 9);
var patient = new Patient("P-001", "Андрій Шевченко", "+380631234567", new DateTime(1988, 4, 12), RiskGroup.Medium);
var vitals = new VitalSigns(37.2, 96, 138, 88, 95);
var appointment = new Appointment(patient, doctor, DateTime.Now.AddHours(2), "Контроль тиску");

Console.WriteLine(patient.Describe());
Console.WriteLine($"Пацієнт повнолітній: {patient.IsAdult()}");
Console.WriteLine($"Пацієнт потребує уваги лікаря: {patient.NeedsDoctorAttention(vitals)}");
Console.WriteLine($"Лікар досвідчений: {doctor.IsExperienced()}");
Console.WriteLine($"Прийом активний: {appointment.IsPlanned()}");
Console.WriteLine("Фініш імітації");

public enum RiskGroup
{
    Low,
    Medium,
    High
}

public class Patient
{
    public Patient(string id, string fullName, string phone, DateTime birthDate, RiskGroup riskGroup)
    {
        Id = id;
        FullName = fullName;
        Phone = phone;
        BirthDate = birthDate;
        RiskGroup = riskGroup;
    }

    public string Id { get; }

    public string FullName { get; set; }

    public string Phone { get; set; }

    public DateTime BirthDate { get; }

    public RiskGroup RiskGroup { get; set; }

    public int Age => (int)((DateTime.Today - BirthDate).TotalDays / 365.25);

    public bool IsAdult() => Age >= 18;

    public bool IsHighRisk() => RiskGroup == RiskGroup.High;

    public bool NeedsDoctorAttention(VitalSigns vitalSigns)
    {
        return IsHighRisk() || vitalSigns.IsCritical() || vitalSigns.SystolicPressure >= 135;
    }

    public string Describe() => $"Пацієнт {FullName}, вік {Age}, група ризику: {RiskGroup}";
}

public class Doctor
{
    public Doctor(string id, string fullName, string specialization, int yearsOfExperience)
    {
        Id = id;
        FullName = fullName;
        Specialization = specialization;
        YearsOfExperience = yearsOfExperience;
    }

    public string Id { get; }

    public string FullName { get; set; }

    public string Specialization { get; set; }

    public int YearsOfExperience { get; set; }

    public bool IsExperienced() => YearsOfExperience >= 5;
}

public class Appointment
{
    public Appointment(Patient patient, Doctor doctor, DateTime scheduledAt, string reason)
    {
        Patient = patient;
        Doctor = doctor;
        ScheduledAt = scheduledAt;
        Reason = reason;
    }

    public Patient Patient { get; }

    public Doctor Doctor { get; }

    public DateTime ScheduledAt { get; }

    public string Reason { get; set; }

    public bool IsPlanned() => ScheduledAt > DateTime.Now;
}

public class VitalSigns
{
    public VitalSigns(double temperature, int pulse, int systolicPressure, int diastolicPressure, int oxygenSaturation)
    {
        Temperature = temperature;
        Pulse = pulse;
        SystolicPressure = systolicPressure;
        DiastolicPressure = diastolicPressure;
        OxygenSaturation = oxygenSaturation;
    }

    public double Temperature { get; }

    public int Pulse { get; }

    public int SystolicPressure { get; }

    public int DiastolicPressure { get; }

    public int OxygenSaturation { get; }

    public bool IsCritical() => Temperature >= 38 || Pulse > 110 || SystolicPressure >= 150 || OxygenSaturation < 94;
}
