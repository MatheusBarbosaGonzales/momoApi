using Microsoft.EntityFrameworkCore;
using momoApi.Data;
using momoApi.Exceptions;
using momoApi.Model;

namespace momoApi.Repository;

public class BankAccountRepository : IBankAccountRepository
{
    private readonly DatabaseContext _context;
    
    public BankAccountRepository(DatabaseContext context)
    {
        _context = context;
    }
    
    public async Task<IEnumerable<BankAccountModel>> GetAll() => await _context.BankAccounts.ToListAsync();

    public async Task<BankAccountModel> GetById(long id) =>
        await _context.BankAccounts.FirstOrDefaultAsync(ba => ba.Id == id) 
        ?? throw new BankAccountNotFoundException(id);
    
    public async Task Add(BankAccountModel bankAccount)
    {
        _context.BankAccounts.Add(bankAccount);
        await _context.SaveChangesAsync();
    }

    public async Task ChangeAccountOwner(long bankAccountId, long newBankAccountOwnerId)
    {
        var bankAccount =  await GetById(bankAccountId);
        bankAccount.OwnerId = newBankAccountOwnerId;
        await _context.SaveChangesAsync();
    }

    public async Task UpdateBalance(long id, decimal balance)
    {
        var bankAccount =  await GetById(id);
        bankAccount.Balance = balance;
        await _context.SaveChangesAsync();
    }
    

    public async Task Delete(long id)
    {
        var bankAccount =  await GetById(id);
        _context.BankAccounts.Remove(bankAccount);
        await _context.SaveChangesAsync();
    }
}