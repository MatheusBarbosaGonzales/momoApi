using momoApi.Dto;
using momoApi.Model;

namespace momoApi.Service;

public interface IUserService
{
    public Task<UserViewDto> CreateUserAdmin(CreateUserByAdminDto createUserDto);
    public Task<UserViewDto> CreateUser(CreateUserDto createUserDto);
    public Task<UserViewDto> GetUserById(int id);
    public Task<IEnumerable<UserViewDto>> GetAll();
}