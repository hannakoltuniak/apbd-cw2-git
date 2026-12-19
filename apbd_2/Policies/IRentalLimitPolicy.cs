using apbd_2.Models;

namespace apbd_2.Policies;

public interface IRentalLimitPolicy
{
    int GetMaxActiveRentals(User user);
}
