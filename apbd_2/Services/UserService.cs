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
        if (_users.GetById(user.Id) == null) 
            _users.Add(user);
    }
}
