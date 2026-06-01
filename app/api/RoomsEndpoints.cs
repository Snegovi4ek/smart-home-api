using rut_smart_home.net.dto;
using rut_smart_home.net.dto.request;
using rut_smart_home.net.dto.response;
using rut_smart_home.net.interfaces;

namespace rut_smart_home.net.api;

public static class RoomsEndpoints
{
    public static RouteGroupBuilder MapRoomsEndpoints(this RouteGroupBuilder api)
    {
        var group = api.MapGroup("/rooms").WithTags("Rooms");

        group.MapGet("/", async (Guid? homeId, IRoomService rooms, IMapper mapper) =>
            {
                var list = await rooms.GetAllAsync(homeId);
                return Results.Ok(list.Select(mapper.Map));
            })
            .WithSummary("Список комнат")
            .Produces<IEnumerable<RoomResponse>>(StatusCodes.Status200OK);

        group.MapGet("/{roomId:guid}", async (Guid roomId, IRoomService rooms, IMapper mapper) =>
            {
                var entity = await rooms.GetByIdAsync(roomId);
                return entity is null
                    ? Results.NotFound(new ErrorResponse { Message = "Комната не найдена." })
                    : Results.Ok(mapper.Map(entity));
            })
            .WithSummary("Комната по id")
            .Produces<RoomResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapPost("/", async (CreateRoomRequest body, IRoomService rooms, IMapper mapper) =>
            {
                try
                {
                    var created = await rooms.AddAsync(body);
                    return Results.Created($"/api/rooms/{created.Id}", mapper.Map(created));
                }
                catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Создать комнату")
            .Produces<RoomResponse>(StatusCodes.Status201Created)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest);

        group.MapPut("/{roomId:guid}", async (Guid roomId, UpdateRoomRequest body, IRoomService rooms, IMapper mapper) =>
            {
                try
                {
                    var updated = await rooms.UpdateAsync(roomId, body);
                    return updated is null
                        ? Results.NotFound(new ErrorResponse { Message = "Комната не найдена." })
                        : Results.Ok(mapper.Map(updated));
                }
                catch (ArgumentException ex)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Обновить комнату")
            .Produces<RoomResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapDelete("/{roomId:guid}", async (Guid roomId, IRoomService rooms) =>
            {
                try
                {
                    var deleted = await rooms.DeleteAsync(roomId);
                    return deleted
                        ? Results.NoContent()
                        : Results.NotFound(new ErrorResponse { Message = "Комната не найдена." });
                }
                catch (InvalidOperationException ex)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Удалить комнату")
            .Produces(StatusCodes.Status204NoContent)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        return api;
    }
}
