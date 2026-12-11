/* ============================================================================
   AutoHandel – db/003_demo_data.sql
   Demo data for presentations and manual tests (light version for lab 1):
   11 vehicles in all 8 statuses, 8 customers, 5 service providers, purchases in scenarios
   Z2–Z8, one consignment vehicle (Z9), sales S1 and S2, costs, service tasks, photos,
   price history and one reservation.
   All people and companies are fictional. NIP and VIN numbers have valid check digits,
   e-mails use the reserved domain example.com, PESEL is left empty (it is encrypted by the app).
   Exchange rates: real NBP table A mid rates from the working day before the purchase.
   Tax amounts follow documentation chapters 7–8 and are rounded to grosz (half away from zero).
   Every demo vehicle has Description starting with [DEMO].
   Idempotent: if demo vehicles already exist, the script does nothing.
   Requires: 001_schema.sql, 002_reference_data.sql, 101_widen_exchange_rates.sql (6-decimal rates).
   Run: sqlcmd -S localhost -E -C -d AutoHandel -i db/003_demo_data.sql
   ============================================================================ */
USE AutoHandel;
GO
SET NOCOUNT ON;
SET XACT_ABORT ON;  -- any error rolls back the whole transaction
GO

IF EXISTS (SELECT 1 FROM dbo.Vehicle WHERE Description LIKE N'[[]DEMO]%')
BEGIN
    PRINT 'Demo data already loaded - nothing to do.';
    RETURN;
END;

-- Rates have 6 decimals (JPY 0.024677); on the old decimal(10,4) column they would be silently rounded.
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.Purchase') AND name = N'NbpRate' AND scale < 6)
BEGIN
    RAISERROR('Run db/101_widen_exchange_rates.sql before the demo data.', 16, 1);
    RETURN;
END;

BEGIN TRANSACTION;

/* ---------- Lookups from reference data (by natural key, never by hard-coded id) ---------- */
DECLARE @admin int = (SELECT AppUserId FROM dbo.AppUser WHERE Login = 'admin');

DECLARE @locYard int    = (SELECT LocationId FROM dbo.Location WHERE Name = N'Plac główny');
DECLARE @locGarage int  = (SELECT LocationId FROM dbo.Location WHERE Name = N'Garaż');
DECLARE @locService int = (SELECT LocationId FROM dbo.Location WHERE Name = N'Serwis i lakiernia partnerska');
DECLARE @locCarrier int = (SELECT LocationId FROM dbo.Location WHERE Name = N'U przewoźnika');

DECLARE @pl int = (SELECT CountryId FROM dbo.Country WHERE IsoCode = 'PL');
DECLARE @de int = (SELECT CountryId FROM dbo.Country WHERE IsoCode = 'DE');
DECLARE @jp int = (SELECT CountryId FROM dbo.Country WHERE IsoCode = 'JP');
DECLARE @us int = (SELECT CountryId FROM dbo.Country WHERE IsoCode = 'US');

DECLARE @srcMobile int  = (SELECT PurchaseSourceId FROM dbo.PurchaseSource WHERE Name = N'mobile.de');
DECLARE @srcScout int   = (SELECT PurchaseSourceId FROM dbo.PurchaseSource WHERE Name = N'AutoScout24');
DECLARE @srcOtomoto int = (SELECT PurchaseSourceId FROM dbo.PurchaseSource WHERE Name = N'Otomoto');
DECLARE @srcUss int     = (SELECT PurchaseSourceId FROM dbo.PurchaseSource WHERE Name = N'USS (Japonia)');
DECLARE @srcCopart int  = (SELECT PurchaseSourceId FROM dbo.PurchaseSource WHERE Name = N'Copart');
DECLARE @srcDealer int  = (SELECT PurchaseSourceId FROM dbo.PurchaseSource WHERE Name = N'Dealer');

DECLARE @catTransport int   = (SELECT CostCategoryId FROM dbo.CostCategory WHERE Name = N'Transport');
DECLARE @catAuction int     = (SELECT CostCategoryId FROM dbo.CostCategory WHERE Name = N'Opłata aukcyjna');
DECLARE @catCustomsAg int   = (SELECT CostCategoryId FROM dbo.CostCategory WHERE Name = N'Agencja celna');
DECLARE @catTranslation int = (SELECT CostCategoryId FROM dbo.CostCategory WHERE Name = N'Tłumaczenia');
DECLARE @catInspection int  = (SELECT CostCategoryId FROM dbo.CostCategory WHERE Name = N'Badanie techniczne');
DECLARE @catRegistration int= (SELECT CostCategoryId FROM dbo.CostCategory WHERE Name = N'Rejestracja');
DECLARE @catParts int       = (SELECT CostCategoryId FROM dbo.CostCategory WHERE Name = N'Części');
DECLARE @catMechanic int    = (SELECT CostCategoryId FROM dbo.CostCategory WHERE Name = N'Naprawa mechaniczna');
DECLARE @catPaint int       = (SELECT CostCategoryId FROM dbo.CostCategory WHERE Name = N'Lakiernictwo');
DECLARE @catDetailing int   = (SELECT CostCategoryId FROM dbo.CostCategory WHERE Name = N'Detailing');

