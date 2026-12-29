using System.Collections.Generic;
using Newtonsoft.Json;

namespace CurrencyConverterApp.Models
{
    public class DailyRateRecord
    {
        [JsonProperty("date")]
        public string Date { get; set; }

        [JsonProperty("base")]
        public string Base { get; set; }

        [JsonProperty("rates")]
        public Dictionary<string, decimal> Rates { get; set; }
    }
}