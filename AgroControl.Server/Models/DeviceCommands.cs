namespace AgroControl.Server.Models;

public sealed class DeviceCommands
{
    public bool PumpOn { get; set; }
    public bool LampOn { get; set; }
    public int LampBrightness { get; set; } = 100;

    public DeviceCommands Copy() => new()
    {
        PumpOn = PumpOn,
        LampOn = LampOn,
        LampBrightness = LampBrightness
    };
}
