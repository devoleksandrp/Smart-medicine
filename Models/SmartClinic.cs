using SmartMedicine.Exceptions;

namespace SmartMedicine.Models;

public sealed class SmartClinic : IIdentifiable
{
    private readonly List<Department> _departments = new();
    private readonly List<Appointment> _appointments = new();

    public SmartClinic()
        : this("CL-000", "Нова Smart-клініка", Array.Empty<Department>())
    {
    }

    public SmartClinic(string id, string name, IEnumerable<Department> departments)
    {
        Id = id;
        Name = name;
        _departments.AddRange(departments);
    }

    public SmartClinic(SmartClinic source)
        : this(source.Id + "-COPY", source.Name, source._departments)
    {
        _appointments.AddRange(source._appointments);
    }

    public string Id { get; }

    public string Name { get; set; }

    public IReadOnlyList<Department> Departments => _departments;

    public IReadOnlyList<Appointment> Appointments => _appointments;

    public Appointment ScheduleAppointment(Patient patient, Doctor doctor, DateTime scheduledAt, AppointmentKind kind, string reason)
    {
        if (scheduledAt <= DateTime.Now)
        {
            throw new AppointmentSchedulingException("Дата прийому має бути в майбутньому.");
        }

        if (!doctor.IsAvailableFor(scheduledAt))
        {
            throw new AppointmentSchedulingException("Лікар уже має прийом у цей час.");
        }

        var appointment = new Appointment($"A-{_appointments.Count + 1:000}", patient, doctor, scheduledAt, kind, reason);
        _appointments.Add(appointment);
        doctor.Reserve(scheduledAt);
        return appointment;
    }

    public Department GetDepartmentAt(int index) => _departments[index];

    public bool HasTelemedicineDepartment() => _departments.Any(d => d.Name.Contains("Теле", StringComparison.OrdinalIgnoreCase));

    public string Describe()
    {
        return $"Клініка '{Name}' має {_departments.Count} відділення; телемедицина доступна: {HasTelemedicineDepartment()}";
    }
}
