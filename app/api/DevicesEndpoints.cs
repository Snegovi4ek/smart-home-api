using rut_smart_home.net.dto;
using rut_smart_home.net.dto.request;
using rut_smart_home.net.dto.response;
using rut_smart_home.net.interfaces;

namespace rut_smart_home.net.api;

public static class DevicesEndpoints
{
    public static RouteGroupBuilder MapDevicesEndpoints(this RouteGroupBuilder api)
    {
        var root = api.MapGroup("/devices");

        MapSensors(root);
        MapEquipment(root);

        return api;
    }

    private static void MapSensors(RouteGroupBuilder devices)
    {
        var group = devices.MapGroup("/sensors").WithTags("Sensors");

        group.MapGet("/", async (Guid? roomId, ISensorService sensors, IMapper mapper) =>
            {
                var list = await sensors.GetAllAsync(roomId);
                return Results.Ok(list.Select(mapper.Map));
            })
            .WithSummary("Список датчиков")
            .Produces<IEnumerable<SensorResponse>>(StatusCodes.Status200OK);

        group.MapGet("/{sensorId:guid}", async (Guid sensorId, ISensorService sensors, IMapper mapper) =>
            {
                var entity = await sensors.GetByIdAsync(sensorId);
                return entity is null
                    ? Results.NotFound(new ErrorResponse { Message = "Датчик не найден." })
                    : Results.Ok(mapper.Map(entity));
            })
            .WithSummary("Датчик по id")
            .Produces<SensorResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapPost("/", async (CreateSensorRequest body, ISensorService sensors, IMapper mapper) =>
            {
                try
                {
                    var created = await sensors.AddAsync(body);
                    return Results.Created($"/api/devices/sensors/{created.Id}", mapper.Map(created));
                }
                catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Создать датчик")
            .Produces<SensorResponse>(StatusCodes.Status201Created)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest);

        group.MapPut("/{sensorId:guid}", async (Guid sensorId, UpdateSensorRequest body, ISensorService sensors, IMapper mapper) =>
            {
                try
                {
                    var updated = await sensors.UpdateAsync(sensorId, body);
                    return updated is null
                        ? Results.NotFound(new ErrorResponse { Message = "Датчик не найден." })
                        : Results.Ok(mapper.Map(updated));
                }
                catch (ArgumentException ex)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Обновить датчик")
            .Produces<SensorResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapDelete("/{sensorId:guid}", async (Guid sensorId, ISensorService sensors) =>
            {
                try
                {
                    var deleted = await sensors.DeleteAsync(sensorId);
                    return deleted
                        ? Results.NoContent()
                        : Results.NotFound(new ErrorResponse { Message = "Датчик не найден." });
                }
                catch (InvalidOperationException ex)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Удалить датчик")
            .Produces(StatusCodes.Status204NoContent)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);
    }

    private static void MapEquipment(RouteGroupBuilder devices)
    {
        var group = devices.MapGroup("/equipment").WithTags("Devices");

        group.MapGet("/", async (Guid? roomId, IDeviceService devicesSvc, IMapper mapper) =>
            {
                var list = await devicesSvc.GetAllAsync(roomId);
                return Results.Ok(list.Select(mapper.Map));
            })
            .WithSummary("Список управляемых устройств")
            .Produces<IEnumerable<DeviceResponse>>(StatusCodes.Status200OK);

        group.MapGet("/{deviceId:guid}", async (Guid deviceId, IDeviceService devicesSvc, IMapper mapper) =>
            {
                var entity = await devicesSvc.GetByIdAsync(deviceId);
                return entity is null
                    ? Results.NotFound(new ErrorResponse { Message = "Устройство не найдено." })
                    : Results.Ok(mapper.Map(entity));
            })
            .WithSummary("Устройство по id")
            .Produces<DeviceResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapPost("/", async (CreateDeviceRequest body, IDeviceService devicesSvc, IMapper mapper) =>
            {
                try
                {
                    var created = await devicesSvc.AddAsync(body);
                    return Results.Created($"/api/devices/equipment/{created.Id}", mapper.Map(created));
                }
                catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Создать устройство")
            .Produces<DeviceResponse>(StatusCodes.Status201Created)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest);

        group.MapPut("/{deviceId:guid}", async (Guid deviceId, UpdateDeviceRequest body, IDeviceService devicesSvc, IMapper mapper) =>
            {
                try
                {
                    var updated = await devicesSvc.UpdateAsync(deviceId, body);
                    return updated is null
                        ? Results.NotFound(new ErrorResponse { Message = "Устройство не найдено." })
                        : Results.Ok(mapper.Map(updated));
                }
                catch (ArgumentException ex)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Обновить устройство")
            .Produces<DeviceResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapDelete("/{deviceId:guid}", async (Guid deviceId, IDeviceService devicesSvc) =>
            {
                var deleted = await devicesSvc.DeleteAsync(deviceId);
                return deleted
                    ? Results.NoContent()
                    : Results.NotFound(new ErrorResponse { Message = "Устройство не найдено." });
            })
            .WithSummary("Удалить устройство")
            .Produces(StatusCodes.Status204NoContent)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);
    }
}
