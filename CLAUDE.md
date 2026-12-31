# StockCalculator — wymagania i decyzje

## Cel
Aplikacja webowa .NET 10 (Blazor Web App, Interactive Server) — kalkulator zysku/straty z transakcji akcjami.

## Wymagania funkcjonalne
- Dwa formularze: **Kupno** i **Sprzedaż**, każdy z polami:
  - Ilość akcji — liczba rzeczywista dodatnia (> 0) (`decimal`, limit techniczny 1e12)
  - Cena za akcję — liczba rzeczywista dodatnia (> 0) (`decimal`, limit techniczny 1e12)
  - Prowizja % — liczba rzeczywista nieujemna, maksimum 100, domyślnie 0 (także po „Wyczyść”); pole wyczyszczone ręcznie zgłasza błąd „Podaj prowizję.”
- Przeliczenie dla każdego formularza:
  - `stocks = ilość * cena`
  - `commission = stocks * prowizja / 100`
  - `total = stocks + commission` (dla obu formularzy, zgodnie ze specyfikacją)
- Ilość akcji przy Sprzedaży ≤ ilość przy Kupnie (`TradeInputValidator.ValidateSellQuantity`; w UI komunikat pod polem „Ilość akcji” Sprzedaży, sprawdzany na bieżąco po zmianie którejkolwiek ilości).
- Wynik brutto = `Sprzedaż.total - Kupno.total`, zaokrąglony do 2 miejsc (`MidpointRounding.AwayFromZero`).
- Podatek Belki (`CapitalGainsTax`): 19% wyniku brutto, tylko gdy brutto > 0 (strata/0 → podatek 0), zaokrąglony do 2 miejsc. Wynik netto = brutto − podatek. Kwoty są w wybranej walucie.
  - Uproszczenie: liczony per transakcja; nie uwzględnia rozliczenia rocznego PIT-38 (zaokrąglanie do pełnych zł, kompensata strat).
- Kwoty w wynikach (podsumowanie formularzy i wynik końcowy) są pokazywane z oznaczeniem wybranej waluty: „zł” dla PLN, a dla pozostałych jej kod, np. „EUR” (`NumberFormatter.Money`, formatowanie wg wybranego języka).
- Prezentacja pod formularzami — nagłówek z wartością netto + pola: wynik brutto, podatek Belki, wynik netto:
  - zysk → zielony (`alert-success`): „Zysk {|netto|}”
  - strata → czerwony (`alert-danger`): „Strata {|netto|}”
  - 0 → żółty (`alert-warning`): sama wartość
- Zmiana dowolnego pola czyści poprzedni wynik (brak nieaktualnych danych).
- Kursy walut: ostatnie opublikowane średnie kursy **USD** i **EUR** wg NBP (jeśli nie ma kursu z bieżącego dnia, to z ostatniego dnia publikacji), pobierane podczas uruchamiania aplikacji i raz dziennie o 12:30 przez background worker, trzymane w pamięci w `Dictionary<string, decimal>` (klucz: symbol waluty, wartość: kurs) razem z `Dictionary<string, DateOnly>` dat publikacji (`ExchangeRatesSnapshot`). Pokazywane na stronie głównej nad formularzami (`ExchangeRatesPanel`) z datą publikacji: „4,0835 zł (z dnia 26.11.2026)”.
- Pole wyboru **Waluta** w obu formularzach, w jednej linii z polem „Cena za akcję”: PLN, EUR, USD, domyślnie PLN. Pole jest zawsze aktywne, także gdy brakuje kursu lub jego pobranie się nie powiodło, bo obliczenia nie korzystają z kursów. Spoza tej listy waluta jest odrzucana (`TradeInputValidator.ValidateCurrency`).
- Waluta przy Kupnie i Sprzedaży musi być identyczna (`TradeInputValidator.ValidateSellCurrency`; w UI komunikat pod polem „Waluta” Sprzedaży, sprawdzany dopiero po kliknięciu „Przelicz” i znikający po zmianie którejkolwiek waluty; `StockTradeCalculator` odrzuca różne waluty także niezależnie od UI). Przy różnych walutach „Przelicz” nie liczy wyniku, a odrzucenie trafia do `Logs\Warning`.
- Obliczenia w wybranej walucie: wartość akcji, prowizja, wynik brutto, podatek i wynik netto są liczone i pokazywane w walucie z formularza, bez przeliczania na PLN (`TradeInput.Currency`, `TradeCalculation.Currency`, `ProfitLossResult.Currency`). Kursy NBP mają charakter wyłącznie informacyjny: są pokazywane w panelu, a nie wpływają na obliczenia ani na pole Waluta. Zmiana waluty czyści wynik jak zmiana każdego pola.
  - Uproszczenie: podatek Belki to 19% wyniku w wybranej walucie. Do PIT-38 przychód i koszty przelicza się na PLN po kursie średnim NBP z ostatniego dnia roboczego przed dniem każdej transakcji, więc dla walut obcych wynik i podatek są tylko szacunkiem.

