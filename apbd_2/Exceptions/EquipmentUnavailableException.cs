namespace apbd_2.Exceptions;

public class EquipmentUnavailableException : RentalSystemException
{
    public EquipmentUnavailableException(string equipmentName)
        : base($"Sprzęt \"{equipmentName}\" nie jest dostępny.")
    {
    }
}
