# Naming map: documentation (Polish) → code (English)

The PDF documentation (`docs/AutoHandel-dokumentacja.pdf`) uses Polish identifiers. The code, database and
commits use the English names below. When the PDF names a Polish class or table, use its English equivalent.
Polish legal/tax terms without a good English equivalent stay as they are: `Nip`, `Pesel`, `Regon`, `Pcc`,
`Ksef`, `Akc-U` (`AkcU` in code), document prefixes `ZK`, `FV`, `FM`, `UM`, `KP`, `KW`.
User-facing texts stay Polish (resource file `Resources/Strings/AppResources.resx`).

## Tables (33)
| Polish (PDF) | English (code/DB) | | Polish (PDF) | English (code/DB) |
|---|---|---|---|---|
| Marka | Brand | | DziennikZmian | AuditLog |
| Kraj | Country | | EtapRejestracji | RegistrationStep |
| Oddzial | Branch | | Zalacznik | Attachment |
| Klient | Customer | | Rezerwacja | Reservation |
| ZrodloZakupu | PurchaseSource | | Wydarzenie | CalendarEvent |
| Uslugodawca | ServiceProvider | | Zapytanie | CustomerInquiry |
| KategoriaKosztu | CostCategory | | Zamiana | TradeIn |
| ScenariuszPodatkowy | TaxScenario | | Reklamacja | Complaint |
| UstawienieFirmy | CompanySetting | | Rozrachunek | Settlement |
| Lokalizacja | Location | | Platnosc | Payment |
| Uzytkownik | AppUser | | OperacjaKasowa | CashTransaction |
| Model | VehicleModel | | KosztStaly | FixedCost |
| Pojazd | Vehicle | | CelSprzedazowy | SalesTarget |
| Zakup | Purchase | | Powiadomienie | Notification |
| ZadanieSerwisowe | ServiceTask | | ZdjeciePojazdu | VehiclePhoto |
| Koszt | VehicleCost | | HistoriaCeny | PriceHistory |
| DokumentSprzedazy | SalesDocument | | | |

Columns: full list in `db/001_schema.sql` (generated from `db/generate_schema.py`). Common ones:
`Id<Tabela>` → `<Table>Id`, `CzyAktywny` → `IsActive`, `DataUtworzenia` → `CreatedAt`, `DataZmiany` → `UpdatedAt`,
`Wersja` → `RowVersion`, `Nazwa` → `Name`, `Opis` → `Description`, `Status` → `Status`, `Typ` → `Type`,
`Rodzaj` → `Kind`, `Numer` → `Number`, `KodWaluty` → `CurrencyCode`, `KursNBP` → `NbpRate`,
`KwotaNetto` → `NetAmount`, `Vat` → `VatAmount`, `CenaWystawienia` → `ListPrice`, `CenaMinimalna` → `MinimumPrice`,
`Rocznik` → `ModelYear`, `Przebieg` → `Mileage`, `RodzajNapedu` → `Powertrain`, `CzyKomis` → `IsConsignment`,
`IdWlasciciela` → `OwnerId`, `IdSprzedajacego` → `SellerId`, `IdNabywcy` → `BuyerId`, `Clo` → `CustomsDuty`,
`Akcyza` → `Excise`, `VatImportowy` → `ImportVat`, `CzyDowodPochodzenia` → `HasProofOfOrigin`.

## Enums
- `VehicleStatus`: Okazja → `Opportunity`, Kupione → `Purchased`, WTransporcie → `InTransit`,
  WPrzygotowaniu → `InPreparation`, NaSprzedaz → `ForSale`, Zarezerwowane → `Reserved`, Sprzedane → `Sold`,
  Odpuszczona → `Abandoned` (values 1–8).
- `Powertrain`: Petrol, Diesel, Hev, Phev, Bev. Tax scenario codes stay `Z1–Z9` (purchase) and `S1–S5` (sale).

