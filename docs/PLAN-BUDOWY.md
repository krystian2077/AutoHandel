# AutoHandel – plan budowy w Claude Code

Plan krok po kroku. Każdy krok ma: cel, gotowy prompt do wklejenia w Claude Code, kryteria ukończenia
i pytania, które mogą paść na labie. Specyfikacja: `docs/AutoHandel-dokumentacja.pdf`
(numery rozdziałów w nawiasach). Zasady pracy Claude Code: `CLAUDE.md`.

---

## 0. Zanim zaczniesz

### Instalacje (Windows)
- [ ] .NET 10 SDK: `winget install Microsoft.DotNet.SDK.10` → `dotnet --version` pokazuje 10.x
- [ ] `dotnet workload install maui` (konsola jako administrator) → `dotnet workload list` pokazuje `maui`
- [ ] `dotnet tool install -g dotnet-ef` → `dotnet ef --version` pokazuje 10.x
- [x] SQL Server 2025 Enterprise Developer (zainstalowany 10.12.2026): instancja domyślna `MSSQLSERVER`, serwer `localhost`,
      uwierzytelnianie Windows. Edycja Developer jest darmowa do nauki i testów (nie do produkcji).
- [ ] `sqlcmd`: `winget install Microsoft.Sqlcmd` → `sqlcmd -S localhost -E -C -Q "SELECT @@VERSION"` pokazuje SQL Server 2025
- [ ] Git, konto GitHub, Rider, DataGrip
- [ ] Claude Code zainstalowany **lokalnie na Windowsie** (MAUI Windows buduje się tylko na Windowsie)
- [ ] Zmienna środowiskowa użytkownika `AUTOHANDEL_DB` (potem zamknij i otwórz terminal):
      `setx AUTOHANDEL_DB "Server=localhost;Database=AutoHandel;Trusted_Connection=True;TrustServerCertificate=True"`
- [ ] Druga zmienna do testów integracyjnych (osobna baza, kasowana przez testy):
      `setx AUTOHANDEL_TEST_DB "Server=localhost;Database=AutoHandel_Test;Trusted_Connection=True;TrustServerCertificate=True"`

### Jak pracować z Claude Code
1. Uruchamiaj `claude` w folderze repozytorium (`PDAB\AutoHandel`). `CLAUDE.md` wczyta się sam.
2. **Jeden krok = jedna rozmowa.** Po skończonym kroku wpisz `/clear` i zacznij następny.
3. Przy większych krokach włącz **tryb planowania** (Shift+Tab), przeczytaj plan, dopiero potem zatwierdź.
4. Czytaj każdy diff przed akceptacją. Jeśli czegoś nie rozumiesz, zapytaj od razu (`/wyjasnij`).
5. Po kroku: `dotnet build`, `dotnet test`, uruchom aplikację, sprawdź kryteria, zrób commit.
6. Komendy pakietu leżą w `docs/claude-commands/`. W kroku 0.1 Claude Code kopiuje je do `.claude/commands/`
   (albo skopiuj je sam). Potem działają: `/krok <numer>` wykonuje krok z planu, `/wyjasnij <plik lub temat>` tłumaczy kod
   pod pytania na labie, `/przeglad` sprawdza zmiany pod kątem architektury i DoD.

### Kolejność a laby
| Bramka | Kroki | Co pokazujesz | Punkty |
|---|---|---|---|
| lab1 (sob. 12.12, 18:00) | 0.1–0.4, 0.7 (+0.9 jeśli zdążysz) | baza 33 tabel (9 bez FK, 24 z FK) z danymi demo, menu ze wszystkimi modułami | 5 + 3 |
| po lab1 | 0.5, 0.6, 0.8, 0.9 | fundamenty kodu, interceptory, testy architektury, README | – |
| lab2 | 1.1–1.4 | listy wszystkich tabel bez FK, kokpit w pierwszej wersji | 5 |
| lab3 | 1.5–1.7, 2.1–2.3 | dodawanie do tabel bez FK, listy tabel z FK z nazwami powiązań | 5 + 6 |
| lab4 | 2.4–4.6 | dodawanie z FK w oknach modalnych, min. 5 widoków biznesowych | 8 + 12 |
| lab5 | 5.1–5.7 | filtrowanie i sortowanie we wszystkich tabelach, dodatki | 4 + 12 |

