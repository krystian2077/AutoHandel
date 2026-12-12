# AutoHandel – pytania kontrolne

Pytania, które może zadać prowadzący na labie (kod, technologie, architektura, komunikacja z bazą, przetwarzanie
danych), z krótkimi odpowiedziami. Ćwiczenie: `/przepytaj <lab albo temat>` w Claude Code. Po każdym kroku planu
dopisz tu nowe pytania (polecenie `/krok` to przypomina).

Zasada odpowiedzi: jedno zdanie „co to jest”, jedno „po co w AutoHandel”, potem pokaż w kodzie.

---

## A. Architektura i C# (każdy lab)

**1. Jakie warstwy ma aplikacja i w którą stronę idą zależności?**
Domain, Application, Infrastructure, Presentation. Zależności tylko do środka: Presentation → Application → Domain,
Infrastructure → Application → Domain. Presentation zna Infrastructure tylko w `MauiProgram.cs`, żeby zarejestrować
usługi w DI. Pilnują tego testy architektury (ArchUnitNET), więc złamanie reguły zatrzymuje build w CI.

**2. Po co interfejsy (porty) w Application, skoro jest jedna implementacja?**
Application mówi, *czego* potrzebuje (`IClock`, `IUnitOfWork`, później `IExchangeRateProvider`), a Infrastructure
mówi, *jak* to zrobić. Dzięki temu handler testuję z NSubstitute bez bazy, a zmiana źródła kursów nie rusza logiki.
To zasada odwrócenia zależności (D z SOLID).

**3. Co to jest wstrzykiwanie zależności i gdzie się dzieje?**
Obiekt dostaje potrzebne usługi w konstruktorze zamiast tworzyć je sam. Rejestracja w `MauiProgram.cs`
(`AddApplication()`, `AddInfrastructure()`), kontener MAUI tworzy strony i ViewModele. Czas życia: Singleton
(jedna instancja), Scoped (jedna na zakres, u nas na jedno wywołanie dyspozytora), Transient (nowa za każdym razem).

**4. Co to jest `async`/`await` i po co `CancellationToken`?**
`await` zwalnia wątek UI na czas I/O (baza, HTTP), więc okno nie zamarza. `CancellationToken` pozwala przerwać
operację, np. gdy użytkownik zmieni filtr przed końcem poprzedniego zapytania. Nie używamy `.Result` ani `.Wait()`,
bo blokują wątek i mogą zakleszczyć UI.

**5. Dlaczego błąd biznesowy to `Result`, a nie wyjątek?**
„Marka o tej nazwie już istnieje” to normalna sytuacja, nie awaria. `Result.Failure(Error)` jest jawny w sygnaturze,
tani i łatwy do pokazania pod polem formularza. Wyjątki zostają dla awarii technicznych (brak połączenia z bazą).
ADR-006.

**6. Co to jest `record` i dlaczego polecenia i elementy list są rekordami?**
Typ z równością po wartościach i niezmiennymi właściwościami (`init`). Polecenie i wiersz listy to dane do
przeniesienia, nie obiekty z zachowaniem, więc niezmienność chroni przed przypadkową zmianą po drodze.

**7. Co to są generyki? Pokaż przykład z projektu.**
Klasa lub metoda z parametrem typu, np. `ICommandHandler<TCommand, TResult>`, `PagedResult<T>`,
`CollectionViewModel<T>`. Jeden kod działa dla wielu typów, a kompilator pilnuje zgodności.

**8. Co to jest lambda i delegat? Gdzie ich używasz?**
Delegat to typ „wskaźnika na metodę” (`Func<T>`, `Action`), lambda to krótki zapis anonimowej metody
(`b => b.Name`). Używam w LINQ (`Where`, `OrderBy`, `Select`), w `RelayCommand(execute, canExecute)` i w filtrach EF.

