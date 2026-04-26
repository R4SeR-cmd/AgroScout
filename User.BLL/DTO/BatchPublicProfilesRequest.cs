namespace User.BLL.DTO;

public class BatchPublicProfilesRequest
{
    public List<Guid> UserIds { get; set; } = new();
}
