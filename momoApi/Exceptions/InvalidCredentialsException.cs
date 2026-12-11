namespace momoApi.Exceptions;

public class InvalidCredentialsException : Exception
{
    public InvalidCredentialsException() :base("Invalid Credentials")
    {
    }
}