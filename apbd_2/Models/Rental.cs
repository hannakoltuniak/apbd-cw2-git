namespace apbd_2.Models;

public class Rental : IEntity
{
    public Guid Id { get; }
    public User User { get; }
    public Equipment Equipment { get; }
    public DateTime RentedAt { get; }
    public DateTime DueAt { get; }
    public DateTime? ReturnedAt { get; private set; }
    public decimal Penalty { get; private set; }

    public bool IsActive => ReturnedAt is null;

    public Rental(User user, Equipment equipment, DateTime rentedAt, DateTime dueAt)
    {
        Id = Guid.NewGuid();
        User = user;
        Equipment = equipment;
        RentedAt = rentedAt;
        DueAt = dueAt;
    }

    public bool IsOverdue(DateTime now)
    {
        throw new NotImplementedException();
    }

    public bool WasReturnedOnTime()
    {
        throw new NotImplementedException();
    }

    public void Complete(DateTime returnedAt, decimal penalty)
    {
        throw new NotImplementedException();
    }
}
