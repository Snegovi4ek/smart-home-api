namespace rut_smart_home.net.dto.request;

public record CreateHomeRequest
{
    public Guid? Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string? Description { get; init; }
}
