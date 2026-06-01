namespace SmartMedicine.Models;

public abstract class Person : IIdentifiable
{
    private string _phone = "невідомо";

    protected Person()
        : this("unknown", "Невідома особа", "невідомо")
    {
    }

    protected Person(string id, string fullName, string phone)
    {
        Id = string.IsNullOrWhiteSpace(id) ? throw new ArgumentException("Ідентифікатор не може бути порожнім.") : id;
        FullName = string.IsNullOrWhiteSpace(fullName) ? throw new ArgumentException("ПІБ не може бути порожнім.") : fullName;
        Phone = phone;
    }

    protected Person(Person source)
        : this(source.Id, source.FullName, source.Phone)
    {
    }

    public string Id { get; }

    public string FullName { get; set; }

    public string Phone
    {
        get => _phone;
        set => _phone = string.IsNullOrWhiteSpace(value)
            ? throw new ArgumentException("Телефон не може бути порожнім.")
            : value;
    }

    public bool HasContactPhone() => Phone != "невідомо";

    public abstract string Describe();
}
