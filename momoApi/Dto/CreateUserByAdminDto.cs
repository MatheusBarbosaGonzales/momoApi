using System.ComponentModel.DataAnnotations;
using momoApi.Model;

namespace momoApi.Dto;

public class CreateUserByAdminDto
{
    [Required]
    public string Name { get; set; }
    [Required]
    [EmailAddress]
    public string Email { get; set; }
    [Required]
    [StringLength(20, MinimumLength = 6)]
    public string Password { get; set; }
    [Required]
    public UserRole UserRole { get; set; }
}