**9. Czym jest CQRS-lite w AutoHandel i dlaczego bez MediatR?**
Rozdzielam polecenia (zmieniają dane) od zapytań (tylko czytają). `IDispatcher` znajduje handler w DI, tworzy dla
niego zakres i przepuszcza przez dekoratory: logowanie → autoryzacja → walidacja. Bez MediatR, bo od 2025 (wersja 13)
ma licencję komercyjną, a własny dyspozytor to kilkadziesiąt linii, które umiem wytłumaczyć. ADR-005.

**10. Co to jest dekorator i jak działa walidacja w dyspozytorze?**
Obiekt, który ma ten sam interfejs co handler i owija go dodatkowym zachowaniem. `ValidationDecorator` uruchamia
walidatory FluentValidation; przy błędach zwraca `Result.Failure` i handler w ogóle się nie wykonuje.

---

## B. Baza danych i EF Core (lab 1, każdy kolejny)

**11. Ile tabel ma baza i ile z kluczami obcymi?**
33 tabele: 9 bez FK (np. `Brand`, `Customer`, `CostCategory`) i 24 z FK (np. `Vehicle`, `Purchase`,
`SalesDocument`), razem 46 kluczy obcych. Minimum kursu (8 tabel, 4 z FK) jest przekroczone wielokrotnie.

**12. Co to jest database-first i dlaczego nie migracje?**
Najpierw schemat w SQL (`db/001_schema.sql`), potem `db/scaffold.ps1` generuje encje i `DbContext`. Tak jak na
wykładzie. Zmiana schematu = nowy skrypt `db/1xx_*.sql` i ponowny scaffold. Wygenerowanych plików nie edytuję,
zachowanie dopisuję w klasach częściowych `Xxx.Behavior.cs`. ADR-002.

**13. Co to jest klasa częściowa (`partial`) i po co tutaj?**
Jedna klasa w kilku plikach. Scaffold nadpisuje swój plik przy każdym uruchomieniu, a moje metody w drugim pliku
zostają nietknięte.

**14. Dlaczego kwoty to `decimal(12,2)`, a kursy `decimal(12,6)`?**
`decimal` liczy dokładnie w systemie dziesiętnym, `float`/`double` nie (0,1 + 0,2 ≠ 0,3). Kursy mają 6 miejsc,
bo NBP podaje jena z 6 miejscami; przy 4 miejscach błąd wynosił około 56 zł na auto. Skrypt `db/101`.

**15. Co to jest soft delete i jak działa?**
Wiersza nie kasujemy, tylko ustawiamy `IsActive = 0` („archiwizacja”). `SoftDeleteInterceptor` zamienia
usunięcie na aktualizację, a filtr zapytań EF ukrywa nieaktywne wiersze. Dokumenty księgowe nie mogą znikać. ADR-009.

**16. Dlaczego pojazd mógł zniknąć z listy po archiwizacji marki i jak to naprawiłeś?**
EF stosuje filtr także do encji na końcu *wymaganej* nawigacji i robi z niej `INNER JOIN`. Marka nieaktywna →
pojazd odpada z wyniku. Naprawa: nazwany filtr `SoftDelete` wyłączany tylko dla słownika albo jawny left join,
archiwalna nazwa z dopiskiem „(archiwum)”, a archiwizacja marki używanej przez aktywne auta jest blokowana. Test
integracyjny pokazuje błąd i jego naprawę. ADR-019.

**17. Co robią interceptory EF?**
Wpinają się w `SaveChanges`. `TimestampInterceptor` ustawia `CreatedAt`/`UpdatedAt` z `IClock`,
`SoftDeleteInterceptor` zamienia usuwanie na archiwizację, `AuditInterceptor` zapisuje do `AuditLog` operację
(I/U/D), kto i kiedy oraz zmienione kolumny. Handlery nie mają przez to kodu audytu.

**18. Dlaczego w `AuditLog` nie ma telefonu ani nazwiska klienta?**
Audyt trzymamy latami, a RODO wymaga minimalizacji danych i prawa do usunięcia. Kolumny z listy `SensitiveColumns`
zapisujemy jako `***`: widać, że zmiana była i kto ją zrobił, ale nie wartość. ADR-017.

