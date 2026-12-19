using apbd_2.Models;
using apbd_2.Services;

namespace apbd_2.UI;

public class ConsolePrinter
{
    public void PrintHeader(string title) => Console.WriteLine($"\n=== {title} ===");

    public void PrintMessage(string message) => Console.WriteLine(message);

    public void PrintError(string message) => Console.WriteLine($"[BŁĄD] {message}");

    public void PrintUsers(IEnumerable<User> users)
    {
        foreach (var user in users)
            Console.WriteLine($"- {FormatName(user)} ({FormatUserType(user.Type)})");
    }

    public void PrintEquipment(IEnumerable<Equipment> items)
    {
        var list = items.ToList();
        if (list.Count == 0)
        {
            Console.WriteLine("Brak sprzętu.");
            return;
        }

        foreach (var item in list)
            Console.WriteLine($"- {item.GetType().Name,-10} {item.Manufacturer} {item.Name} [{FormatStatus(item.Status)}]");
    }

    public void PrintRentals(IEnumerable<Rental> rentals)
    {
        var list = rentals.ToList();
        if (list.Count == 0)
        {
            Console.WriteLine("Brak wypożyczeń.");
            return;
        }

        foreach (var rental in list)
            PrintRental(rental);
    }

    public void PrintRental(Rental rental)
    {
        Console.WriteLine(
            $"- {FormatName(rental.User)}: {rental.Equipment.Name}, " +
            $"od {rental.RentedAt:dd.MM.yyyy} do {rental.DueAt:dd.MM.yyyy}, {FormatReturn(rental)}");
    }

    public void PrintReport(RentalReport report)
    {
        Console.WriteLine($"Sprzęt łącznie:             {report.TotalEquipment}");
        Console.WriteLine($"  dostępny:                 {report.AvailableEquipment}");
        Console.WriteLine($"  wypożyczony:              {report.RentedEquipment}");
        Console.WriteLine($"  niedostępny:              {report.UnavailableEquipment}");
        Console.WriteLine($"Użytkownicy:                {report.TotalUsers}");
        Console.WriteLine($"Aktywne wypożyczenia:       {report.ActiveRentals}");
        Console.WriteLine($"Przeterminowane:            {report.OverdueRentals}");
        Console.WriteLine($"Suma kar:                   {report.TotalPenalties:0.00} zł");
    }

    private static string FormatName(User user) => $"{user.FirstName} {user.LastName}";

    private static string FormatUserType(UserType type) => type switch
    {
        UserType.Student => "student",
        UserType.Employee => "pracownik",
        _ => type.ToString()
    };

    private static string FormatStatus(EquipmentStatus status) => status switch
    {
        EquipmentStatus.Available => "dostępny",
        EquipmentStatus.Rented => "wypożyczony",
        EquipmentStatus.Unavailable => "niedostępny",
        _ => status.ToString()
    };

    private static string FormatReturn(Rental rental)
    {
        if (rental.IsActive)
            return "nie zwrócono";

        var timeliness = rental.WasReturnedOnTime() ? "w terminie" : "po terminie";
        return $"zwrot {rental.ReturnedAt:dd.MM.yyyy} ({timeliness}), kara: {rental.Penalty:0.00} zł";
    }
}
