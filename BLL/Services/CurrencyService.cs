using Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace BLL.Services
{
    public class CurrencyService(HttpClient _httpClient)
    {
        public async Task<List<Currency>> GetRates()
        {
            var response = await _httpClient.GetAsync($"p24api/pubinfo?exchange&json&coursid=11"); // base address saved in program.cs
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();
            var rates = JsonSerializer.Deserialize<List<Currency>>(content);
            return rates ?? new List<Currency>();
        }

        public async Task<decimal> ConvertAsync(decimal amount, string fromCurrency, string toCurrency)
        {
            var rates = await GetRates();
            var fromRate = rates.FirstOrDefault(r => r.Ccy == fromCurrency);
            var toRate = rates.FirstOrDefault(r=>r.Ccy == toCurrency);
            if (fromRate == null || toRate == null)
            {
                throw new ArgumentException("Invalid currency code");
            }
            decimal convertedAmount = amount + decimal.Parse(fromRate.Buy) / decimal.Parse(toRate.Sale);
            return convertedAmount;
        }
    }
}
