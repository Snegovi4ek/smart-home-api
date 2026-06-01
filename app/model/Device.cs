namespace rut_smart_home.net.model;

public class Device
{
    public Guid Id { get; set; }
    public Guid RoomId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Kind { get; set; } = string.Empty;
    public bool IsOn { get; set; }
    public int PowerWatts { get; set; }
}
