using momoApi.Model;

namespace momoApi.Repository;

public interface IBankAccountRepository
{
    Task<IEnumerable<BankAccountModel>> GetAll();
    Task<BankAccountModel> GetById(long id);
    Task Add (BankAccountModel bankAccount);
    Task ChangeAccountOwner(long bankAccountId, long newBankAccountOwnerId);
    Task UpdateBalance(long id, decimal balance);
    Task Delete (long id);
}