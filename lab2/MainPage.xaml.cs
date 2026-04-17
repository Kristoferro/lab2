using System.Text.Json; // do deserializacji

namespace lab2;

public partial class MainPage : ContentPage
{
    private readonly ApiService _apiService = new ApiService(); // serwis do komunikacji z API VIES
    private readonly AppDbContext _db = new AppDbContext(); // konkretny kontekst bazy danych

    public MainPage()
    {
        InitializeComponent();
        RefreshList();
    }

    private async void OnCounterClicked(object sender, EventArgs e)
    {
       
        string country = CountryEntry.Text?.ToUpper(); // Pobieramy kraj i zamieniamy na duże litery
        string vat = VatEntry.Text;// Pobieranie Vatu

        // Sprawdzenie czy cos zostalo wprowadzone do pol
        if (string.IsNullOrEmpty(country) || string.IsNullOrEmpty(vat))
        {
            ResultDisplay.Text = "BŁĄD: Musisz podać zarówno kraj (np. PL), jak i numer VAT!";
            return;
        }

        // 1. Sprawdzanie w bazie danych
        var existing = _db.VatEntities.FirstOrDefault(x => x.VatNumber == vat);
        if (existing != null)
        {
            ResultDisplay.Text = $"[Z BAZY] {existing.Name}\n{existing.Address}";
            return;
        }

        // 2. Pobieranie z API
        ResultDisplay.Text = "Łączenie z serwerem VIES...";
        try
        {
            string json = await _apiService.GetVatData(country, vat);

            // 3. Próba zamiany tekstu na obiekt (deserializacja)
            var apiData = JsonSerializer.Deserialize<VatResponse>(json);

            if (apiData != null && apiData.isValid)
            {
                // 4. Zapis do bazy, jeśli firma jest poprawna
                var newEntity = new VatEntity
                {
                    Name = apiData.name,
                    VatNumber = apiData.vatNumber,
                    Address = apiData.address.Replace("\n", " "),
                    SavedAt = DateTime.Now
                };

                _db.VatEntities.Add(newEntity);
                _db.SaveChanges();

                ResultDisplay.Text = $"[Z API] Pomyślnie pobrano:\n{newEntity.Name}";
                RefreshList();
            }
            else
            {
                // Obsługa przypadku gdy API zwróci odpowiedź ale NIP jest nieaktywny
                ResultDisplay.Text = "API: Podany numer VAT jest nieprawidłowy lub nieaktywny.";
            }
        }
        catch (Exception ex)
        {
            // Wyświetlenie bledu jak brak internetu
            ResultDisplay.Text = $"BŁĄD KRYTYCZNY: {ex.Message}";
        }
    }

    private void RefreshList()
    {
     
        // Pobierz wszystko z bazy i wrzuć do ListView 
        VatListView.ItemsSource = _db.VatEntities.ToList();
    }
    private void OnSortClicked(object sender, EventArgs e)
    {
        // sortowanie po nazwie firmy alfabetycznie
        var sortedList = _db.VatEntities.OrderBy(x => x.Name).ToList();
        VatListView.ItemsSource = sortedList;
        ResultDisplay.Text = "Lista została posortowana alfabetycznie.";
    }
}