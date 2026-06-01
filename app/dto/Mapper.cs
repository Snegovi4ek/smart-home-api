using rut_smart_home.net.dto.response;
using rut_smart_home.net.model;

namespace rut_smart_home.net.dto;

public class Mapper : IMapper
{
    public HomeResponse Map(Home entity) => new()
    {
        Id = entity.Id,
        Name = entity.Name,
        Description = entity.Description
    };

    public RoomResponse Map(Room entity) => new()
    {
        Id = entity.Id,
        HomeId = entity.HomeId,
        Name = entity.Name,
        Floor = entity.Floor
    };

    public SensorResponse Map(Sensor entity) => new()
    {
        Id = entity.Id,
        RoomId = entity.RoomId,
        Name = entity.Name,
        Kind = entity.Kind,
        Unit = entity.Unit,
        LastReadingValue = entity.LastReadingValue,
        LastReadingAtUtc = entity.LastReadingAtUtc
    };

    public DeviceResponse Map(Device entity) => new()
    {
        Id = entity.Id,
        RoomId = entity.RoomId,
        Name = entity.Name,
        Kind = entity.Kind,
        IsOn = entity.IsOn,
        PowerWatts = entity.PowerWatts
    };

    public ReadingResponse Map(Reading entity) => new()
    {
        Id = entity.Id,
        SensorId = entity.SensorId,
        RecordedAtUtc = entity.RecordedAtUtc,
        Value = entity.Value
    };
}
