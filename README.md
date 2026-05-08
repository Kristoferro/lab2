
# System Weryfikacji VAT VIES (.NET MAUI)

Aplikacja wieloplatformowa (.NET MAUI) stworzona w ramach projektu laboratoryjnego, służąca do weryfikacji numerów VAT w unijnym systemie **VIES** (VAT Information Exchange System).

## 🚀 Funkcjonalności
- **Integracja z zewnętrznym API**: Pobieranie danych kontrahentów bezpośrednio z serwerów Komisji Europejskiej.
- **Deserializacja danych (JSON)**: Automatyczne przetwarzanie odpowiedzi tekstowej z API na obiekty C# przy użyciu `System.Text.Json`.
- **Lokalna baza danych (SQLite)**: Trwałe przechowywanie pobranych danych przy użyciu **Entity Framework Core**.
- **Optymalizacja zapytań (Caching)**: Mechanizm sprawdzający obecność danych w lokalnej bazie przed wykonaniem zapytania sieciowego (oszczędność czasu i transferu).
- **Zarządzanie rekordami**: Możliwość wyświetlania historii wyszukiwań na liście (`ListView`) oraz sortowanie alfabetyczne firm za pomocą kwerend **LINQ**.

## 🛠 Technologie
- **Framework**: .NET 8.0 MAUI
- **Baza danych**: SQLite
- **ORM**: Entity Framework Core 8.0.3
- **Język**: C#
- **Format danych**: JSON

## 📂 Struktura projektu
- `ApiService.cs`: Klasa odpowiedzialna za komunikację asynchroniczną z API VIES.
- `AppDbContext.cs`: Konfiguracja połączenia z bazą SQLite i definicja tabel.
- `VatEntity.cs`: Model danych reprezentujący rekord w bazie danych (Id, Name, Address, VatNumber, SavedAt).
- `VatResponse.cs`: Klasa pomocnicza do deserializacji surowych danych JSON z API.
- `MainPage.xaml / .cs`: Warstwa prezentacji i logika obsługi zdarzeń (kliknięcia, sortowanie).

## 💻 Testowanie
1. Przykładowe dane do testów:
   - Kraj: `PL`, NIP: `5260309174` (Microsoft)
   - Kraj: `PL`, NIP: `6972132594` (Dino Polska)
