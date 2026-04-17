using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace lab2;

public class ApiService
{
    // klient wyslajacy zapytanie do sieci
    private readonly HttpClient _client = new HttpClient();

    // Ta metoda jest "asynchroniczna" co oznacza ze moze dzialac w tle
    public async Task<string> GetVatData(string countryCode, string vatNumber)
    {
        // budowanie urla do API VIES gdzie {countryCode} i {vatNumber} sa podstawiane z argumentów metody
        string url = $"https://ec.europa.eu/taxation_customs/vies/rest-api/ms/{countryCode}/vat/{vatNumber}";

        try
        {
           // Wysylamy Get'a jezeli dobrze pojdzie otrzymujemy informacje zwrotna
            return await _client.GetStringAsync(url);
        }
        catch (Exception ex)
        {
           // Jezeli pojawi sie problem z np polaczeniem to zwracamy komunikat o bledzie
            return $"Błąd połączenia: {ex.Message}";
        }
    }
}