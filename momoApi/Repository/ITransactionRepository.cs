using momoApi.Model;

namespace momoApi.Repository;

public interface ITransactionRepository
{
    Task<IEnumerable<TransactionModel>> GetAll();
    Task<TransactionModel> GetById(long id);
    Task AddTransactions (List<TransactionModel> transaction);
    Task Delete (long id); 
}