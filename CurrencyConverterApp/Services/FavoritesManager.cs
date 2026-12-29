using System.Collections.Generic;

namespace CurrencyConverterApp.Services
{
    public class FavoritesManager
    {
        public List<string> Pairs = new List<string>();

        public bool AddPair(string fromCurrency, string toCurrency)
        {
            if (string.IsNullOrWhiteSpace(fromCurrency) || string.IsNullOrWhiteSpace(toCurrency))
                return false;

            string from = fromCurrency.Trim().ToUpper();
            string to = toCurrency.Trim().ToUpper();

            if (from == to)
                return false;

            string pair = from + " -> " + to;
            if (Pairs.Contains(pair))
                return false;

            Pairs.Add(pair);
            return true;
        }

        public void RemoveAt(int index)
        {
            if (index >= 0 && index < Pairs.Count)
                Pairs.RemoveAt(index);
        }

        public void Clear()
        {
            Pairs.Clear();
        }
    }
}