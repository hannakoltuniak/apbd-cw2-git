using apbd_2.Models;
using apbd_2.Services;

namespace apbd_2.UI;

public class ConsolePrinter
{
    public void PrintHeader(string title) => Console.WriteLine($"\n=== {title} ===");

    public void PrintError(string message) => Console.WriteLine($"[BŁĄD] {message}");

    public void PrintEquipment(IEnumerable<Equipment> items)
    {
        throw new NotImplementedException();
    }

    public void PrintRentals(IEnumerable<Rental> rentals)
    {
        throw new NotImplementedException();
    }

    public void PrintReport(RentalReport report)
    {
        throw new NotImplementedException();
    }
}
