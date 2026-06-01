namespace SmartMedicine.Models;

public abstract class MedicalWorker : Person
{
    protected MedicalWorker()
    {
        Role = "Працівник";
    }

    protected MedicalWorker(string id, string fullName, string phone, string role)
        : base(id, fullName, phone)
    {
        Role = role;
    }

    protected MedicalWorker(MedicalWorker source)
        : base(source)
    {
        Role = source.Role;
    }

    public string Role { get; protected set; }

    public bool CanContactPatient(Patient patient) => patient.HasContactPhone();
}
