using rut_smart_home.net.dto;
using rut_smart_home.net.dto.request;
using rut_smart_home.net.dto.response;
using rut_smart_home.net.interfaces;

namespace rut_smart_home.net.api;

public static class ReadingsEndpoints
{
    public static RouteGroupBuilder MapReadingsEndpoints(this RouteGroupBuilder api)
    {
        var group = api.MapGroup("/readings").WithTags("Readings");

        group.MapGet("/sensors/{sensorId:guid}/summary",
                async (Guid sensorId, IReadingService readings) =>
            {
                var summary = await readings.GetSensorSummaryAsync(sensorId);
                return summary is null
                    ? Results.NotFound(new ErrorResponse { Message = "Датчик не найден." })
                    : Results.Ok(summary);
            })
            .WithSummary("Сводка по показаниям датчика")
            .WithDescription("Количество записей и последнее показание; после POST /api/readings поля последнего показания совпадают с кэшем на датчике.")
            .Produces<SensorReadingSummaryResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapGet("/", async (Guid? sensorId, IReadingService readings, IMapper mapper) =>
            {
                var list = await readings.GetAllAsync(sensorId);
                return Results.Ok(list.Select(mapper.Map));
            })
            .WithSummary("Список показаний")
            .Produces<IEnumerable<ReadingResponse>>(StatusCodes.Status200OK);

        group.MapGet("/{readingId:guid}", async (Guid readingId, IReadingService readings, IMapper mapper) =>
            {
                var entity = await readings.GetByIdAsync(readingId);
                return entity is null
                    ? Results.NotFound(new ErrorResponse { Message = "Показание не найдено." })
                    : Results.Ok(mapper.Map(entity));
            })
            .WithSummary("Показание по id")
            .Produces<ReadingResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapPost("/", async (CreateReadingRequest body, IReadingService readings, IMapper mapper) =>
            {
                try
                {
                    var created = await readings.CreateAsync(body);
                    return Results.Created($"/api/readings/{created.Id}", mapper.Map(created));
                }
                catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Записать показание (бизнес-операция)")
            .WithDescription(
                "Создаёт Reading, обновляет кэш на Sensor. Автоматика (тот же дом): " +
                "temperature: > 25 °C — включить `ac` в комнате датчика, иначе в доме; ≤ 25 °C — выключить первый включённый `ac` (комната, затем дом). " +
                "humidity: < 35 % — включить `humidifier`; ≥ 35 % — выключить `humidifier` (комната, затем дом).")
            .Produces<ReadingResponse>(StatusCodes.Status201Created)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest);

        group.MapDelete("/{readingId:guid}", async (Guid readingId, IReadingService readings) =>
            {
                var deleted = await readings.DeleteAsync(readingId);
                return deleted
                    ? Results.NoContent()
                    : Results.NotFound(new ErrorResponse { Message = "Показание не найдено." });
            })
            .WithSummary("Удалить показание")
            .Produces(StatusCodes.Status204NoContent)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        return api;
    }
}
