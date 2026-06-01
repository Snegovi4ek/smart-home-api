namespace rut_smart_home.net.dto.response;

public record SensorReadingSummaryResponse
{
    public Guid SensorId { get; init; }
    public int ReadingsCount { get; init; }
    public Guid? LatestReadingId { get; init; }
    public decimal? LatestValue { get; init; }
    public DateTime? LatestRecordedAtUtc { get; init; }
}
