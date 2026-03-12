using User.BLL.DTO;

namespace User.BLL.Services.Interfaces;

public interface IUserService
{
    Task RegisterAsync(RegisterUserRequest request, CancellationToken cancellationToken = default);
}

