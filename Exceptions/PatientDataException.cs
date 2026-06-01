namespace SmartMedicine.Exceptions;

public sealed class PatientDataException : SmartMedicineException
{
    public PatientDataException(string message)
        : base(message)
    {
    }
}
