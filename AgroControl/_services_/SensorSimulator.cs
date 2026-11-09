namespace AgroControl._services_;

public class SensorSimulator
{
    private readonly Random _random = new();

    public double Temperature { get; private set; } = 24.0;
    public double AirHumidity { get; private set; } = 58.0;
    public double SoilMoisture { get; private set; } = 42.0;
    public double WaterLevel { get; private set; } = 75.0;
    public double SoilPh { get; private set; } = 6.5;

    public bool IsPumpOn { get; set; }

    public void Update()
    {
        Temperature = ChangeValue(Temperature, 0.2, 15, 35);
        AirHumidity = ChangeValue(AirHumidity, 1.0, 20, 90);
        SoilPh = ChangeValue(SoilPh, 0.03, 4.0, 8.0);

        if (IsPumpOn)
        {
            SoilMoisture += 1.2;
            WaterLevel -= 0.8;
        }
        else
        {
            SoilMoisture -= 0.15;
        }

        SoilMoisture = Math.Clamp(SoilMoisture, 0, 100);
        WaterLevel = Math.Clamp(WaterLevel, 0, 100);

        if (WaterLevel <= 0)
            IsPumpOn = false;
    }

    private double ChangeValue(double value, double step, double min, double max)
    {
        value += (_random.NextDouble() * 2 - 1) * step;
        return Math.Clamp(value, min, max);
    }
}