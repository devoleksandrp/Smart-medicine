namespace SmartMedicine.Models;

public sealed class Doctor : MedicalWorker, IComparable<Doctor>
{
    private readonly List<DateTime> _busySlots = new();

    public Doctor()
        : this("D-000", "Черговий лікар", "невідомо", "Загальна практика", 0, 0)
    {
    }

    public Doctor(string id, string fullName, string phone, string specialization, int yearsOfExperience, double rating)
        : base(id, fullName, phone, "Лікар")
    {
        Specialization = specialization;
        YearsOfExperience = yearsOfExperience;
        Rating = rating;
    }

    public Doctor(Doctor source)
        : this(source.Id + "-COPY", source.FullName, source.Phone, source.Specialization, source.YearsOfExperience, source.Rating)
    {
    }

    public string Specialization { get; set; }

    public int YearsOfExperience { get; set; }

    public double Rating { get; private set; }

    public IReadOnlyList<DateTime> BusySlots => _busySlots;

    public void Reserve(DateTime dateTime)
    {
        _busySlots.Add(dateTime);
    }

    public bool IsExperienced() => YearsOfExperience >= 5;

    public bool IsAvailableFor(DateTime dateTime)
    {
        return !_busySlots.Any(slot => Math.Abs((slot - dateTime).TotalMinutes) < 30);
    }

    public override string Describe()
    {
        return $"{Role} {FullName}, спеціалізація: {Specialization}, рейтинг: {Rating:0.0}";
    }

    public int CompareTo(Doctor? other)
    {
        if (other is null)
        {
            return 1;
        }

        return Rating.CompareTo(other.Rating);
    }
}
