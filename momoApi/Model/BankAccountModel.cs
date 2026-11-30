namespace momoApi.Model;

public class BankAccountModel
{
    public long Id { get; set; }
    public decimal Balance { get; set; }
    public UserModel Account { get; set; }
}