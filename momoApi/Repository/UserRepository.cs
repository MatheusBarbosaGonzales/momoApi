using AutoMapper;
using Microsoft.EntityFrameworkCore;
using momoApi.Data;
using momoApi.Dto;
using momoApi.Exceptions;
using momoApi.Model;

namespace momoApi.Repository;

public class UserRepository : IUserRepository
{
    private readonly DatabaseContext _context;

    private  readonly IMapper _mapper;
    public UserRepository(DatabaseContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }
    
    public async Task<IEnumerable<UserModel>> GetAll() => 
        await _context.Users.Include(b => b.BankAccount).ToListAsync();
    

    public async Task<UserModel> GetById(long id) =>  
        await _context.Users.Include(b => b.BankAccount).FirstOrDefaultAsync(b =>  b.Id == id)
        ?? throw new UserNotFoundException();

    public async Task<UserModel> GetByEmail(string email) =>
        await _context.Users.Include(b => b.BankAccount).FirstOrDefaultAsync(b =>  b.Email == email)
            ?? throw new UserNotFoundException();


    public async Task AddByAdmin(UserModel user)
    {
        var hashPassword = BCrypt.Net.BCrypt.HashPassword(user.Password);
        user.Password = hashPassword;
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
    }
    
    public async Task AddByUser(UserModel user)
    {
        user.UserRole = UserRole.USER;
        var hashPassword = BCrypt.Net.BCrypt.HashPassword(user.Password);
        user.Password = hashPassword;
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
    }
    

    public async Task UpdateByAdmin(long id, UserUpdateAdminDto dto)
    {
       UserModel userModel = await GetById(id);
       
       userModel.Name = dto.Name ?? userModel.Name;
       userModel.Email = dto.Email ?? userModel.Email;
       userModel.Password =  BCrypt.Net.BCrypt.HashPassword(dto.Password) ?? userModel.Password;
       userModel.UserRole = dto.UserRole ?? userModel.UserRole;
       
       await _context.SaveChangesAsync();
    }

    public async Task UpdateByUser(long id, UserUpdateDto dto)
    {
        UserModel userModel = await GetById(id);
        userModel.Name = dto.Name ?? userModel.Name;
        userModel.Email = dto.Email ?? userModel.Email;
        userModel.Password =  BCrypt.Net.BCrypt.HashPassword(dto.Password) ?? userModel.Password;

        await _context.SaveChangesAsync();
    }

    public async Task Delete(long id)
    {
         var user = await GetById(id);
         _context.Users.Remove(user);
         await _context.SaveChangesAsync();
         
    }
}