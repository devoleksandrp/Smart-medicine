namespace SmartMedicine.Exceptions;

public sealed class AppointmentSchedulingException : SmartMedicineException
{
    public AppointmentSchedulingException(string message)
        : base(message)
    {
    }
}
