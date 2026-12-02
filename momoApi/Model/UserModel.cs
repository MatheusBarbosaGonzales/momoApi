namespace momoApi.Model;

public class UserModel
{
    public long Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
    public UserRole UserRole { get; set; }
    public BankAccountModel BankAccount { get; set; }
}