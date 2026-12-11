/* ============================================================================
   AutoHandel – db/002_reference_data.sql
   Reference data required by the application (not demo data).
   Idempotent: inserts only missing rows (by natural key). Display values are Polish (UI language).
   Requires: 001_schema.sql.
   ============================================================================ */
USE AutoHandel;
GO
SET NOCOUNT ON;
GO

/* ---------- Tax scenarios (documentation chapter 7) ---------- */
INSERT INTO dbo.TaxScenario (Code, Name, Kind, HasCustomsDuty, HasExcise, HasPcc, HasImportVat, IsVatDeductible, VatRate, IsMarginScheme, RequiresVatEu, Notes)
SELECT v.Code, v.Name, v.Kind, v.Duty, v.Excise, v.Pcc, v.ImportVat, v.Deductible, v.Rate, v.Margin, v.VatEu, v.Notes
FROM (VALUES
 ('Z1', N'Nowe od dealera w PL',               1, 0,0,0,0, 1, 23.00, 0, 0, N'Faktura VAT 23%. Akcyzę zapłacił dealer. Sprzedaż: S1.'),
 ('Z2', N'Używane od firmy w PL (VAT)',        1, 0,0,0,0, 1, 23.00, 0, 0, N'Faktura VAT 23%, pełne odliczenie. Sprzedaż: S1.'),
 ('Z3', N'Używane od firmy w PL (VAT-marża)',  1, 0,0,0,0, 0, NULL,  1, 0, N'Faktura VAT-marża, bez odliczenia. Sprzedaż: S2.'),
 ('Z4', N'Od osoby prywatnej w PL',            1, 0,0,1,0, 0, NULL,  1, 0, N'Umowa kupna-sprzedaży, PCC 2% (PCC-3 w 14 dni). Sprzedaż: S2.'),
 ('Z5', N'Od osoby prywatnej z UE',            1, 0,1,0,0, 0, NULL,  1, 0, N'Umowa, akcyza (AKC-U w 14 dni od wjazdu). Sprzedaż: S2.'),
 ('Z6', N'Od dealera z UE na marży',           1, 0,1,0,0, 0, NULL,  1, 0, N'Faktura z adnotacją o marży (np. DE §25a), akcyza. Sprzedaż: S2.'),
 ('Z7', N'Od dealera z UE netto (WNT)',        1, 0,1,0,0, 1, 23.00, 0, 1, N'Faktura 0% (WDT u sprzedawcy), akcyza + VAT 23% od WNT neutralnie. Sprzedaż: S1.'),
 ('Z8', N'Import spoza UE',                    1, 1,1,0,1, 1, 23.00, 0, 0, N'Zgłoszenie celne (SAD): cło 10% od CIF (0% z dowodem pochodzenia), akcyza, VAT importowy 23%. Sprzedaż: S1.'),
 ('Z9', N'Auto przyjęte w komis',              1, 0,0,0,0, 0, NULL,  0, 0, N'Umowa komisu, auto nie jest własnością firmy, zysk = prowizja.'),
 ('S1', N'Sprzedaż krajowa (VAT 23%)',         2, 0,0,0,0, 0, 23.00, 0, 0, N'Auto kupione z odliczeniem VAT (Z1, Z2, Z7, Z8). Faktura VAT w KSeF.'),
 ('S2', N'Sprzedaż krajowa na marży',          2, 0,0,0,0, 0, 23.00, 1, 0, N'VAT 23/123 od marży. Auto kupione bez VAT (Z3–Z6, komis). FA(3): P_PMarzy_3_1.'),
 ('S3', N'Sprzedaż firmie z UE (WDT)',         2, 0,0,0,0, 0, 0.00,  0, 1, N'0% przy ważnym VAT-UE nabywcy (VIES) i dowodach wywozu; nie dla aut z procedury marży.'),
 ('S4', N'Eksport poza UE',                    2, 0,0,0,0, 0, 0.00,  0, 0, N'0% z potwierdzeniem wywozu z urzędu celnego.'),
 ('S5', N'Sprzedaż osobie prywatnej z UE',     2, 0,0,0,0, 0, 23.00, 0, 0, N'Jak w kraju; wyjątek: nowy środek transportu zawsze jako WDT.')
) AS v (Code, Name, Kind, Duty, Excise, Pcc, ImportVat, Deductible, Rate, Margin, VatEu, Notes)
WHERE NOT EXISTS (SELECT 1 FROM dbo.TaxScenario s WHERE s.Code = v.Code);
GO