DECLARE @z2 int = (SELECT TaxScenarioId FROM dbo.TaxScenario WHERE Code = 'Z2');
DECLARE @z3 int = (SELECT TaxScenarioId FROM dbo.TaxScenario WHERE Code = 'Z3');
DECLARE @z4 int = (SELECT TaxScenarioId FROM dbo.TaxScenario WHERE Code = 'Z4');
DECLARE @z5 int = (SELECT TaxScenarioId FROM dbo.TaxScenario WHERE Code = 'Z5');
DECLARE @z6 int = (SELECT TaxScenarioId FROM dbo.TaxScenario WHERE Code = 'Z6');
DECLARE @z7 int = (SELECT TaxScenarioId FROM dbo.TaxScenario WHERE Code = 'Z7');
DECLARE @z8 int = (SELECT TaxScenarioId FROM dbo.TaxScenario WHERE Code = 'Z8');
DECLARE @s1 int = (SELECT TaxScenarioId FROM dbo.TaxScenario WHERE Code = 'S1');
DECLARE @s2 int = (SELECT TaxScenarioId FROM dbo.TaxScenario WHERE Code = 'S2');

/* ---------- Customers (8): buyers, sellers and a consignment owner ---------- */
INSERT INTO dbo.Customer (IsCompany, FirstName, LastName, CompanyName, Nip, VatEuNumber, CountryCode, Phone, Email, Street, City, PostalCode, GdprConsent, ConsentDate)
VALUES
 (0, N'Jan',       N'Kowalski',   NULL, NULL, NULL, 'PL', '+48 600 100 201', N'jan.kowalski@example.com',     N'ul. Polna 12',          N'Nowy Targ', '34-400', 1, '2026-10-20'),
 (0, N'Anna',      N'Nowak',      NULL, NULL, NULL, 'PL', '+48 600 100 202', N'anna.nowak@example.com',       N'ul. Słoneczna 5/3',     N'Kraków',    '30-001', 1, '2026-11-03'),
 (0, N'Piotr',     N'Wiśniewski', NULL, NULL, NULL, 'PL', '+48 600 100 203', N'piotr.wisniewski@example.com', N'os. Zielone 7',         N'Myślenice', '32-400', 1, '2026-11-25'),
 (0, N'Katarzyna', N'Zielińska',  NULL, NULL, NULL, 'PL', '+48 600 100 204', N'k.zielinska@example.com',      N'ul. Krótka 2',          N'Zakopane',  '34-500', 1, '2026-12-08'),
 (1, NULL, NULL, N'Auto-Serwis Podhale Sp. z o.o.', '6771234561', 'PL6771234561', 'PL', '+48 18 200 30 01', N'biuro@autoserwis-podhale.example.com', N'ul. Fabryczna 8', N'Nowy Targ', '34-400', 1, '2026-08-01'),
 (1, NULL, NULL, N'Transbud Logistyka Sp. z o.o.',  '5269876549', 'PL5269876549', 'PL', '+48 12 300 40 02', N'flota@transbud.example.com',           N'ul. Magazynowa 21', N'Kraków', '31-501', 1, '2026-09-01'),
 (0, N'Hans',      N'Becker',     NULL, NULL, NULL, 'DE', '+49 151 2000 3001', N'hans.becker@example.com',    N'Lindenstraße 14',       N'Dresden',   '01067', 1, '2026-09-14'),
 (1, NULL, NULL, N'Autohaus Rhein GmbH',            NULL, 'DE123456789', 'DE', '+49 221 400 5002', N'verkauf@autohaus-rhein.example.com', N'Industriestraße 3', N'Köln', '50667', 1, '2026-10-19');

DECLARE @cKowalski int   = (SELECT CustomerId FROM dbo.Customer WHERE Email = N'jan.kowalski@example.com');
DECLARE @cNowak int      = (SELECT CustomerId FROM dbo.Customer WHERE Email = N'anna.nowak@example.com');
DECLARE @cWisniewski int = (SELECT CustomerId FROM dbo.Customer WHERE Email = N'piotr.wisniewski@example.com');
DECLARE @cZielinska int  = (SELECT CustomerId FROM dbo.Customer WHERE Email = N'k.zielinska@example.com');
DECLARE @cPodhale int    = (SELECT CustomerId FROM dbo.Customer WHERE Nip = '6771234561');
DECLARE @cTransbud int   = (SELECT CustomerId FROM dbo.Customer WHERE Nip = '5269876549');
DECLARE @cBecker int     = (SELECT CustomerId FROM dbo.Customer WHERE Email = N'hans.becker@example.com');
DECLARE @cRhein int      = (SELECT CustomerId FROM dbo.Customer WHERE VatEuNumber = 'DE123456789');