Jeśli lab jest blisko, a krok się przeciąga: najpierw najprostsza działająca wersja według wykładu,
upiększanie później (plan awaryjny, rozdz. 27).

### Ścieżka na lab 1 (sobota 12.12, 18:00)
Na lab 1 liczy się baza (5 pkt) i menu/nawigacja (3 pkt). Robisz tylko to, w tej kolejności:
1. **Piątek wieczór:** instalacje z listy wyżej, `git init` w `PDAB\AutoHandel`, pusty prywatny repo na GitHubie.
2. **Krok 0.1** – solucja i 8 projektów (ok. 1 h).
3. **Krok 0.2** – baza z `db/001_schema.sql` (15 min, skrypt jest przetestowany).
4. **Krok 0.3** – słowniki + **lekkie** dane demo: wystarczy ok. 10 aut i 8 klientów, resztę dopiszesz po labie.
5. **Krok 0.4** – scaffold encji (pokazuje, że baza „żyje” w kodzie).
6. **Krok 0.7** – Shell z menu i pustymi stronami modułów. To jest druga część punktów.
7. Commit, tag `lab1`, push. Jeśli zostaje czas: krok 0.9 (README).

Kroki 0.5, 0.6 i 0.8 robisz po labie, przed listami z lab 2. Na labie pokaż: diagram bazy w DataGrip
(Ctrl+Alt+Shift+U), liczbę tabel i FK zapytaniem z kroku 0.2, uruchomioną aplikację z menu.
Przygotuj odpowiedzi na „Pytania na lab” z kroków 0.1–0.4 i 0.7 (pomoże `/wyjasnij`).

---

## FAZA 0 – Fundament (lab1)

### Krok 0.1 – Solucja i projekty
**Cel:** szkielet 4 projektów + 4 testowych z poprawnymi referencjami i wspólną konfiguracją.
```
Wykonaj krok 0.1 z docs/PLAN-BUDOWY.md. Utwórz AutoHandel.sln z projektami:
src/AutoHandel.Domain (classlib net10.0), src/AutoHandel.Application (classlib net10.0),
src/AutoHandel.Infrastructure (classlib net10.0), src/AutoHandel.Presentation (maui, tylko Windows:
net10.0-windows10.0.19041.0, usuń inne platformy), tests/AutoHandel.Domain.Tests,
tests/AutoHandel.Application.Tests, tests/AutoHandel.Infrastructure.Tests,
tests/AutoHandel.Architecture.Tests (xUnit). Referencje zgodnie z regułą zależności z CLAUDE.md.
Dodaj Directory.Build.props (Nullable, ImplicitUsings, TreatWarningsAsErrors, AnalysisLevel
latest-recommended, EnforceCodeStyleInBuild, LangVersion latest), Directory.Packages.props
(centralne wersje), .editorconfig (rozdz. 23 PDF), .gitignore dla .NET/Rider, global.json z SDK 10.
Usuń przykładowe klasy. Skopiuj docs/claude-commands/*.md do .claude/commands/. Na koniec dotnet build i wyjaśnij mi, po co każdy projekt i każda referencja.
```
**Gotowe, gdy:** `dotnet build` przechodzi bez ostrzeżeń; Domain nie ma żadnych referencji;
Presentation referencjonuje Application i Infrastructure (tylko do DI).
**Pytania na lab:** Po co 4 projekty zamiast jednego? Co to reguła zależności? Dlaczego Domain nie zna EF?

