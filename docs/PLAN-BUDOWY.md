# AutoHandel – plan budowy (wersja 2)

Wersja 2 z 12.12.2026, po lab 1. Zastępuje plan z 10.12.2026. Źródła: analiza projektu po lab 1
([Claude Doc](https://claude.ai/artifact/WLDsGvmzvj6Z2CAJvcuAQQ)), `docs/DECISIONS.md`, ADR 001–024,
specyfikacja `docs/AutoHandel-dokumentacja.pdf` (wersja 1.1, rozdziały w nawiasach).

Każdy krok ma: cel, gotowy prompt do Claude Code, kryteria „Gotowe, gdy” i pytania na lab.
Kroki oznaczone **[R]** piszesz **sam, ręcznie**, a Claude Code tylko recenzuje i tłumaczy. To pierwszy
egzemplarz każdego rodzaju (lista, formularz, modal, raport): na nim prowadzący sprawdzi, czy rozumiesz kod.

---

## 0. Jak pracować

### Rytm jednego kroku
1. `git switch main && git pull`, potem `git switch -c feat/<krótka-nazwa>` (albo `fix/`, `docs/`, `test/`).
2. W Claude Code: `/krok <numer>` (albo wklej prompt z planu). Przy większych krokach tryb planowania (Shift+Tab).
3. Czytasz każdy diff przed akceptacją. Czego nie rozumiesz, pytasz od razu: `/wyjasnij <plik>`.
4. `dotnet build`, `dotnet test`, uruchomienie aplikacji, kryteria „Gotowe, gdy”.
5. **Zrozumienie:** zamykasz Claude Code i opowiadasz na głos każdy nowy plik w 60 sekund. Potem `/przepytaj <temat>`.
6. Commit (Conventional Commits po angielsku), push, PR do `main`, zielone CI, **squash merge** (ADR-023).
7. Po pokazaniu etapu na labie: tag `labN` na `main` i GitHub Release (krok 4.9).

### Zasady, które nie podlegają negocjacji
- Reguła zależności, `Result` zamiast wyjątków dla reguł biznesowych, `Money`, `IClock`, async + `CancellationToken`.
- Żadnych danych osobowych w logach ani w `AuditLog` (ADR-017). Żadnych sekretów w repo.
- Nie wyłączasz testów ani ostrzeżeń, żeby było zielono.
- Jeden krok = jedna gałąź = jeden PR. Mały PR czyta się w 10 minut, duży nie czyta się wcale.

### Polecenia Claude Code (`.claude/commands/`)
| Polecenie | Do czego |
|---|---|
| `/krok <numer>` | wykonuje krok z planu (krok [R]: tryb nauczyciela, nie pisze kodu za Ciebie) |
| `/wyjasnij <plik lub temat>` | tłumaczy kod pod pytania kontrolne |
| `/przeglad` | przegląd zmian pod kątem architektury i Definition of Done |
| `/przepytaj <temat lub lab>` | egzamin ustny: zadaje pytania po jednym, ocenia odpowiedzi (`docs/PYTANIA-KONTROLNE.md`) |

---

## 1. Mapa: laboratoria, wymagania, kroki

| Bramka | Wymagania (pkt) | Kroki | Co pokazujesz |
|---|---|---|---|
| lab1 ✔ (12.12) | 1 baza (5), 2 menu (3) | F0 | baza 33 tabel z danymi demo, menu, motyw – **zaliczone** |
| przed lab2 | – | P0.1–P0.4 | porządek repo, uczciwe README, menu pełne |
| lab2 | 3 listy bez FK (5) + 8 filtr/sort (4, w silniku od razu) | 1.1–1.6 | 9 list bez FK z filtrem, sortowaniem i stronicowaniem, kokpit KPI |
| lab3 | 4 dodawanie bez FK (5), 5 listy z FK (6) | 2.1–2.9 | 9 formularzy bez FK, listy **wszystkich 24** tabel z FK |
| lab4 | 6 dodawanie z FK w modalach (8), 7 widoki biznesowe (12) | 3.1–3.8 | modale wyboru, formularze 23 tabel z FK, 4 widoki biznesowe |
| lab5 | 8 filtr/sort dopracowany (4), 9 dodatki (12) | 4.1–4.9 | 4 dodatki z różnych kategorii + zapas, wersja 0.5.0 |
| po labach | – | F6–F10 | wersja 1.0, praca inżynierska |

Zakres „wszystkich tabel” (ADR-024): prowadzący zna i akceptuje rozmiar projektu, więc wymagania 3–6 spełniamy dla
wszystkich 33 tabel. Jedyny wyjątek to `AuditLog`: wiersze tworzy wyłącznie `AuditInterceptor`, ręczne dodawanie
podważałoby sens audytu, więc ta tabela ma listę i podgląd, bez formularza. `PriceHistory` dostaje wiersze przez akcję
biznesową „Zmień cenę” w karcie pojazdu (to też jest dodawanie z FK, tylko z sensem biznesowym). Pełna macierz:
załącznik A.

Daty labów 2–5: `TODO(krystian):` wpisz do `docs/DECISIONS.md`, gdy prowadzący je poda.

---

## 2. Stan po lab 1 (12.12.2026)

Zrobione: solucja 4 + 4 projekty, baza 33 tabel (`db/001`, `002`, `101`, `003`), scaffold EF Core 10, Shell z menu,
system projektowy (jasny/ciemny), własne `ViewModelBase`/`RelayCommand`/`AsyncRelayCommand`, `Result`/`Error`,
CQRS-lite (`Dispatcher` + dekoratory Logging → Authorization → Validation), `IUnitOfWork`, interceptory soft delete /
timestamp / audyt, Serilog do pliku, testy (15 jednostkowych, 2 integracyjne, 5 architektury), CI na GitHub Actions,
README, CHANGELOG, ADR 001–016. Tag `lab1`.

Do poprawy (analiza po lab 1): kroki P0 i 2.1–2.3 poniżej.

---

## ETAP P0 – porządek przed lab 2 (ok. 1 dzień)

### Krok P0.1 – Git: zmergować to, co czeka
Bez Claude Code, ręcznie (warto umieć). Obie gałęzie są ułożone jedna na drugiej, więc scalamy je zwykłym
merge commitem (jak PR #1–#3), bez przepisywania historii; squash obowiązuje od następnych PR-ów.
```powershell
git fetch --prune
git switch main
git pull --ff-only
gh pr create --base main --head feat/infrastructure --title "feat(infra): add unit of work, EF interceptors and file logging" --fill
# po zielonym CI: "Create a merge commit" w GitHubie, potem drugi PR (zawiera już tylko testy architektury i CI)
gh pr create --base main --head chore/architecture-ci --title "test(arch): add architecture tests and CI workflow" --fill
# po merge
git switch main
git pull --ff-only
git branch -d feat/scaffold feat/shell feat/foundations feat/infrastructure chore/architecture-ci feat/database
```
Potem w ustawieniach repo na GitHubie: Settings → Branches → reguła dla `main`: wymagany PR, wymagany status
`ci / build-test`, Settings → General: tylko squash merge, automatyczne usuwanie gałęzi po merge.
**Gotowe, gdy:** `main` zawiera wszystko, lokalny `main` = `origin/main`, nie da się pushować na `main` bez PR.
**Pytania na lab:** Czym różni się merge od squash i rebase? Po co ochrona gałęzi?

### Krok P0.2 – Menu kompletne
```
Wykonaj krok P0.2 z docs/PLAN-BUDOWY.md. W AppShell.xaml dodaj w grupie Kartoteki pozycje Oddziały (Branch)
i Ustawienia firmy (CompanySetting), a w grupie Ustawienia pozycję Dziennik zmian (AuditLog). Dodaj trasy w
Navigation/Routes.cs i teksty w AppResources.resx. Na razie PlaceholderPage. Uporządkuj kolejność pozycji
w Kartotekach alfabetycznie po polsku. Zbuduj i uruchom. Wyjaśnij mi, czym jest ShellContent i Route.
```
**Gotowe, gdy:** w menu są wszystkie moduły z rozdz. 22 PDF plus Oddziały, Ustawienia firmy, Dziennik zmian.

### Krok P0.3 – CI na poziomie zespołu
```
Wykonaj krok P0.3. W .github/workflows/ci.yml dodaj: concurrency (anuluj poprzedni przebieg tej samej gałęzi),
cache pakietów NuGet (actions/setup-dotnet z cache i packages.lock.json albo actions/cache), podsumowanie
pokrycia w GITHUB_STEP_SUMMARY (ReportGenerator jako lokalne narzędzie w dotnet-tools.json, zapytaj przed
dodaniem). Dodaj .github/dependabot.yml (nuget i github-actions, co tydzień) oraz
.github/pull_request_template.md (Co i dlaczego, Jak sprawdzić, Pytania na lab, Checklista DoD).
Wyjaśnij każdą zmianę.
```
**Gotowe, gdy:** drugi push na tę samą gałąź anuluje pierwszy przebieg; PR pokazuje szablon i pokrycie.

### Krok P0.4 – Komentarz w skrypcie bazy
```
Wykonaj krok P0.4. W db/generate_schema.py popraw tekst nagłówka generowanego 001_schema.sql: kursy mają
decimal(12,6) od skryptu 101 (DECISIONS). Skryptu 001 nie edytuj ręcznie i nie regeneruj go (jest wydany);
dopisz tylko komentarz w db/101_widen_exchange_rates.sql, że nagłówek 001 jest nieaktualny w tym punkcie.
```
**Gotowe, gdy:** każdy, kto czyta skrypty, widzi właściwy typ kursu.

---

## FAZA 1 – Listy (lab 2)

### Krok 1.1 [R] – Lista marek ręcznie, według wykładu
Piszesz sam, wzorem `FakturyViewModel` i `KolekcjaViewModel` z MAUI4 (wykład), ale dane bierzesz przez warstwę
Application: `GetBrandListQuery`, `BrandListItem`, `GetBrandListHandler` (projekcja LINQ w Infrastructure przez
port `IBrandListQuery` albo `IListQuery<BrandListItem>`), `BrandsViewModel`, `BrandsPage` z `CollectionView`.
Prompt do recenzji (po napisaniu):
```
Krok 1.1 [R]: napisałem sam listę marek. NIE zmieniaj plików. Zrób przegląd jak senior: reguła zależności,
nazwy, async i CancellationToken, AsNoTracking i projekcja, x:DataType, brak logiki w code-behind.
Wypisz problemy od najważniejszych, dla każdego podpowiedź, a nie gotowy kod. Potem zadaj mi 5 pytań o ten kod.
```
**Gotowe, gdy:** lista marek działa, umiesz narysować na kartce drogę od kliknięcia w menu do zapytania SQL.
**Pytania na lab:** Co to `ObservableCollection` i dlaczego nie `List`? Kiedy EF wysyła zapytanie? Po co `x:DataType`?

### Krok 1.2 – Silnik list z filtrem, sortowaniem i stronicowaniem
```
Wykonaj krok 1.2. Wyciągnij wspólną część z listy marek do CollectionViewModel<TItem> (Template Method,
abstrakcyjne LoadPageAsync(ListCriteria, ct)): IsLoading, stan pusty, błąd, odświeżanie, stronicowanie
(PagedResult), wyszukiwanie z opóźnieniem 300 ms i anulowaniem poprzedniego zapytania (CancellationTokenSource),
sortowanie po kolumnie. W Application: IListQuery<TItem> i generyczny handler zapytania listy. W Infrastructure:
ListQueryBase<TEntity,TItem> z metodami Project (Expression), ApplySearch, i białą listą sortowania
IReadOnlyDictionary<string, Expression<Func<TItem, object>>> – nazwa kolumny z UI nigdy nie trafia do SQL.
TableDescriptor<TItem> opisuje kolumny (nagłówek z AppResources, format, szerokość, czy sortowalna, filtr).
Ogólny widok listy (Controls/DataListView) budowany z opisu, z FilterBar (szukaj, filtry, licznik wyników,
Wyczyść). Przepnij Brand i Country. Testy: CollectionViewModel z NSubstitute (stronicowanie, anulowanie
wyszukiwania), zapytanie listy na AUTOHANDEL_TEST_DB (filtr, sort, strona). Najpierw plan, potem kod.
```
**Gotowe, gdy:** lista marek i krajów ma szukanie, sortowanie, strony; dodanie listy = projekcja + opis kolumn.
**Pytania na lab:** Co to Template Method? Generyki i `where`? Czym różni się `Expression<Func<>>` od `Func<>`?
Dlaczego biała lista sortowania?

### Krok 1.3 – Listy wszystkich 9 tabel bez FK
```
Wykonaj krok 1.3. Listy na silniku dla Branch, Customer, PurchaseSource, ServiceProvider, CostCategory,
TaxScenario, CompanySetting (Brand i Country już są). Pięć stanów ekranu z rozdz. 21 PDF (ładowanie, dane,
pusto, brak wyników filtra, błąd). Kody słownikowe (tinyint) wyświetlane po polsku przez enum + zasoby.
Customer: nazwa wyświetlana (osoba albo firma), NIP sformatowany, PESEL zawsze zamaskowany (ADR-018),
bez odszyfrowywania w liście. Testy zapytań dla 3 list.
```
**Gotowe, gdy:** 9 list działa w obu motywach i z klawiatury.

### Krok 1.4 – Kokpit w pierwszej wersji
```
Wykonaj krok 1.4. DashboardPage z 4 kartami KPI (auta na stanie, kapitał zamrożony = suma kosztu aut nie
sprzedanych, zysk w bieżącym miesiącu, auta > 90 dni na placu) z jednego zapytania agregującego na kartę
w Application (GetDashboardKpiQuery). Komponent KpiCard w Controls (ContentView z BindableProperty).
Dzisiejsza data z IClock. Testy zapytania na bazie testowej z kontrolowanymi danymi.
```

### Krok 1.5 – Panel deweloperski SQL (wow)
```
Wykonaj krok 1.5. Tylko w konfiguracji Debug: DbCommandInterceptor zapisuje ostatnie 20 poleceń SQL (tekst,
czas w ms, liczba wierszy, bez wartości parametrów – mogą być danymi osobowymi) do bufora w pamięci.
Strona Ustawienia → Diagnostyka pokazuje bufor, połączenie z bazą (serwer, baza, wersja SQL Server) i wersję
aplikacji. Wyjaśnij mi, jak LINQ zamienia się w SQL (IQueryable, drzewo wyrażeń, ToQueryString).
```
**Gotowe, gdy:** na labie pokazujesz listę, a potem SQL, który ją pobrał, i czas zapytania.

### Krok 1.6 – Bramka lab 2
```
Przygotuj mnie do lab 2: co pokazuję i w jakiej kolejności (lista → filtr → sort → SQL w diagnostyce →
test architektury, który robi się czerwony po dodaniu using EF Core w Domain), oraz 10 pytań z
docs/PYTANIA-KONTROLNE.md dla tego labu. Sprawdź DoD, CHANGELOG (0.2.0), README (sekcja Status).
```
**Bramka lab2:** 9 list bez FK, filtr i sort we wszystkich listach. Tag `lab2`, wersja 0.2.0.

---

## FAZA 2 – Formularze bez FK i listy z FK (lab 3)

### Krok 2.1 – Archiwizacja zamiast znikających wierszy (ADR-019)
```
Wykonaj krok 2.1 (ADR-019). 1) W AutoHandelDbContext.Partial.cs zamień filtry na nazwane filtry EF Core 10
HasQueryFilter("SoftDelete", e => e.IsActive) i dodaj stałą QueryFilters.SoftDelete. 2) Napisz test integracyjny,
który pokazuje problem: zarchiwizowana marka z modelem i pojazdem – lista pojazdów nadal pokazuje pojazd
(najpierw czerwony). 3) Napraw: w projekcjach list, które sięgają przez wymaganą nawigację do słownika,
użyj IgnoreQueryFilters([QueryFilters.SoftDelete]) na słowniku albo jawnego left join; nazwa zarchiwizowanego
słownika z dopiskiem „(archiwum)”. 4) Reguła biznesowa: archiwizacja słownika używanego przez aktywne rekordy
zwraca Result.Failure z liczbą powiązań (np. „Marka jest używana przez 3 pojazdy”), Error.Code w zasobach.
5) Pickery pokazują tylko aktywne pozycje. Wyjaśnij mi INNER JOIN vs LEFT JOIN w tym kontekście.
```
**Gotowe, gdy:** test z punktu 2 zielony; ostrzeżenie EF 10622 nie pojawia się w logu.
**Pytania na lab:** Co to soft delete? Dlaczego pojazd mógł zniknąć? Jak to naprawiłeś?

### Krok 2.2 – Audyt bez danych osobowych (ADR-017)
```
Wykonaj krok 2.2 (ADR-017). W Infrastructure/Persistence/Interceptors dodaj SensitiveColumns: mapę tabela →
kolumny z danymi osobowymi lub sekretami (Customer: FirstName, LastName, Pesel, PeselHash, Phone, Email, Street,
City, PostalCode; AppUser: PasswordHash, Email, FullName; inne z rozdz. 20 PDF, wypisz mi listę do akceptacji).
AuditValues zapisuje dla nich "***" (zmiana jest widoczna, wartość nie). Test integracyjny: zmiana telefonu
klienta daje wpis U z "Phone":"***". Test jednostkowy, że każda kolumna z listy istnieje w modelu EF
(literówka = czerwony test).
```
**Gotowe, gdy:** w `AuditLog` nie ma żadnej wartości z listy wrażliwych kolumn.

### Krok 2.3 – Nawigacja do szczegółów i usługa modali (ADR-020)
```
Wykonaj krok 2.3 (ADR-020). INavigationService: GoToRootAsync(route) dla pozycji menu ("//route"),
GoToAsync(route, parameters) względnie dla stron szczegółów (Routing.RegisterRoute w AppShell.xaml.cs),
GoBackAsync(). Parametry przez IQueryAttributable w ViewModelu. IModalService.ShowAsync<TResult>(page) –
PushModalAsync i wynik przez TaskCompletionSource<TResult?> (null = Anuluj), zamknięcie Esc.
Na próbę: z listy marek podwójne kliknięcie otwiera BrandDetailPage z parametrem BrandId.
Testy ViewModeli z fałszywym INavigationService. Wyjaśnij mi TaskCompletionSource na przykładzie.
```

### Krok 2.4 [R] – Formularz marki ręcznie, według wykładu
Piszesz sam, wzorem `TowarView`/`ObiektViewModel` z MAUI3: `AddBrandCommand` (record), `AddBrandValidator`
(FluentValidation), `AddBrandHandler` (zapis przez `IUnitOfWork`), `BrandFormViewModel` z `SaveCommand`
i walidacją w ViewModelu przez `INotifyDataErrorInfo`. Prompt do recenzji jak w 1.1.
**Pytania na lab:** Jak działa `INotifyDataErrorInfo`? Gdzie jest walidacja i dlaczego w trzech miejscach?

### Krok 2.5 – Silnik formularzy i Result pod polami (ADR-022)
```
Wykonaj krok 2.5 (ADR-022). Wyciągnij ItemViewModel<TForm> z formularza marki: INotifyDataErrorInfo, błędy
z Result.Errors rozkładane po Error.PropertyName na pola, błędy bez pola w pasku komunikatu (nie w oknie),
Zapisz nieaktywny przy błędach i podczas zapisu, pytanie o porzucenie zmian. FormDescriptor opisuje pola (typ
kontrolki, wymagane, format, maska, picker). Dwa rodzaje zapisu: proste kartoteki przez generyczny
SaveRecordCommand<TEntity> z walidatorem per tabela, operacje biznesowe przez własne polecenia. Kod błędu
w komunikacie i w logu (np. „Kod: 7F3A”, ErrorHandler). Testy ItemViewModel z NSubstitute.
```

### Krok 2.6 – Obiekty wartości
```
Wykonaj krok 2.6. Domain/ValueObjects: Nip (suma kontrolna, wagi 6,5,7,2,3,4,5,6,7), Pesel (suma kontrolna,
data urodzenia), VatEuNumber, Vin (17 znaków, bez I/O/Q, cyfra kontrolna tylko jako ostrzeżenie), Money
(decimal, PLN domyślnie, zaokrąglanie AwayFromZero do grosza, operatory, bez mieszania walut), ExchangeRate
(6 miejsc), EngineCapacity. Fabryki zwracają Result<T>. Pełne testy [Theory] z poprawnymi i błędnymi danymi,
także granice. Użyj ich w walidatorach Customer i Vehicle.
```

### Krok 2.7 – PESEL szyfrowany (ADR-018)
```
Wykonaj krok 2.7 (ADR-018). Port IPersonalDataProtector w Application. W Infrastructure: AES-GCM (klucz 256 bit
w pliku %LocalAppData%\AutoHandel\keys\pesel.key chronionym DPAPI ProtectedData, LocalMachine albo CurrentUser –
zapytaj), format v1|nonce|ciphertext|tag. Nowy skrypt db/102_customer_pesel_hash.sql: kolumna PeselHash
varbinary(32) NULL + indeks (HMAC-SHA256 z osobnym kluczem) do wyszukiwania po PESEL, potem db/scaffold.ps1.
Konwersja tylko w handlerach klienta, nie w EF value converter (jawność przy labie). UI: PESEL zamaskowany,
odsłonięcie wymaga kliknięcia i trafia do AuditLog jako odczyt (operacja R, jeśli dodasz – zapytaj).
Testy: szyfrowanie-odszyfrowanie, różne szyfrogramy dla tego samego PESEL, ten sam hash.
```

### Krok 2.8 – Formularze wszystkich 9 tabel bez FK
```
Wykonaj krok 2.8. Formularze dodawania i edycji na silniku dla Brand, Country, Branch, Customer,
PurchaseSource, ServiceProvider, CostCategory, TaxScenario, CompanySetting. Customer: osoba albo firma
(CK_Customer_Kind), NIP/PESEL/VAT-UE przez obiekty wartości, zgoda RODO z datą. TaxScenario: kod musi mieć
implementację strategii (na razie lista kodów Z1–Z9, S1–S5 w Domain), inaczej błąd walidacji. CompanySetting:
klucz z listy znanych ustawień, wartość walidowana według typu. Edycja z kontrolą współbieżności tam, gdzie
jest RowVersion (Customer): konflikt = komunikat z wyborem Odśwież / Nadpisz. Test integracyjny konfliktu.
```
**Gotowe, gdy:** 9 formularzy, wszystkie błędy pod polami, konflikt współbieżności pokazany na dwóch oknach.

### Krok 2.9 – Listy wszystkich 24 tabel z FK
```
Wykonaj krok 2.9. Listy na silniku z klasami XxxListItem (wykład: XxxForView) i projekcją LINQ po nawigacjach
(rozdz. 14 PDF) dla wszystkich 24 tabel z FK, w trzech PR-ach:
a) rdzeń: Location (oddział), VehicleModel (marka), Vehicle (marka, model, lokalizacja, status, dni na placu,
   koszt dotychczasowy), Purchase, VehicleCost, ServiceTask, SalesDocument, VehiclePhoto (miniatura), PriceHistory;
b) obsługa: Reservation, CalendarEvent, CustomerInquiry, TradeIn, Complaint, RegistrationStep, Attachment,
   Notification;
c) firma: AppUser, Settlement, Payment, CashTransaction, FixedCost, SalesTarget, AuditLog (tylko odczyt,
   podgląd zmian przed/po jako tabela różnic).
Każda lista: AsNoTracking, jedno zapytanie (test liczący zapytania przez DbCommandInterceptor), filtr i sort
z silnika, StatusBadge dla statusów. Pokaż mi SQL listy pojazdów i wyjaśnij JOIN-y.
```
**Gotowe, gdy:** 24 listy, test „lista pojazdów = 1 zapytanie” zielony.
**Bramka lab3:** formularze bez FK + listy wszystkich tabel z FK. Tag `lab3`, wersja 0.3.0 (przygotowanie jak 1.6).

---

## FAZA 3 – Dodawanie z FK w modalach i logika biznesowa (lab 4)

### Krok 3.1 [R] – Pierwszy modal wyboru ręcznie
Piszesz sam `SelectCustomerModal` (wyszukiwanie, lista, Wybierz/Anuluj, Esc) i użycie w formularzu pojazdu
komisowego (`OwnerId`) przez `IModalService` z kroku 2.3. Recenzja jak w 1.1.
**Pytania na lab:** Jak modal zwraca wynik? Co się dzieje, gdy użytkownik zamknie okno?

### Krok 3.2 – Modale i pickery dla wszystkich powiązań
```
Wykonaj krok 3.2. Uogólnij modal do SelectModal<TItem> na silniku list (ta sama lista z filtrem w oknie):
SelectVehicleModal, SelectCustomerModal (z przyciskiem Nowy klient otwierającym formularz w kolejnym modalu
i zwracającym nowego klienta), SelectSalesDocumentModal. Pickery (Picker z ItemDisplayBinding) dla krótkich
słowników: Brand, VehicleModel filtrowany marką, Location, Branch, Country, PurchaseSource, ServiceProvider,
CostCategory, TaxScenario. FormDescriptor zna rodzaj wyboru dla każdego FK. Testy ViewModeli.
```

### Krok 3.3 – Maszyna stanów i zachowanie pojazdu
```
Wykonaj krok 3.3. Domain: VehicleStateMachine z przejściami z CLAUDE.md, Vehicle.Behavior.cs (ChangeStatus
zwraca Result, ChangeListPrice dodaje PriceHistory i pilnuje MinimumPrice <= ListPrice). Test architektury:
setter Vehicle.Status wywoływany tylko z Vehicle.Behavior.cs. Testy [Theory] wszystkich dozwolonych i
niedozwolonych przejść. Karta pojazdu (VehicleDetailPage): dane, zakładki koszty / serwis / historia ceny /
oś statusów, przyciski zmiany statusu i Zmień cenę.
```

### Krok 3.4 – Formularze z FK: pojazd i jego otoczenie
```
Wykonaj krok 3.4. Formularze z modalami i pickerami dla Location, VehicleModel, Vehicle (VIN przez Vin,
model przez picker filtrowany marką, właściciel komisu przez SelectCustomerModal), VehicleCost (budżet
przygotowania: ostrzeżenie po przekroczeniu), ServiceTask (plan kontra wykonanie), VehiclePhoto (FilePicker,
kopia do %LocalAppData%\AutoHandel\photos, ścieżka względna w bazie). Polecenia biznesowe dla Vehicle i
VehicleCost, generyczny zapis dla reszty (ADR-022). Testy handlerów.
```

### Krok 3.5 – Zakup i sprzedaż w wersji prostej
```
Wykonaj krok 3.5. PurchaseVehicleCommand + handler: pojazd (SelectVehicleModal albo nowy), sprzedający
(SelectCustomerModal), źródło, kraj, scenariusz Z1–Z9 (picker), cena w walucie i kurs NBP wpisywany ręcznie
(adapter NBP dopiero w 4.2), koszty importu na razie kwotami. IDocumentNumberGenerator ZK/YYYY/MM/NNN
z UPDLOCK, HOLDLOCK w tej samej transakcji (test równoległy na bazie testowej). Zakup ustawia status
Purchased przez maszynę stanów. To samo dla IssueSalesDocumentCommand (FV/YYYY/MM/NNN, scenariusz S1–S5,
limit gotówki 15 000 zł B2B jako Result.Failure, ostrzeżenie AML od 10 000 EUR). Bez PDF i KSeF.
```

### Krok 3.6 – Formularze pozostałych tabel z FK
```
Wykonaj krok 3.6. Formularze z modalami i pickerami dla: Reservation (pojazd + klient, daty, zaliczka,
pojazd przechodzi w Reserved), CalendarEvent, CustomerInquiry, TradeIn (dokument sprzedaży + zakup),
Complaint, RegistrationStep, Attachment, Settlement (dokładnie jedna strona: klient albo usługodawca,
CK_Settlement_OneParty), Payment (rozrachunek, kwota nie większa niż saldo), CashTransaction (KP/KW,
numeracja), FixedCost, SalesTarget (unikalny miesiąc), Notification (przypomnienie dla użytkownika),
AppUser (bez hasła; hasło i logowanie w F8). AuditLog bez formularza (ADR-024). W dwóch PR-ach.
```
**Gotowe, gdy:** każda tabela z FK poza `AuditLog` ma formularz, każde FK wybierane modalem albo pickerem.

### Krok 3.7 – Cztery widoki logiki biznesowej
```
Wykonaj krok 3.7 w czterech PR-ach, każdy: logika w Domain (czyste funkcje z testami [Theory] na liczbach
z rozdz. 5–8 PDF), zapytanie LINQ w Infrastructure (GroupBy, Sum, Average, jedno zapytanie), strona z
filtrem okresu. 1) Rentowność aut: ProfitCalculator (VAT-marża, koszty bez prawa do odliczenia; test na
przykładzie Audi z zyskiem 7 160 zł), zysk, marża %, dni na stanie, sortowanie. 2) Wiek stanu i zamrożony
kapitał: przedziały 0–30, 31–60, 61–90, 90+ dni, suma kosztu w każdym, lista aut do przeceny. 3) Ranking
źródeł i krajów: liczba aut, średni zysk, średni czas sprzedaży. 4) Kalkulator importu:
ImportCostCalculator + ExciseRateTable z datami obowiązywania (cło od CIF, akcyza 3,1 % / 18,6 %, VAT
importowy; HEV/PHEV: TODO z pytaniem, jeśli brak pewności), „Zapisz jako okazję” tworzy pojazd w statusie
Opportunity. Na koniec wyjaśnij mi GroupBy na SQL.
```
**Pytania na lab:** Jak liczysz zysk przy VAT-marży? Dlaczego logika w Domain, a nie w zapytaniu SQL?

### Krok 3.8 – Bramka lab 4
Przygotowanie jak 1.6, plus pokaz współbieżności (dwa okna, ten sam pojazd). Tag `lab4`, wersja 0.4.0.

---

## FAZA 4 – Filtry dopracowane i elementy dodatkowe (lab 5)

Wymaganie 9 mówi o rozwiązaniach różnych **technicznie**. Cztery główne dodatki z czterech kategorii (4.2–4.5),
zapas na wypadek, gdyby któryś nie został uznany (4.6).

### Krok 4.1 – Filtry i sortowanie: dopracowanie
```
Wykonaj krok 4.1. FilterBar: filtry typu zakres dat, zakres kwot, wybór z listy (status, marka, kraj) z
TableDescriptor; sortowanie kliknięciem w nagłówek ze strzałką kierunku; zapamiętanie filtrów listy w
Preferences; skróty Ctrl+F (szukaj) i Esc (wyczyść). Testy zapytań dla filtrów zakresu na bazie testowej.
```

### Krok 4.2 – Dodatek 1: integracja REST z kursami NBP
```
Wykonaj krok 4.2. Port IExchangeRateProvider, adapter NBP (tabela A, kurs z ostatniego dnia roboczego przed
datą, obsługa 404 w weekend i święto), typowany HttpClient z Microsoft.Extensions.Http.Resilience (ponowienie,
wyłącznik obwodu, timeout), pamięć podręczna kursów w ramach sesji, ręczny wpis przy awarii. Testy adaptera na
nagranych odpowiedziach JSON (HttpMessageHandler zastępczy). Podpięcie w zakupie z kroku 3.5.
```

### Krok 4.3 – Dodatek 2: dokumenty PDF (QuestPDF)
```
Wykonaj krok 4.3. IDocumentGenerator, QuestPDF (licencja Community): oferta pojazdu ze zdjęciem i faktura
(VAT i VAT-marża z adnotacją „procedura marży – towary używane”), dane firmy z CompanySetting, kwota słownie.
Test: wygenerowany PDF ma oczekiwany tekst (QuestPDF + odczyt tekstu) albo snapshot (Verify, zapytaj).
```

### Krok 4.4 – Dodatek 3: eksport do Excela (ClosedXML)
```
Wykonaj krok 4.4. ISpreadsheetExporter, eksport każdej listy z bieżącym filtrem i sortowaniem do .xlsx
(kolumny z TableDescriptor, formaty kwot i dat, autofiltr, zamrożony nagłówek). Test: plik ma nagłówki i
liczbę wierszy równą wynikowi zapytania.
```

### Krok 4.5 – Dodatek 4: wykresy
```
Wykonaj krok 4.5. Wykresy w kokpicie i widokach biznesowych: zysk miesięczny (słupki), struktura stanu wg
wieku (słupki skumulowane), ranking źródeł (poziome). Syncfusion, jeśli klucz jest zarejestrowany, inaczej
LiveCharts2 (zapytaj). Kolory z tokenów, działa w obu motywach.
```

### Krok 4.6 – Zapas dodatków (minimum dwa)
- 4.6a XML faktury KSeF FA(3) bez wysyłki, walidowany oficjalnym schematem XSD w teście.
- 4.6b Dziennik zmian w UI: kto, kiedy, co zmienił (tabela różnic przed/po), dane wrażliwe jako `***`.
- 4.6c Dekoder VIN (NHTSA vPIC) w formularzu pojazdu, z adapterem i testami na nagranych odpowiedziach.
- 4.6d VIES i GUS po NIP w formularzu klienta.
Prompt dla każdego: `Wykonaj krok 4.6<litera> z docs/PLAN-BUDOWY.md. Najpierw plan (warstwy, klasy, testy).`

### Krok 4.7 – Wydajność na prawdziwej skali (wow)
```
Wykonaj krok 4.7. db/900_load_test_data.sql (tylko na bazie lokalnej, nigdy w demo): 10 000 pojazdów, 30 000
kosztów, 4 000 sprzedaży, dane losowe, ale spełniające CHECK. Zmierz czas list i widoków biznesowych, pokaż
plany wykonania najwolniejszych zapytań, dodaj brakujące indeksy nowym skryptem db/1xx_. Wyniki (przed/po)
w docs/performance.md – to materiał do pracy inżynierskiej.
```

### Krok 4.8 – Testy mutacyjne domeny (wow)
```
Wykonaj krok 4.8. Stryker.NET jako lokalne narzędzie (zapytaj), uruchomienie na AutoHandel.Domain.Tests dla
Taxes i Calculations. Wynik mutacyjny w README. Dopisz testy dla mutantów, które przeżyły, i wyjaśnij mi,
czym wynik mutacyjny różni się od pokrycia.
```

### Krok 4.9 – Bramka lab 5 i wydanie 0.5.0
```
Wykonaj krok 4.9. Testy ręczne przepływów A–E (rozdz. 24) w docs/manual-tests.md z datą i wersją;
README (zrzuty ekranu, Status), CHANGELOG 0.5.0; workflow release.yml: na tagu v* dotnet publish aplikacji
Windows (folder samodzielny, zip) i GitHub Release z opisem z CHANGELOG. Przygotuj mnie do lab 5.
```
**Bramka lab5:** tag `lab5` i `v0.5.0`, GitHub Release z plikiem do pobrania. Projekt na zaliczenie gotowy.

---

## FAZY 6–10 – Po labach, w stronę wersji 1.0 i pracy inżynierskiej

Każdą fazę zaczynaj w trybie planowania:
```
Zaczynamy fazę <N> (<nazwa>) z rozdziału 27 PDF i docs/PLAN-BUDOWY.md. Rozpisz ją na kroki po 1–3 godziny
w formacie tego planu (cel, prompt, gotowe gdy, pytania), oznacz kroki [R], dopisz do planu i poczekaj.
```
- **F6 Klient i obsługa:** rezerwacje z zaliczką i wygaśnięciem, jazdy próbne, kalendarz, dopasowanie aut do zapytań, zamiana, reklamacje, e-mail (MailKit). 0.6.0.
- **F7 Finanse:** rozrachunki i płatności, kasa KP/KW, koszty stałe z rozkładem na auta, cele sprzedażowe, zestawienie VAT, eksport dla księgowej. 0.7.0.
- **F8 Firma i bezpieczeństwo:** logowanie (PBKDF2 600 000 iteracji), role i uprawnienia na akcję w `AuthorizationDecorator`, RODO (eksport danych klienta, anonimizacja razem z `AuditLog`), kopie zapasowe, etapy rejestracji. 0.8.0.
- **F9 Rynek i integracje:** biała lista VAT, KSeF testowy (KSeF.Client), import z Excela, strona www z ofertą. 0.9.0.
- **F10 Produkt 1.0:** tryb demo, instalator MSIX, dopracowanie UX i dostępności, `SchemaVersion` i sprawdzenie wersji bazy przy starcie, README i zrzuty do portfolio. 1.0.0.

### Ścieżka pracy inżynierskiej (równolegle)
- Problem badawczy: poprawne rozliczenie podatków importu (Z1–Z9, S1–S5) i rzeczywistej marży auta.
- Materiał zbierasz od teraz: ADR-y → rozdział „Decyzje projektowe”; `docs/performance.md`, wynik mutacyjny,
  liczba testów i pokrycie → rozdział „Weryfikacja”; specyfikacja PDF → rozdział „Projekt systemu”.
- Po lab 5: konspekt pracy z promotorem.

---

## Przydatne prompty

**Tryb nauczyciela (kroki [R]):**
```
Jestem w kroku <numer> [R]. Nie pisz za mnie kodu. Prowadź mnie pytaniami i podpowiedziami, pokazuj fragmenty
dokumentacji Microsoft, a gotowy kod dopiero, gdy trzy razy utknę w tym samym miejscu.
```
**Gdy coś nie działa:**
```
Build/test/aplikacja zwraca: <wklej błąd>. Znajdź przyczynę, zanim cokolwiek zmienisz.
Napraw minimalnie, nie wyłączaj testów ani ostrzeżeń, i wyjaśnij przyczynę.
```
**Przed labem:**
```
Przygotuj mnie do labu <N>: co pokazuję, w jakiej kolejności, plan B, gdyby coś nie działało (zrzuty,
nagranie), i /przepytaj z pytań tego labu w docs/PYTANIA-KONTROLNE.md.
```
**Przegląd architektury:** `/przeglad`

---

## Załącznik A – macierz pokrycia tabel (wymagania 3–6)

| Tabela | FK | Lista (krok) | Dodawanie (krok) | Sposób wyboru powiązań |
|---|---|---|---|---|
| Brand | – | 1.1 | 2.4 | – |
| Country | – | 1.2 | 2.8 | – |
| Branch | – | 1.3 | 2.8 | – |
| Customer | – | 1.3 | 2.8 | – |
| PurchaseSource | – | 1.3 | 2.8 | – |
| ServiceProvider | – | 1.3 | 2.8 | – |
| CostCategory | – | 1.3 | 2.8 | – |
| TaxScenario | – | 1.3 | 2.8 | – |
| CompanySetting | – | 1.3 | 2.8 | – |
| Location | Branch | 2.9a | 3.4 | picker |
| VehicleModel | Brand | 2.9a | 3.4 | picker |
| Vehicle | VehicleModel, Location, Customer | 2.9a | 3.4 | picker, modal klienta |
| Purchase | Vehicle, Customer, PurchaseSource, Country, TaxScenario | 2.9a | 3.5 | modal pojazdu i klienta, pickery |
| VehicleCost | Vehicle, CostCategory, ServiceProvider, ServiceTask | 2.9a | 3.4 | modal pojazdu, pickery |
| ServiceTask | Vehicle, ServiceProvider | 2.9a | 3.4 | modal pojazdu, picker |
| SalesDocument | Vehicle, Customer, TaxScenario | 2.9a | 3.5 | modal pojazdu i klienta, picker |
| VehiclePhoto | Vehicle | 2.9a | 3.4 | modal pojazdu, wybór pliku |
| PriceHistory | Vehicle, AppUser | 2.9a | 3.3 (akcja „Zmień cenę”) | z karty pojazdu |
| Reservation | Vehicle, Customer | 2.9b | 3.6 | modale |
| CalendarEvent | Vehicle, Customer, AppUser | 2.9b | 3.6 | modale, picker |
| CustomerInquiry | Customer | 2.9b | 3.6 | modal klienta |
| TradeIn | SalesDocument, Purchase | 2.9b | 3.6 | modale |
| Complaint | SalesDocument, Customer | 2.9b | 3.6 | modale |
| RegistrationStep | Vehicle | 2.9b | 3.6 | modal pojazdu |
| Attachment | Vehicle | 2.9b | 3.6 | modal pojazdu, wybór pliku |
| Notification | AppUser | 2.9b | 3.6 | picker |
| AppUser | Branch | 2.9c | 3.6 | picker |
| Settlement | Customer, ServiceProvider, Vehicle | 2.9c | 3.6 | modale, picker |
| Payment | Settlement | 2.9c | 3.6 | modal rozrachunku |
| CashTransaction | Branch, AppUser | 2.9c | 3.6 | pickery |
| FixedCost | Branch, CostCategory | 2.9c | 3.6 | pickery |
| SalesTarget | Branch | 2.9c | 3.6 | picker |
| AuditLog | AppUser | 2.9c | – (tylko system, ADR-024) | – |
