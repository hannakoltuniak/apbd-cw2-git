namespace apbd_2.Models;

public abstract class Equipment : IEntity
{
    public Guid Id { get; }
    public string Name { get; }
    public string Manufacturer { get; }
    public EquipmentStatus Status { get; private set; }

    protected Equipment(string name, string manufacturer)
    {
        Id = Guid.NewGuid();
        Name = name;
        Manufacturer = manufacturer;
        Status = EquipmentStatus.Available;
    }

    public void MarkAsRented()
    {
        throw new NotImplementedException();
    }

    public void MarkAsAvailable()
    {
        throw new NotImplementedException();
    }

    public void MarkAsUnavailable()
    {
        throw new NotImplementedException();
    }
}
