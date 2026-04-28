using Microsoft.AspNetCore.Identity;

namespace User.DAL.Entity;

public class User : IdentityUser<Guid>
{
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string Role { get; set; } = "Scout";
    public DateTime CreatedAt { get; set; }
}

