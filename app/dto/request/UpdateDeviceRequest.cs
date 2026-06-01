namespace rut_smart_home.net.dto.request;

public record UpdateDeviceRequest
{
    public string Name { get; init; } = string.Empty;
    public string Kind { get; init; } = string.Empty;
    public bool IsOn { get; init; }
    public int PowerWatts { get; init; }
}
