namespace rut_smart_home.net.dto.request;

public record UpdateSensorRequest
{
    public string Name { get; init; } = string.Empty;
    public string Kind { get; init; } = string.Empty;
    public string? Unit { get; init; }
}