### Krok 0.2 – Baza danych
**Cel:** baza `AutoHandel` z 33 tabelami ze skryptu `db/001_schema.sql`.
```
Wykonaj krok 0.2. Przeczytaj db/001_schema.sql i porównaj z rozdziałem 20 PDF. Uruchom skrypt na
bazie z AUTOHANDEL_DB przez sqlcmd (utwórz bazę AutoHandel, jeśli nie istnieje). Popraw błędy składni,
jeśli wystąpią, ale nie zmieniaj modelu bez pytania. Potem pokaż zapytaniem liczbę tabel, kluczy
obcych i indeksów oraz listę tabel bez FK i z FK.
```
**Gotowe, gdy:** 33 tabele (9 bez FK, 24 z FK, 46 kluczy obcych); skrypt da się uruchomić drugi raz bez błędów.
Skrypt był już sprawdzony na SQL Server 2025 (Developer i Express) oraz 2022, więc błędy oznaczają raczej problem z połączeniem lub uprawnieniami.
Nazwy są angielskie (docs/NAMING.md), PDF używa polskich.
**Pytania na lab:** Które tabele mają klucze obce i do czego? Co to miękkie usuwanie? Po co rowversion?

### Krok 0.3 – Słowniki i dane demo
`db/002_reference_data.sql` jest gotowy i sprawdzony (14 scenariuszy, 18 krajów, 20 kategorii kosztów,
12 źródeł, 32 marki, 63 modele, lokalizacje, oddział, admin, 18 ustawień). Wartości wyświetlane są po polsku.
```
Wykonaj krok 0.3. Uruchom db/002_reference_data.sql. Potem napisz db/003_demo_data.sql (idempotentny,
oznacz dane demo, np. Description zaczyna się od [DEMO]): ok. 25 aut ze wszystkich krajów, scenariuszy
Z1–Z9 i 8 statusów, z zakupami (kursy NBP z realnych dat), kosztami, zadaniami serwisowymi,
zdjęciami (ścieżki do plików przykładowych), historią cen, kilkoma sprzedażami S1–S5, rezerwacją,
komisem i ok. 15 klientami. Dane fikcyjne, ale z poprawnymi sumami kontrolnymi NIP i VIN.
Kwoty spójne z rozdziałami 5–8 (np. auto z Niemiec Z6: akcyza 3,1% lub 18,6%). Uruchom i pokaż
liczbę wierszy w każdej tabeli.
```
**Gotowe, gdy:** każda tabela rdzenia ma dane; dane demo są fikcyjne, ale realistyczne.

### Krok 0.4 – Scaffold
```
Wykonaj krok 0.4. Dodaj pakiety EF Core 10 (SqlServer, Design) do Infrastructure, utwórz
db/scaffold.ps1 z poleceniem z CLAUDE.md i uruchom go. Sprawdź, że encje są w
src/AutoHandel.Domain/Entities bez zależności od EF, a AutoHandelDbContext w
Infrastructure/Persistence. Utwórz AutoHandelDbContext.Partial.cs z OnModelCreatingPartial
(na razie globalne filtry IsActive). Wyjaśnij, czym różni się to od scaffoldu z wykładu.
```
**Gotowe, gdy:** build zielony; ponowne `./db/scaffold.ps1` nie psuje kodu ręcznego.
**Pytania na lab:** Co to database-first? Co robi `dotnet ef dbcontext scaffold`? Po co partial?

### Krok 0.5 – Fundamenty kodu
```
Wykonaj krok 0.5. W Domain/Common: Result, Result<T>, Error (rozdz. 13). W Application/Common:
ICommandHandler, IQueryHandler, IDispatcher (tworzy scope DI na każde wywołanie),
LoggingDecorator, ValidationDecorator (FluentValidation), AuthorizationDecorator (na razie przepuszcza), IClock,
ICurrentUser, ListCriteria, PagedResult (rozdz. 14). Testy jednostkowe dla Result
i dekoratora walidacji. Wyjaśnij przepływ wywołania polecenia od ViewModelu do bazy.
```