/* ---------- Countries (chapter 8). Zone: 1 EU, 2 EFTA/EEA, 3 non-EU.
   Transport costs and delivery times are estimates, editable in the app. ---------- */
INSERT INTO dbo.Country (Name, IsoCode, Zone, CurrencyCode, DefaultDutyRate, HasPreferentialAgreement, IsLeftHandTraffic, TypicalTransport, EstimatedTransportCost, DeliveryDays)
SELECT v.Name, v.Iso, v.Zone, v.Currency, v.Duty, v.Pref, v.LeftHand, v.Transport, v.Cost, v.Days
FROM (VALUES
 (N'Polska',           'PL', 1, 'PLN',  0.00, 0, 0, N'własny dojazd / laweta',     500.00,  2),
 (N'Niemcy',           'DE', 1, 'EUR',  0.00, 0, 0, N'laweta / na kołach',         2500.00,  5),
 (N'Francja',          'FR', 1, 'EUR',  0.00, 0, 0, N'laweta',                     4000.00,  7),
 (N'Belgia',           'BE', 1, 'EUR',  0.00, 0, 0, N'laweta',                     3500.00,  6),
 (N'Holandia',         'NL', 1, 'EUR',  0.00, 0, 0, N'laweta',                     3300.00,  6),
 (N'Włochy',           'IT', 1, 'EUR',  0.00, 0, 0, N'laweta',                     4500.00,  8),
 (N'Austria',          'AT', 1, 'EUR',  0.00, 0, 0, N'laweta / na kołach',         2800.00,  5),
 (N'Dania',            'DK', 1, 'DKK',  0.00, 0, 0, N'laweta',                     3500.00,  6),
 (N'Szwecja',          'SE', 1, 'SEK',  0.00, 0, 0, N'laweta + prom',              4000.00,  8),
 (N'Czechy',           'CZ', 1, 'CZK',  0.00, 0, 0, N'na kołach',                  1500.00,  3),
 (N'Szwajcaria',       'CH', 2, 'CHF', 10.00, 1, 0, N'laweta + odprawa',           4500.00, 10),
 (N'Norwegia',         'NO', 2, 'NOK', 10.00, 1, 0, N'laweta + prom + odprawa',    5500.00, 12),
 (N'Wielka Brytania',  'GB', 3, 'GBP', 10.00, 1, 1, N'laweta + prom + odprawa',    5500.00, 12),
 (N'USA',              'US', 3, 'USD', 10.00, 0, 0, N'kontener do Bremerhaven/Gdyni', 9000.00, 45),
 (N'Kanada',           'CA', 3, 'CAD', 10.00, 1, 0, N'kontener',                   10000.00, 50),
 (N'Japonia',          'JP', 3, 'JPY', 10.00, 1, 1, N'statek RoRo / kontener',     8000.00, 60),
 (N'Chiny',            'CN', 3, 'CNY', 10.00, 0, 0, N'kontener / kolej',           9000.00, 45),
 (N'Zjednoczone Emiraty Arabskie', 'AE', 3, 'AED', 10.00, 0, 0, N'kontener',       8500.00, 35)
) AS v (Name, Iso, Zone, Currency, Duty, Pref, LeftHand, Transport, Cost, Days)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Country k WHERE k.IsoCode = v.Iso);
GO

/* ---------- Cost categories ---------- */
INSERT INTO dbo.CostCategory (Name, IsTax, IncludedInMargin, SortOrder)
SELECT v.Name, v.IsTax, v.InMargin, v.SortOrder
FROM (VALUES
 (N'Transport', 0, 1, 10), (N'Opłata aukcyjna', 0, 1, 20), (N'Prowizja pośrednika', 0, 1, 30),
 (N'Agencja celna', 0, 1, 40), (N'Cło', 1, 1, 50), (N'Akcyza', 1, 1, 60), (N'PCC', 1, 1, 70),
 (N'VAT importowy', 1, 0, 80), (N'Tłumaczenia', 0, 1, 90), (N'Badanie techniczne', 0, 1, 100),
 (N'Rejestracja', 0, 1, 110), (N'Części', 0, 1, 120), (N'Naprawa mechaniczna', 0, 1, 130),
 (N'Lakiernictwo', 0, 1, 140), (N'Detailing', 0, 1, 150), (N'Opony', 0, 1, 160),
 (N'Ogłoszenia', 0, 1, 170), (N'Ubezpieczenie', 0, 1, 180), (N'Paliwo', 0, 1, 190), (N'Inne', 0, 1, 999)
) AS v (Name, IsTax, InMargin, SortOrder)
WHERE NOT EXISTS (SELECT 1 FROM dbo.CostCategory k WHERE k.Name = v.Name);
GO