/* ---------- Service providers (5) ---------- */
-- Specialization: 1 mechanic, 2 body shop, 3 detailing, 4 transport, 5 customs agency, 6 translator
INSERT INTO dbo.ServiceProvider (Name, Specialization, Nip, Phone, Email, City, Rating)
VALUES
 (N'Mechanika Pojazdowa Gąsienica', 1, '9451122336', '+48 600 200 301', N'warsztat@mechanika-g.example.com', N'Nowy Targ', 5),
 (N'Lakiernia Kolor-Pro',           2, '7345566772', '+48 600 200 302', N'biuro@kolorpro.example.com',       N'Rabka-Zdrój', 4),
 (N'Detailing Blask',               3, '6793344558', '+48 600 200 303', N'kontakt@blask.example.com',        N'Nowy Targ', 5),
 (N'Trans-Lawet Sp. z o.o.',        4, '1239876502', '+48 600 200 304', N'zlecenia@translawet.example.com',  N'Kraków', 4),
 (N'Tłumacz przysięgły Maria Lis',  6, NULL,         '+48 600 200 305', N'maria.lis@example.com',            N'Nowy Targ', 5);

DECLARE @spMechanic int  = (SELECT ServiceProviderId FROM dbo.ServiceProvider WHERE Name = N'Mechanika Pojazdowa Gąsienica');
DECLARE @spPaint int     = (SELECT ServiceProviderId FROM dbo.ServiceProvider WHERE Name = N'Lakiernia Kolor-Pro');
DECLARE @spDetailing int = (SELECT ServiceProviderId FROM dbo.ServiceProvider WHERE Name = N'Detailing Blask');
DECLARE @spTransport int = (SELECT ServiceProviderId FROM dbo.ServiceProvider WHERE Name = N'Trans-Lawet Sp. z o.o.');
DECLARE @spTranslator int= (SELECT ServiceProviderId FROM dbo.ServiceProvider WHERE Name = N'Tłumacz przysięgły Maria Lis');

/* ---------- Vehicles (11), one per line; status: 1 Opportunity ... 8 Abandoned ---------- */
-- Powertrain: 1 petrol, 2 diesel, 3 HEV, 4 PHEV, 5 BEV
INSERT INTO dbo.Vehicle (VehicleModelId, LocationId, OwnerId, Vin, ModelYear, Mileage, EngineCapacityCm3, Powertrain, PowerHp, Color, Equipment, Description,
                         IsRegisteredInPoland, Status, MarketPricePln, ListPrice, MinimumPrice, PreparationBudget, IsMileageVerified, DamageHistory,
                         IntakeDate, EntryToPolandDate, IsConsignment, OwnerPayoutAmount, ConsignmentFee)
SELECT m.VehicleModelId, v.LocationId, v.OwnerId, v.Vin, v.ModelYear, v.Mileage, v.Cm3, v.Powertrain, v.Hp, v.Color, v.Equipment, v.Description,
       v.RegisteredPl, v.Status, v.Market, v.ListPrice, v.MinPrice, v.Budget, v.MileageOk, v.Damage,
       v.Intake, v.Entry, v.Consignment, v.Payout, v.Fee
