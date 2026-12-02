namespace momoApi.Exceptions;

public class UserNotFoundException : Exception
{
    public UserNotFoundException(long id) : base($"User with ID {id} was not found.")
    {
    }

}