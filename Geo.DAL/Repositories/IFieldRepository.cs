using Geo.DAL.Entity;

namespace Geo.DAL.Repositories;

public interface IFieldRepository
{
    Task<Field> AddAsync(Field field, CancellationToken ct = default);
    Task<Field?> GetByIdForUserAsync(Guid id, Guid userId, CancellationToken ct = default);
    Task<IReadOnlyList<Field>> GetByUserIdAsync(Guid userId, CancellationToken ct = default);
    Task<bool> DeleteAsync(Guid id, Guid userId, CancellationToken ct = default);
}
