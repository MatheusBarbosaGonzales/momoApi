namespace momoApi.Service;

public interface IAuthService
{
    public Task<string> Authenticate(string username, string password);
}