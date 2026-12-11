namespace momoApi.Exceptions;

public class TransactionNotFoundException : Exception
{
    public TransactionNotFoundException(long id) : base($"Transaction with id {id} not found")
    {   
    }
}