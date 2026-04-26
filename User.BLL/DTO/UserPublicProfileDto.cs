namespace User.BLL.DTO;

public record UserPublicProfileDto(Guid UserId, string FirstName, string LastName, string Role);