## Pobieranie kursów walut (API NBP)
- Dokumentacja: https://api.nbp.pl/. API publiczne, bez klucza.
- Endpoint (tabela A, ostatni opublikowany kurs średni): `GET https://api.nbp.pl/api/exchangerates/rates/a/{usd|eur}/?format=json`. Zwraca kurs z bieżącego dnia, jeśli jest już opublikowany, a w przeciwnym razie z ostatniego dnia publikacji (`effectiveDate`).
- Odpowiedź 200: `{"table":"A","currency":"dolar amerykański","code":"USD","rates":[{"no":"213/A/NBP/2026","effectiveDate":"2026-11-02","mid":3.9389}]}`. Kurs średni to `rates[0].mid` (PLN za 1 jednostkę waluty, 4 miejsca po przecinku).
- 404 (`Brak danych`) dla tego endpointu nie powinno wystąpić. Gdyby wystąpiło, provider zwraca `null`, a magazyn zachowuje ostatni znany kurs.
- Implementacja: `IExchangeRateProvider` / `NbpExchangeRateProvider` w `Core/ExchangeRates`, typowany `HttpClient` rejestrowany w `Program.cs`, timeout 10 s.
- Inne błędy (status inny niż 404, sieć, timeout, nieprawidłowa treść) są logowane jako Error (`Logs\Error`) i zgłaszane jako `ExchangeRateUnavailableException`. Anulowanie przez wywołującego przechodzi dalej jako `OperationCanceledException`.
- Harmonogram: `ExchangeRateRefreshService` (`BackgroundService` w `Web/ExchangeRates`) wywołuje `ExchangeRateStore.LoadLatestRatesAsync` przed uruchomieniem Kestrela, a potem raz dziennie o `ExchangeRates:DailyRefreshTime` z `appsettings.json` (domyślnie `12:30:00`, czas lokalny serwera). Pobieranie przy starcie daje od razu ostatni opublikowany kurs, a pobranie o 12:30 zastępuje go kursem z bieżącego dnia. Start po 12:30 zastępuje pobranie z tego dnia.
- Worker sprawdza harmonogram co 30 s (`DailyRefreshSchedule`), więc pobranie następuje do 30 s po ustawionej godzinie, a po uśpieniu komputera nadrabia je po wybudzeniu. Nieudane lub puste pobranie nie jest ponawiane tego samego dnia.
- Godzina 12:30 daje zapas na publikację tabeli około południa. Jeśli NBP opublikuje tabelę później, pobranie zwraca kurs z poprzedniego dnia publikacji i panel pokazuje go do następnego dnia albo restartu. Godzinę można zmienić w konfiguracji.
- Kursy nie wygasają: zostają w pamięci do następnego udanego pobrania. Błąd pobierania (lub odpowiedź 404) zachowuje ostatni znany kurs danej waluty. Panel pokazuje „brak kursu” tylko wtedy, gdy od uruchomienia żadne pobranie się nie powiodło.
- `ExchangeRateStore` (singleton) przechowuje niezmienny `ExchangeRatesSnapshot` (kursy i daty publikacji podmieniane razem) i udostępnia `Rates`, `RatesBySymbol` oraz zdarzenie `RatesChanged`. `Home.razor` subskrybuje zdarzenie i przekazuje dane do `ExchangeRatesPanel`; otwieranie strony nie wysyła zapytań do API.
- `RatesChanged` jest zgłaszane tylko przy faktycznej zmianie kursów lub ich dat publikacji. Wtedy na otwartych stronach odświeża się tylko panel. Wybrane waluty i obliczony wynik zostają bez zmian.
- Klient HTTP jest pobierany z nowego scope przy każdym pobraniu, żeby `IHttpClientFactory` mógł rotować połączenia. Odpowiedź 404 jest logowana tylko na poziomie Debug.

## Wymagania niefunkcjonalne
- **Serilog** (konfiguracja w `appsettings.json` → `Serilog:WriteTo`), osobne foldery, rolling dzienny, 31 plików, 10 MB.
  - Ścieżki względne (`Logs\...`) rozwiązywane przy starcie względem katalogu programu (`AppContext.BaseDirectory`) przez `Logging/SerilogConfigurationExtensions.ResolveRelativeLogPathsAgainst`; ścieżki absolutne zostają bez zmian.
  - `Logs\Information\stockcalculator-YYYYMMDD.log` — wyłącznie informacja „Profit/loss calculation performed” (bez danych wejściowych/wyników); filtr `Serilog.Expressions` po poziomie Information i `SourceContext` = `StockTradeCalculator`.
  - `Logs\Error\stockcalculator-YYYYMMDD.log` — Error i Fatal: błędy obliczeń, wyjątki nieobsłużone/obwodu Blazor, crash startu.
  - `Logs\Warning\stockcalculator-YYYYMMDD.log` — wyłącznie Warning: odrzucenia walidacji formularzy, ostrzeżenia frameworka.
  - Pozostałe (requesty HTTP i inne Information) tylko na konsolę.
