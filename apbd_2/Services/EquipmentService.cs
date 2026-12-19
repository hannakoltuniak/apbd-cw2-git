using apbd_2.Models;
using apbd_2.Repositories;

namespace apbd_2.Services;

public class EquipmentService
{
    private readonly IRepository<Equipment> _equipment;

    public EquipmentService(IRepository<Equipment> equipment)
    {
        _equipment = equipment;
    }

    public void Add(Equipment item)
    {
        throw new NotImplementedException();
    }

    public IReadOnlyList<Equipment> GetAll()
    {
        throw new NotImplementedException();
    }

    public IReadOnlyList<Equipment> GetAvailable()
    {
        throw new NotImplementedException();
    }

    public void MarkAsUnavailable(Guid equipmentId)
    {
        throw new NotImplementedException();
    }
}
