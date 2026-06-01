using rut_smart_home.net.dto.request;
using rut_smart_home.net.model;

namespace rut_smart_home.net.interfaces;

public interface IHomeService
{
    Task<IReadOnlyList<Home>> GetAllAsync();
    Task<Home?> GetByIdAsync(Guid id);
    Task<Home> AddAsync(CreateHomeRequest request);
    Task<Home?> UpdateAsync(Guid id, UpdateHomeRequest request);
    Task<bool> DeleteAsync(Guid id);
}
