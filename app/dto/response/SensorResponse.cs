namespace rut_smart_home.net.dto.response;

public record SensorResponse
{
    public Guid Id { get; init; }
    public Guid RoomId { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Kind { get; init; } = string.Empty;
    public string? Unit { get; init; }
    public decimal? LastReadingValue { get; init; }
    public DateTime? LastReadingAtUtc { get; init; }
}