**19. Co to jest `DbContext` i dlaczego żyje krótko?**
Sesja pracy z bazą: śledzi zmiany encji i zapisuje je w `SaveChanges`. Nowy kontekst na każdy przypadek użycia
(zakres w dyspozytorze), bo długo żyjący kontekst rośnie w pamięci i pokazuje nieaktualne dane. ADR-013.

**20. Co to jest Unit of Work?**
Jedno miejsce, które zapisuje wszystkie zmiany przypadku użycia razem, w jawnej transakcji: albo wszystko, albo nic.
U nas `IUnitOfWork.SaveChangesAsync`.

**21. Co to jest `RowVersion` i optymistyczna współbieżność?**
Kolumna, którą SQL Server zmienia przy każdej aktualizacji. Jeśli dwie osoby edytują ten sam rekord, druga dostaje
`DbUpdateConcurrencyException`, bo wersja się nie zgadza. Pokazujemy komunikat „rekord zmienił ktoś inny” i
pozwalamy odświeżyć dane (krok 2.8).

**22. Jak przechowujesz PESEL?**
Zaszyfrowany AES-GCM kluczem chronionym przez Windows DPAPI, w kolumnie `varbinary`. Do wyszukiwania osobna kolumna
`PeselHash` (HMAC-SHA256), bo szyfrogram za każdym razem jest inny. W UI PESEL jest zamaskowany. ADR-018.

---

## C. Lab 2 – listy, LINQ, filtrowanie, sortowanie

**23. Jak działa lista od ViewModelu do bazy?**
`BrandListPage` → `BrandListViewModel : CollectionViewModel<BrandListItem>` → `IDispatcher.QueryAsync(GetBrandListQuery)`
→ handler w Infrastructure: zapytanie LINQ z projekcją do `BrandListItem`, `AsNoTracking`, `ToListAsync` → SQL.
Wynik trafia do `ObservableCollection`, a widok odświeża się przez binding.

**24. Co to jest LINQ i jaka jest różnica między składnią zapytania a metod?**
Język zapytań w C#. Składnia zapytania (`from b in db.Brands where … select new …`) jak na wykładzie i składnia metod
(`db.Brands.Where(…).Select(…)`) kompilują się do tego samego. EF tłumaczy drzewo wyrażeń na SQL.

**25. Co to jest projekcja i dlaczego `XxxListItem`, a nie encja?**
`Select(b => new BrandListItem { Name = b.Name, ... })` pobiera tylko potrzebne kolumny, nie śledzi obiektów i nie wycieka encji do UI.
Odpowiednik `TowarForView` z wykładu.

**26. Po co `AsNoTracking()`?**
Lista tylko czyta, więc EF nie musi pamiętać obiektów do zapisu. Mniej pamięci, szybciej.

**27. Gdzie dzieje się filtrowanie i sortowanie: w C# czy w SQL?**
W SQL. `Where`, `OrderBy`, `Skip`, `Take` na `IQueryable` są tłumaczone na `WHERE`, `ORDER BY`, `OFFSET/FETCH`.
Do pamięci trafia tylko jedna strona wyników. Kolumna sortowania pochodzi z białej listy `SortColumns` w `ListQueryBase`,
więc użytkownik nie wstrzyknie własnego wyrażenia.

**28. Co to jest problem N+1 i jak go sprawdzasz?**
Jedno zapytanie po listę i osobne zapytanie dla każdego wiersza (np. po markę). Unikamy go projekcją z join.
Test liczy zapytania wysłane do bazy przy ładowaniu listy i wymaga dokładnie jednego (albo dwóch z liczeniem stron).

**29. Jak działa `CollectionViewModel<T>`?**
Wzorzec metody szablonowej (odpowiednik `KolekcjaViewModel`): klasa bazowa ma wspólny przebieg (ładowanie,
filtr, sortowanie, stronicowanie, `IsBusy`, komunikat o pustej liście), a klasa pochodna podaje tylko zapytanie
i opis kolumn.