### Krok 0.6 – Infrastruktura bazowa
```
Wykonaj krok 0.6. W Infrastructure: rejestracja DbContext (fabryka/scoped), interceptory
TimestampInterceptor, SoftDeleteInterceptor, AuditInterceptor (rozdz. 15), IUnitOfWork, SystemClock, Serilog do
pliku %LocalAppData%\AutoHandel\logi, DependencyInjection.cs. Test integracyjny na bazie z AUTOHANDEL_TEST_DB (AutoHandel_Test na localhost, odtwarzana skryptami z db/):
usunięcie rekordu ustawia IsActive=0 i dodaje wpis w AuditLog.
```

### Krok 0.7 – Prezentacja: Shell, system projektowy, Helpers
```
Wykonaj krok 0.7. W Presentation: Resources/Styles/Colors.xaml i Styles.xaml z tokenami z rozdz. 21 (nazwy z docs/NAMING.md)
(tryb jasny i ciemny przez AppThemeBinding), AppShell z FlyoutItem w grupach Pulpit, Handel,
Serwis, Analizy, Kartoteki, Ustawienia i pustymi stronami dla wszystkich modułów z rozdz. 22,
Helpers/RelayCommand i AsyncRelayCommand (własne, z CanExecute i obsługą wyjątków),
ViewModels/Base/ViewModelBase (INotifyPropertyChanged, SetProperty, IsBusy), INavigationService,
IDialogService, Resources/Strings/AppResources.resx (polskie teksty UI), globalna obsługa błędów, MauiProgram jako Composition Root. Uruchom aplikację.
Wyjaśnij, jak działa Binding i Command na przykładzie.
```
**Gotowe, gdy:** aplikacja startuje, menu pokazuje wszystkie moduły, przełącznik motywu działa.
**Pytania na lab:** Jak działa INotifyPropertyChanged? Co to ICommand i CanExecute? Gdzie jest DI?

### Krok 0.8 – Testy architektury i CI
```
Wykonaj krok 0.8. Testy ArchUnitNET z rozdz. 24: Domain nie zależy od innych warstw ani EF Core,
Application nie zależy od Infrastructure i Presentation, handlery mają sufiks Handler, ViewModele
sufiks ViewModel. Dodaj .github/workflows/ci.yml z rozdz. 25 (windows-latest, format, build, test).
```

### Krok 0.9 – Repozytorium i bramka lab1
```
Wykonaj krok 0.9. README.md po angielsku (opis, zrzut ekranu, uruchomienie w 5 krokach, architektura w skrócie),
CHANGELOG.md (0.1.0), docs/adr/ z ADR 001–015 z rozdz. 19 po angielsku (krótko, format Nygarda), plus ADR-016: English identifiers.
Sprawdź listę „Gotowe” wszystkich kroków 0.x i wypisz, co pokazać na lab1.
```
**Bramka lab1:** baza 33 tabel z danymi, menu. Tag `lab1`, wersja 0.1.0.

---

## FAZA 1 – Kartoteki (lab2, lab3)

### Krok 1.1 – Pierwsza lista ręcznie, według wykładu
```
Wykonaj krok 1.1. Zrób listę marek dokładnie wzorem z wykładu (CollectionViewModel = KolekcjaViewModel z abstrakcyjnym
GetItemsAsync, BrandsViewModel, BrandsPage z CollectionView), ale dane przez zapytanie z warstwy
Application (GetBrandListQuery + handler + IListQuery). Potem to samo dla Country.
Wyjaśnij mi każdą linię, porównując z kodem z wykładu.
```