FROM (VALUES
 (N'Audi', N'A4',            @locYard,    NULL,         'WAUZZZF47KA012345', 2019, 148000, 1968, 2, 190, N'Szary',     N'Virtual Cockpit, LED, Navi',      N'[DEMO] Z Niemiec od osoby prywatnej (Z5), sprzedane na marży.', 1, 7, 100000.00, 99900.00,  94000.00,  6000.00, 1, NULL, '2026-09-18', '2026-09-17', 0, NULL, NULL),
 (N'BMW', N'X5',             @locYard,    NULL,         '5UXCR6C01N9B23456', 2022,  62000, 2993, 2, 286, N'Czarny',    N'M Pakiet, panorama, HUD',         N'[DEMO] Od dealera z Niemiec na marży (§25a, Z6).',             1, 5, 295000.00, 289000.00, 272000.00, 4000.00, 1, NULL, '2026-10-27', '2026-10-26', 0, NULL, NULL),
 (N'Volkswagen', N'Golf',    @locService, NULL,         'WVWZZZCD3NW045678', 2022,  41000, 1498, 1, 150, N'Biały',     N'Life, ACC, kamera',               N'[DEMO] Od dealera z Niemiec netto, WNT (Z7). W przygotowaniu.', 0, 4, 92000.00,  NULL,      NULL,      3000.00, 1, NULL, '2026-11-20', '2026-11-19', 0, NULL, NULL),
 (N'Mazda', N'CX-5',         @locCarrier, NULL,         'JMZKF6W75N0567890', 2022,  28000, 2488, 1, 194, N'Czerwony',  N'Takumi, skóra, BOSE',             N'[DEMO] Import z Japonii z aukcji USS (Z8), w drodze statkiem.', 0, 3, 125000.00, NULL,      NULL,      2500.00, 1, NULL, NULL,         NULL,         0, NULL, NULL),
 (N'Ford', N'Mustang',       @locGarage,  NULL,         '1FA6P8CF5L5134567', 2020,  54000, 4951, 1, 450, N'Niebieski', N'GT Premium, MagneRide',           N'[DEMO] Import z USA z Copart (Z8), zarezerwowany.',            0, 6, 195000.00, 189000.00, 178000.00, 9000.00, 0, N'Uszkodzony przód (aukcja Copart), naprawiony.', '2026-11-04', '2026-10-28', 0, NULL, NULL),
 (N'Skoda', N'Octavia',      @locYard,    NULL,         'TMBJR7NX8MY078901', 2021,  98000, 1968, 2, 150, N'Srebrny',   N'Style, Matrix LED',               N'[DEMO] Od firmy w PL z fakturą VAT (Z2), sprzedana firmie (S1).', 1, 7, 108000.00, 109900.00, 104000.00, 1000.00, 1, NULL, '2026-08-11', NULL,         0, NULL, NULL),
 (N'Opel', N'Astra',         @locYard,    NULL,         'W0VZZZF36P0089012', 2023,  23000, 1199, 1, 130, N'Granatowy', N'Elegance, IntelliLux',            N'[DEMO] Od osoby prywatnej w PL (Z4, PCC 2%).',                 1, 5, 66000.00,  64900.00,  61000.00,  800.00,  1, NULL, '2026-11-03', NULL,         0, NULL, NULL),
 (N'Volvo', N'XC60',         @locYard,    NULL,         'YV1UZK1V8P1090123', 2023,  45000, 1969, 2, 197, N'Szary',     N'Plus, Harman Kardon',             N'[DEMO] Od firmy w PL na VAT-marży (Z3), świeżo kupione.',       1, 2, 165000.00, NULL,      NULL,      2000.00, 1, NULL, '2026-12-08', NULL,         0, NULL, NULL),
 (N'Toyota', N'Corolla',     @locYard,    @cWisniewski, 'SB1Z93BE9N0101234', 2022,  51000, 1798, 3, 140, N'Biały',     N'Comfort, kamera',                 N'[DEMO] Auto w komisie (Z9), właściciel: osoba prywatna.',       1, 5, 72000.00,  71000.00,  70000.00,  NULL,    1, NULL, '2026-11-25', NULL,         1, 68000.00, 3000.00),
 (N'Porsche', N'Macan',      NULL,        NULL,         'WP1ZZZ957MLB12345', 2021,  70000, 1984, 1, 265, N'Czarny',    N'Sport Chrono, Bose',              N'[DEMO] Okazja z AutoScout24 – do wyceny.',                     0, 1, 215000.00, NULL,      NULL,      NULL,    NULL, NULL, NULL,       NULL,         0, NULL, NULL),
 (N'Nissan', N'GT-R',        NULL,        NULL,         'JN1AR5EF6EM290123', 2014,  88000, 3799, 1, 550, N'Srebrny',   N'Black Edition',                   N'[DEMO] Odrzucone: szkoda ramy w raporcie aukcyjnym.',          0, 8, 260000.00, NULL,      NULL,      NULL,    0, N'Szkoda ramy (raport Copart).', NULL, NULL,  0, NULL, NULL)
) AS v (Brand, Model, LocationId, OwnerId, Vin, ModelYear, Mileage, Cm3, Powertrain, Hp, Color, Equipment, Description,
        RegisteredPl, Status, Market, ListPrice, MinPrice, Budget, MileageOk, Damage, Intake, Entry, Consignment, Payout, Fee)
JOIN dbo.Brand b ON b.Name = v.Brand
JOIN dbo.VehicleModel m ON m.BrandId = b.BrandId AND m.Name = v.Model;