**30. Co to jest `INotifyPropertyChanged` i `ObservableCollection`?**
Interfejs, przez który ViewModel mówi widokowi „ta właściwość się zmieniła” (`SetProperty` w `ViewModelBase`).
`ObservableCollection` robi to samo dla dodania i usunięcia elementów listy.

**31. Co to jest `x:DataType` (compiled bindings)?**
Informacja dla kompilatora XAML, jakiego typu jest `BindingContext`. Błędy w ścieżkach bindingu wychodzą przy
kompilacji, a binding działa szybciej, bo bez refleksji.

---

## D. Lab 3 – formularze i walidacja

**32. Jak działa `ICommand` i Twój `RelayCommand`?**
`ICommand` ma `Execute` i `CanExecute`; przycisk wywołuje `Execute` i sam się wyłącza, gdy `CanExecute` zwraca
`false`. `RelayCommand` przyjmuje te dwie metody jako delegaty. `AsyncRelayCommand` dodatkowo blokuje podwójne
kliknięcie w trakcie zapisu i przekazuje wyjątki do `IErrorHandler`.

**33. Gdzie jest walidacja i dlaczego w kilku miejscach?**
W ViewModelu (`INotifyDataErrorInfo`, błąd od razu pod polem), w Application (FluentValidation w dekoratorze,
ostatnia linia obrony niezależna od UI) i w bazie (`NOT NULL`, `CHECK`, `UNIQUE`). Każda warstwa chroni siebie.

**34. Jak działa `INotifyDataErrorInfo`?**
ViewModel trzyma słownik błędów per właściwość, zgłasza `ErrorsChanged`, a widok pokazuje błąd pod polem.
`HasErrors` wyłącza przycisk Zapisz.

**35. Jak błąd z handlera trafia pod pole formularza?**
`Error` ma `PropertyName`. `ItemViewModel` rozkłada błędy z `Result` po nazwach pól, a błędy bez pola pokazuje
w pasku komunikatu. ADR-022.

**36. Co to jest obiekt wartości? Przykład.**
Mały niezmienny typ z regułą poprawności, porównywany po wartości: `Nip` (suma kontrolna), `Vin`, `Money`.
Niepoprawnego obiektu nie da się utworzyć, bo fabryka zwraca `Result`.

**37. Dlaczego zwykłe kartoteki zapisuje jeden generyczny handler, a zakup ma własny?**
Kartoteka to zapis pól po walidacji, więc jeden przetestowany kod dla wielu tabel. Zakup ma reguły podatkowe,
statusy i kilka tabel naraz, więc ma własne polecenie i handler. Pierwszy formularz napisałem ręcznie i z niego
wydzieliłem wersję generyczną.

---

## E. Lab 4 – klucze obce, modale, widoki biznesowe

**38. Jak w formularzu wybierasz wartość klucza obcego?**
Przycisk otwiera okno modalne z listą (np. `SelectCustomerModal`) przez `IModalService.ShowAsync<T>()`. Formularz
czeka na wynik `await`, zapisuje `CustomerId` i pokazuje nazwę klienta. ADR-020.

**39. Co to jest `TaskCompletionSource` i jak go użyłeś?**
„Ręcznie sterowany” `Task`. Usługa modali tworzy go, otwiera okno i zwraca jego `Task`. Okno po wyborze wywołuje
`SetResult(klient)`, a po Anuluj `SetResult(null)`, i wtedy `await` w formularzu się kończy.

**40. Jak działa maszyna stanów pojazdu?**
Osiem statusów (Okazja … Sprzedany, Porzucony) i lista dozwolonych przejść. `VehicleStateMachine` sprawdza
przejście, a niedozwolone (np. z Okazji od razu do Sprzedany) zwraca `Result.Failure`. Każde przejście ma test.

**41. Jak liczysz rentowność pojazdu?**
Cena sprzedaży netto minus cena zakupu w PLN (kurs NBP z dnia przed zakupem), cło, akcyza, transport i koszty
przygotowania z `VehicleCost`. Zapytanie grupuje koszty po pojeździe (`GroupBy`, `Sum`) w SQL.

