#nullable disable

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("ПІБ студента: ____________________");
Console.WriteLine("Курс: ___   Група: ___");
Console.WriteLine("Варіант: Моделювання бізнес-процесів в системі Smart-медицина");
Console.WriteLine("Версія 1");
Console.WriteLine("Старт імітації");

var patient = new Patient
{
    Id = "P-001",
    FullName = "Андрій Шевченко",
    RiskGroup = "Середня"
};

var doctor = new Doctor
{
    Id = "D-100",
    FullName = "Олена Коваль",
    Specialization = "Кардіолог"
};

var department = new Department
{
    Id = "CARD",
    Name = "Кардіологія",
    MainDoctor = doctor
};

var clinic = new SmartClinic
{
    Id = "SM-01",
    Name = "Smart-медицина Київ",
    Department = department
};

Console.WriteLine(clinic.Describe());
Console.WriteLine(patient.Describe());
Console.WriteLine(doctor.Describe());
Console.WriteLine("Фініш імітації");

public class SmartClinic
{
    public string Id;
    public string Name;
    public Department Department;

    public string Describe()
    {
        return $"Клініка {Name}, відділення: {Department.Name}";
    }
}

public class Department
{
    public string Id;
    public string Name;
    public Doctor MainDoctor;
}

public class Patient
{
    public string Id;
    public string FullName;
    public string RiskGroup;

    public string Describe()
    {
        return $"Пацієнт {FullName}, група ризику: {RiskGroup}";
    }
}

public class Doctor
{
    public string Id;
    public string FullName;
    public string Specialization;

    public string Describe()
    {
        return $"Лікар {FullName}, спеціалізація: {Specialization}";
    }
}
