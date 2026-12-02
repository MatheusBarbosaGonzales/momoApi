namespace momoApi.Model;

public class BankAccountModel
{
    public long Id { get; set; }
    public decimal Balance { get; set; }
    public long OwnerId { get; set; }
    public UserModel AccountOwner { get; set; }
    public ICollection<TransactionModel> Transactions { get; set; }
}