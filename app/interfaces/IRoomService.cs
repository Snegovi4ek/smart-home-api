using rut_smart_home.net.dto.request;
using rut_smart_home.net.model;

namespace rut_smart_home.net.interfaces;

public interface IRoomService
{
    Task<IReadOnlyList<Room>> GetAllAsync(Guid? homeId);
    Task<Room?> GetByIdAsync(Guid id);
    Task<Room> AddAsync(CreateRoomRequest request);
    Task<Room?> UpdateAsync(Guid id, UpdateRoomRequest request);
    Task<bool> DeleteAsync(Guid id);
}
