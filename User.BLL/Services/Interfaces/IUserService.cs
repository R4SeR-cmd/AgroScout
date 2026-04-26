using User.BLL.DTO;

namespace User.BLL.Services.Interfaces;

public interface IUserService
{
    Task RegisterAsync(RegisterUserRequest request, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<UserPublicProfileDto>> GetPublicProfilesByIdsAsync(
        IReadOnlyCollection<Guid> ids,
        CancellationToken cancellationToken = default);

    Task<UserProfileMeDto?> GetProfileByIdAsync(Guid userId, CancellationToken cancellationToken = default);

    Task UpdateProfileAsync(Guid userId, UpdateProfileRequest request, CancellationToken cancellationToken = default);
}

