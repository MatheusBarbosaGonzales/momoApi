using System.Transactions;
using Microsoft.EntityFrameworkCore;
using momoApi.Data;
using momoApi.Model;

namespace momoApi.Repository;

public class TransactionRepository : ITransactionRepository
{
    private readonly DatabaseContext _context;

    public TransactionRepository(DatabaseContext context)
    {
        _context = context;
    }
    
    public async Task<IEnumerable<TransactionModel>> GetAll() => await _context.Transactions.Include(transaction => transaction.BankAccount).ToListAsync(); 

    public async Task<TransactionModel> GetById(long id) =>
         await _context.Transactions.Include(transaction => transaction.BankAccount)
            !.FirstOrDefaultAsync(transaction => transaction.Id == id) ?? throw new TransactionAbortedException();
    
    public Task AddTransactions(List<TransactionModel> transaction)
    {
        throw new NotImplementedException();
    }
    
    public async Task Delete(long id)
    {
        var transactionModel = await GetById(id);
        _context.Transactions.Remove(transactionModel);
        await _context.SaveChangesAsync();
    }
}