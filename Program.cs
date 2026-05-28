Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("Версія 4: перевантаження операторів");
Console.WriteLine("Старт імітації");

var morning = new VitalSigns(37.2, 96, 138, 88, 95);
var evening = new VitalSigns(36.9, 88, 128, 82, 97);
var average = (morning + evening) / 2;
var limit = new VitalSigns(38.0, 110, 150, 95, 94);

Console.WriteLine($"Ранкові показники: {morning}");
Console.WriteLine($"Вечірні показники: {evening}");
Console.WriteLine($"Середні показники: {average}");
Console.WriteLine($"Середні показники кращі за ліміт: {average < limit}");
Console.WriteLine($"Оператор ! для критичного стану: {!limit}");
Console.WriteLine($"Показники після ++: {++average}");
Console.WriteLine("Фініш імітації");

public readonly struct VitalSigns : IComparable<VitalSigns>
{
    public VitalSigns(double temperature, int pulse, int systolicPressure, int diastolicPressure, int oxygenSaturation)
    {
        Temperature = temperature;
        Pulse = pulse;
        SystolicPressure = systolicPressure;
        DiastolicPressure = diastolicPressure;
        OxygenSaturation = oxygenSaturation;
    }

    public double Temperature { get; }

    public int Pulse { get; }

    public int SystolicPressure { get; }

    public int DiastolicPressure { get; }

    public int OxygenSaturation { get; }

    public double RiskScore => Temperature + Pulse / 10.0 + SystolicPressure / 20.0 + (100 - OxygenSaturation);

    public bool IsCritical() => Temperature >= 38 || Pulse > 110 || SystolicPressure >= 150 || OxygenSaturation < 94;

    public int CompareTo(VitalSigns other) => RiskScore.CompareTo(other.RiskScore);

    public static VitalSigns operator +(VitalSigns left, VitalSigns right)
    {
        return new VitalSigns(left.Temperature + right.Temperature, left.Pulse + right.Pulse, left.SystolicPressure + right.SystolicPressure, left.DiastolicPressure + right.DiastolicPressure, left.OxygenSaturation + right.OxygenSaturation);
    }

    public static VitalSigns operator -(VitalSigns left, VitalSigns right)
    {
        return new VitalSigns(left.Temperature - right.Temperature, left.Pulse - right.Pulse, left.SystolicPressure - right.SystolicPressure, left.DiastolicPressure - right.DiastolicPressure, left.OxygenSaturation - right.OxygenSaturation);
    }

    public static VitalSigns operator *(VitalSigns vitalSigns, int factor)
    {
        return new VitalSigns(vitalSigns.Temperature * factor, vitalSigns.Pulse * factor, vitalSigns.SystolicPressure * factor, vitalSigns.DiastolicPressure * factor, vitalSigns.OxygenSaturation * factor);
    }

    public static VitalSigns operator /(VitalSigns vitalSigns, int divisor)
    {
        return new VitalSigns(vitalSigns.Temperature / divisor, vitalSigns.Pulse / divisor, vitalSigns.SystolicPressure / divisor, vitalSigns.DiastolicPressure / divisor, vitalSigns.OxygenSaturation / divisor);
    }

    public static VitalSigns operator +(VitalSigns vitalSigns) => vitalSigns;

    public static VitalSigns operator -(VitalSigns vitalSigns)
    {
        return new VitalSigns(-vitalSigns.Temperature, -vitalSigns.Pulse, -vitalSigns.SystolicPressure, -vitalSigns.DiastolicPressure, -vitalSigns.OxygenSaturation);
    }

    public static VitalSigns operator ++(VitalSigns vitalSigns) => vitalSigns + new VitalSigns(0.1, 1, 1, 1, 0);

    public static VitalSigns operator --(VitalSigns vitalSigns) => vitalSigns - new VitalSigns(0.1, 1, 1, 1, 0);

    public static bool operator !(VitalSigns vitalSigns) => vitalSigns.IsCritical();

    public static bool operator true(VitalSigns vitalSigns) => !vitalSigns.IsCritical();

    public static bool operator false(VitalSigns vitalSigns) => vitalSigns.IsCritical();

    public static bool operator ==(VitalSigns left, VitalSigns right) => left.Equals(right);

    public static bool operator !=(VitalSigns left, VitalSigns right) => !left.Equals(right);

    public static bool operator <(VitalSigns left, VitalSigns right) => left.CompareTo(right) < 0;

    public static bool operator >(VitalSigns left, VitalSigns right) => left.CompareTo(right) > 0;

    public static bool operator <=(VitalSigns left, VitalSigns right) => left.CompareTo(right) <= 0;

    public static bool operator >=(VitalSigns left, VitalSigns right) => left.CompareTo(right) >= 0;

    public override bool Equals(object? obj) => obj is VitalSigns other && CompareTo(other) == 0;

    public override int GetHashCode() => HashCode.Combine(Temperature, Pulse, SystolicPressure, DiastolicPressure, OxygenSaturation);

    public override string ToString() => $"T={Temperature:0.0}°C, пульс={Pulse}, тиск={SystolicPressure}/{DiastolicPressure}, SpO2={OxygenSaturation}%";
}
