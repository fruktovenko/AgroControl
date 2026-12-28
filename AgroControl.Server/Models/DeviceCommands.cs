namespace AgroControl.Server.Models;

public class DeviceCommands
{
    public bool PumpOn { get; set; }
    public bool LampOn { get; set; }
    public int LampBrightness { get; set; } = 100;
}