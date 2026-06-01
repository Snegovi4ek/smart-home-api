using Microsoft.EntityFrameworkCore;
using rut_smart_home.net.database;
using rut_smart_home.net.dto.request;
using rut_smart_home.net.interfaces;
using rut_smart_home.net.model;

namespace rut_smart_home.net.services;

public class DeviceService(SmartHomeDbContext db) : IDeviceService
{
    public async Task<IReadOnlyList<Device>> GetAllAsync(Guid? roomId)
    {
        var query = db.Devices.AsNoTracking().AsQueryable();
        if (roomId is { } rid)
        {
            query = query.Where(x => x.RoomId == rid);
        }

        return await query.OrderBy(x => x.Name).ToListAsync();
    }

    public async Task<Device?> GetByIdAsync(Guid id)
        => await db.Devices.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<Device> AddAsync(CreateDeviceRequest request)
    {
        Validate(request.Name, request.Kind, request.PowerWatts);
        await EnsureRoomExistsAsync(request.RoomId);

        var id = request.Id ?? Guid.NewGuid();
        if (await db.Devices.AnyAsync(x => x.Id == id))
        {
            throw new InvalidOperationException($"Устройство с идентификатором {id} уже существует.");
        }

        var entity = new Device
        {
            Id = id,
            RoomId = request.RoomId,
            Name = request.Name.Trim(),
            Kind = request.Kind.Trim(),
            IsOn = request.IsOn,
            PowerWatts = request.PowerWatts
        };

        db.Devices.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<Device?> UpdateAsync(Guid id, UpdateDeviceRequest request)
    {
        Validate(request.Name, request.Kind, request.PowerWatts);

        var entity = await db.Devices.FirstOrDefaultAsync(x => x.Id == id);
        if (entity is null)
        {
            return null;
        }

        entity.Name = request.Name.Trim();
        entity.Kind = request.Kind.Trim();
        entity.IsOn = request.IsOn;
        entity.PowerWatts = request.PowerWatts;
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var entity = await db.Devices.FirstOrDefaultAsync(x => x.Id == id);
        if (entity is null)
        {
            return false;
        }

        db.Devices.Remove(entity);
        await db.SaveChangesAsync();
        return true;
    }

    private static void Validate(string name, string kind, int powerWatts)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Имя устройства не должно быть пустым.");
        }

        if (string.IsNullOrWhiteSpace(kind))
        {
            throw new ArgumentException("Тип устройства не должен быть пустым.");
        }

        if (powerWatts < 0)
        {
            throw new ArgumentException("Мощность не может быть отрицательной.");
        }
    }

    private async Task EnsureRoomExistsAsync(Guid roomId)
    {
        if (!await db.Rooms.AnyAsync(x => x.Id == roomId))
        {
            throw new InvalidOperationException("Комната не найдена.");
        }
    }
}