**42. Jak nadajesz numery dokumentów, żeby dwie osoby nie dostały tego samego?**
Generator czyta i zwiększa licznik w transakcji z blokadą `UPDLOCK, HOLDLOCK`, więc drugi zapis czeka, aż pierwszy
skończy. Test współbieżny uruchamia kilka zapisów naraz i sprawdza, że numery są unikalne.

**43. Co to jest wzorzec strategii w podatkach?**
Każdy scenariusz zakupu (Z1–Z9) i sprzedaży (S1–S5) to osobna klasa z tym samym interfejsem. `TaxEngine` wybiera
strategię po kodzie scenariusza. Nowy scenariusz = nowa klasa, bez zmiany istniejących (O z SOLID). ADR-007.

---

## F. Lab 5 – dodatki i jakość

**44. Jak pobierasz kursy NBP i co, gdy API nie odpowiada?**
Typowany `HttpClient` z polityką odporności (ponowienia z odstępem, limit czasu, circuit breaker). Wynik trafia do
pamięci podręcznej. Gdy NBP nie odpowiada, użytkownik dostaje komunikat i może wpisać kurs ręcznie.

**45. Jak generujesz PDF i Excel?**
QuestPDF (dokument opisany w C#, płynne API) i ClosedXML (arkusz bez Excela na komputerze). Generatory są
w Infrastructure za portami, więc ViewModel nie zna bibliotek.

**46. Jak sprawdzasz wydajność przy dużej liczbie danych?**
Skrypt ładuje 10 000 pojazdów, test mierzy czas otwarcia listy, filtrowania i sortowania. Pomagają indeksy
`IX_…`, stronicowanie w SQL i projekcje.

**47. Co to są testy mutacyjne?**
Narzędzie (Stryker.NET) celowo psuje kod (np. `>` na `>=`) i sprawdza, czy testy to wykryją. Wynik mówi, ile
testy naprawdę chronią, a nie tylko ile linii wykonują.

**48. Jak wygląda Twój proces pracy w Git?**
Gałąź na każdy krok, Conventional Commits, PR do chronionego `main`, CI (format, build, testy, architektura),
squash merge, tag `labN` po pokazaniu etapu. ADR-023.

---

## G. Nawigacja i Shell

**49. Czym jest `ShellContent` i `Route` w `AppShell.xaml`?**
`ShellContent` to jedna pozycja menu: tytuł plus strona, którą Shell tworzy dopiero przy pierwszym wejściu
(`ContentTemplate` = leniwe tworzenie, więc start aplikacji jest szybki). Kilka `ShellContent` w jednym
`FlyoutItem` daje zakładki. `Route` to nazwa adresu strony, np. `branches`; dzięki niej przechodzę z kodu przez
`Shell.Current.GoToAsync("//branches")` zamiast trzymać referencję do strony. Nazwy tras są stałymi w
`Navigation/Routes.cs`, więc literówkę złapie kompilator, a nie użytkownik.

**50. Kiedy lista marek ładuje dane i dlaczego nie robi tego code-behind?**
`AppearingBehavior` na stronie uruchamia `LoadCommand` przy każdym pokazaniu strony (pierwsze wejście i powrót
do zakładki), więc dane są świeże. To zachowanie (Behavior) ustawione w XAML, a code-behind ma tylko
`InitializeComponent` i `BindingContext`. Ładowanie w konstruktorze ViewModelu byłoby „odpal i zapomnij” bez obsługi
błędów i bez odświeżania.

**51. Dlaczego w `BrandsViewModel` jest alias `IDispatcher`?**
MAUI ma własny `IDispatcher` (wątek UI) w globalnych usingach. Alias mówi kompilatorowi, że chodzi o nasz
dyspozytor zapytań z warstwy Application.

**52. Co to jest Template Method i gdzie go używasz?**
Klasa bazowa ustala kolejność kroków, a klasa pochodna wypełnia tylko te, które się różnią. `ListQueryBase.GetPageAsync`
zawsze robi: projekcja → szukanie → filtry → liczenie → sortowanie → strona; `BrandListQuery` podaje tylko projekcję,
kolumny do szukania i do sortowania. Tak samo `CollectionViewModel` (kiedy ładować) i `LoadPageAsync` (skąd).

**53. Czym różni się `Expression<Func<T, X>>` od `Func<T, X>`?**
`Func` to skompilowany kod, który da się tylko wykonać w C#. `Expression` to opis kodu (drzewo), który EF Core czyta
i tłumaczy na SQL. Dlatego `Projection` i kolumny sortowania są typu `Expression`: z `Func` EF musiałby pobrać całą
tabelę do pamięci i dopiero tam filtrować.

**54. Dlaczego sortowanie idzie przez białą listę?**
Z ekranu przychodzi tylko nazwa kolumny (tekst). `SortColumns` zamienia ją na nasze wyrażenie; nieznana nazwa
(np. `"Name; DROP TABLE Brand"`) wraca do sortowania domyślnego. Tekst z UI nigdy nie staje się częścią SQL – jest na to
test `GetPageAsync_UnknownSortColumn_FallsBackToName`.

**55. Jak działa wyszukiwanie z opóźnieniem i po co anulowanie?**
Każda zmiana `SearchText` anuluje poprzedni `CancellationTokenSource` i czeka 300 ms. Pisanie „Toyota” wysyła więc
jedno zapytanie, nie sześć. Anulowanie chroni też przed wyścigiem: wolna, starsza odpowiedź nie nadpisze nowszej
(test `LoadCommand_OlderSlowAnswerArrivesLast_ShowsNewerAnswer`).

**56. Generyki i `where` – przykład z projektu?**
`ListQueryBase<TEntity, TItem> where TEntity : class` – ograniczenie `class` jest potrzebne, bo `db.Set<TEntity>()`
działa tylko dla typów referencyjnych. `CollectionViewModel<TItem>` ma typowane `Items`, a niegeneryczna klasa
bazowa `CollectionViewModel` pozwala wspólnemu widokowi wiązać się z każdą listą przez `x:DataType`.

**57. Jak testujesz ViewModel, skoro projekt MAUI nie jest zwykłą biblioteką?**
Projekt `AutoHandel.Presentation.Tests` kompiluje pliki z `ViewModels/Base` jako podlinkowane źródła (ADR-025).
Te klasy używają tylko typów .NET, więc testy uruchamiają dokładnie ten kod, co aplikacja.

**58. Jakie stany ma każdy ekran listy i skąd ViewModel wie, który pokazać?**
Pięć (rozdz. 21 PDF): ładowanie, dane, pusto, brak wyników filtra, błąd. `CollectionViewModel` po zapytaniu ustawia
`State`: są wiersze → `Data`; zero wierszy i wpisane wyszukiwanie lub filtr → `NoResults` (przycisk „Wyczyść filtry”);
zero bez kryteriów → `Empty`; wyjątek → `Error` (przycisk „Spróbuj ponownie”, stare wiersze znikają). Widok wiąże się
z bool-ami `IsEmpty`, `HasNoResults`, `HasError`, bo XAML pokazuje/ukrywa kontrolkę tylko po bool.

**59. Dlaczego kody słownikowe (tinyint) są enumami w Domain, a teksty w zasobach?**
Liczba w bazie (`Type = 2`) nic nie mówi w kodzie; `PurchaseSourceType.Auction` mówi. Enum jest regułą biznesową, więc
żyje w Domain (bez zależności). Polski tekst to sprawa UI, więc jest w `AppResources.resx` pod kluczem
`PurchaseSourceTypeAuction`; test `AppResources_EveryEnumValue_HasPolishLabel` pilnuje, żeby żadnej wartości nie zabrakło.

**60. Jak lista klientów chroni PESEL?**
Projekcja czyta tylko `HasPesel = c.Pesel != null` – SQL zwraca bit, a nie zaszyfrowane bajty, więc lista nie może
niczego odszyfrować ani wypisać (ADR-018). Ekran pokazuje maskę `•••••••••••`. Szukanie po PESEL przyjdzie później
przez `PeselHash`, nigdy przez odszyfrowanie całej tabeli.
