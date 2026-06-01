namespace rut_smart_home.net.dto.response;

public record ReadingResponse
{
    public Guid Id { get; init; }
    public Guid SensorId { get; init; }
    public DateTime RecordedAtUtc { get; init; }
    public decimal Value { get; init; }
}
