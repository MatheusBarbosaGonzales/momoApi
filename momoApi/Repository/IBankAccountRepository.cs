using momoApi.Model;

namespace momoApi.Repository;

public interface IBankAccountRepository
{
    IEnumerable<BankAccountModel> GetAll();
    BankAccountModel GetById(long id);
    void Add (BankAccountModel bankAccount);
    void Update(BankAccountModel bankAccount);
    void Delete (long id);
}