/* ---------- Purchase sources. Type: 1 portal, 2 auction, 3 dealer, 4 private ---------- */
INSERT INTO dbo.PurchaseSource (Name, Type, CommissionPercent, Website)
SELECT v.Name, v.Type, v.Commission, v.Website
FROM (VALUES
 (N'mobile.de', 1, NULL, N'https://www.mobile.de'), (N'AutoScout24', 1, NULL, N'https://www.autoscout24.com'),
 (N'Otomoto', 1, NULL, N'https://www.otomoto.pl'), (N'OLX', 1, NULL, N'https://www.olx.pl'),
 (N'USS (Japonia)', 2, 5.00, N'https://www.ussnet.co.jp'), (N'Copart', 2, 8.00, N'https://www.copart.com'),
 (N'IAAI', 2, 8.00, N'https://www.iaai.com'), (N'BCA', 2, 3.00, N'https://www.bca.com'),
 (N'Autorola', 2, 3.00, N'https://www.autorola.eu'), (N'Dealer', 3, NULL, NULL),
 (N'Leasing / flota', 3, NULL, NULL), (N'Prywatnie', 4, NULL, NULL)
) AS v (Name, Type, Commission, Website)
WHERE NOT EXISTS (SELECT 1 FROM dbo.PurchaseSource z WHERE z.Name = v.Name);
GO

/* ---------- Brands ---------- */
INSERT INTO dbo.Brand (Name, CountryOfOrigin)
SELECT v.Name, v.Country
FROM (VALUES
 (N'Audi', N'Niemcy'), (N'BMW', N'Niemcy'), (N'Mercedes-Benz', N'Niemcy'), (N'Volkswagen', N'Niemcy'),
 (N'Porsche', N'Niemcy'), (N'Opel', N'Niemcy'), (N'Skoda', N'Czechy'), (N'Seat', N'Hiszpania'),
 (N'Cupra', N'Hiszpania'), (N'Renault', N'Francja'), (N'Peugeot', N'Francja'), (N'Citroen', N'Francja'),
 (N'Fiat', N'Włochy'), (N'Alfa Romeo', N'Włochy'), (N'Volvo', N'Szwecja'), (N'Toyota', N'Japonia'),
 (N'Lexus', N'Japonia'), (N'Honda', N'Japonia'), (N'Mazda', N'Japonia'), (N'Nissan', N'Japonia'),
 (N'Subaru', N'Japonia'), (N'Mitsubishi', N'Japonia'), (N'Hyundai', N'Korea Południowa'), (N'Kia', N'Korea Południowa'),
 (N'Ford', N'USA'), (N'Tesla', N'USA'), (N'Jeep', N'USA'), (N'Dodge', N'USA'), (N'Chevrolet', N'USA'),
 (N'Land Rover', N'Wielka Brytania'), (N'BYD', N'Chiny'), (N'MG', N'Chiny')
) AS v (Name, Country)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Brand m WHERE m.Name = v.Name);
GO

