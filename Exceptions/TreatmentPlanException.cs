namespace SmartMedicine.Exceptions;

public sealed class TreatmentPlanException : SmartMedicineException
{
    public TreatmentPlanException(string message)
        : base(message)
    {
    }
}
