namespace apbd_2.Models;

public abstract class User : IEntity
{
    public Guid Id { get; }
    public string FirstName { get; }
    public string LastName { get; }
    public abstract UserType Type { get; }

    protected User(string firstName, string lastName)
    {
        Id = Guid.NewGuid();
        FirstName = firstName;
        LastName = lastName;
    }
}
