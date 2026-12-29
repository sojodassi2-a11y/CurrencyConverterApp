using System;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Services
{
    public class CurrencyConverterService
    {
        public bool Convert(DailyRateRecord record, string fromCurrency, string toCurrency, decimal amount, out decimal result, out string error)
        {
            result = 0m;
            error = "";

            if (record == null || record.Rates == null)
            {
                error = "No rates available.";
                return false;
            }

            if (amount <= 0m)
            {
                error = "Amount must be greater than zero.";
                return false;
            }

            if (!record.Rates.ContainsKey(fromCurrency) || !record.Rates.ContainsKey(toCurrency))
            {
                error = "Currency not found.";
                return false;
            }

            decimal fromRate = record.Rates[fromCurrency];
            decimal toRate = record.Rates[toCurrency];

            if (fromRate <= 0m || toRate <= 0m)
            {
                error = "Invalid exchange rate.";
                return false;
            }

            decimal amountInUsd = amount / fromRate;
            result = Math.Round(amountInUsd * toRate, 4);
            return true;
        }
    }
}