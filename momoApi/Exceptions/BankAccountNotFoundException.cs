namespace momoApi.Exceptions;

public class BankAccountNotFoundException: Exception
{
    public BankAccountNotFoundException(long id ) : base($"Bank account with ID {id} was not found.")
    {
        
    }
}