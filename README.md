# Wypożyczalnia sprzętu uczelnianego

Aplikacja konsolowa w C# (APBD, ćwiczenia 2). Pozwala rejestrować sprzęt i użytkowników, wypożyczać i zwracać sprzęt, naliczać kary za opóźnienia i generować raport o stanie wypożyczalni.

## Uruchomienie

Wymagany .NET SDK 10.

```
git clone https://github.com/hannakoltuniak/apbd-cw2-git.git
cd apbd-cw2-git
dotnet run --project apbd_2
```

Program wykonuje scenariusz demonstracyjny z klasy `DemoScenario`: dodanie danych, poprawne wypożyczenie, dwie niepoprawne operacje, zwrot w terminie, zwrot opóźniony z karą i raport końcowy. Dane są trzymane w pamięci, a daty w scenariuszu są stałe, więc wynik jest zawsze taki sam.

## Struktura projektu

| Folder | Odpowiedzialność |
|---|---|
| `Models` | model domeny: sprzęt, użytkownicy, wypożyczenia |
| `Repositories` | przechowywanie danych |
| `Policies` | reguły, które mogą się zmieniać: limity i kary |
| `Services` | operacje biznesowe |
| `Exceptions` | przewidywalne błędy biznesowe |
| `UI` | wypisywanie w konsoli i scenariusz demonstracyjny |

`Program.cs` tylko tworzy obiekty, łączy je ze sobą i uruchamia scenariusz.

## Decyzje projektowe

Podzieliłam kod według powodu, dla którego może się zmienić. Zmiana wyglądu konsoli dotyczy tylko `UI`, zmiana stawki kary tylko `Policies`, a zmiana sposobu przechowywania danych tylko `Repositories`.

Zależności idą w jedną stronę: `UI` korzysta z `Services`, a `Services` z `Models`, `Policies` i `Repositories`. Model nie wie nic o serwisach ani o konsoli.

Wszystko jest w jednym projekcie, podzielonym na foldery. Przy tej wielkości aplikacji osobne projekty dla warstw dodałyby tylko konfiguracji.

### Kohezja

- `DailyPenaltyCalculator` wyłącznie liczy karę, a `RentalLimitPolicy` wyłącznie podaje limit użytkownika.
- `ConsolePrinter` tylko formatuje i wypisuje dane.
- Serwisy są podzielone według tematu: użytkownicy, sprzęt, wypożyczenia i raport, zamiast jednej klasy robiącej wszystko.
- `Rental` sam odpowiada na pytania o własny stan, np. `IsOverdue` i `WasReturnedOnTime`, bo ma wszystkie potrzebne do tego dane.

### Coupling

- `RentalService` zależy od interfejsów `IPenaltyCalculator` i `IRentalLimitPolicy`, a nie od konkretnych klas. Inną regułę kary można podstawić w `Program.cs` bez zmian w serwisie.
- Serwisy korzystają z `IRepository<T>`, więc nie wiedzą, że dane są w liście w pamięci.
- Zależności są przekazywane przez konstruktor, dzięki czemu widać, czego klasa potrzebuje.
- `ReportService` zwraca obiekt `RentalReport` z samymi danymi, a o ich wyświetleniu decyduje `ConsolePrinter`.

### Odpowiedzialności klas

| Klasa | Za co odpowiada |
|---|---|
| `UserService` | dodawanie użytkowników |
| `EquipmentService` | dodawanie sprzętu, listy sprzętu, oznaczanie jako niedostępny |
| `RentalService` | wypożyczenia i zwroty, sprawdzanie dostępności i limitów, listy wypożyczeń |
| `ReportService` | zliczanie danych do raportu |
| `RentalLimitPolicy` | limity: 2 dla studenta, 5 dla pracownika |
| `DailyPenaltyCalculator` | reguła naliczania kary |
| `InMemoryRepository<T>` | przechowywanie obiektów i wyszukiwanie po id |
| `ConsolePrinter` | wypisywanie w konsoli |
| `DemoScenario` | kolejność kroków w prezentacji |

### Dziedziczenie

Dziedziczenie wynika z modelu domeny:

- `Laptop`, `Projector` i `Camera` są sprzętem. Wspólne dane i status są w abstrakcyjnej klasie `Equipment`, a w klasach pochodnych tylko pola specyficzne, np. `RamGb` albo `BrightnessLumens`.
- `Student` i `Employee` są użytkownikami. Wspólne dane są w abstrakcyjnej klasie `User`.

Klasy bazowe są abstrakcyjne, bo nie istnieje „sprzęt” ani „użytkownik” bez konkretnego typu. `Rental` nie dziedziczy po sprzęcie ani użytkowniku, tylko ma do nich referencje, bo je łączy, a nie jest ich rodzajem.

Limity są w `RentalLimitPolicy`, a nie w klasach `Student` i `Employee`, bo to reguła wypożyczalni, a nie cecha osoby.

### Obsługa błędów

Operacja, która łamie regułę biznesową, rzuca wyjątek dziedziczący po `RentalSystemException`:

- `EntityNotFoundException`: nie ma obiektu o podanym id,
- `EquipmentUnavailableException`: sprzęt nie jest dostępny,
- `RentalLimitExceededException`: użytkownik osiągnął limit.

`DemoScenario` łapie przy wypożyczaniu tylko `RentalSystemException`, więc przewidywane błędy są wypisywane jako komunikat, a błędy w samym programie nie są ukrywane. `RentalService.Rent` sprawdza wszystkie warunki przed zmianą danych, więc nieudana próba niczego nie zmienia.

### Reguła naliczania kary

Kara wynosi 10 zł za każdy pełny dzień opóźnienia. Zwrot w terminie oraz spóźnienie krótsze niż 24 godziny są bezpłatne. Na przykład zwrot 3 dni po terminie kosztuje 30 zł.

Stawka jest stałą `RatePerDay` w `DailyPenaltyCalculator`, a limity są stałymi w `RentalLimitPolicy`, więc każdą z tych wartości zmienia się w jednym miejscu.
