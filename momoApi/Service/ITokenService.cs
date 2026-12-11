using momoApi.Model;

namespace momoApi.Service;

public interface ITokenService
{
    public string GenerateJwtToken(UserModel user);
}