DECLARE @vAudi int    = (SELECT VehicleId FROM dbo.Vehicle WHERE Vin = 'WAUZZZF47KA012345');
DECLARE @vBmw int     = (SELECT VehicleId FROM dbo.Vehicle WHERE Vin = '5UXCR6C01N9B23456');
DECLARE @vGolf int    = (SELECT VehicleId FROM dbo.Vehicle WHERE Vin = 'WVWZZZCD3NW045678');
DECLARE @vMazda int   = (SELECT VehicleId FROM dbo.Vehicle WHERE Vin = 'JMZKF6W75N0567890');
DECLARE @vMustang int = (SELECT VehicleId FROM dbo.Vehicle WHERE Vin = '1FA6P8CF5L5134567');
DECLARE @vSkoda int   = (SELECT VehicleId FROM dbo.Vehicle WHERE Vin = 'TMBJR7NX8MY078901');
DECLARE @vAstra int   = (SELECT VehicleId FROM dbo.Vehicle WHERE Vin = 'W0VZZZF36P0089012');
DECLARE @vVolvo int   = (SELECT VehicleId FROM dbo.Vehicle WHERE Vin = 'YV1UZK1V8P1090123');
DECLARE @vCorolla int = (SELECT VehicleId FROM dbo.Vehicle WHERE Vin = 'SB1Z93BE9N0101234');

/* ---------- Purchases (8) ----------
   Rates: NBP table A, working day before purchase (Polish VAT/excise rule).
   Z5 Audi:    18 500 EUR x 4.3228 = 79 971.80; excise 3.1% (<= 2000 cm3) = 2 479.13
   Z6 BMW:     41 000 EUR x 4.3702 = 179 178.20; excise 18.6% (> 2000 cm3) = 33 327.15
   Z7 Golf:    16 900 EUR x 4.4070 = 74 478.30; excise 3.1% = 2 308.83; WNT VAT 23% = 17 130.01 (neutral)
   Z8 Mazda:   CIF (2 450 000 + 130 000 + 15 000 JPY) x 0.024677 = 64 036.82; duty 0% (EU–Japan EPA, proof of origin);
               excise 18.6% x (CIF + duty) = 11 910.85; import VAT 23% x (CIF + duty + excise) = 17 467.96
   Z8 Mustang: CIF (21 500 + 1 450 + 150 USD) x 3.7998 = 87 775.38; duty 10% = 8 777.54;
               excise 18.6% = 17 958.84; import VAT 23% = 26 337.70
   Z2 Skoda:   72 000.00 net + VAT 23% 16 560.00
   Z4 Astra:   52 000.00, PCC 2% = 1 040.00 (art. 7 ust. 1 pkt 1 lit. b ustawy o PCC)
   Z3 Volvo:   148 000.00 VAT-margin invoice, no VAT to deduct */
INSERT INTO dbo.Purchase (VehicleId, SellerId, PurchaseSourceId, CountryId, TaxScenarioId, Number, PurchaseDate, SellerDocumentNumber,
                          PriceInCurrency, CurrencyCode, NbpRate, RateDate, NbpTableNumber, PricePln, InputVat, CustomsDuty, Excise, Pcc, ImportVat,
                          HasProofOfOrigin, ExciseDeadline, RegistrationDeadline)
VALUES
 (@vSkoda,   @cPodhale,  @srcDealer,  @pl, @z2, 'ZK/2026/08/001', '2026-08-10', N'FV 412/08/2026',      72000.00,   'PLN', 1.0000, '2026-08-07', NULL,             72000.00,  16560.00, 0.00,    0.00,     0.00,    0.00,     0, NULL,         NULL),
 (@vAudi,    @cBecker,   @srcMobile,  @de, @z5, 'ZK/2026/09/001', '2026-09-14', N'Kaufvertrag 14.09.2026', 18500.00, 'EUR', 4.3228, '2026-09-11', '177/A/NBP/2026', 79971.80,  0.00,     0.00,    2479.13,  0.00,    0.00,     0, '2026-10-01', '2026-10-17'),
 (@vMustang, NULL,       @srcCopart,  @us, @z8, 'ZK/2026/09/002', '2026-09-21', N'Copart lot 51234567', 21500.00,   'USD', 3.7998, '2026-09-18', '182/A/NBP/2026', 81695.70,  0.00,     8777.54, 17958.84, 0.00,    26337.70, 0, NULL,         '2026-11-27'),
 (@vMazda,   NULL,       @srcUss,     @jp, @z8, 'ZK/2026/10/001', '2026-10-05', N'USS Tokyo 30-1187',   2450000.00, 'JPY', 0.024677, '2026-10-02', '192/A/NBP/2026', 60458.65, 0.00,    0.00,    11910.85, 0.00,    17467.96, 1, NULL,         NULL),
 (@vBmw,     @cRhein,    @srcScout,   @de, @z6, 'ZK/2026/10/002', '2026-10-20', N'RE-2026-10457 §25a',  41000.00,   'EUR', 4.3702, '2026-10-19', '203/A/NBP/2026', 179178.20, 0.00,     0.00,    33327.15, 0.00,    0.00,     0, '2026-11-09', '2026-11-25'),
 (@vAstra,   @cNowak,    @srcOtomoto, @pl, @z4, 'ZK/2026/11/001', '2026-11-03', N'Umowa 03.11.2026',    52000.00,   'PLN', 1.0000, '2026-10-30', NULL,             52000.00,  0.00,     0.00,    0.00,     1040.00, 0.00,     0, NULL,         NULL),
 (@vGolf,    @cRhein,    @srcDealer,  @de, @z7, 'ZK/2026/11/002', '2026-11-16', N'RE-2026-11602',       16900.00,   'EUR', 4.4070, '2026-11-13', '221/A/NBP/2026', 74478.30,  17130.01, 0.00,    2308.83,  0.00,    0.00,     0, '2026-12-03', '2026-12-19'),
 (@vVolvo,   @cPodhale,  @srcDealer,  @pl, @z3, 'ZK/2026/12/001', '2026-12-07', N'FV-M 77/12/2026',     148000.00,  'PLN', 1.0000, '2026-12-04', NULL,             148000.00, 0.00,     0.00,    0.00,     0.00,    0.00,     0, NULL,         NULL);
