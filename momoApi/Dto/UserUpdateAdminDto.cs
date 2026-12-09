using momoApi.Model;

namespace momoApi.Dto;

public class UserUpdateAdminDto
{
    public string? Name { get; set; }
    public string? Email { get; set; }
    public string? Password { get; set; }
     public UserRole? UserRole { get; set; }

}