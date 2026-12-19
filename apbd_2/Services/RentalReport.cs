namespace apbd_2.Services;

public class RentalReport
{
    public int TotalEquipment { get; }
    public int AvailableEquipment { get; }
    public int RentedEquipment { get; }
    public int UnavailableEquipment { get; }
    public int TotalUsers { get; }
    public int ActiveRentals { get; }
    public int OverdueRentals { get; }
    public decimal TotalPenalties { get; }

    public RentalReport(
        int totalEquipment,
        int availableEquipment,
        int rentedEquipment,
        int unavailableEquipment,
        int totalUsers,
        int activeRentals,
        int overdueRentals,
        decimal totalPenalties)
    {
        TotalEquipment = totalEquipment;
        AvailableEquipment = availableEquipment;
        RentedEquipment = rentedEquipment;
        UnavailableEquipment = unavailableEquipment;
        TotalUsers = totalUsers;
        ActiveRentals = activeRentals;
        OverdueRentals = overdueRentals;
        TotalPenalties = totalPenalties;
    }
}
