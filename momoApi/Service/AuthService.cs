using momoApi.Exceptions;
using momoApi.Repository;

namespace momoApi.Service;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;

    private readonly ITokenService _tokenService;
    public AuthService(IUserRepository userRepository, ITokenService tokenService)
    {
        _userRepository = userRepository;
        _tokenService = tokenService;
    }
    public async Task<string> Authenticate(string email, string password)
    {
        try
        {
            var user = await _userRepository.GetByEmail(email);
            if (BCrypt.Net.BCrypt.Verify(password, user.Password))
            {
                return _tokenService.GenerateJwtToken(user);
            }
        }
        catch (UserNotFoundException)
        {
            throw new InvalidCredentialsException();
        }
        throw new InvalidCredentialsException();
    }
}