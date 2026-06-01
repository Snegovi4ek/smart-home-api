namespace rut_smart_home.net.dto.response;

public record ErrorResponse
{
    public string Message { get; init; } = string.Empty;
}
