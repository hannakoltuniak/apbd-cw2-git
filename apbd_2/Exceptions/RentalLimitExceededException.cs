namespace apbd_2.Exceptions;

public class RentalLimitExceededException : RentalSystemException
{
    public RentalLimitExceededException(string userName, int limit)
        : base($"Użytkownik {userName} osiągnął limit aktywnych wypożyczeń ({limit}).")
    {
    }
}
