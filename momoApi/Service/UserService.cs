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
    public async Task<UserViewDto> CreateUserAdmin(CreateUserByAdminDto createUserDto)
    {
        var user = _mapper.Map<UserModel>(createUserDto);
        await _userRepository.AddByAdmin(user);
        return _mapper.Map<UserViewDto>(user);
    }
    public async Task<UserViewDto> CreateUser(CreateUserDto createUserDto)
    {
        var user = _mapper.Map<UserModel>(createUserDto);
        await _userRepository.AddByUser(user);
        return _mapper.Map<UserViewDto>(user);
    }

    public Task<UserViewDto> GetUserById(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<IEnumerable<UserViewDto>> GetAll()
    {
        var list = await _userRepository.GetAll();
        return _mapper.Map<IEnumerable<UserViewDto>>(list);
    }
}