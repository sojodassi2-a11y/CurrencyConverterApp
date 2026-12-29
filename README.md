# CurrencyConverterApp

C# WinForms Currency Converter application developed for Visual Programming.

## Features
- Login screen (`LoginForm`)
- Main dashboard (`MainForm`) with four modules:
  - Rates (load and import JSON rate data)
  - Converter (currency conversion and favorites)
  - Favorites (view and remove saved pairs)
  - History (dates and currency counts)

## Data
- Rate data is stored in `Data/rates.json` and formatted with `CultureInfo.InvariantCulture`.

## How to Run
1. Open `CurrencyConverterApp.sln` in Visual Studio.
2. Build the solution (`Ctrl + Shift + B`).
3. Ensure `Data/rates.json` is available in the output folder (`bin/Debug/Data/rates.json`).
4. Run the project (`F5`).