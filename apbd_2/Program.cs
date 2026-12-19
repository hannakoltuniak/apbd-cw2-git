using System.Text;
using apbd_2.Models;
using apbd_2.Policies;
using apbd_2.Repositories;
using apbd_2.Services;
using apbd_2.UI;

namespace apbd_2;

internal class Program
{
    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        var users = new InMemoryRepository<User>();
        var equipment = new InMemoryRepository<Equipment>();
        var rentals = new InMemoryRepository<Rental>();

        var demo = new DemoScenario(
            new UserService(users),
            new EquipmentService(equipment),
            new RentalService(users, equipment, rentals, new RentalLimitPolicy(), new DailyPenaltyCalculator()),
            new ReportService(users, equipment, rentals),
            new ConsolePrinter());

        demo.Run();
    }
}
