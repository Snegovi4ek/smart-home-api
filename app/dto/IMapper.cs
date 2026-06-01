using rut_smart_home.net.dto.response;
using rut_smart_home.net.model;

namespace rut_smart_home.net.dto;

public interface IMapper
{
    HomeResponse Map(Home entity);
    RoomResponse Map(Room entity);
    SensorResponse Map(Sensor entity);
    DeviceResponse Map(Device entity);
    ReadingResponse Map(Reading entity);
}
