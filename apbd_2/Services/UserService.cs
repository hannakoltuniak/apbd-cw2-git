using apbd_2.Models;
using apbd_2.Repositories;

namespace apbd_2.Services;

public class UserService
{
    private readonly IRepository<User> _users;

    public UserService(IRepository<User> users)
    {
        _users = users;
    }

    public void Add(User user)
    {
        throw new NotImplementedException();
    }
}
