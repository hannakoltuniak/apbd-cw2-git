namespace apbd_2.Exceptions;

public abstract class RentalSystemException : Exception
{
    protected RentalSystemException(string message)
        : base(message)
    {
    }
}
