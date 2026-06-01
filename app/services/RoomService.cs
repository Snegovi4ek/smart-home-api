using Microsoft.EntityFrameworkCore;
using rut_smart_home.net.database;
using rut_smart_home.net.dto.request;
using rut_smart_home.net.interfaces;
using rut_smart_home.net.model;

namespace rut_smart_home.net.services;

public class RoomService(SmartHomeDbContext db) : IRoomService
{
    public async Task<IReadOnlyList<Room>> GetAllAsync(Guid? homeId)
    {
        var query = db.Rooms.AsNoTracking().AsQueryable();
        if (homeId is { } hid)
        {
            query = query.Where(x => x.HomeId == hid);
        }

        return await query.OrderBy(x => x.Floor).ThenBy(x => x.Name).ToListAsync();
    }

    public async Task<Room?> GetByIdAsync(Guid id)
        => await db.Rooms.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<Room> AddAsync(CreateRoomRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            throw new ArgumentException("Имя комнаты не должно быть пустым.");
        }

        if (!await db.Homes.AnyAsync(x => x.Id == request.HomeId))
        {
            throw new InvalidOperationException("Дом не найден.");
        }

        var id = request.Id ?? Guid.NewGuid();
        if (await db.Rooms.AnyAsync(x => x.Id == id))
        {
            throw new InvalidOperationException($"Комната с идентификатором {id} уже существует.");
        }

        var entity = new Room
        {
            Id = id,
            HomeId = request.HomeId,
            Name = request.Name.Trim(),
            Floor = request.Floor
        };

        db.Rooms.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<Room?> UpdateAsync(Guid id, UpdateRoomRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            throw new ArgumentException("Имя комнаты не должно быть пустым.");
        }

        var entity = await db.Rooms.FirstOrDefaultAsync(x => x.Id == id);
        if (entity is null)
        {
            return null;
        }

        entity.Name = request.Name.Trim();
        entity.Floor = request.Floor;
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var entity = await db.Rooms.FirstOrDefaultAsync(x => x.Id == id);
        if (entity is null)
        {
            return false;
        }

        if (await db.Sensors.AnyAsync(x => x.RoomId == id) || await db.Devices.AnyAsync(x => x.RoomId == id))
        {
            throw new InvalidOperationException("Нельзя удалить комнату: в ней есть датчики или устройства.");
        }

        db.Rooms.Remove(entity);
        await db.SaveChangesAsync();
        return true;
    }
}
