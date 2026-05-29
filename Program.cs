Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("Версія 5: успадкування, інтерфейси та абстрактні класи");
Console.WriteLine("Старт імітації");

Person patient = new Patient("P-001", "Андрій Шевченко", "+380631234567", RiskGroup.Medium);
MedicalWorker doctor = new Doctor("D-100", "Олена Коваль", "+380671112233", "Кардіолог", 9);
MedicalWorker nurse = new Nurse("N-220", "Ірина Мельник", "+380501234567", "Віддалений моніторинг");

var process = new ConsultationProcess("Віддалена консультація", (Patient)patient, (Doctor)doctor);
var result = process.Execute();

Console.WriteLine(patient.Describe());
Console.WriteLine(doctor.Describe());
Console.WriteLine(nurse.Describe());
Console.WriteLine(result);
Console.WriteLine($"Процес завершений: {process.IsCompleted}");
Console.WriteLine("Фініш імітації");

public interface IIdentifiable
{
    string Id { get; }
}

public interface IBusinessProcess
{
    string Name { get; }

    bool IsCompleted { get; }

    string Execute();
}

public enum RiskGroup
{
    Low,
    Medium,
    High
}

public abstract class Person : IIdentifiable
{
    protected Person(string id, string fullName, string phone)
    {
        Id = id;
        FullName = fullName;
        Phone = phone;
    }

    public string Id { get; }

    public string FullName { get; set; }

    public string Phone { get; set; }

    public bool HasContactPhone() => !string.IsNullOrWhiteSpace(Phone);

    public abstract string Describe();
}

public sealed class Patient : Person
{
    public Patient(string id, string fullName, string phone, RiskGroup riskGroup)
        : base(id, fullName, phone)
    {
        RiskGroup = riskGroup;
    }

    public RiskGroup RiskGroup { get; set; }

    public bool IsHighRisk() => RiskGroup == RiskGroup.High;

    public override string Describe() => $"Пацієнт {FullName}, група ризику: {RiskGroup}";
}

public abstract class MedicalWorker : Person
{
    protected MedicalWorker(string id, string fullName, string phone, string role)
        : base(id, fullName, phone)
    {
        Role = role;
    }

    public string Role { get; protected set; }

    public bool CanContactPatient(Patient patient) => patient.HasContactPhone();
}

public sealed class Doctor : MedicalWorker
{
    public Doctor(string id, string fullName, string phone, string specialization, int yearsOfExperience)
        : base(id, fullName, phone, "Лікар")
    {
        Specialization = specialization;
        YearsOfExperience = yearsOfExperience;
    }

    public string Specialization { get; set; }

    public int YearsOfExperience { get; set; }

    public bool IsExperienced() => YearsOfExperience >= 5;

    public override string Describe() => $"{Role} {FullName}, спеціалізація: {Specialization}";
}

public sealed class Nurse : MedicalWorker
{
    public Nurse(string id, string fullName, string phone, string careArea)
        : base(id, fullName, phone, "Медична сестра")
    {
        CareArea = careArea;
    }

    public string CareArea { get; set; }

    public override string Describe() => $"{Role} {FullName}, напрям: {CareArea}";
}

public abstract class BusinessProcess : IBusinessProcess
{
    protected BusinessProcess(string name)
    {
        Name = name;
    }

    public string Name { get; }

    public bool IsCompleted { get; protected set; }

    public abstract string Execute();
}

public sealed class ConsultationProcess : BusinessProcess
{
    public ConsultationProcess(string name, Patient patient, Doctor doctor)
        : base(name)
    {
        Patient = patient;
        Doctor = doctor;
    }

    public Patient Patient { get; }

    public Doctor Doctor { get; }

    public override string Execute()
    {
        IsCompleted = true;
        return $"Процес '{Name}': {Doctor.FullName} консультує пацієнта {Patient.FullName}.";
    }
}
