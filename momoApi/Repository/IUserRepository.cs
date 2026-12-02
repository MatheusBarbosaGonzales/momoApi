using momoApi.Model;

namespace momoApi.Repository;

public interface IUserRepository
{
    IEnumerable<UserModel> GetAll();
    UserModel GetById(long id);
    void Add (UserModel user);
    void Update(UserModel user);
    void Delete (UserModel user);
}