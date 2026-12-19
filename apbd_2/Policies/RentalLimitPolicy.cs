using apbd_2.Models;

namespace apbd_2.Policies;

public class RentalLimitPolicy : IRentalLimitPolicy
{
    private const int StudentLimit = 2;
    private const int EmployeeLimit = 5;

    public int GetMaxActiveRentals(User user)
    {
        throw new NotImplementedException();
    }
}
