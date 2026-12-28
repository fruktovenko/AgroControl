namespace AgroControl.Server.Models;

public sealed class SensorData
{
    public double? Temperature { get; set; }
    public double? AirHumidity { get; set; }
    public double? SoilMoisture { get; set; }
    public int? SoilRaw { get; set; }
    public bool? Motion { get; set; }
    public bool? PumpOn { get; set; }
    public bool? LampOn { get; set; }
    public int? LampBrightness { get; set; }
    public DateTimeOffset? LastUpdate { get; set; }
    public bool Connected { get; set; }

    public SensorData Copy() => new()
    {
        Temperature = Temperature,
        AirHumidity = AirHumidity,
        SoilMoisture = SoilMoisture,
        SoilRaw = SoilRaw,
        Motion = Motion,
        PumpOn = PumpOn,
        LampOn = LampOn,
        LampBrightness = LampBrightness,
        LastUpdate = LastUpdate,
        Connected = Connected
    };
}