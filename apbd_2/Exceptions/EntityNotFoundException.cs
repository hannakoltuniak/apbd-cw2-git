namespace apbd_2.Exceptions;

public class EntityNotFoundException : RentalSystemException
{
    public EntityNotFoundException(string entityName, Guid id)
        : base($"Nie znaleziono: {entityName} (id: {id}).")
    {
    }
}
