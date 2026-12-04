using momoApi.Model;

namespace momoApi.Repository;

public interface IUserRepository
{
    IEnumerable<UserModel> GetAll();
    Task<UserModel> GetById(long id);
    void Add (UserModel user);
    void Update(UserModel user);
    Task Delete (long id);
}