### Krok 1.2 – Uniwersalny silnik list
```
Wykonaj krok 1.2. Wyciągnij wspólną część z 1.1 do CollectionViewModel<T>: ładowanie, IsLoading,
pusty stan, błąd, odświeżanie, stronicowanie (ListCriteria, PagedResult). Dodaj TableDescriptor
(kolumny, nagłówki, formaty) i ogólny widok listy budowany z opisu. Przepnij Brand i Country na silnik.
Testy ViewModelu z NSubstitute. Wyjaśnij generyki i Template Method.
```

### Krok 1.3 – Listy wszystkich słowników
```
Wykonaj krok 1.3. Listy na silniku dla wszystkich 9 tabel bez FK: Brand, Country, Branch, Customer,
PurchaseSource, ServiceProvider, CostCategory, TaxScenario, CompanySetting.
Pięć stanów ekranu z rozdz. 21.
```

### Krok 1.4 – Kokpit w pierwszej wersji
```
Wykonaj krok 1.4. DashboardPage z kartami KPI (auta na stanie, kapitał zamrożony, zysk w miesiącu,
auta >90 dni) z zapytań agregujących w Application. Komponent KpiCard w Controls.
```
**Bramka lab2:** listy wszystkich tabel bez FK. Tag `lab2`.

### Krok 1.5 – Formularz ręcznie, potem silnik formularzy
```
Wykonaj krok 1.5. Dodawanie marki wzorem wykładu (ItemViewModel = ObiektViewModel, SaveCommand), ale zapis przez
AddBrandCommand + walidator FluentValidation + handler. Walidacja w ViewModelu przez
INotifyDataErrorInfo, błędy pod polami, Zapisz nieaktywny przy błędach. Potem wyciągnij
ItemViewModel<T> i formularz budowany z TableDescriptor (pola wymagane, formaty).
```

### Krok 1.6 – Obiekty wartości do formularzy
```
Wykonaj krok 1.6. W Domain/ValueObjects: Nip (suma kontrolna, wagi 6,5,7,2,3,4,5,6,7), Pesel,
VatEuNumber, Vin (17 znaków, bez I/O/Q, cyfra kontrolna tylko jako ostrzeżenie), Money,
ExchangeRate, EngineCapacity. Pełne testy [Theory]. Użyj ich w walidatorach Customer.
```

### Krok 1.7 – Dodawanie do wszystkich tabel bez FK
```
Wykonaj krok 1.7. Formularze dodawania i edycji dla wszystkich tabel z 1.3 na silniku formularzy.
Edycja z kontrolą współbieżności tam, gdzie jest kolumna RowVersion.
```

---

## FAZA 2 – Pojazd i zakup (lab3, lab4)

### Krok 2.1 – Listy z FK i ForView
```
Wykonaj krok 2.1. Listy tabel z FK z klasami XxxListItem (wykład: XxxForView) i projekcją LINQ po nawigacjach (rozdz. 14):
Location (z oddziałem), VehicleModel (z marką), Vehicle (marka, model, lokalizacja, status, dni na placu,
koszt dotychczasowy), Purchase, VehicleCost, ServiceTask, SalesDocument, VehiclePhoto, PriceHistory. AsNoTracking,
jedno zapytanie na listę (test liczący zapytania). StatusBadge w Controls.
```
**Bramka lab3:** dodawanie bez FK (1.5–1.7) + listy z FK (2.1). Tag `lab3`.

### Krok 2.2 – Maszyna stanów i zachowanie pojazdu
```
Wykonaj krok 2.2. VehicleStateMachine z przejściami z CLAUDE.md, Vehicle.Behavior.cs
(ChangeStatus zwraca Result, ChangeListPrice zapisuje PriceHistory). Testy wszystkich dozwolonych
i kilku niedozwolonych przejść.
```

### Krok 2.3 – Karta pojazdu
```
Wykonaj krok 2.3. VehicleDetailPage: nawigacja z listy z parametrem VehicleId, galeria, dane,
zakładki koszty / serwis / historia ceny / oś czasu statusów, przyciski zmiany statusu.
```

