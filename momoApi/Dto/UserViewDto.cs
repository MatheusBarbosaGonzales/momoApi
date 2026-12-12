using momoApi.Model;

namespace momoApi.Dto;

public class UserViewDto
{
    public long Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public UserRole UserRole { get; set; }
}