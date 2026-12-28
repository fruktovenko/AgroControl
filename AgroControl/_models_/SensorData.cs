namespace AgroControl._models_;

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
}