### Krok 2.4 – Okna modalne wyboru
```
Wykonaj krok 2.4. IDialogService z oknami modalnymi SelectVehicleModal i SelectCustomerModal
(wyszukiwanie, PushModalAsync, zwracanie wyniku przez TaskCompletionSource), przycisk
„Nowy klient” w modalu. Pickery dla słowników.
```

### Krok 2.5 – Silnik podatkowy zakupu
```
Wykonaj krok 2.5. Domain/Taxes: IPurchaseScenario i klasy Z1–Z9 (rozdz. 7), ExciseRateTable
z datami obowiązywania (3,1% do 2000 cm³, 18,6% powyżej, hybrydy i BEV według aktualnych przepisów
– zostaw TODO z pytaniem, jeśli nie masz pewności), ImportCostCalculator (cło od CIF, akcyza,
VAT importowy). Testy z przykładami liczbowymi dla każdego scenariusza.
```

### Krok 2.6 – Kurs NBP i dekoder VIN
```
Wykonaj krok 2.6. Porty IExchangeRateProvider i IVinDecoder; adaptery NBP (tabela A, kurs z ostatniego dnia
roboczego przed datą) i NHTSA vPIC z typowanym HttpClient i polityką odporności; ręczny wpis przy
awarii. Testy adapterów na nagranych odpowiedziach JSON.
```

### Krok 2.7 – Kreator zakupu
```
Wykonaj krok 2.7. PurchaseVehicleCommand + handler (rozdz. 14) i PurchaseWizardPage z krokami: auto
(VIN → dekoder), sprzedający, źródło i kraj, scenariusz, cena i kurs, koszty importu, podsumowanie.
DocumentNumberGenerator ZK/YYYY/MM/NNN z UPDLOCK, HOLDLOCK. Zakup ustawia status Purchased.
```
**Gotowe, gdy:** zakup auta z Niemiec i z Japonii daje poprawne kwoty; pojawia się w kokpicie.

---

## FAZA 3 – Koszty (lab4)

### Krok 3.1 – Koszty i zadania serwisowe
```
Wykonaj krok 3.1. Dodawanie kosztów (z FK: pojazd, kategoria, usługodawca) i zadań serwisowych,
plan kontra wykonanie, budżet przygotowania z ostrzeżeniem po przekroczeniu.
```

### Krok 3.2 – Kalkulator zysku na karcie auta
```
Wykonaj krok 3.2. ProfitCalculator w domenie (rozdz. 5, przykład Audi z zyskiem 7 160 zł jako test),
uwzględnia VAT-marżę i koszty bez prawa do odliczenia. Na karcie auta kalkulacja na żywo.
```

### Krok 3.3 – Kalkulator importu (widok biznesowy 1)
```
Wykonaj krok 3.3. ImportCalculatorPage: kraj, cena w walucie, pojemność, napęd, transport →
cło, akcyza, VAT, koszt w PL, sugerowana cena, przewidywany zysk; „Zapisz jako okazję”.
```

---

## FAZA 4 – Sprzedaż i dokumenty (lab4)

### Krok 4.1 – Scenariusze sprzedaży S1–S5 i dokument sprzedaży
```
Wykonaj krok 4.1. ISaleScenario S1–S5 (VAT 23%, VAT-marża, WDT 0% z weryfikacją VAT-UE,
eksport, komis), IssueSalesDocumentCommand, numeracja FV/YYYY/MM/NNN, limit gotówki
15 000 zł B2B i ostrzeżenie AML od 10 000 EUR. Testy.
```

### Krok 4.2 – Komis i rozliczenie komisu (widok biznesowy 2)
### Krok 4.3 – PDF: oferta i faktura (QuestPDF)
### Krok 4.4 – XML faktury KSeF FA(3) (bez wysyłki)
### Krok 4.5 – Rentowność aut (widok biznesowy 3)
### Krok 4.6 – Raport miesięczny z VAT, ranking źródeł, terminy i alerty (widoki 4–6)
Prompt dla każdego z kroków 4.2–4.6:
```
Wykonaj krok <numer> z docs/PLAN-BUDOWY.md według rozdziałów 5–7 PDF. Najpierw pokaż plan
(warstwy, klasy, testy), poczekaj na akceptację, potem implementuj z testami.
```
**Bramka lab4:** dodawanie z FK w modalach (2.4, 2.7, 3.1) + min. 5 widoków biznesowych. Tag `lab4`.

