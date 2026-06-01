namespace rut_smart_home.net.dto.request;

public record CreateReadingRequest
{
    public Guid SensorId { get; init; }
    public decimal Value { get; init; }
}
