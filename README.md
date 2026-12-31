# StockCalculator

A simple calculator for working out the profit or loss on stock trades. It is a **.NET 10** web application (Blazor Web App, Interactive Server) built with **Bootstrap 5.3.3** and **Serilog** logging.

**Version on Azure:** https://stockcalculator-202612102048.azurewebsites.net (see [Azure App Service (Free F1)](#azure-app-service-free-f1)).

The user interface is available in Polish (default) and English. UI labels are quoted below as they appear in the Polish version, with their English meaning in parentheses.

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
- Language menu (flag button): Polish or English. Switching does not reload the page, so the entered values and the result stay in place. The choice is remembered in the `StockCalculator.Culture` cookie.
- Theme button (moon or sun): switches between light and dark. The choice is remembered, and the system theme is used by default.
- Numbers and dates are formatted for the selected language (`pl-PL` or `en-GB`).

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

Run the scripts in the `install\windows` folder from a command prompt opened as administrator.

```bash
install\windows\install-service.cmd [install_directory]
```

The install script does the following, in order:
1. Publishes the app in the Release configuration to `%ProgramFiles%\StockCalculator` or to the given directory.
2. Creates a self-signed `CN=StockCalculator` certificate in the `LocalMachine\My` store, or uses an existing one, and adds it to the trusted certificates in `LocalMachine\Root`.
3. Registers the **StockCalculator** service with delayed automatic start and restart on failure.

After installation the app is available at **https://localhost:5001**.

```bash
install\windows\uninstall-service.cmd
```

The uninstall script removes only the service. The app files, logs and certificate remain on disk.

## Azure App Service (Free F1)

The app can run on the free **F1** plan of Azure App Service (Linux, .NET 10). An Azure account is required. The `install\azure` folder contains PowerShell scripts that create the Azure resources and deploy the app. Run them from the repository root in Windows PowerShell 5.1 or PowerShell 7.

### Limitations of the F1 plan

- **No Always On**: the app is unloaded after about 20 minutes without traffic. The first request after that is slower (cold start), because the app starts again and fetches the exchange rates. Fetching at startup means the panel always shows the latest published rate, so the daily 12:30 fetch is not needed.
- **5 concurrent WebSocket connections**: every open browser tab uses one (Blazor Server). Enough for personal use, not for many users at once.
- **60 CPU minutes per day**, 1 GB of memory, 1 GB of storage.
- Only the `*.azurewebsites.net` address with its default HTTPS certificate. A custom domain requires a paid plan.

### Prerequisites

- [Azure CLI](https://learn.microsoft.com/cli/azure/install-azure-cli-windows): `winget install --id Microsoft.AzureCLI`
- .NET 10 SDK
- `tar.exe`, which ships with Windows 10 1803 and later. The scripts use it to build the ZIP package because PowerShell's `Compress-Archive` writes `\` in paths, which Azure (Kudu) rejects.

### Signing in

You do not need to run `az login` yourself. Both scripts check first whether the Azure CLI already holds a valid sign-in. If there is none, or if it has expired, or if Azure requires MFA again, the script runs `az login` and opens a browser window where you complete the sign-in. It reuses the tenant you signed in to last. To pick a tenant explicitly, pass `-TenantId <tenant-id>` to either script.

If script execution is blocked, allow it for the current session only:

```powershell
Set-ExecutionPolicy -Scope Process -ExecutionPolicy Bypass
```

### First deployment (creating the application)

```powershell
.\install\azure\New-StockCalculatorAzure.ps1
```

The script creates the resource group, the App Service plan and the web app, configures the app, then builds the application and deploys it. It is safe to run again: resources that already exist are reused. The app name becomes part of the `<app-name>.azurewebsites.net` address, so with the default name the app is available at **https://stockcalculator-202612102048.azurewebsites.net**. The name must be globally unique and use only lowercase letters, digits and hyphens (2–60 characters).

| Parameter | Default | Description |
|---|---|---|
| `-AppName` | `stockcalculator-202612102048` | Web app name |
| `-ResourceGroup` | `rg-stockcalculator` | Resource group |
| `-Location` | `swedencentral` | Azure region. Some regions do not accept new free (F1) plans; if that happens, try another one. |
| `-PlanName` | `plan-stockcalculator` | App Service plan |
| `-Sku` | `F1` | Plan pricing tier (`F1` is free) |
| `-TenantId` | last used tenant | Microsoft Entra tenant to sign in to |

The script configures the web app as follows:

| Setting | Value | Why |
|---|---|---|
| HTTPS Only | On | |
| ARR affinity | On | Keeps a browser connected to the same instance. |
| Web sockets | On | Blazor Server uses SignalR over WebSockets. |
| App setting `ASPNETCORE_ENVIRONMENT` | `Azure` | Loads `appsettings.Azure.json`, which writes logs to `/home/LogFiles/StockCalculator`. |
| App setting `TZ` | `Europe/Warsaw` | The daily fetch time refers to the server's local time, which is UTC by default. |

The `Azure` environment is separate from `Production`, so the Windows service keeps writing logs to the program directory.

### Updating the application

After changing the code, deploy the current working tree to the existing app:

```powershell
.\install\azure\Update-StockCalculatorAzure.ps1
```

For an app with a different name, resource group or tenant, pass `-AppName`, `-ResourceGroup` or `-TenantId`. After signing in, the script runs `dotnet publish` in Release mode and packs the output with `tar.exe`. If the app is stopped, the script starts it. Then it deploys the package with `az webapp deploy` and checks that the home page responds. On the free F1 tier, the first request after a deployment can take a minute. After a deployment, refresh the page with Ctrl+F5 so the browser does not serve cached JS and CSS.

Logs can be viewed in the portal under Advanced Tools (Kudu), in `/home/LogFiles/StockCalculator`.

## Logs

Logs are written to the `Logs` folder in the program directory. Files roll daily, 31 files are kept, and a single file is at most 10 MB.

| Folder | Contents |
|---|---|
| `Logs\Information` | Only a record that a calculation was performed, without inputs or results. |
| `Logs\Warning` | Form validation rejections and framework warnings. |
| `Logs\Error` | Calculation errors, NBP exchange rate fetch errors, unhandled exceptions and startup failures. |

All other logs go to the console only. The configuration is in the `Serilog` section of `appsettings.json`. On Azure, `appsettings.Azure.json` moves the log folders to `/home/LogFiles/StockCalculator`.

## Structure

```
src/StockCalculator.Core         domain: models, validation, calculator, capital gains tax, NBP exchange rates
src/StockCalculator.Web          Blazor app: page, forms, result summary, exchange rates panel
tests/StockCalculator.Core.Tests domain unit tests
tests/StockCalculator.Web.Tests  language and home page tests
install/windows/                 Windows service install and uninstall scripts
install/azure/                   Azure App Service deployment scripts
```
