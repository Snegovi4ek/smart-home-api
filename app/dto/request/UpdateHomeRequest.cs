namespace rut_smart_home.net.dto.request;

public record UpdateHomeRequest
{
    public string Name { get; init; } = string.Empty;
    public string? Description { get; init; }
}
