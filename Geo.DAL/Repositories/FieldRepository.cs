using Geo.DAL.Context;
using Geo.DAL.Entity;
using Microsoft.EntityFrameworkCore;

namespace Geo.DAL.Repositories;

public class FieldRepository : IFieldRepository
{
    private readonly GeoDbContext _db;

    public FieldRepository(GeoDbContext db)
    {
        _db = db;
    }

    public async Task<Field> AddAsync(Field field, CancellationToken ct = default)
    {
        _db.Fields.Add(field);
        await _db.SaveChangesAsync(ct);
        return field;
    }

    public Task<Field?> GetByIdForUserAsync(Guid id, Guid userId, CancellationToken ct = default) =>
        _db.Fields.AsNoTracking().FirstOrDefaultAsync(f => f.Id == id && f.UserId == userId, ct);

    public async Task<IReadOnlyList<Field>> GetByUserIdAsync(Guid userId, CancellationToken ct = default) =>
        await _db.Fields.AsNoTracking()
            .Where(f => f.UserId == userId)
            .OrderBy(f => f.Name)
            .ToListAsync(ct);

    public async Task<bool> DeleteAsync(Guid id, Guid userId, CancellationToken ct = default)
    {
        var field = await _db.Fields.FirstOrDefaultAsync(f => f.Id == id && f.UserId == userId, ct);
        if (field is null)
            return false;
        _db.Fields.Remove(field);
        await _db.SaveChangesAsync(ct);
        return true;
    }
}
