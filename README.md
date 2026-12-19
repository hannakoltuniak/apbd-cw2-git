# Wypożyczalnia sprzętu uczelnianego

Aplikacja konsolowa w C# (APBD, ćwiczenia 2).

## Uruchomienie

Wymagany .NET SDK 10.

```
dotnet run --project apbd_2
```

## Struktura projektu

| Folder | Odpowiedzialność |
|---|---|
| `Models` | model domeny: sprzęt, użytkownicy, wypożyczenia |
| `Repositories` | przechowywanie danych |
| `Policies` | reguły, które mogą się zmieniać: limity i kary |
| `Services` | operacje biznesowe |
| `Exceptions` | przewidywalne błędy biznesowe |
| `UI` | wypisywanie w konsoli i scenariusz demonstracyjny |

## Decyzje projektowe

TODO: dlaczego taki podział klas, plików i warstw?

### Kohezja

TODO: wskaż konkretne klasy.

### Coupling

TODO: wskaż konkretne klasy.

### Odpowiedzialności klas

TODO

### Dziedziczenie

TODO: gdzie jest użyte i dlaczego wynika z modelu domeny?

### Obsługa błędów

TODO

### Reguła naliczania kary

TODO
