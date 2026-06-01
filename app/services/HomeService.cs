using Microsoft.EntityFrameworkCore;
using rut_smart_home.net.database;
using rut_smart_home.net.dto.request;
using rut_smart_home.net.interfaces;
using rut_smart_home.net.model;

namespace rut_smart_home.net.services;

public class HomeService(SmartHomeDbContext db) : IHomeService
{
    public async Task<IReadOnlyList<Home>> GetAllAsync()
        => await db.Homes.AsNoTracking().OrderBy(x => x.Name).ToListAsync();

    public async Task<Home?> GetByIdAsync(Guid id)
        => await db.Homes.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<Home> AddAsync(CreateHomeRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            throw new ArgumentException("Имя дома не должно быть пустым.");
        }

        var id = request.Id ?? Guid.NewGuid();
        if (await db.Homes.AnyAsync(x => x.Id == id))
        {
            throw new InvalidOperationException($"Дом с идентификатором {id} уже существует.");
        }

        var entity = new Home
        {
            Id = id,
            Name = request.Name.Trim(),
            Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim()
        };

        db.Homes.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<Home?> UpdateAsync(Guid id, UpdateHomeRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            throw new ArgumentException("Имя дома не должно быть пустым.");
        }

        var entity = await db.Homes.FirstOrDefaultAsync(x => x.Id == id);
        if (entity is null)
        {
            return null;
        }

        entity.Name = request.Name.Trim();
        entity.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var entity = await db.Homes.FirstOrDefaultAsync(x => x.Id == id);
        if (entity is null)
        {
            return false;
        }

        if (await db.Rooms.AnyAsync(x => x.HomeId == id))
        {
            throw new InvalidOperationException("Нельзя удалить дом: в нём есть комнаты.");
        }

        db.Homes.Remove(entity);
        await db.SaveChangesAsync();
        return true;
    }
}
