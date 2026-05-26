Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("Версія 2: конструктори та аксесори");
Console.WriteLine("Старт імітації");

var doctor = new Doctor("D-100", "Олена Коваль", "Кардіолог", 9);
var patient = new Patient("P-001", "Андрій Шевченко", "+380631234567", "Середня");
var patientCopy = new Patient(patient);
patientCopy.Phone = "+380631111111";

var department = new Department("CARD", "Кардіологія", doctor);
var clinic = new SmartClinic("SM-01", "Smart-медицина Київ", department);

Console.WriteLine(clinic.Describe());
Console.WriteLine(patient.Describe());
Console.WriteLine($"Копія пацієнта: {patientCopy.FullName}, телефон: {patientCopy.Phone}");
Console.WriteLine($"Створено пацієнтів: {Patient.CreatedCount}");
Console.WriteLine("Фініш імітації");

public class SmartClinic
{
    public SmartClinic()
        : this("CL-000", "Нова клініка", new Department())
    {
    }

    public SmartClinic(string id, string name, Department department)
    {
        Id = id;
        Name = name;
        Department = department;
    }

    public SmartClinic(SmartClinic source)
        : this(source.Id + "-COPY", source.Name, source.Department)
    {
    }

    public string Id { get; }

    public string Name { get; set; }

    public Department Department { get; set; }

    public string Describe() => $"Клініка {Name}, відділення: {Department.Name}";
}

public class Department
{
    public Department()
        : this("DEP", "Нове відділення", new Doctor())
    {
    }

    public Department(string id, string name, Doctor mainDoctor)
    {
        Id = id;
        Name = name;
        MainDoctor = mainDoctor;
    }

    public string Id { get; }

    public string Name { get; set; }

    public Doctor MainDoctor { get; set; }
}

public class Patient
{
    private string _phone = "невідомо";

    static Patient()
    {
        CreatedCount = 0;
    }

    public Patient()
        : this("P-000", "Новий пацієнт", "невідомо", "Низька")
    {
    }

    public Patient(string id, string fullName, string phone, string riskGroup)
    {
        Id = id;
        FullName = fullName;
        Phone = phone;
        RiskGroup = riskGroup;
        CreatedCount++;
    }

    public Patient(Patient source)
        : this(source.Id + "-COPY", source.FullName, source.Phone, source.RiskGroup)
    {
    }

    private Patient(string fullName)
        : this("P-PRIVATE", fullName, "невідомо", "Низька")
    {
    }

    public static int CreatedCount { get; private set; }

    public string Id { get; }

    public string FullName { get; set; }

    public string Phone
    {
        get => _phone;
        set => _phone = string.IsNullOrWhiteSpace(value) ? "невідомо" : value;
    }

    public string RiskGroup { get; set; }

    public string Describe() => $"Пацієнт {FullName}, телефон: {Phone}, група ризику: {RiskGroup}";
}

public class Doctor
{
    public Doctor()
        : this("D-000", "Черговий лікар", "Загальна практика", 0)
    {
    }

    public Doctor(string id, string fullName, string specialization, int yearsOfExperience)
    {
        Id = id;
        FullName = fullName;
        Specialization = specialization;
        YearsOfExperience = yearsOfExperience;
    }

    public Doctor(Doctor source)
        : this(source.Id + "-COPY", source.FullName, source.Specialization, source.YearsOfExperience)
    {
    }

    public string Id { get; }

    public string FullName { get; set; }

    public string Specialization { get; set; }

    public int YearsOfExperience { get; set; }
}