- **Bootstrap 5.3.3** (CDN jsDelivr + SRI) z przełącznikiem motywu jasny/ciemny (`data-bs-theme`, `wwwroot/js/theme.js`; jeden okrągły przycisk z ikoną księżyca/słońca, widoczność ikon steruje CSS; zapamiętanie w `localStorage`, domyślnie wg `prefers-color-scheme`).
- **Języki interfejsu**: polski (domyślny, niezależnie od `Accept-Language`) i angielski, wzorowane na WeatherChecker. Menu z flagami w nagłówku (`HeaderActions.razor`, `wwwroot/js/language.js`).
  - Teksty: `Localization/UiTexts.Polish.cs` i `UiTexts.English.cs` (właściwości `required`, więc brak tłumaczenia to błąd kompilacji); `UiLanguage` łączy teksty, kulturę (`pl-PL`/`en-GB`) i `NumberFormatter`. Nowych tekstów nie wpisywać na stałe w komponentach.
  - Zmiana języka działa bez przeładowania strony i zachowuje dane formularzy, wynik i komunikaty walidacji: `LanguageSelector` (scoped) kaskaduje `UiLanguage` do wszystkich komponentów (`[CascadingParameter]`).
  - Wybór jest zapisywany na rok w cookie `StockCalculator.Culture`, odczytywanym przez `UseRequestLocalization`.
  - Walidacja w Core zwraca `TradeField` + `TradeRule` bez tekstów. `EditContext` przechowuje neutralne klucze (`ValidationMessageKeys`), tłumaczone przy wyświetlaniu przez `TradeFieldErrors.razor`; do logów trafiają klucze, nie tłumaczenia.
- **Usługa Windows** `StockCalculator` (`UseWindowsService`, content root = katalog programu): `install\windows\install-service.cmd [katalog]` (jako administrator) — publikuje Release do `%ProgramFiles%\StockCalculator` (lub podanego katalogu), tworzy/używa certyfikatu self-signed `CN=StockCalculator` w `LocalMachine\My` (+ zaufanie w `LocalMachine\Root`), rejestruje usługę (start opóźniony automatyczny, restart po awarii) z Kestrel na `https://localhost:5001` przez argumenty `--Kestrel:Endpoints:Https:*`. Opis: „Prosty kalkulator do obliczania zysków lub strat z akcji.”. `install\windows\uninstall-service.cmd` usuwa usługę (pliki, logi, certyfikat zostają).
- **Azure App Service F1 (Linux, `DOTNETCORE:10.0`)**: skrypty PowerShell wzorowane na projekcie WeatherChecker — `install\azure\New-StockCalculatorAzure.ps1` (grupa zasobów, plan, web app, konfiguracja, pierwsze wdrożenie; domyślnie `stockcalculator-202612102048`, `rg-stockcalculator`, `plan-stockcalculator`, `swedencentral`), `install\azure\Update-StockCalculatorAzure.ps1` (wdrożenie bieżącego kodu), wspólny moduł `install\azure\StockCalculatorAzure.psm1` (logowanie `az login` z MFA, `dotnet publish`, paczka zip przez `tar.exe`, `az webapp deploy`, test strony głównej).
  - Konfiguracja aplikacji: HTTPS Only, ARR affinity, Web sockets, `ASPNETCORE_ENVIRONMENT=Azure`, `TZ=Europe/Warsaw`.
  - Środowisko `Azure` ładuje `appsettings.Azure.json`, który nadpisuje ścieżki logów na absolutne `/home/LogFiles/StockCalculator/...` (katalog aplikacji może być tylko do odczytu). Osobne środowisko zamiast `Production`, bo usługa Windows działa jako `Production` i musi zachować logi w katalogu programu.
  - F1 nie ma Always On — po bezczynności aplikacja jest wyładowywana, a pobieranie kursów przy starcie daje aktualny kurs. Limit F1: 5 jednoczesnych WebSocketów.

## Struktura
- `src/StockCalculator.Core` — domena: modele (`TradeInput`, `TradeCalculation`, `ProfitLossResult`), walidacja (`TradeInputValidator`, `TradeLimits`), `StockTradeCalculator` (logowanie przez `ILogger`), `CapitalGainsTax` (podatek Belki), `ExchangeRates/` (kursy walut NBP, `ExchangeRateStore`, `ExchangeRatesSnapshot`, `DailyRefreshSchedule`).
- `src/StockCalculator.Web` — Blazor: `Pages/Home.razor` (strona), `Calculator/TradeForm.razor`, `Calculator/ProfitLossSummary.razor`, `Calculator/ExchangeRatesPanel.razor`, `ExchangeRates/ExchangeRateRefreshService`, `Localization/` (języki), `Forms/TradeFormModel` (+ `TradeFieldRuleAttribute` delegujący do walidatora Core — jedno źródło reguł).
- `tests/StockCalculator.Core.Tests`, `tests/StockCalculator.Web.Tests` (języki, strona główna przez `WebApplicationFactory`) — xUnit + FluentAssertions.

## Konwencje (z instrukcji projektu)
Kod nowoczesny, produkcyjny, modułowy; samodokumentujące się nazwy zamiast komentarzy; obsługa błędów i edge case'ów; podejście deklaratywne; przy zmianach pokazywać tylko zmienione fragmenty.
