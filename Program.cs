using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using lab6.Models;
using lab6.Services;

namespace MonobankApiLab
{
    class Program
    {
        private static readonly Dictionary<int, string> CurrencyNames = new Dictionary<int, string>
        {
            { 980, "UAH (Гривня)" },
            { 840, "USD (Долар)" },
            { 978, "EUR (Євро)" },
            { 826, "GBP (Фунт)" },
            { 985, "PLN (Злотий)" },
            { 392, "JPY (Єна)" },
            { 756, "CHF (Франк)" }
        };

        static async Task Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            var apiService = new MonobankApiService();

            while (true)
            {
                Console.WriteLine("1. Отримати список усіх пар з обраною валютою (Фільтрація)");
                Console.WriteLine("2. Отримати детальний курс конкретної пари (Пошук)");
                Console.WriteLine("3. Топ-5 валют за крос-курсом до гривні (Сортування)");
                Console.WriteLine("0. Вихід");
                Console.Write("Оберіть дію: ");

                string choice = Console.ReadLine();
                if (choice == "0") break;

                try
                {
                    var data = await apiService.GetCurrenciesAsync();

                    switch (choice)
                    {
                        case "1":
                            await HandleListRequest(data);
                            break;
                        case "2":
                            await HandleSpecificObjectRequest(data);
                            break;
                        case "3":
                            await HandleCustomRequest(data);
                            break;
                        default:
                            Console.WriteLine("Невірний вибір.");
                            break;
                    }
                }

                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"\n[ПОМИЛКА]: {ex.Message}");
                    Console.WriteLine("Зачекайте.");
                    Console.ResetColor();
                }
            }
        }

        //запит 1: отримання списку за параметром (фільтрація)
        static async Task HandleListRequest(List<CurrencyRate> data)
        {
            Console.Write("Введіть код валюти (наприклад, 840 для USD або 980 для UAH): ");
            if (int.TryParse(Console.ReadLine(), out int code))
            {
                //фільтрація
                var filtered = data.Where(c => c.CurrencyCodeA == code || c.CurrencyCodeB == code).ToList();

                if (filtered.Any())
                {
                    Console.WriteLine($"\nЗнайдено {filtered.Count} пар:");
                    foreach (var rate in filtered)
                    {
                        PrintRate(rate);
                    }
                }
                else
                {
                    Console.WriteLine("Дані для цієї валюти не знайдені.");
                }
            }
            else
            {
                Console.WriteLine("Некоректний код валюти.");
            }
        }
        //запит 2: отримання детальної інформації про об'єкт
        static async Task HandleSpecificObjectRequest(List<CurrencyRate> data)
        {
            Console.WriteLine("Шукаємо пару. Наприклад: USD (840) до UAH (980)");
            Console.Write("Введіть код базової валюти (Code A): ");
            int codeA = int.Parse(Console.ReadLine() ?? "0");
            Console.Write("Введіть код цільової валюти (Code B): ");
            int codeB = int.Parse(Console.ReadLine() ?? "0");

            //пошук конкретного об'єкта
            var specificRate = data.FirstOrDefault(c => c.CurrencyCodeA == codeA && c.CurrencyCodeB == codeB);

            if (specificRate != null)
            {
                Console.WriteLine("\nДетальна інформація:");
                PrintRate(specificRate);

                //перетворення Unix Time в звичайну дату
                DateTime date = DateTimeOffset.FromUnixTimeSeconds(specificRate.Date).DateTime.ToLocalTime();
                Console.WriteLine($"Дата оновлення: {date}");
            }
            else
            {
                Console.WriteLine("Таку пару валют не знайдено.");
            }
        }

        //запит 3: сортування
        static async Task HandleCustomRequest(List<CurrencyRate> data)
        {
            Console.WriteLine("\nТоп-5 найдорожчих валют по відношенню до гривні:");

            //фільтрація, сортування, вибірка
            var topRates = data
                .Where(c => c.CurrencyCodeB == 980 && c.RateCross.HasValue)
                .OrderByDescending(c => c.RateCross)
                .Take(5)
                .ToList();

            foreach (var rate in topRates)
            {
                string name = GetCurrencyName(rate.CurrencyCodeA);
                Console.WriteLine($"{name}: {rate.RateCross} грн");
            }
        }

        static void PrintRate(CurrencyRate rate)
        {
            string nameA = GetCurrencyName(rate.CurrencyCodeA);
            string nameB = GetCurrencyName(rate.CurrencyCodeB);

            if (rate.RateBuy.HasValue && rate.RateSell.HasValue)
            {
                Console.WriteLine($"{nameA} -> {nameB} | Купівля: {rate.RateBuy} | Продаж: {rate.RateSell}");
            }
            else if (rate.RateCross.HasValue)
            {
                Console.WriteLine($"{nameA} -> {nameB} | Крос-курс: {rate.RateCross}");
            }
        }

        static string GetCurrencyName(int code)
        {
            return CurrencyNames.ContainsKey(code) ? CurrencyNames[code] : code.ToString();
        }
    }
}