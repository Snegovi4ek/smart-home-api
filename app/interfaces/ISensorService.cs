using rut_smart_home.net.dto.request;
using rut_smart_home.net.model;

namespace rut_smart_home.net.interfaces;

public interface ISensorService
{
    Task<IReadOnlyList<Sensor>> GetAllAsync(Guid? roomId);
    Task<Sensor?> GetByIdAsync(Guid id);
    Task<Sensor> AddAsync(CreateSensorRequest request);
    Task<Sensor?> UpdateAsync(Guid id, UpdateSensorRequest request);
    Task<bool> DeleteAsync(Guid id);
}
