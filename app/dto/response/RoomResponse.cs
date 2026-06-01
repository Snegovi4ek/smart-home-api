namespace rut_smart_home.net.dto.response;

public record RoomResponse
{
    public Guid Id { get; init; }
    public Guid HomeId { get; init; }
    public string Name { get; init; } = string.Empty;
    public int? Floor { get; init; }
}