-- TODO(krystian): the consignment Corolla (Z9) has no Purchase row - the PDF does not say whether a
-- consignment contract is stored as a Purchase. Confirm before the consignment module (step 4.2).

/* ---------- Service tasks (8); Type: 1 defect, 2 repair, 3 detailing, 4 modification;
              Priority: 1 low, 2 normal, 3 high; Status: 1 to do, 2 in progress, 3 done ---------- */
INSERT INTO dbo.ServiceTask (VehicleId, ServiceProviderId, Description, Type, Priority, Status, PlannedCost, ActualCost, PlannedDate, CompletedDate)
VALUES
 (@vAudi,    @spPaint,     N'Lakierowanie zderzaka i błotnika',            2, 2, 3, 600.00,  600.00,  '2026-09-22', '2026-09-23'),
 (@vAudi,    @spMechanic,  N'Klocki, tarcze, wymiana oleju',               2, 2, 3, 2500.00, 2500.00, '2026-09-21', '2026-09-21'),
 (@vBmw,     @spDetailing, N'Detailing pełny z korektą lakieru',           3, 2, 3, 1500.00, 1500.00, '2026-10-29', '2026-10-30'),
 (@vGolf,    @spMechanic,  N'Serwis olejowy i filtry',                     2, 2, 3, 800.00,  800.00,  '2026-11-24', '2026-11-24'),
 (@vGolf,    @spPaint,     N'Lakierowanie drzwi kierowcy (rysa)',          2, 3, 2, 1500.00, NULL,    '2026-12-12', NULL),
 (@vMustang, @spMechanic,  N'Naprawa przodu po szkodzie (części + montaż)', 2, 3, 3, 5000.00, 5000.00, '2026-11-06', '2026-11-12'),
 (@vMustang, @spPaint,     N'Lakierowanie maski i zderzaka',               2, 3, 3, 3000.00, 3000.00, '2026-11-13', '2026-11-16'),
 (@vMazda,   @spMechanic,  N'Przegląd po transporcie morskim',             1, 2, 1, 600.00,  NULL,    '2026-12-20', NULL);

DECLARE @tAudiPaint int    = (SELECT ServiceTaskId FROM dbo.ServiceTask WHERE VehicleId = @vAudi    AND ServiceProviderId = @spPaint);
DECLARE @tAudiMech int     = (SELECT ServiceTaskId FROM dbo.ServiceTask WHERE VehicleId = @vAudi    AND ServiceProviderId = @spMechanic);
DECLARE @tBmwDetail int    = (SELECT ServiceTaskId FROM dbo.ServiceTask WHERE VehicleId = @vBmw     AND ServiceProviderId = @spDetailing);
DECLARE @tGolfMech int     = (SELECT ServiceTaskId FROM dbo.ServiceTask WHERE VehicleId = @vGolf    AND ServiceProviderId = @spMechanic);
DECLARE @tMustangMech int  = (SELECT ServiceTaskId FROM dbo.ServiceTask WHERE VehicleId = @vMustang AND ServiceProviderId = @spMechanic);
DECLARE @tMustangPaint int = (SELECT ServiceTaskId FROM dbo.ServiceTask WHERE VehicleId = @vMustang AND ServiceProviderId = @spPaint);

