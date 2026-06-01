using Microsoft.EntityFrameworkCore;
using rut_smart_home.net.database;
using rut_smart_home.net.dto.request;
using rut_smart_home.net.interfaces;
using rut_smart_home.net.model;

namespace rut_smart_home.net.services;

public class SensorService(SmartHomeDbContext db) : ISensorService
{
    public async Task<IReadOnlyList<Sensor>> GetAllAsync(Guid? roomId)
    {
        var query = db.Sensors.AsNoTracking().AsQueryable();
        if (roomId is { } rid)
        {
            query = query.Where(x => x.RoomId == rid);
        }

        return await query.OrderBy(x => x.Name).ToListAsync();
    }

    public async Task<Sensor?> GetByIdAsync(Guid id)
        => await db.Sensors.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<Sensor> AddAsync(CreateSensorRequest request)
    {
        ValidateLabels(request.Name, request.Kind);
        await EnsureRoomExistsAsync(request.RoomId);

        var id = request.Id ?? Guid.NewGuid();
        if (await db.Sensors.AnyAsync(x => x.Id == id))
        {
            throw new InvalidOperationException($"Датчик с идентификатором {id} уже существует.");
        }

        var entity = new Sensor
        {
            Id = id,
            RoomId = request.RoomId,
            Name = request.Name.Trim(),
            Kind = request.Kind.Trim(),
            Unit = string.IsNullOrWhiteSpace(request.Unit) ? null : request.Unit.Trim()
        };

        db.Sensors.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<Sensor?> UpdateAsync(Guid id, UpdateSensorRequest request)
    {
        ValidateLabels(request.Name, request.Kind);

        var entity = await db.Sensors.FirstOrDefaultAsync(x => x.Id == id);
        if (entity is null)
        {
            return null;
        }

        entity.Name = request.Name.Trim();
        entity.Kind = request.Kind.Trim();
        entity.Unit = string.IsNullOrWhiteSpace(request.Unit) ? null : request.Unit.Trim();
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var entity = await db.Sensors.FirstOrDefaultAsync(x => x.Id == id);
        if (entity is null)
        {
            return false;
        }

        if (await db.Readings.AnyAsync(x => x.SensorId == id))
        {
            throw new InvalidOperationException("Нельзя удалить датчик: по нему есть показания.");
        }

        db.Sensors.Remove(entity);
        await db.SaveChangesAsync();
        return true;
    }

    private static void ValidateLabels(string name, string kind)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Имя датчика не должно быть пустым.");
        }

        if (string.IsNullOrWhiteSpace(kind))
        {
            throw new ArgumentException("Тип датчика не должен быть пустым.");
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
