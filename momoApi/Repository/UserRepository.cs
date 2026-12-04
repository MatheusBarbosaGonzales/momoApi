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
    

    public async Task<UserModel> GetById(long id) =>  
        await _context.Users.Include(b => b.BankAccount).FirstOrDefaultAsync(b =>  b.Id == id)
        ?? throw new UserNotFoundException(id);

    public void Add(UserModel user)
    {
        _context.Users.Add(user);
        _context.SaveChanges();
    }

    public void Update(UserModel user)
    {
       
    }

    public async Task Delete(long id)
    {
         var user = await _context.Users.FirstOrDefaultAsync(b => b.Id == id) ??
                    throw new UserNotFoundException(id);
         _context.Users.Remove(user);
         await _context.SaveChangesAsync();
         
    }
}