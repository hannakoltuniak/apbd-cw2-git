using apbd_2.Exceptions;
using apbd_2.Models;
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
        var start = new DateTime(2026, 3, 2);
        var later = start.AddDays(10);

        _printer.PrintHeader("1. Dodanie sprzętu");
        var laptop = new Laptop("ThinkPad T14", "Lenovo", "Intel Core i7", 16);
        var spareLaptop = new Laptop("Latitude 5440", "Dell", "Intel Core i5", 8);
        var projector = new Projector("EB-FH52", "Epson", 4000, "1920x1080");
        var camera = new Camera("EOS R10", "Canon", 24.2, true);
        _equipmentService.Add(laptop);
        _equipmentService.Add(spareLaptop);
        _equipmentService.Add(projector);
        _equipmentService.Add(camera);
        _printer.PrintEquipment(_equipmentService.GetAll());

        _printer.PrintHeader("2. Dodanie użytkowników");
        var student = new Student("Anna", "Nowak", "s12345");
        var employee = new Employee("Jan", "Kowalski", "Katedra Baz Danych");
        _userService.Add(student);
        _userService.Add(employee);
        _printer.PrintUsers([student, employee]);

        _printer.PrintHeader("3. Poprawne wypożyczenie");
        var laptopRental = _rentalService.Rent(student.Id, laptop.Id, start, 7);
        var cameraRental = _rentalService.Rent(student.Id, camera.Id, start, 7);
        _rentalService.Rent(employee.Id, spareLaptop.Id, start, 14);
        _printer.PrintMessage("Aktywne wypożyczenia studenta:");
        _printer.PrintRentals(_rentalService.GetActiveByUser(student.Id));
        _printer.PrintMessage("Sprzęt dostępny:");
        _printer.PrintEquipment(_equipmentService.GetAvailable());

        _printer.PrintHeader("4. Niepoprawna operacja");
        _printer.PrintMessage("Trzecie wypożyczenie studenta:");
        TryRent(student, projector, start);
        _equipmentService.MarkAsUnavailable(projector.Id);
        _printer.PrintMessage("Wypożyczenie projektora oddanego do serwisu:");
        TryRent(employee, projector, start);

        _printer.PrintHeader("5. Zwrot w terminie");
        _printer.PrintRental(_rentalService.Return(laptopRental.Id, start.AddDays(5)));

        _printer.PrintHeader("6. Zwrot opóźniony z karą");
        _printer.PrintMessage($"Przeterminowane na dzień {later:dd.MM.yyyy}:");
        _printer.PrintRentals(_rentalService.GetOverdue(later));
        _printer.PrintMessage("Po zwrocie:");
        _printer.PrintRental(_rentalService.Return(cameraRental.Id, later));

        _printer.PrintHeader("7. Raport końcowy");
        _printer.PrintEquipment(_equipmentService.GetAll());
        _printer.PrintReport(_reportService.Generate(later));
    }

    private void TryRent(User user, Equipment equipment, DateTime rentedAt)
    {
        try
        {
            _printer.PrintRental(_rentalService.Rent(user.Id, equipment.Id, rentedAt, 7));
        }
        catch (RentalSystemException ex)
        {
            _printer.PrintError(ex.Message);
        }
    }
}