/* ---------- Vehicle costs (PLN); Type: 1 part, 2 labour, 3 service, 4 fee.
              Invoiced costs: net + 23% VAT (gross amounts are round numbers). ---------- */
INSERT INTO dbo.VehicleCost (VehicleId, CostCategoryId, ServiceProviderId, ServiceTaskId, CostDate, Type, NetAmount, VatAmount, HasVatInvoice, IsVatDeductible, IsPlanned, Description)
VALUES
 -- Audi A4 (example from documentation chapter 5)
 (@vAudi,    @catTransport,    @spTransport,  NULL,             '2026-09-17', 3, 1788.62, 411.38, 1, 1, 0, N'Laweta Dresden – Nowy Targ'),
 (@vAudi,    @catTranslation,  @spTranslator, NULL,             '2026-09-18', 3, 300.00,  0.00,   0, 0, 0, N'Tłumaczenie umowy i dowodu'),
 (@vAudi,    @catInspection,   NULL,          NULL,             '2026-09-19', 4, 149.00,  0.00,   0, 0, 0, N'Badanie techniczne'),
 (@vAudi,    @catRegistration, NULL,          NULL,             '2026-09-30', 4, 151.00,  0.00,   0, 0, 0, N'Tablice, dowód, karta'),
 (@vAudi,    @catPaint,        @spPaint,      @tAudiPaint,      '2026-09-23', 3, 487.80,  112.20, 1, 1, 0, N'Zderzak i błotnik'),
 (@vAudi,    @catParts,        @spMechanic,   @tAudiMech,       '2026-09-21', 1, 1056.91, 243.09, 1, 1, 0, N'Klocki, tarcze, olej'),
 (@vAudi,    @catMechanic,     @spMechanic,   @tAudiMech,       '2026-09-21', 2, 975.61,  224.39, 1, 1, 0, N'Robocizna'),
 (@vAudi,    @catDetailing,    @spDetailing,  NULL,             '2026-09-24', 3, 1463.41, 336.59, 1, 1, 0, N'Detailing przed sprzedażą'),
 -- BMW X5
 (@vBmw,     @catTransport,    @spTransport,  NULL,             '2026-10-26', 3, 2032.52, 467.48, 1, 1, 0, N'Laweta Köln – Nowy Targ'),
 (@vBmw,     @catTranslation,  @spTranslator, NULL,             '2026-10-27', 3, 250.00,  0.00,   0, 0, 0, N'Tłumaczenie faktury'),
 (@vBmw,     @catInspection,   NULL,          NULL,             '2026-10-28', 4, 149.00,  0.00,   0, 0, 0, N'Badanie techniczne'),
 (@vBmw,     @catDetailing,    @spDetailing,  @tBmwDetail,      '2026-10-30', 3, 1219.51, 280.49, 1, 1, 0, N'Detailing pełny'),
 -- VW Golf
 (@vGolf,    @catTransport,    @spTransport,  NULL,             '2026-11-19', 3, 2032.52, 467.48, 1, 1, 0, N'Laweta Köln – Nowy Targ'),
 (@vGolf,    @catMechanic,     @spMechanic,   @tGolfMech,       '2026-11-24', 2, 650.41,  149.59, 1, 1, 0, N'Serwis olejowy'),
 (@vGolf,    @catPaint,        @spPaint,      NULL,             '2026-12-12', 3, 1219.51, 280.49, 1, 1, 1, N'Plan: lakierowanie drzwi'),
 -- Mazda CX-5 (planned import costs)
 (@vMazda,   @catTransport,    NULL,          NULL,             '2026-12-15', 3, 4200.00, 0.00,   0, 0, 1, N'Plan: statek RoRo Jokohama – Gdynia'),
 (@vMazda,   @catCustomsAg,    NULL,          NULL,             '2026-12-16', 3, 975.61,  224.39, 1, 1, 1, N'Plan: odprawa celna w Gdyni'),
 -- Ford Mustang
 (@vMustang, @catAuction,      NULL,          NULL,             '2026-09-21', 4, 3990.00, 0.00,   0, 0, 0, N'Opłata aukcyjna Copart (1 050 USD)'),
 (@vMustang, @catTransport,    NULL,          NULL,             '2026-10-28', 3, 6800.00, 0.00,   0, 0, 0, N'Kontener USA – Bremerhaven + laweta'),
 (@vMustang, @catCustomsAg,    NULL,          NULL,             '2026-10-27', 3, 1219.51, 280.49, 1, 1, 0, N'Odprawa celna SAD'),
 (@vMustang, @catMechanic,     @spMechanic,   @tMustangMech,    '2026-11-12', 1, 4065.04, 934.96, 1, 1, 0, N'Części i montaż przodu'),
 (@vMustang, @catPaint,        @spPaint,      @tMustangPaint,   '2026-11-16', 3, 2439.02, 560.98, 1, 1, 0, N'Maska i zderzak'),
 -- Skoda Octavia, Opel Astra
 (@vSkoda,   @catDetailing,    @spDetailing,  NULL,             '2026-08-12', 3, 650.41,  149.59, 1, 1, 0, N'Detailing przed sprzedażą'),
 (@vAstra,   @catDetailing,    @spDetailing,  NULL,             '2026-11-05', 3, 406.50,  93.50,  1, 1, 0, N'Mycie i pranie tapicerki');

