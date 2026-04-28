using System.ComponentModel.DataAnnotations;

namespace User.BLL.DTO;

public class UpdateProfileRequest
{
    [Required]
    [MaxLength(100)]
    public string FirstName { get; set; } = "";

    [Required]
    [MaxLength(100)]
    public string LastName { get; set; } = "";
}
