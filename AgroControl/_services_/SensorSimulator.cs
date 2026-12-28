using AgroControl._models_;

namespace AgroControl._services_;

public sealed class SensorSimulator
{
    private readonly Random _random = new();

    public double Temperature { get; private set; } = 24.0;
    public double AirHumidity { get; private set; } = 58.0;
    public double SoilMoisture { get; private set; } = 42.0;
    public bool Motion { get; private set; }
    public bool IsPumpOn { get; set; }
    public bool IsLampOn { get; set; }
    public int LampBrightness { get; set; } = 100;

    public void Update()
    {
        Temperature = ChangeValue(Temperature, 0.2, 15, 35);
        AirHumidity = ChangeValue(AirHumidity, 0.8, 20, 90);

        if (IsPumpOn)
            SoilMoisture += 0.6;
        else
            SoilMoisture -= 0.08;

        SoilMoisture = Math.Clamp(SoilMoisture, 0, 100);
        Motion = _random.Next(0, 12) == 0;
    }

    public SensorData ToSensorData() => new()
    {
        Temperature = Temperature,
        AirHumidity = AirHumidity,
        SoilMoisture = SoilMoisture,
        Motion = Motion,
        PumpOn = IsPumpOn,
        LampOn = IsLampOn,
        LampBrightness = LampBrightness,
        LastUpdate = DateTimeOffset.Now,
        Connected = true
    };

    private double ChangeValue(double value, double step, double min, double max)
    {
        value += (_random.NextDouble() * 2 - 1) * step;
        return Math.Clamp(value, min, max);
    }
}
