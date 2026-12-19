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
        throw new NotImplementedException();
    }
}
