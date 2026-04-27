using lab6.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace lab6.Services
{
    public class MonobankApiService
    {
        private static readonly HttpClient _httpClient = new HttpClient();
        private const string ApiUrl = "https://api.monobank.ua/bank/currency";

        private List<CurrencyRate> _cachedData = null;
        private DateTime _lastFetchTime = DateTime.MinValue;

        public async Task<List<CurrencyRate>> GetCurrenciesAsync()
        {
            //якщо минуло менше 65 секунд з останнього запиту, повертається кеш
            if (_cachedData != null && (DateTime.Now - _lastFetchTime).TotalSeconds < 65)
            {
                return _cachedData;
            }

            try
            {
                HttpResponseMessage response = await _httpClient.GetAsync(ApiUrl);

                //якщо відповідь не успішна, викидаємо виключення з деталями помилки
                if (!response.IsSuccessStatusCode)
                {
                    string errorDetails = await response.Content.ReadAsStringAsync();
                    throw new Exception($"Помилка HTTP: {(int)response.StatusCode}. Деталі: {errorDetails}");
                }

                string json = await response.Content.ReadAsStringAsync();
                
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                _cachedData = JsonSerializer.Deserialize<List<CurrencyRate>>(json, options);
                _lastFetchTime = DateTime.Now;

                return _cachedData;
            }
            catch (HttpRequestException ex)
            {
                throw new Exception("Помилка з'єднання з API.", ex);
            }
        }
    }
}