## Classes and folders
| Polish (PDF) | English (code) |
|---|---|
| Wynik, Wynik&lt;T&gt;, Blad | Result, Result&lt;T&gt;, Error |
| Pieniadz, KursWaluty, Pojemnosc, NumerVatUe | Money, ExchangeRate, EngineCapacity, VatEuNumber (Vin, Nip, Pesel unchanged) |
| MaszynaStanowPojazdu | VehicleStateMachine |
| SilnikPodatkowy, IScenariuszZakupu, IScenariuszSprzedazy | TaxEngine, IPurchaseScenario, ISaleScenario |
| TabelaStawekAkcyzy | ExciseRateTable |
| KalkulatorImportu, KalkulatorZysku, OcenaOkazji, SugerowanaCena | ImportCostCalculator, ProfitCalculator, DealScore, PriceSuggestion |
| RozliczenieKomisu, RegulyAlertow | ConsignmentSettlement, AlertRules |
| Pojazd.Zachowanie.cs | Vehicle.Behavior.cs |
| IObslugaPolecenia, IObslugaZapytania, IDyspozytor | ICommandHandler, IQueryHandler, IDispatcher |
| dekoratory: Logowanie, Autoryzacja, Walidacja | LoggingDecorator, AuthorizationDecorator, ValidationDecorator |
| KupPojazdPolecenie / KupPojazdHandler | PurchaseVehicleCommand / PurchaseVehicleHandler |
| KryteriaListy, StronaWynikow, IZapytaniaListy&lt;T&gt; | ListCriteria, PagedResult&lt;T&gt;, IListQuery&lt;T&gt; |
| PojazdForView (wykład: XxxForView) | VehicleListItem |
| IJednostkaPracy, INumerator, IZegar, IBiezacyUzytkownik, IHaslo | IUnitOfWork, IDocumentNumberGenerator, IClock, ICurrentUser, IPasswordHasher |
| IKursyWalut, IRejestrFirm, IBialaLista, IWeryfikacjaVatUe, IDekoderVin | IExchangeRateProvider, ICompanyRegistry, IVatWhiteList, IVatEuValidator, IVinDecoder |
| IGeneratorDokumentow, IEksportArkuszy, IWysylkaEmail, IKsef, IMagazynPlikow | IDocumentGenerator, ISpreadsheetExporter, IEmailSender, IKsefClient, IFileStorage |
| ZnacznikiCzasu-, MiekkieUsuwanie-, AudytInterceptor | TimestampInterceptor, SoftDeleteInterceptor, AuditInterceptor |
| Numerator | DocumentNumberGenerator |
| ViewModelBase, KolekcjaViewModel&lt;T&gt;, ObiektViewModel&lt;T&gt;, KreatorViewModel | ViewModelBase, CollectionViewModel&lt;T&gt;, ItemViewModel&lt;T&gt;, WizardViewModel |
| OpisTabeli | TableDescriptor |
| INawigacja, IDialogi | INavigationService, IDialogService |
| KartaKpi, PlakietkaStatusu, KartaAuta, PoleKwoty, WyborKlienta, PustyStan, PasekFiltrow | KpiCard, StatusBadge, VehicleCard, MoneyEntry, CustomerPicker, EmptyState, FilterBar |
| Encje/, WartosciObiekty/, Podatki/, Kalkulacje/, Reguly/, Wspolne/ | Entities/, ValueObjects/, Taxes/, Calculations/, Rules/, Common/ |
| Abstrakcje/, Integracje/, Dokumenty/, Pliki/, Bezpieczenstwo/, Czas/ | Abstractions/, Integrations/, Documents/, Files/, Security/, Time/ |
| Nawigacja/, Dialogi/, ViewModels/Abstract/ | Navigation/, Dialogs/, ViewModels/Base/ |
| Tokeny: Tlo, Karta, TekstGlowny, TekstPomocniczy, Akcent, Zysk, Uwaga, Strata | Background, Surface, TextPrimary, TextSecondary, Accent, Profit, Warning, Loss |

Lecture mapping for oral questions: `CollectionViewModel<T>` = lecture `KolekcjaViewModel`,
`ItemViewModel<T>` = lecture `ObiektViewModel`, `VehicleListItem` = lecture `XxxForView`.