/* ---------- Models. BodyType: 1 sedan, 2 estate, 3 hatchback, 4 SUV, 5 coupe, 6 convertible, 7 van, 8 pickup ---------- */
INSERT INTO dbo.VehicleModel (BrandId, Name, Generation, BodyType, YearFrom, YearTo)
SELECT m.BrandId, v.Model, v.Gen, v.Body, v.YearFrom, v.YearTo
FROM (VALUES
 (N'Audi', N'A4', N'B9', 1, 2015, NULL), (N'Audi', N'A6', N'C8', 1, 2018, NULL), (N'Audi', N'Q5', N'FY', 4, 2017, NULL), (N'Audi', N'Q7', N'4M', 4, 2015, NULL),
 (N'BMW', N'Seria 3', N'G20', 1, 2019, NULL), (N'BMW', N'Seria 5', N'G30', 1, 2017, 2023), (N'BMW', N'X3', N'G01', 4, 2017, NULL), (N'BMW', N'X5', N'G05', 4, 2018, NULL),
 (N'Mercedes-Benz', N'Klasa C', N'W206', 1, 2021, NULL), (N'Mercedes-Benz', N'Klasa E', N'W213', 1, 2016, 2023), (N'Mercedes-Benz', N'GLC', N'X254', 4, 2022, NULL),
 (N'Volkswagen', N'Golf', N'VIII', 3, 2019, NULL), (N'Volkswagen', N'Passat', N'B8', 2, 2014, 2023), (N'Volkswagen', N'Tiguan', N'II', 4, 2016, 2024), (N'Volkswagen', N'ID.4', NULL, 4, 2021, NULL),
 (N'Porsche', N'Macan', NULL, 4, 2014, NULL), (N'Porsche', N'Cayenne', N'III', 4, 2017, NULL),
 (N'Opel', N'Astra', N'L', 3, 2021, NULL), (N'Opel', N'Insignia', N'B', 1, 2017, 2022),
 (N'Skoda', N'Octavia', N'IV', 2, 2020, NULL), (N'Skoda', N'Superb', N'III', 2, 2015, 2023), (N'Skoda', N'Kodiaq', N'I', 4, 2016, 2024),
 (N'Seat', N'Leon', N'IV', 3, 2020, NULL), (N'Cupra', N'Formentor', NULL, 4, 2020, NULL),
 (N'Renault', N'Megane', N'IV', 3, 2016, 2023), (N'Peugeot', N'308', N'III', 3, 2021, NULL), (N'Peugeot', N'3008', N'II', 4, 2016, 2023), (N'Citroen', N'C5 Aircross', NULL, 4, 2018, NULL),
 (N'Fiat', N'500', NULL, 3, 2007, NULL), (N'Alfa Romeo', N'Giulia', NULL, 1, 2016, NULL),
 (N'Volvo', N'XC60', N'II', 4, 2017, NULL), (N'Volvo', N'XC90', N'II', 4, 2015, NULL), (N'Volvo', N'V60', N'II', 2, 2018, NULL),
 (N'Toyota', N'Corolla', N'E210', 3, 2018, NULL), (N'Toyota', N'RAV4', N'XA50', 4, 2018, NULL), (N'Toyota', N'Land Cruiser', N'J250', 4, 2023, NULL), (N'Toyota', N'Prius', N'XW60', 3, 2022, NULL),
 (N'Lexus', N'RX', N'AL30', 4, 2022, NULL), (N'Lexus', N'NX', N'AZ20', 4, 2021, NULL),
 (N'Honda', N'Civic', N'XI', 3, 2021, NULL), (N'Honda', N'CR-V', N'VI', 4, 2022, NULL),
 (N'Mazda', N'CX-5', N'II', 4, 2017, NULL), (N'Mazda', N'MX-5', N'ND', 6, 2015, NULL),
 (N'Nissan', N'Qashqai', N'III', 4, 2021, NULL), (N'Nissan', N'GT-R', N'R35', 5, 2007, NULL),
 (N'Subaru', N'Forester', N'V', 4, 2018, NULL), (N'Mitsubishi', N'Outlander', N'IV', 4, 2021, NULL),
 (N'Hyundai', N'Tucson', N'IV', 4, 2020, NULL), (N'Kia', N'Sportage', N'V', 4, 2021, NULL), (N'Kia', N'EV6', NULL, 4, 2021, NULL),
 (N'Ford', N'Mustang', N'VI', 5, 2015, 2023), (N'Ford', N'F-150', N'XIV', 8, 2020, NULL), (N'Ford', N'Focus', N'IV', 3, 2018, 2025),
 (N'Tesla', N'Model 3', NULL, 1, 2017, NULL), (N'Tesla', N'Model Y', NULL, 4, 2020, NULL),
 (N'Jeep', N'Grand Cherokee', N'WL', 4, 2021, NULL), (N'Dodge', N'Challenger', NULL, 5, 2008, 2023), (N'Dodge', N'RAM 1500', NULL, 8, 2019, NULL),
 (N'Chevrolet', N'Camaro', N'VI', 5, 2016, 2024),
 (N'Land Rover', N'Range Rover Sport', N'III', 4, 2022, NULL), (N'Land Rover', N'Defender', NULL, 4, 2020, NULL),
 (N'BYD', N'Seal', NULL, 1, 2023, NULL), (N'MG', N'MG4', NULL, 3, 2022, NULL)
) AS v (Brand, Model, Gen, Body, YearFrom, YearTo)
JOIN dbo.Brand m ON m.Name = v.Brand
WHERE NOT EXISTS (SELECT 1 FROM dbo.VehicleModel x WHERE x.BrandId = m.BrandId AND x.Name = v.Model);
GO

