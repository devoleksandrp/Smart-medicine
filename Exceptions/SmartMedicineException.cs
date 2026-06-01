namespace SmartMedicine.Exceptions;

public class SmartMedicineException : Exception
{
    public SmartMedicineException()
    {
    }

    public SmartMedicineException(string message)
        : base(message)
    {
    }

    public SmartMedicineException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