---

## FAZA 5 – Kokpit, analityka, filtry, dodatki (lab5)

### Krok 5.1 – Filtrowanie i sortowanie w silniku list
```
Wykonaj krok 5.1. FilterBar: szukaj (z opóźnieniem 300 ms i anulowaniem), filtry z TableDescriptor,
sortowanie po kliknięciu w nagłówek z białej listy wyrażeń (Expression<Func<T,object>>),
licznik wyników, „Wyczyść”. Działa we wszystkich listach. Testy zapytań na bazie z AUTOHANDEL_TEST_DB.
```
### Krok 5.2 – Kokpit pełny (sprawy na dziś, wiek stanu 0–30/31–60/61–90/90+)
### Krok 5.3 – Wykresy (Syncfusion; LiveCharts2, jeśli brak klucza)
### Krok 5.4 – Eksport Excel (ClosedXML) z każdej listy
### Krok 5.5 – VIES i GUS po NIP w formularzu klienta
### Krok 5.6 – Zdjęcia aut (SkiaSharp: miniatury 320 px) i dopracowanie trybu ciemnego
### Krok 5.7 – Bramka lab5: testy ręczne przepływów A–E (rozdz. 24), README, CHANGELOG 0.5.0
**Bramka lab5:** tag `lab5`, wersja 0.5.0. Projekt na zaliczenie gotowy.

---

## FAZY 6–10 – Rozbudowa po labach

Każdą fazę zaczynaj w trybie planowania od promptu:
```
Zaczynamy fazę <N> (<nazwa>) z rozdziału 27 PDF. Rozpisz ją na kroki po 1–3 godziny pracy
w formacie kroków z docs/PLAN-BUDOWY.md (cel, prompt, kryteria ukończenia), dopisz je do planu
i poczekaj na akceptację. Tabele są już w bazie.
```
- **F6 Klient i obsługa:** rezerwacje z zaliczką, jazdy próbne, kalendarz, zapytania klientów z dopasowaniem aut, zamiana, reklamacje, powiadomienia e-mail (MailKit). Wersja 0.6.0.
- **F7 Finanse:** rozrachunki i płatności, kasa (KP/KW), koszty stałe z rozkładem na auta, cele sprzedażowe, zestawienie VAT, eksport dla księgowej. 0.7.0.
- **F8 Firma i bezpieczeństwo:** logowanie (PBKDF2 600 000 iteracji), role i uprawnienia na akcję, dziennik zmian w UI, RODO (eksport, anonimizacja), kopie zapasowe, etapy rejestracji. 0.8.0.
- **F9 Rynek i integracje:** biała lista, KSeF testowy (KSeF.Client), import z Excela, załączniki, strona www z ofertą. 0.9.0.
- **F10 Produkt 1.0:** tryb demo, instalator MSIX, wydajność, UX, README i zrzuty do portfolio. 1.0.0.

---

## Przydatne prompty

**Gdy coś nie działa:**
```
Build/test/aplikacja zwraca: <wklej błąd>. Znajdź przyczynę, zanim cokolwiek zmienisz.
Napraw minimalnie, nie wyłączaj testów ani ostrzeżeń.
```
**Przed labem:**
```
Przygotuj mnie do labu <N>: wypisz, co pokazuję, w jakiej kolejności, i 10 pytań, które może zadać
prowadzący o ten kod, z krótkimi odpowiedziami odwołującymi się do konkretnych plików.
```
**Przegląd architektury:**
```
/przeglad
```
