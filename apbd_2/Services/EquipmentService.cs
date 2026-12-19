using apbd_2.Exceptions;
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
        if (_equipment.GetById(item.Id) == null) 
            _equipment.Add(item);
    }

    public IReadOnlyList<Equipment> GetAll()
    {
        return _equipment.GetAll();
    }

    public IReadOnlyList<Equipment> GetAvailable()
    {
        return _equipment.GetAll().Where(x => x.Status == EquipmentStatus.Available).ToList();
    }

    public void MarkAsUnavailable(Guid equipmentId)
    {
        var equipment = _equipment.GetById(equipmentId) ?? throw new EntityNotFoundException("Equipment", equipmentId);

        equipment.MarkAsUnavailable();
    }
}
