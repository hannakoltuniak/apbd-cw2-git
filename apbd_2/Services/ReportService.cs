using apbd_2.Models;
using apbd_2.Repositories;

namespace apbd_2.Services;

public class ReportService
{
    private readonly IRepository<User> _users;
    private readonly IRepository<Equipment> _equipment;
    private readonly IRepository<Rental> _rentals;

    public ReportService(
        IRepository<User> users,
        IRepository<Equipment> equipment,
        IRepository<Rental> rentals)
    {
        _users = users;
        _equipment = equipment;
        _rentals = rentals;
    }

    public RentalReport Generate(DateTime now)
    {
        var equipment = _equipment.GetAll();
        var rentals = _rentals.GetAll();

        return new RentalReport(
            totalEquipment: equipment.Count,
            availableEquipment: equipment.Count(x => x.Status == EquipmentStatus.Available),
            rentedEquipment: equipment.Count(x => x.Status == EquipmentStatus.Rented),
            unavailableEquipment: equipment.Count(x => x.Status == EquipmentStatus.Unavailable),
            totalUsers: _users.GetAll().Count,
            activeRentals: rentals.Count(x => x.IsActive),
            overdueRentals: rentals.Count(x => x.IsOverdue(now)),
            totalPenalties: rentals.Sum(x => x.Penalty));
    }
}
