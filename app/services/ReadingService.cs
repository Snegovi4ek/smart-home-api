using Microsoft.EntityFrameworkCore;
using rut_smart_home.net.database;
using rut_smart_home.net.dto.request;
using rut_smart_home.net.dto.response;
using rut_smart_home.net.interfaces;
using rut_smart_home.net.model;

namespace rut_smart_home.net.services;

public class ReadingService(SmartHomeDbContext db) : IReadingService
{
    private const decimal HotRoomCelsius = 25m;
    private const decimal DryRoomHumidityPercent = 35m;

    private static readonly StringComparison KindCmp = StringComparison.OrdinalIgnoreCase;

    public async Task<IReadOnlyList<Reading>> GetAllAsync(Guid? sensorId)
    {
        var query = db.Readings.AsNoTracking().AsQueryable();
        if (sensorId is { } sid)
        {
            query = query.Where(x => x.SensorId == sid);
        }

        return await query.OrderByDescending(x => x.RecordedAtUtc).ToListAsync();
    }

    public async Task<Reading?> GetByIdAsync(Guid id)
        => await db.Readings.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<Reading> CreateAsync(CreateReadingRequest request)
    {
        var sensor = await db.Sensors.FirstOrDefaultAsync(x => x.Id == request.SensorId);
        if (sensor is null)
        {
            throw new InvalidOperationException("Датчик не найден.");
        }

        var recordedAt = DateTime.UtcNow;
        var reading = new Reading
        {
            Id = Guid.NewGuid(),
            SensorId = request.SensorId,
            RecordedAtUtc = recordedAt,
            Value = request.Value
        };

        db.Readings.Add(reading);
        sensor.LastReadingValue = request.Value;
        sensor.LastReadingAtUtc = recordedAt;

        await TryAutoControlDevicesAsync(sensor, request.Value);

        await db.SaveChangesAsync();
        return reading;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var entity = await db.Readings.FirstOrDefaultAsync(x => x.Id == id);
        if (entity is null)
        {
            return false;
        }

        db.Readings.Remove(entity);
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<SensorReadingSummaryResponse?> GetSensorSummaryAsync(Guid sensorId)
    {
        var sensorExists = await db.Sensors.AsNoTracking().AnyAsync(x => x.Id == sensorId);
        if (!sensorExists)
        {
            return null;
        }

        var count = await db.Readings.CountAsync(x => x.SensorId == sensorId);
        var latest = await db.Readings.AsNoTracking()
            .Where(x => x.SensorId == sensorId)
            .OrderByDescending(x => x.RecordedAtUtc)
            .FirstOrDefaultAsync();

        return new SensorReadingSummaryResponse
        {
            SensorId = sensorId,
            ReadingsCount = count,
            LatestReadingId = latest?.Id,
            LatestValue = latest?.Value,
            LatestRecordedAtUtc = latest?.RecordedAtUtc
        };
    }

    private async Task TryAutoControlDevicesAsync(Sensor sensor, decimal value)
    {
        if (IsTemperature(sensor))
        {
            if (value > HotRoomCelsius)
            {
                await TryTurnOnFirstDeviceInRoomThenHomeAsync(sensor.RoomId, "ac");
            }
            else
            {
                await TryTurnOffFirstDeviceInRoomThenHomeAsync(sensor.RoomId, "ac");
            }

            return;
        }

        if (IsHumidity(sensor))
        {
            if (value < DryRoomHumidityPercent)
            {
                await TryTurnOnFirstDeviceInRoomThenHomeAsync(sensor.RoomId, "humidifier");
            }
            else
            {
                await TryTurnOffFirstDeviceInRoomThenHomeAsync(sensor.RoomId, "humidifier");
            }
        }
    }

    private static bool IsTemperature(Sensor sensor) =>
        string.Equals(sensor.Kind, "temperature", KindCmp);

    private static bool IsHumidity(Sensor sensor) =>
        string.Equals(sensor.Kind, "humidity", KindCmp);

    private async Task<List<Guid>?> RoomIdsInSameHomeOrNullAsync(Guid sensorRoomId)
    {
        var homeId = await db.Rooms
            .AsNoTracking()
            .Where(r => r.Id == sensorRoomId)
            .Select(r => r.HomeId)
            .FirstOrDefaultAsync();

        if (homeId == Guid.Empty)
        {
            return null;
        }

        return await db.Rooms
            .AsNoTracking()
            .Where(r => r.HomeId == homeId)
            .Select(r => r.Id)
            .ToListAsync();
    }

    private async Task TryTurnOnFirstDeviceInRoomThenHomeAsync(Guid sensorRoomId, string deviceKindLower)
    {
        var inSameRoom = await db.Devices.FirstOrDefaultAsync(d =>
            d.RoomId == sensorRoomId &&
            !d.IsOn &&
            d.Kind.ToLower() == deviceKindLower);

        if (inSameRoom is not null)
        {
            inSameRoom.IsOn = true;
            return;
        }

        var roomIds = await RoomIdsInSameHomeOrNullAsync(sensorRoomId);
        if (roomIds is null || roomIds.Count == 0)
        {
            return;
        }

        var inSameHome = await db.Devices.FirstOrDefaultAsync(d =>
            roomIds.Contains(d.RoomId) &&
            !d.IsOn &&
            d.Kind.ToLower() == deviceKindLower);

        if (inSameHome is not null)
        {
            inSameHome.IsOn = true;
        }
    }

    private async Task TryTurnOffFirstDeviceInRoomThenHomeAsync(Guid sensorRoomId, string deviceKindLower)
    {
        var inSameRoom = await db.Devices.FirstOrDefaultAsync(d =>
            d.RoomId == sensorRoomId &&
            d.IsOn &&
            d.Kind.ToLower() == deviceKindLower);

        if (inSameRoom is not null)
        {
            inSameRoom.IsOn = false;
            return;
        }

        var roomIds = await RoomIdsInSameHomeOrNullAsync(sensorRoomId);
        if (roomIds is null || roomIds.Count == 0)
        {
            return;
        }

        var inSameHome = await db.Devices.FirstOrDefaultAsync(d =>
            roomIds.Contains(d.RoomId) &&
            d.IsOn &&
            d.Kind.ToLower() == deviceKindLower);

        if (inSameHome is not null)
        {
            inSameHome.IsOn = false;
        }
    }
}
