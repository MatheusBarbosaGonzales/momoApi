using momoApi.Model;

namespace momoApi.Repository;

public interface IUserRepository
{
    IEnumerable<UserModel> GetAllUsers();
    UserModel GetUserById(long id);
    void Add (UserModel user);
    void Update(UserModel user);
    void Delete (UserModel user);
}