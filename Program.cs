using SmartMedicine.Exceptions;
using SmartMedicine.Models;
using SmartMedicine.Processes;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("ПІБ студента: ____________________");
Console.WriteLine("Курс: ___   Група: ___");
Console.WriteLine("Варіант завдання: Моделювання бізнес-процесів в системі Smart-медицина");
Console.WriteLine("Версія 6");
Console.WriteLine("Старт імітації");
Console.WriteLine(new string('-', 72));

try
{
    var cardio = new Department("CARD", "Кардіологія");
    var telemedicine = new Department("TELE", "Телемедицина");

    var clinic = new SmartClinic("SM-01", "Smart-медицина Київ", new[] { cardio, telemedicine });

    var doctor = new Doctor(
        id: "D-100",
        fullName: "Олена Коваль",
        phone: "+380671112233",
        specialization: "Кардіолог",
        yearsOfExperience: 9,
        rating: 4.8);

    var nurse = new Nurse("N-220", "Ірина Мельник", "+380501234567", "Віддалений моніторинг");
    cardio.AddDoctor(doctor);
    telemedicine.AddDoctor(doctor);
    telemedicine.AssignNurse(nurse);

    var patient = Patient.CreateRegistered(
        id: "P-501",
        fullName: "Андрій Шевченко",
        phone: "+380631234567",
        birthDate: new DateTime(1988, 4, 12),
        riskGroup: RiskGroup.Medium);

    var copiedPatient = new Patient(patient);
    copiedPatient.Phone = "+380631111111";

    var device = new RemoteMonitoringDevice("DEV-77", "PulseBand Pro", patient);
    var morningVitals = new VitalSigns(37.2, 96, 138, 88, 95);
    var eveningVitals = new VitalSigns(36.9, 88, 128, 82, 97);
    device.Record(morningVitals);
    device.Record(eveningVitals);

    var averageVitals = (morningVitals + eveningVitals) / 2;
    var criticalLimit = new VitalSigns(38.0, 110, 150, 95, 94);

    var appointment = clinic.ScheduleAppointment(
        patient,
        doctor,
        DateTime.Now.AddHours(2),
        AppointmentKind.RemoteConsultation,
        "Контроль тиску після повідомлення від смарт-браслета");

    var record = new MedicalRecord(patient);
    record.AddObservation("Пацієнт скаржиться на підвищений тиск зранку.");

    var plan = new TreatmentPlan("TP-900", patient, doctor, "7-денний контроль тиску");
    plan.AddStep("Вимірювати тиск двічі на день");
    plan.AddStep("Передати показники через мобільний застосунок");
    plan.AddStep("Повторна онлайн-консультація через 7 днів");

    var consultation = new ConsultationProcess(clinic, appointment, record, device, plan);
    var report = consultation.Execute();

    Console.WriteLine("Реліз 1: декомпозиція та каркас");
    Console.WriteLine(clinic.Describe());
    Console.WriteLine(patient.Describe());
    Console.WriteLine(doctor.Describe());
    Console.WriteLine();

    Console.WriteLine("Реліз 2: конструктори та аксесори");
    Console.WriteLine($"Копія пацієнта: {copiedPatient.FullName}, телефон після зміни аксесором: {copiedPatient.Phone}");
    Console.WriteLine($"Статистика створених пацієнтів: {Patient.CreatedCount}");
    Console.WriteLine();

    Console.WriteLine("Реліз 3: предикатні функції та методи першого пріоритету");
    Console.WriteLine($"Пацієнт повнолітній: {patient.IsAdult()}");
    Console.WriteLine($"Потрібна консультація: {patient.NeedsDoctorAttention(averageVitals)}");
    Console.WriteLine($"Лікар доступний: {doctor.IsAvailableFor(appointment.ScheduledAt)}");
    Console.WriteLine();

    Console.WriteLine("Реліз 4: перевантаження операторів");
    Console.WriteLine($"Ранкові показники: {morningVitals}");
    Console.WriteLine($"Вечірні показники: {eveningVitals}");
    Console.WriteLine($"Середні показники: {averageVitals}");
    Console.WriteLine($"Середні показники кращі за критичний ліміт: {averageVitals < criticalLimit}");
    Console.WriteLine($"Оператор ! для критичного стану: {!criticalLimit}");
    Console.WriteLine();

    Console.WriteLine("Реліз 5: успадкування, інтерфейси, абстрактні класи");
    Console.WriteLine(nurse.Describe());
    Console.WriteLine($"Процес '{consultation.Name}' завершений: {consultation.IsCompleted}");
    Console.WriteLine();

    Console.WriteLine("Реліз 6: виняткові ситуації та повний сценарій");
    Console.WriteLine(report);
    DemonstrateExceptions(clinic, patient, doctor);
}
catch (SmartMedicineException ex)
{
    Console.WriteLine($"Помилка бізнес-процесу Smart-медицини: {ex.Message}");
}
catch (Exception ex)
{
    Console.WriteLine($"Непередбачена помилка: {ex.Message}");
}

Console.WriteLine(new string('-', 72));
Console.WriteLine("Фініш імітації");

static void DemonstrateExceptions(SmartClinic clinic, Patient patient, Doctor doctor)
{
    var scenarios = new Action[]
    {
        () => clinic.ScheduleAppointment(patient, doctor, DateTime.Now.AddMinutes(-5), AppointmentKind.OfficeVisit, "Некоректна дата"),
        () => patient.Phone = string.Empty,
        () => _ = new VitalSigns(36.6, 80, 120, 0, 98).PressureRatio(),
        () => _ = clinic.GetDepartmentAt(100)
    };

    foreach (var scenario in scenarios)
    {
        try
        {
            scenario();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Оброблено виняткову ситуацію: {ex.GetType().Name} - {ex.Message}");
        }
    }
}
