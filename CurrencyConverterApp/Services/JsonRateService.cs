using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using CurrencyConverterApp.Models;
using Newtonsoft.Json;

namespace CurrencyConverterApp.Services
{
    public class JsonRateService
    {
        public SortedList<DateTime, DailyRateRecord> RatesByDate { get; } = new SortedList<DateTime, DailyRateRecord>();

        public int LoadFolder(string folderPath, List<string> errors)
        {
            if (!Directory.Exists(folderPath))
            {
                errors.Add("Data folder not found.");
                return 0;
            }

            string[] files = Directory.GetFiles(folderPath, "*.json");
            return ImportFiles(files, errors);
        }

        public int ImportFiles(IEnumerable<string> files, List<string> errors)
        {
            int count = 0;
            if (files == null)
            {
                return 0;
            }

            foreach (string file in files)
            {
                try
                {
                    string json = File.ReadAllText(file);
                    DailyRateRecord record = JsonConvert.DeserializeObject<DailyRateRecord>(json);

                    if (record == null || record.Rates == null || record.Rates.Count == 0)
                    {
                        errors.Add(Path.GetFileName(file) + ": invalid JSON");
                        continue;
                    }

                    DateTime date;
                    if (!DateTime.TryParseExact(record.Date, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
                    {
                        errors.Add(Path.GetFileName(file) + ": invalid date");
                        continue;
                    }

                    if (!record.Rates.ContainsKey("USD") || record.Rates["USD"] != 1m)
                    {
                        errors.Add(Path.GetFileName(file) + ": USD must be 1");
                        continue;
                    }

                    if (record.Rates.Any(x => x.Value <= 0m))
                    {
                        errors.Add(Path.GetFileName(file) + ": rates must be positive");
                        continue;
                    }

                    RatesByDate[date.Date] = record;
                    count++;
                }
                catch (Exception ex)
                {
                    errors.Add(Path.GetFileName(file) + ": " + ex.Message);
                }
            }

            return count;
        }

        public DailyRateRecord GetLatest()
        {
            if (RatesByDate.Count == 0)
            {
                return null;
            }

            return RatesByDate.Values[RatesByDate.Count - 1];
        }

        public DailyRateRecord GetByDate(DateTime date)
        {
            DailyRateRecord record;
            return RatesByDate.TryGetValue(date.Date, out record) ? record : null;
        }
    }
}