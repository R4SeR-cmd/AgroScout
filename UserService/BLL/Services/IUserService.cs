using UserService.DTO;

namespace UserService.BLL.Services;

public interface IUserService
{
    Task<AuthResponseDto?> RegisterAsync(RegisterDto dto, CancellationToken cancellationToken = default);
    Task<AuthResponseDto?> LoginAsync(LoginDto dto, CancellationToken cancellationToken = default);
}
