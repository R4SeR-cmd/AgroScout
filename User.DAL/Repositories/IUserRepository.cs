using User.DAL.Entity;

namespace User.DAL.Repositories;

public interface IUserRepository
{
	Task<User.DAL.Entity.User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<User.DAL.Entity.User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(User.DAL.Entity.User user, CancellationToken cancellationToken = default);
    Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default);
}

