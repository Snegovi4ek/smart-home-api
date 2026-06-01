namespace rut_smart_home.net.model;

public class Room
{
    public Guid Id { get; set; }
    public Guid HomeId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int? Floor { get; set; }
}
