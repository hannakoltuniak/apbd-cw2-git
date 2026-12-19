using apbd_2.Models;
using apbd_2.Policies;
using apbd_2.Repositories;

namespace apbd_2.Services;

public class RentalService
{
    private readonly IRepository<User> _users;
    private readonly IRepository<Equipment> _equipment;
    private readonly IRepository<Rental> _rentals;
    private readonly IRentalLimitPolicy _limitPolicy;
    private readonly IPenaltyCalculator _penaltyCalculator;

    public RentalService(
        IRepository<User> users,
        IRepository<Equipment> equipment,
        IRepository<Rental> rentals,
        IRentalLimitPolicy limitPolicy,
        IPenaltyCalculator penaltyCalculator)
    {
        _users = users;
        _equipment = equipment;
        _rentals = rentals;
        _limitPolicy = limitPolicy;
        _penaltyCalculator = penaltyCalculator;
    }

    public Rental Rent(Guid userId, Guid equipmentId, DateTime rentedAt, int days)
    {
        throw new NotImplementedException();
    }

    public Rental Return(Guid rentalId, DateTime returnedAt)
    {
        throw new NotImplementedException();
    }

    public IReadOnlyList<Rental> GetActiveByUser(Guid userId)
    {
        throw new NotImplementedException();
    }

    public IReadOnlyList<Rental> GetOverdue(DateTime now)
    {
        throw new NotImplementedException();
    }
}
