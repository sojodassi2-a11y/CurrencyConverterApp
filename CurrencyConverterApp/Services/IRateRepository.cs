using System;
using System.Collections.Generic;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Services
{
    public interface IRateRepository
    {
        SortedList<DateTime, DailyRateRecord> Rates { get; }
        int LoadFromFolder(string folderPath, List<string> errors);
        int ImportFiles(IEnumerable<string> filePaths, List<string> errors);
        DailyRateRecord Latest();
        DailyRateRecord ByDate(DateTime date);
    }
}