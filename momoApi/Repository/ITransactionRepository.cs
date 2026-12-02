using momoApi.Model;

namespace momoApi.Repository;

public interface ITransactionRepository
{
    IEnumerable<TransactionModel> GetAll();
    TransactionModel GetById(long id);
    void AddTransactions (List<TransactionModel> transaction);
    void Update (TransactionModel transaction);
    void Delete (TransactionModel transaction); 
}