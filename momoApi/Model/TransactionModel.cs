namespace momoApi.Model;

public class TransactionModel
{
    public long Id { get; set; }
    public long Fid { get; set; }
    public string Description { get; set; }
    public string Name { get; set; }
    public decimal TransactionAmount { get; set; }
    public TransactionType TransactionType { get; set; }
    public DateOnly TransactionDate { get; set; }
    public long BankAccountId { get; set; }
    public BankAccountModel BankAccount { get; set; }
}