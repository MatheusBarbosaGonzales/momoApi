using momoApi.Dto;

namespace momoApi.Service;

public interface IUserService
{
    public Task<UserViewDto> CreateUser(CreateUserDto createUserDto);
}