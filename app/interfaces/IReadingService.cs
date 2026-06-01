using rut_smart_home.net.dto.request;
using rut_smart_home.net.dto.response;
using rut_smart_home.net.model;

namespace rut_smart_home.net.interfaces;

public interface IReadingService
{
    Task<IReadOnlyList<Reading>> GetAllAsync(Guid? sensorId);
    Task<Reading?> GetByIdAsync(Guid id);
    Task<Reading> CreateAsync(CreateReadingRequest request);
    Task<bool> DeleteAsync(Guid id);
    Task<SensorReadingSummaryResponse?> GetSensorSummaryAsync(Guid sensorId);
}
