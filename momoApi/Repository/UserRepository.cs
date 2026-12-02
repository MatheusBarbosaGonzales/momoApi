using Microsoft.EntityFrameworkCore;
using momoApi.Data;
using momoApi.Exceptions;
using momoApi.Model;

namespace momoApi.Repository;

public class UserRepository : IUserRepository
{
    private readonly DatabaseContext _context;

    public UserRepository(DatabaseContext context)
    {
        _context = context;
    }
    
    public IEnumerable<UserModel> GetAll() => _context.Users.Include(b => b.BankAccount).ToList();
    

    public UserModel GetById(long id) =>  
        _context.Users.Include(b => b.BankAccount).FirstOrDefault(b => b.Id == id)
        ?? throw new UserNotFoundException(id);

    public void Add(UserModel user)
    {
        throw new NotImplementedException();
    }

    public void Update(UserModel user)
    {
        throw new NotImplementedException();
    }

    public void Delete(UserModel user)
    {
        throw new NotImplementedException();
    }
}