using System.Text;
using SmartMedicine.Exceptions;
using SmartMedicine.Models;

namespace SmartMedicine.Processes;

public sealed class ConsultationProcess : BusinessProcess
{
    public ConsultationProcess(
        SmartClinic clinic,
        Appointment appointment,
        MedicalRecord record,
        RemoteMonitoringDevice device,
        TreatmentPlan treatmentPlan)
        : base("Віддалена консультація пацієнта")
    {
        Clinic = clinic;
        Appointment = appointment;
        Record = record;
        Device = device;
        TreatmentPlan = treatmentPlan;
    }

    public SmartClinic Clinic { get; }

    public Appointment Appointment { get; }

    public MedicalRecord Record { get; }

    public RemoteMonitoringDevice Device { get; }

    public TreatmentPlan TreatmentPlan { get; }

    public override string Execute()
    {
        if (!Appointment.Doctor.CanContactPatient(Appointment.Patient))
        {
            throw new PatientDataException("Неможливо провести консультацію без контактного телефону пацієнта.");
        }

        if (!TreatmentPlan.IsReady())
        {
            throw new TreatmentPlanException("План лікування не містить кроків.");
        }

        var builder = new StringBuilder();
        builder.AppendLine($"Клініка: {Clinic.Name}");
        builder.AppendLine($"Прийом: {Appointment.Kind}, причина: {Appointment.Reason}");
        builder.AppendLine($"Лікар: {Appointment.Doctor.FullName}");
        builder.AppendLine($"Пацієнт: {Appointment.Patient.FullName}");
        builder.AppendLine($"Пристрій активний: {Device.IsActive()}");
        builder.AppendLine($"Критичні вимірювання: {Device.HasCriticalMeasurements()}");
        builder.AppendLine($"Записів у медичній карті: {Record.Observations.Count}");
        builder.AppendLine($"План лікування: {TreatmentPlan.Title}");

        foreach (var step in TreatmentPlan.Steps)
        {
            builder.AppendLine($"- {step}");
        }

        IsCompleted = true;
        return builder.ToString();
    }
}
