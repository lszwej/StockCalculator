# StockCalculator

A simple calculator for working out the profit or loss on stock trades. It is a **.NET 10** web application (Blazor Web App, Interactive Server) built with **Bootstrap 5.3.3** and **Serilog** logging.

The user interface is in Polish. UI labels are quoted below as they appear in the app, with English translations in parentheses.

## Features

- Two forms: **Kupno** (Buy) and **Sprzedaż** (Sell), each with these fields:
  - **Ilość akcji** (Number of shares): a real number greater than 0.
  - **Cena za akcję** (Price per share): a real number greater than 0.
  - **Waluta** (Currency): PLN, EUR or USD, PLN by default.
  - **Prowizja %** (Commission %): a non-negative number, at most 100, 0 by default.
- The number of shares sold cannot exceed the number of shares bought. The app checks this as you type.
- The buy and sell currencies must be the same. The app checks this when you click **Przelicz** (Calculate) and shows an error instead of a result if the currencies differ. The error disappears when you change a currency.
- Calculations are done in the selected currency, without conversion to PLN, and all amounts in the results are shown in that currency.
- The result shows the gross amount, the Polish capital gains tax ("podatek Belki", 19%) and the net amount, colour-coded by outcome:
  - profit in green;
  - loss in red;
  - zero in yellow.
- Changing any field clears the previous result.
- Theme switch: light or dark. The choice is remembered, and the system theme is used by default.
- Numbers are formatted using the `pl-PL` culture.

## How it is calculated

For each form:

```
stocks     = quantity × price
commission = stocks × commission% / 100
total      = stocks + commission
```

Result:

```
gross = Sell.total − Buy.total             (rounded to 2 decimal places, AwayFromZero)
tax   = 19% × gross, only when gross > 0   (rounded to 2 decimal places)
net   = gross − tax
```

> Tax is calculated separately for each trade. The calculation does not account for the annual PIT-38 tax settlement, i.e. rounding to whole złoty or offsetting losses.

> For foreign currencies, the result and the tax are only an estimate in that currency. For PIT-38, income and costs are converted to PLN at the NBP average exchange rate from the last business day before each trade, so the tax due may differ significantly, and with exchange rate changes a profit in the foreign currency may even turn out to be a loss in PLN.

## Exchange rates

The app fetches the latest published average EUR and USD exchange rates from the [NBP API](https://api.nbp.pl/) (table A) at startup and then in the background once a day at 12:30, and keeps them in memory. The time can be changed in `appsettings.json` (`ExchangeRates:DailyRefreshTime`) and refers to the server's local time. The rates are shown on the home page above the forms together with their publication date, e.g. „4,0835 zł (z dnia 26.11.2026)” ("PLN 4.0835 (as of 26.11.2026)"), and are for information only: they do not affect the calculations or the **Waluta** (Currency) field.

NBP does not publish rates on weekends and public holidays, and on business days it publishes them around noon. Until then the panel shows the rate from the last publication day, e.g. on Monday morning the rate from Friday. The 12:30 fetch replaces it with the current day's rate.

If fetching fails, the last known rate is kept. The panel shows „brak kursu” (no rate) only if no fetch has succeeded since startup, e.g. because there is no network connection. The error is then written to `Logs\Error`, and the calculator keeps working in all currencies.

A failed fetch is not retried on the same day. If NBP has not yet published the table by 12:30, the panel shows the rate from the previous publication day until the next day or until the app or service is restarted. In that case you can set a later fetch time.

Open pages react to exchange rate changes without reloading and show the new values. The selected currencies and the calculated result stay unchanged.

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Access to `api.nbp.pl` if exchange rates should be shown on the page. Calculations work without it.
- Windows, if the app is to run as a service.

## Running

```bash
dotnet run --project src/StockCalculator.Web
```

## Tests

```bash
dotnet test
```

The tests use xUnit and FluentAssertions and cover the domain logic: calculations, validation, the capital gains tax, and fetching and storing exchange rates.

## Windows service

Run the scripts in the `install` folder from a command prompt opened as administrator.

```bash
install\install-service.cmd [install_directory]
```

The install script does the following, in order:
1. Publishes the app in the Release configuration to `%ProgramFiles%\StockCalculator` or to the given directory.
2. Creates a self-signed `CN=StockCalculator` certificate in the `LocalMachine\My` store, or uses an existing one, and adds it to the trusted certificates in `LocalMachine\Root`.
3. Registers the **StockCalculator** service with delayed automatic start and restart on failure.

After installation the app is available at **https://localhost:5001**.

```bash
install\uninstall-service.cmd
```

The uninstall script removes only the service. The app files, logs and certificate remain on disk.

## Logs

Logs are written to the `Logs` folder in the program directory. Files roll daily, 31 files are kept, and a single file is at most 10 MB.

| Folder | Contents |
|---|---|
| `Logs\Information` | Only a record that a calculation was performed, without inputs or results. |
| `Logs\Warning` | Form validation rejections and framework warnings. |
| `Logs\Error` | Calculation errors, NBP exchange rate fetch errors, unhandled exceptions and startup failures. |

All other logs go to the console only. The configuration is in the `Serilog` section of `appsettings.json`.

## Structure

```
src/StockCalculator.Core         domain: models, validation, calculator, capital gains tax, NBP exchange rates
src/StockCalculator.Web          Blazor app: page, forms, result summary, exchange rates panel
tests/StockCalculator.Core.Tests unit tests
install/                         Windows service install and uninstall scripts
```
