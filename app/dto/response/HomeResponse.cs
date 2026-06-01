namespace rut_smart_home.net.dto.response;

public record HomeResponse
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string? Description { get; init; }
}
