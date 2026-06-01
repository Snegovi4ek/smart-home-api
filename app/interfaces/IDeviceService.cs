using rut_smart_home.net.dto.request;
using rut_smart_home.net.model;

namespace rut_smart_home.net.interfaces;

public interface IDeviceService
{
    Task<IReadOnlyList<Device>> GetAllAsync(Guid? roomId);
    Task<Device?> GetByIdAsync(Guid id);
    Task<Device> AddAsync(CreateDeviceRequest request);
    Task<Device?> UpdateAsync(Guid id, UpdateDeviceRequest request);
    Task<bool> DeleteAsync(Guid id);
}