/* ---------- Sales documents (2) ----------
   S1 Skoda: 109 900.00 gross; net = 109 900 / 1.23 = 89 349.59; VAT 20 550.41.
   S2 Audi:  margin = 99 900.00 - 79 971.80 = 19 928.20; VAT 23/123 of margin = 3 726.41 (art. 120 ustawy o VAT).
   Kind: 1 VAT invoice, 2 margin-scheme invoice; PaymentMethod 2 transfer; KsefStatus 1 = to send (sending: phase 9). */
INSERT INTO dbo.SalesDocument (VehicleId, BuyerId, TaxScenarioId, Number, Kind, SaleDate, GrossPrice, NetAmount, VatAmount, Margin,
                               PaymentMethod, PaymentDueDate, IsPaid, KsefStatus)
VALUES
 (@vSkoda, @cTransbud, @s1, 'FV/2026/09/001', 1, '2026-09-05', 109900.00, 89349.59, 20550.41, NULL,     2, '2026-09-19', 1, 1),
 (@vAudi,  @cKowalski, @s2, 'FV/2026/10/001', 2, '2026-10-25', 99900.00,  96173.59, 3726.41,  19928.20, 2, '2026-10-25', 1, 1);

/* ---------- Reservation (Mustang) ---------- */
INSERT INTO dbo.Reservation (VehicleId, CustomerId, DateFrom, DateTo, Deposit, IsRefundable, Status)
VALUES (@vMustang, @cZielinska, '2026-12-08', '2026-12-15', 5000.00, 0, 1);

/* ---------- Price history ---------- */
INSERT INTO dbo.PriceHistory (VehicleId, ChangedAt, OldPrice, NewPrice, Reason, ChangedById)
VALUES
 (@vSkoda,   '2026-08-13 09:00:00', NULL,      109900.00, N'Wystawienie do sprzedaży', @admin),
 (@vAudi,    '2026-09-25 09:00:00', NULL,      99900.00,  N'Wystawienie do sprzedaży', @admin),
 (@vBmw,     '2026-11-02 09:00:00', NULL,      299000.00, N'Wystawienie do sprzedaży', @admin),
 (@vBmw,     '2026-12-02 09:00:00', 299000.00, 289000.00, N'Obniżka po 30 dniach na placu', @admin),
 (@vAstra,   '2026-11-06 09:00:00', NULL,      64900.00,  N'Wystawienie do sprzedaży', @admin),
 (@vMustang, '2026-11-18 09:00:00', NULL,      189000.00, N'Wystawienie do sprzedaży', @admin),
 (@vCorolla, '2026-11-26 09:00:00', NULL,      71000.00,  N'Wystawienie (komis: 68 000 dla właściciela + 3 000 prowizji)', @admin);

/* ---------- Photos (paths to sample files; files are added in step 5.6) ---------- */
INSERT INTO dbo.VehiclePhoto (VehicleId, FilePath, ThumbnailPath, SortOrder, IsMain, IsDamage, Caption)
SELECT v.VehicleId, N'demo/photos/' + v.Vin + N'-' + p.Suffix + N'.jpg', N'demo/photos/thumbs/' + v.Vin + N'-' + p.Suffix + N'.jpg',
       p.SortOrder, p.IsMain, 0, p.Caption
FROM dbo.Vehicle v
CROSS JOIN (VALUES (N'01', 1, 1, N'Przód'), (N'02', 2, 0, N'Wnętrze')) AS p (Suffix, SortOrder, IsMain, Caption)
WHERE v.VehicleId IN (@vAudi, @vBmw, @vMustang, @vSkoda, @vAstra, @vCorolla);

INSERT INTO dbo.VehiclePhoto (VehicleId, FilePath, ThumbnailPath, SortOrder, IsMain, IsDamage, Caption)
VALUES (@vMustang, N'demo/photos/1FA6P8CF5L5134567-damage.jpg', N'demo/photos/thumbs/1FA6P8CF5L5134567-damage.jpg', 3, 0, 1, N'Uszkodzenie przodu z aukcji');

COMMIT TRANSACTION;
PRINT 'AutoHandel demo data loaded.';
GO
