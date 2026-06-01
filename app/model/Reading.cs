namespace rut_smart_home.net.model;

public class Reading
{
    public Guid Id { get; set; }
    public Guid SensorId { get; set; }
    public DateTime RecordedAtUtc { get; set; }
    public decimal Value { get; set; }
}