/* ---------- Branch, locations, administrator ---------- */
IF NOT EXISTS (SELECT 1 FROM dbo.Branch)
    INSERT INTO dbo.Branch (Name, NumberingPrefix) VALUES (N'Oddział główny', NULL);
GO
DECLARE @branch int = (SELECT MIN(BranchId) FROM dbo.Branch);
INSERT INTO dbo.Location (BranchId, Name, Type)
SELECT @branch, v.Name, v.Type
FROM (VALUES (N'Plac główny', 1), (N'Garaż', 2), (N'Serwis i lakiernia partnerska', 3), (N'Port Gdynia', 4), (N'U przewoźnika', 5)) AS v (Name, Type)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Location l WHERE l.Name = v.Name);
-- The administrator password is set by the application on first start (PasswordHash = NULL).
IF NOT EXISTS (SELECT 1 FROM dbo.AppUser WHERE Login = 'admin')
    INSERT INTO dbo.AppUser (BranchId, Login, FullName, Role) VALUES (@branch, 'admin', N'Administrator', 5);
GO

/* ---------- Company settings (key-value). Company data is filled in on the Settings screen. ---------- */
INSERT INTO dbo.CompanySetting (SettingKey, SettingValue, Description)
SELECT v.SettingKey, v.SettingValue, v.Description
FROM (VALUES
 ('Company.Name', N'', N'Pełna nazwa firmy na dokumentach'),
 ('Company.Nip', N'', N'NIP firmy'),
 ('Company.VatEuNumber', N'', N'Numer VAT-UE (WNT, WDT)'),
 ('Company.Address', N'', N'Adres siedziby'),
 ('Company.BankAccount', N'', N'Rachunek do faktur (biała lista)'),
 ('Numbering.Purchase', N'ZK/{YYYY}/{MM}/{NNN}', N'Wzór numeru zakupu'),
 ('Numbering.Invoice', N'FV/{YYYY}/{MM}/{NNN}', N'Wzór numeru faktury'),
 ('Numbering.MarginInvoice', N'FM/{YYYY}/{MM}/{NNN}', N'Wzór numeru faktury VAT-marża'),
 ('Numbering.Contract', N'UM/{YYYY}/{MM}/{NNN}', N'Wzór numeru umowy sprzedaży'),
 ('Numbering.CashIn', N'KP/{YYYY}/{MM}/{NNN}', N'Wzór numeru KP'),
 ('Numbering.CashOut', N'KW/{YYYY}/{MM}/{NNN}', N'Wzór numeru KW'),
 ('Sales.TargetMarginPercent', N'8', N'Docelowa marża do sugerowanej ceny'),
 ('Sales.PaymentTermDays', N'7', N'Domyślny termin płatności'),
 ('Compliance.CashLimitB2BPln', N'15000', N'Limit płatności gotówką między firmami (zł)'),
 ('Compliance.AmlThresholdEur', N'10000', N'Próg transakcji gotówkowej AML (EUR)'),
 ('Dashboard.AgingAlertDays', N'90', N'Po ilu dniach auto stojące jest oznaczane'),
 ('Ksef.Environment', N'test', N'test / demo / production'),
 ('Appearance.Theme', N'system', N'light / dark / system')
) AS v (SettingKey, SettingValue, Description)
WHERE NOT EXISTS (SELECT 1 FROM dbo.CompanySetting u WHERE u.SettingKey = v.SettingKey);
GO

PRINT N'AutoHandel reference data loaded.';
GO
