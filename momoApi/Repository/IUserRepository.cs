using momoApi.Dto;
using momoApi.Model;

namespace momoApi.Repository;

public interface IUserRepository
{
    Task<IEnumerable<UserModel>> GetAll();
    Task<UserModel> GetById(long id);
    Task<UserModel> GetByEmail(string email);
    Task AddByAdmin (UserModel user);
    Task AddByUser (UserModel dto);
    Task UpdateByAdmin(long id, UserUpdateAdminDto user);
    Task UpdateByUser(long userSelfId, UserUpdateDto user);
    Task Delete (long id);
}