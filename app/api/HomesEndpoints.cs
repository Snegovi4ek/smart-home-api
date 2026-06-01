using rut_smart_home.net.dto;
using rut_smart_home.net.dto.request;
using rut_smart_home.net.dto.response;
using rut_smart_home.net.interfaces;

namespace rut_smart_home.net.api;

public static class HomesEndpoints
{
    public static RouteGroupBuilder MapHomesEndpoints(this RouteGroupBuilder api)
    {
        var group = api.MapGroup("/homes").WithTags("Homes");

        group.MapGet("/", async (IHomeService homes, IMapper mapper) =>
            {
                var list = await homes.GetAllAsync();
                return Results.Ok(list.Select(mapper.Map));
            })
            .WithSummary("Список домов")
            .Produces<IEnumerable<HomeResponse>>(StatusCodes.Status200OK);

        group.MapGet("/{homeId:guid}", async (Guid homeId, IHomeService homes, IMapper mapper) =>
            {
                var entity = await homes.GetByIdAsync(homeId);
                return entity is null
                    ? Results.NotFound(new ErrorResponse { Message = "Дом не найден." })
                    : Results.Ok(mapper.Map(entity));
            })
            .WithSummary("Дом по id")
            .Produces<HomeResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapPost("/", async (CreateHomeRequest body, IHomeService homes, IMapper mapper) =>
            {
                try
                {
                    var created = await homes.AddAsync(body);
                    return Results.Created($"/api/homes/{created.Id}", mapper.Map(created));
                }
                catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Создать дом")
            .Produces<HomeResponse>(StatusCodes.Status201Created)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest);

        group.MapPut("/{homeId:guid}", async (Guid homeId, UpdateHomeRequest body, IHomeService homes, IMapper mapper) =>
            {
                try
                {
                    var updated = await homes.UpdateAsync(homeId, body);
                    return updated is null
                        ? Results.NotFound(new ErrorResponse { Message = "Дом не найден." })
                        : Results.Ok(mapper.Map(updated));
                }
                catch (ArgumentException ex)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Обновить дом")
            .Produces<HomeResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapDelete("/{homeId:guid}", async (Guid homeId, IHomeService homes) =>
            {
                try
                {
                    var deleted = await homes.DeleteAsync(homeId);
                    return deleted
                        ? Results.NoContent()
                        : Results.NotFound(new ErrorResponse { Message = "Дом не найден." });
                }
                catch (InvalidOperationException ex)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Удалить дом")
            .Produces(StatusCodes.Status204NoContent)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        return api;
    }
}
