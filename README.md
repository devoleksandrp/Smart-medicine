# SmartMedicine

Тема: **Моделювання бізнес-процесів в системі Smart-медицина**.

Проєкт виконано як консольний застосунок C# для дисципліни **Вступ до ООП**. Основний сценарій імітує роботу Smart-медичної системи: реєстрація пацієнта, підключення пристрою віддаленого моніторингу, запис показників, планування онлайн-консультації, формування медичної карти та плану лікування.

## Як запустити

```powershell
dotnet run --project C:\Users\user\Desktop\OOP\Project\SmartMedicine\SmartMedicine.csproj
```

## Об'єктно-орієнтована декомпозиція

- `SmartClinic` агрегує відділення та прийоми.
- `Department` агрегує лікарів і медичних сестер.
- `Patient`, `Doctor`, `Nurse` описують учасників процесу.
- `MedicalRecord` є композицією для пацієнта.
- `RemoteMonitoringDevice` пов'язаний із пацієнтом і зберігає вимірювання.
- `VitalSigns` моделює медичні показники та містить перевантаження операторів.
- `BusinessProcess`, `ConsultationProcess`, `IBusinessProcess` описують бізнес-процес консультації.
- Власні винятки розміщено в просторі назв `SmartMedicine.Exceptions`.

## План релізів EduScrum

| Реліз | Зміст | Реалізація |
| --- | --- | --- |
| 1 | Декомпозиція предметної області, сценарій, каркас програми | Класи домену, `Program.Main`, запуск імітації |
| 2 | Конструктори та аксесори | Конструктори без параметрів, з параметрами, копіювання, статичні та приватні конструктори, властивості |
| 3 | Предикатні функції та методи | `IsAdult`, `IsHighRisk`, `NeedsDoctorAttention`, `IsAvailableFor`, `HasCriticalMeasurements` |
| 4 | Перевантаження операторів | `VitalSigns`: `+`, `-`, `*`, `/`, унарні `+`, `-`, `++`, `--`, `!`, `true`, `false`, `==`, `!=`, `<`, `>`, `<=`, `>=` |
| 5 | Успадкування, інтерфейси, абстрактні класи | `Person`, `MedicalWorker`, `Doctor`, `Nurse`, `IBusinessProcess`, `BusinessProcess` |
| 6 | Обробка виняткових ситуацій і повний сценарій | `try-catch`, власні винятки, демонстрація некоректної дати, телефону, ділення на нуль, виходу за межі списку |

## Діаграма класів

```mermaid
classDiagram
    class IIdentifiable {
        <<interface>>
        +string Id
    }

    class Person {
        <<abstract>>
        +string Id
        +string FullName
        +string Phone
        +bool HasContactPhone()
        +string Describe()
    }

    class MedicalWorker {
        <<abstract>>
        +string Role
        +bool CanContactPatient(Patient)
    }

    class Patient {
        +DateTime BirthDate
        +RiskGroup RiskGroup
        +int Age
        +bool IsAdult()
        +bool NeedsDoctorAttention(VitalSigns)
    }

    class Doctor {
        +string Specialization
        +int YearsOfExperience
        +double Rating
        +bool IsAvailableFor(DateTime)
    }

    class Nurse {
        +string CareArea
        +bool CanMonitor(RemoteMonitoringDevice)
    }

    class SmartClinic {
        +string Name
        +Appointment ScheduleAppointment(...)
        +bool HasTelemedicineDepartment()
    }

    class Department {
        +string Name
        +void AddDoctor(Doctor)
        +void AssignNurse(Nurse)
    }

    class Appointment {
        +Patient Patient
        +Doctor Doctor
        +AppointmentKind Kind
        +bool IsRemote()
    }

    class MedicalRecord {
        +Patient Patient
        +void AddObservation(string)
    }

    class RemoteMonitoringDevice {
        +Patient Owner
        +void Record(VitalSigns)
        +bool HasCriticalMeasurements()
    }

    class VitalSigns {
        +double Temperature
        +int Pulse
        +bool IsCritical()
    }

    class IBusinessProcess {
        <<interface>>
        +string Execute()
    }

    class BusinessProcess {
        <<abstract>>
        +string Name
        +bool IsCompleted
    }

    class ConsultationProcess {
        +string Execute()
    }

    IIdentifiable <|.. Person
    Person <|-- Patient
    Person <|-- MedicalWorker
    MedicalWorker <|-- Doctor
    MedicalWorker <|-- Nurse
    IIdentifiable <|.. SmartClinic
    IIdentifiable <|.. Department
    SmartClinic o-- Department
    Department o-- Doctor
    Department o-- Nurse
    Appointment --> Patient
    Appointment --> Doctor
    Patient *-- MedicalRecord
    RemoteMonitoringDevice --> Patient
    RemoteMonitoringDevice *-- VitalSigns
    IBusinessProcess <|.. BusinessProcess
    BusinessProcess <|-- ConsultationProcess
    ConsultationProcess --> Appointment
    ConsultationProcess --> MedicalRecord
    ConsultationProcess --> RemoteMonitoringDevice
```

## Примітка щодо дат

Для захисту можна вести чесний журнал виконання за реальними датами роботи. Історію Git-комітів заднім числом підробляти не потрібно.
