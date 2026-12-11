using AutoMapper;
using momoApi.Dto;
using momoApi.Model;
using momoApi.Repository;

namespace momoApi.Service;

public class UserService: IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;
    
    public UserService(IUserRepository userRepository, IMapper mapper)
    {
        _userRepository = userRepository;
        _mapper = mapper;
    }
    public async Task<UserViewDto> CreateUser(CreateUserDto createUserDto)
    {
        var user = _mapper.Map<UserModel>(createUserDto);
        await _userRepository.Add(user);
        return _mapper.Map<UserViewDto>(user);
    }
}