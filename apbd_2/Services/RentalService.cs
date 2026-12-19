using apbd_2.Exceptions;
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
        var user = _users.GetById(userId) ?? throw new EntityNotFoundException("User", userId);
        var equipment = _equipment.GetById(equipmentId) ?? throw new EntityNotFoundException("Equipment", equipmentId);

        if (equipment.Status != EquipmentStatus.Available)
            throw new EquipmentUnavailableException(equipment.Name);

        var limit = _limitPolicy.GetMaxActiveRentals(user);
        if (GetActiveByUser(userId).Count >= limit)
            throw new RentalLimitExceededException($"{user.FirstName} {user.LastName}", limit);

        var dueAt = rentedAt.AddDays(days);

        var rental = new Rental(user, equipment, rentedAt, dueAt);
        _rentals.Add(rental);
        equipment.MarkAsRented();
        return rental;
    }

    public Rental Return(Guid rentalId, DateTime returnedAt)
    {
        var rental = _rentals.GetById(rentalId) ?? throw new EntityNotFoundException("Rental", rentalId);
        var penalty = _penaltyCalculator.Calculate(rental.DueAt, returnedAt);

        rental.Complete(returnedAt, penalty);
        rental.Equipment.MarkAsAvailable();
        return rental;
    }

    public IReadOnlyList<Rental> GetActiveByUser(Guid userId)
    {
        return _rentals.GetAll().Where(x => x.IsActive && x.User.Id == userId).ToList();
    }

    public IReadOnlyList<Rental> GetOverdue(DateTime now)
    {
        return _rentals.GetAll().Where(x => x.IsOverdue(now)).ToList();
    }
}
