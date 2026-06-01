namespace SmartMedicine.Models;

public sealed class Department : IIdentifiable
{
    private readonly List<Doctor> _doctors = new();
    private readonly List<Nurse> _nurses = new();

    public Department()
        : this("DEP", "Нове відділення")
    {
    }

    public Department(string id, string name)
    {
        Id = id;
        Name = name;
    }

    public Department(Department source)
        : this(source.Id + "-COPY", source.Name)
    {
        _doctors.AddRange(source._doctors);
        _nurses.AddRange(source._nurses);
    }

    public string Id { get; }

    public string Name { get; set; }

    public IReadOnlyList<Doctor> Doctors => _doctors;

    public IReadOnlyList<Nurse> Nurses => _nurses;

    public void AddDoctor(Doctor doctor)
    {
        if (!_doctors.Contains(doctor))
        {
            _doctors.Add(doctor);
        }
    }

    public void AssignNurse(Nurse nurse)
    {
        if (!_nurses.Contains(nurse))
        {
            _nurses.Add(nurse);
        }
    }

    public bool HasDoctors() => _doctors.Count > 0;
}
