using apbd_2.Services;

namespace apbd_2.UI;

public class DemoScenario
{
    private readonly UserService _userService;
    private readonly EquipmentService _equipmentService;
    private readonly RentalService _rentalService;
    private readonly ReportService _reportService;
    private readonly ConsolePrinter _printer;

    public DemoScenario(
        UserService userService,
        EquipmentService equipmentService,
        RentalService rentalService,
        ReportService reportService,
        ConsolePrinter printer)
    {
        _userService = userService;
        _equipmentService = equipmentService;
        _rentalService = rentalService;
        _reportService = reportService;
        _printer = printer;
    }

    public void Run()
    {
        _printer.PrintHeader("1. Dodanie sprzętu");

        _printer.PrintHeader("2. Dodanie użytkowników");

        _printer.PrintHeader("3. Poprawne wypożyczenie");

        _printer.PrintHeader("4. Niepoprawna operacja");

        _printer.PrintHeader("5. Zwrot w terminie");

        _printer.PrintHeader("6. Zwrot opóźniony z karą");

        _printer.PrintHeader("7. Raport końcowy");
    }
}
