using momoApi.Dto;
using momoApi.Model;

namespace momoApi.Repository;

public interface IUserRepository
{
    Task<IEnumerable<UserModel>> GetAll();
    Task<UserModel> GetById(long id);
    Task<UserModel> GetByEmail(string email);
    Task Add (UserModel user);
    Task UpdateByAdmin(long id, UserUpdateAdminDto user);
    Task UpdateByUser(long userSelfId, UserUpdateDto user);
    Task Delete (long id);
}