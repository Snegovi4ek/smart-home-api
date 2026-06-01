namespace rut_smart_home.net.model;

public class Sensor
{
    public Guid Id { get; set; }
    public Guid RoomId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Kind { get; set; } = string.Empty;
    public string? Unit { get; set; }
    public decimal? LastReadingValue { get; set; }
    public DateTime? LastReadingAtUtc { get; set; }
}
