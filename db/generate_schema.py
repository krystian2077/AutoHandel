# Generates db/001_schema.sql - single source of truth for tables, columns, types and constraints.
# Usage: python db/generate_schema.py  (overwrites db/001_schema.sql; after release change the schema only via db/1xx_*.sql)
import os
M = 'decimal(12,2)'
T = []
PK = {}

def t(name, desc, cols, checks=(), uq=(), idx=(), tech=True, version=False, pktype='int'):
    PK[name] = name + 'Id' if name not in PK else PK[name]
    T.append(dict(name=name, desc=desc, cols=cols, checks=checks, uq=uq, idx=idx, tech=tech, version=version, pk=PK[name], pktype=pktype))

# column: (name, type, nullable, default, comment, fk=(table, column, cascade?))
def c(n, typ, null=True, d=None, k='', fk=None): return (n, typ, null, d, k, fk)
NN = False

# ---------- tables without foreign keys ----------
t('Brand', 'car brands', [
    c('Name', 'nvarchar(60)', NN), c('CountryOfOrigin', 'nvarchar(60)')], uq=[('Name',)])
t('Country', 'import countries with customs parameters', [
    c('Name', 'nvarchar(60)', NN), c('IsoCode', 'char(2)', NN),
    c('Zone', 'tinyint', NN, k='1 EU, 2 EFTA/EEA, 3 non-EU'),
    c('CurrencyCode', 'char(3)', NN), c('DefaultDutyRate', 'decimal(5,2)', NN, '0'),
    c('HasPreferentialAgreement', 'bit', NN, '0'), c('IsLeftHandTraffic', 'bit', NN, '0'),
    c('TypicalTransport', 'nvarchar(60)'), c('EstimatedTransportCost', M), c('DeliveryDays', 'smallint')],
    checks=[('Zone', 'Zone BETWEEN 1 AND 3'), ('IsoCode', 'LEN(IsoCode) = 2')], uq=[('IsoCode',)])
t('Branch', 'company branches / yards', [
    c('Name', 'nvarchar(100)', NN), c('Nip', 'char(10)', k='Polish tax id (NIP)'), c('Street', 'nvarchar(120)'),
    c('City', 'nvarchar(80)'), c('PostalCode', 'varchar(10)'), c('NumberingPrefix', 'varchar(10)')])
t('Customer', 'buyers, sellers and consignment owners (people and companies)', [
    c('IsCompany', 'bit', NN, '0'), c('FirstName', 'nvarchar(50)'), c('LastName', 'nvarchar(80)'),
    c('CompanyName', 'nvarchar(200)'), c('Nip', 'char(10)', k='Polish tax id (NIP)'), c('VatEuNumber', 'varchar(14)'),
    c('Pesel', 'varbinary(256)', k='Polish personal id, encrypted by the application (GDPR)'), c('CountryCode', 'char(2)', NN, "'PL'"),
    c('Phone', 'varchar(20)'), c('Email', 'nvarchar(254)'), c('Street', 'nvarchar(120)'),
    c('City', 'nvarchar(80)'), c('PostalCode', 'varchar(10)'),
    c('GdprConsent', 'bit', NN, '0'), c('ConsentDate', 'date')],
    checks=[('Kind', '(IsCompany = 1 AND CompanyName IS NOT NULL) OR (IsCompany = 0 AND LastName IS NOT NULL)')],
    idx=[('Nip',), ('LastName',)], version=True)
t('PurchaseSource', 'portals, auctions, dealers, private sellers', [
    c('Name', 'nvarchar(80)', NN), c('Type', 'tinyint', NN, k='1 portal, 2 auction, 3 dealer, 4 private'),
    c('CommissionPercent', 'decimal(5,2)'), c('Website', 'nvarchar(200)')],
    checks=[('Type', 'Type BETWEEN 1 AND 4')], uq=[('Name',)])
t('ServiceProvider', 'mechanics, body shops, transport, customs agencies', [
    c('Name', 'nvarchar(150)', NN),
    c('Specialization', 'tinyint', NN, k='1 mechanic, 2 body shop, 3 detailing, 4 transport, 5 customs agency, 6 translator, 7 other'),
    c('Nip', 'char(10)'), c('Phone', 'varchar(20)'), c('Email', 'nvarchar(254)'),
    c('City', 'nvarchar(80)'), c('Rating', 'tinyint', k='1-5')],
    checks=[('Specialization', 'Specialization BETWEEN 1 AND 7'), ('Rating', 'Rating IS NULL OR Rating BETWEEN 1 AND 5')])
t('CostCategory', 'vehicle cost categories', [
    c('Name', 'nvarchar(60)', NN), c('IsTax', 'bit', NN, '0'),
    c('IncludedInMargin', 'bit', NN, '1'), c('SortOrder', 'smallint', NN, '0')], uq=[('Name',)])
t('TaxScenario', 'tax scenarios Z1-Z9 (purchase) and S1-S5 (sale)', [
    c('Code', 'char(2)', NN), c('Name', 'nvarchar(120)', NN), c('Kind', 'tinyint', NN, k='1 purchase, 2 sale'),
    c('HasCustomsDuty', 'bit', NN, '0'), c('HasExcise', 'bit', NN, '0'), c('HasPcc', 'bit', NN, '0'),
    c('HasImportVat', 'bit', NN, '0'), c('IsVatDeductible', 'bit', NN, '0'), c('VatRate', 'decimal(5,2)'),
    c('IsMarginScheme', 'bit', NN, '0'), c('RequiresVatEu', 'bit', NN, '0'), c('Notes', 'nvarchar(500)')],
    checks=[('Code', "Code LIKE '[ZS][1-9]'"), ('Kind', 'Kind IN (1, 2)')], uq=[('Code',)])
t('CompanySetting', 'company settings as key-value pairs (company data, numbering, rates, margins)', [
    c('SettingKey', 'varchar(100)', NN), c('SettingValue', 'nvarchar(max)'), c('Description', 'nvarchar(300)')], uq=[('SettingKey',)])

# ---------- tables with foreign keys ----------
t('Location', 'places where vehicles are kept', [
    c('BranchId', 'int', fk=('Branch', 'BranchId')), c('Name', 'nvarchar(80)', NN),
    c('Type', 'tinyint', NN, '1', k='1 yard, 2 garage, 3 workshop/body shop, 4 port, 5 other'),
    c('City', 'nvarchar(80)'), c('Street', 'nvarchar(120)'), c('Capacity', 'smallint')],
    checks=[('Type', 'Type BETWEEN 1 AND 5')])
t('AppUser', 'application users', [
    c('BranchId', 'int', fk=('Branch', 'BranchId')), c('Login', 'varchar(50)', NN),
    c('FullName', 'nvarchar(120)', NN), c('Email', 'nvarchar(254)'),
    c('PasswordHash', 'varchar(200)', k='PBKDF2: v1$iterations$salt$hash'),
    c('Role', 'tinyint', NN, k='1 owner, 2 salesperson, 3 workshop, 4 accounting, 5 administrator'),
    c('Permissions', 'nvarchar(max)', k='extra permission codes (JSON) on top of the role'),
    c('IsLocked', 'bit', NN, '0'), c('FailedLogins', 'tinyint', NN, '0'),
    c('LockedUntil', 'datetime2(0)'), c('LastLoginAt', 'datetime2(0)')],
    checks=[('Role', 'Role BETWEEN 1 AND 5')], uq=[('Login',)])
t('VehicleModel', 'models of a brand', [
    c('BrandId', 'int', NN, fk=('Brand', 'BrandId')), c('Name', 'nvarchar(80)', NN), c('Generation', 'nvarchar(40)'),
    c('BodyType', 'tinyint', k='1 sedan, 2 estate, 3 hatchback, 4 SUV, 5 coupe, 6 convertible, 7 van, 8 pickup, 9 other'),
    c('YearFrom', 'smallint'), c('YearTo', 'smallint')],
    checks=[('BodyType', 'BodyType IS NULL OR BodyType BETWEEN 1 AND 9')])
t('Vehicle', 'core of the model: a car from opportunity to sale', [
    c('VehicleModelId', 'int', NN, fk=('VehicleModel', 'VehicleModelId')), c('LocationId', 'int', fk=('Location', 'LocationId')),
    c('OwnerId', 'int', k='owner of a consignment vehicle', fk=('Customer', 'CustomerId')),
    c('Vin', 'char(17)', NN), c('ModelYear', 'smallint', NN), c('Mileage', 'int', NN, '0'), c('EngineCapacityCm3', 'int'),
    c('Powertrain', 'tinyint', NN, k='1 petrol, 2 diesel, 3 HEV, 4 PHEV, 5 BEV'), c('PowerHp', 'smallint'),
    c('Color', 'nvarchar(40)'), c('Equipment', 'nvarchar(max)'), c('Description', 'nvarchar(max)'),
    c('KeyCount', 'tinyint', NN, '2'), c('IsNew', 'bit', NN, '0'), c('IsRegisteredInPoland', 'bit', NN, '0'),
    c('Status', 'tinyint', NN, '1', k='1 Opportunity, 2 Purchased, 3 InTransit, 4 InPreparation, 5 ForSale, 6 Reserved, 7 Sold, 8 Abandoned'),
    c('MarketPricePln', M), c('ListPrice', M), c('MinimumPrice', M), c('PreparationBudget', M),
    c('IsMileageVerified', 'bit'), c('DamageHistory', 'nvarchar(500)'),
    c('IntakeDate', 'date'), c('EntryToPolandDate', 'date'),
    c('IsConsignment', 'bit', NN, '0'), c('OwnerPayoutAmount', M), c('ConsignmentFee', M)],
    checks=[('Status', 'Status BETWEEN 1 AND 8'), ('Powertrain', 'Powertrain BETWEEN 1 AND 5'),
            ('ModelYear', 'ModelYear BETWEEN 1950 AND 2100'), ('Mileage', 'Mileage >= 0'),
            ('Vin', "LEN(Vin) = 17 AND Vin NOT LIKE '%[IOQ]%'"),
            ('Prices', 'MinimumPrice IS NULL OR ListPrice IS NULL OR MinimumPrice <= ListPrice'),
            ('Consignment', 'IsConsignment = 0 OR OwnerId IS NOT NULL')],
    idx=[('Status', 'IntakeDate')], version=True)
t('Purchase', 'vehicle purchase with tax costs', [
    c('VehicleId', 'int', NN, fk=('Vehicle', 'VehicleId')),
    c('SellerId', 'int', k='empty for auctions without seller details', fk=('Customer', 'CustomerId')),
    c('PurchaseSourceId', 'int', fk=('PurchaseSource', 'PurchaseSourceId')), c('CountryId', 'int', NN, fk=('Country', 'CountryId')),
    c('TaxScenarioId', 'int', NN, fk=('TaxScenario', 'TaxScenarioId')),
    c('Number', 'varchar(30)', NN, k='ZK/YYYY/MM/NNN'), c('PurchaseDate', 'date', NN),
    c('SellerDocumentNumber', 'nvarchar(60)'), c('PriceInCurrency', M, NN), c('CurrencyCode', 'char(3)', NN),
    # NbpRate stays decimal(10,4) here because 001 is released; db/101 widens it to decimal(12,6) (DECISIONS).
    c('NbpRate', 'decimal(10,4)', NN, '1'), c('RateDate', 'date', NN), c('NbpTableNumber', 'varchar(20)'),
    c('PricePln', M, NN), c('InputVat', M, NN, '0'), c('CustomsDuty', M, NN, '0'), c('Excise', M, NN, '0'),
    c('Pcc', M, NN, '0'), c('ImportVat', M, NN, '0'), c('HasProofOfOrigin', 'bit', NN, '0'),
    c('ExciseDeadline', 'date'), c('RegistrationDeadline', 'date')],
    checks=[('Rate', 'NbpRate > 0'), ('Amounts', 'PriceInCurrency >= 0 AND PricePln >= 0')],
    uq=[('Number',)], idx=[('PurchaseDate',)], version=True)
t('ServiceTask', 'defects and work on a vehicle', [
    c('VehicleId', 'int', NN, fk=('Vehicle', 'VehicleId')), c('ServiceProviderId', 'int', fk=('ServiceProvider', 'ServiceProviderId')),
    c('Description', 'nvarchar(500)', NN), c('Type', 'tinyint', NN, k='1 defect, 2 repair, 3 detailing, 4 modification'),
    c('Priority', 'tinyint', NN, '2', k='1 low, 2 normal, 3 high'),
    c('Status', 'tinyint', NN, '1', k='1 to do, 2 in progress, 3 done, 4 cancelled'),
    c('PlannedCost', M), c('ActualCost', M), c('PlannedDate', 'date'), c('CompletedDate', 'date')],
    checks=[('Type', 'Type BETWEEN 1 AND 4'), ('Priority', 'Priority BETWEEN 1 AND 3'), ('Status', 'Status BETWEEN 1 AND 4')])
t('VehicleCost', 'vehicle costs (parts, labour, services, fees, taxes)', [
    c('VehicleId', 'int', NN, fk=('Vehicle', 'VehicleId')), c('CostCategoryId', 'int', NN, fk=('CostCategory', 'CostCategoryId')),
    c('ServiceProviderId', 'int', fk=('ServiceProvider', 'ServiceProviderId')), c('ServiceTaskId', 'int', fk=('ServiceTask', 'ServiceTaskId')),
    c('CostDate', 'date', NN), c('Type', 'tinyint', NN, k='1 part, 2 labour, 3 service, 4 fee'),
    c('Quantity', 'decimal(10,2)', NN, '1'), c('NetAmount', M, NN), c('VatAmount', M, NN, '0'),
    c('CurrencyCode', 'char(3)', NN, "'PLN'"), c('NbpRate', 'decimal(10,4)'),
    c('HasVatInvoice', 'bit', NN, '0'), c('IsVatDeductible', 'bit', NN, '0'), c('IsPlanned', 'bit', NN, '0'),
    c('Description', 'nvarchar(300)'), c('DocumentImagePath', 'nvarchar(400)')],
    checks=[('Type', 'Type BETWEEN 1 AND 4'), ('Amounts', 'NetAmount >= 0 AND VatAmount >= 0 AND Quantity > 0')])
t('SalesDocument', 'invoices and sales contracts', [
    c('VehicleId', 'int', NN, fk=('Vehicle', 'VehicleId')), c('BuyerId', 'int', NN, fk=('Customer', 'CustomerId')),
    c('TaxScenarioId', 'int', NN, fk=('TaxScenario', 'TaxScenarioId')),
    c('Number', 'varchar(30)', NN, k='FV/YYYY/MM/NNN'),
    c('Kind', 'tinyint', NN, k='1 VAT invoice, 2 margin-scheme invoice, 3 sales contract, 4 intra-EU/export invoice'),
    c('SaleDate', 'date', NN), c('GrossPrice', M, NN), c('NetAmount', M, NN), c('VatAmount', M, NN, '0'), c('Margin', M),
    c('CurrencyCode', 'char(3)', NN, "'PLN'"), c('NbpRate', 'decimal(10,4)'),
    c('PaymentMethod', 'tinyint', NN, k='1 cash, 2 transfer, 3 card, 4 mixed'), c('PaymentDueDate', 'date'),
    c('IsPaid', 'bit', NN, '0'),
    c('KsefStatus', 'tinyint', NN, '0', k='0 not applicable, 1 to send, 2 sent, 3 accepted, 4 rejected'),
    c('KsefNumber', 'varchar(60)'), c('KsefSentAt', 'datetime2(0)')],
    checks=[('Kind', 'Kind BETWEEN 1 AND 4'), ('PaymentMethod', 'PaymentMethod BETWEEN 1 AND 4'),
            ('KsefStatus', 'KsefStatus BETWEEN 0 AND 4'), ('Amounts', 'GrossPrice >= 0 AND NetAmount >= 0 AND VatAmount >= 0')],
    uq=[('Number',)], idx=[('SaleDate',)], version=True)
t('VehiclePhoto', 'vehicle photo gallery', [
    c('VehicleId', 'int', NN, fk=('Vehicle', 'VehicleId', True)), c('FilePath', 'nvarchar(400)', NN),
    c('ThumbnailPath', 'nvarchar(400)'), c('SortOrder', 'smallint', NN, '0'), c('IsMain', 'bit', NN, '0'),
    c('IsDamage', 'bit', NN, '0'), c('Caption', 'nvarchar(200)')])
t('PriceHistory', 'list price changes', [
    c('VehicleId', 'int', NN, fk=('Vehicle', 'VehicleId', True)), c('ChangedAt', 'datetime2(0)', NN, 'SYSUTCDATETIME()'),
    c('OldPrice', M), c('NewPrice', M, NN), c('Reason', 'nvarchar(200)'),
    c('ChangedById', 'int', fk=('AppUser', 'AppUserId'))])
t('AuditLog', 'audit of every change (written by AuditInterceptor; append-only)', [
    c('AppUserId', 'int', fk=('AppUser', 'AppUserId')), c('OccurredAt', 'datetime2(3)', NN, 'SYSUTCDATETIME()'),
    c('TableName', 'varchar(128)', NN), c('RecordId', 'varchar(50)', NN), c('Operation', 'char(1)', NN, k='I, U, D'),
    c('OldValues', 'nvarchar(max)'), c('NewValues', 'nvarchar(max)'), c('CorrelationId', 'uniqueidentifier')],
    checks=[('Operation', "Operation IN ('I', 'U', 'D')")], idx=[('TableName', 'RecordId')], tech=False, pktype='bigint')
t('RegistrationStep', 'registration steps of an imported vehicle', [
    c('VehicleId', 'int', NN, fk=('Vehicle', 'VehicleId')),
    c('Step', 'tinyint', NN, k='1 customs clearance, 2 translation, 3 technical inspection, 4 excise, 5 temporary registration, 6 permanent registration'),
    c('Status', 'tinyint', NN, '1', k='1 to do, 2 in progress, 3 done'),
    c('DueDate', 'date'), c('CompletedDate', 'date'), c('Cost', M), c('Notes', 'nvarchar(300)')],
    checks=[('Step', 'Step BETWEEN 1 AND 6'), ('Status', 'Status BETWEEN 1 AND 3')])
t('Attachment', 'scanned documents and history reports', [
    c('VehicleId', 'int', NN, fk=('Vehicle', 'VehicleId')),
    c('Type', 'tinyint', NN, k='1 registration certificate, 2 history report, 3 contract, 4 SAD, 5 AKC-U, 6 other'),
    c('FilePath', 'nvarchar(400)', NN), c('FileName', 'nvarchar(200)', NN), c('SizeBytes', 'bigint')],
    checks=[('Type', 'Type BETWEEN 1 AND 6')])
t('Reservation', 'vehicle reservation with deposit', [
    c('VehicleId', 'int', NN, fk=('Vehicle', 'VehicleId')), c('CustomerId', 'int', NN, fk=('Customer', 'CustomerId')),
    c('DateFrom', 'date', NN), c('DateTo', 'date', NN), c('Deposit', M, NN, '0'), c('IsRefundable', 'bit', NN, '1'),
    c('Status', 'tinyint', NN, '1', k='1 active, 2 completed, 3 cancelled, 4 expired')],
    checks=[('Dates', 'DateTo >= DateFrom'), ('Status', 'Status BETWEEN 1 AND 4')])
t('CalendarEvent', 'calendar: test drives, pick-ups, transports', [
    c('VehicleId', 'int', fk=('Vehicle', 'VehicleId')), c('CustomerId', 'int', fk=('Customer', 'CustomerId')),
    c('AppUserId', 'int', fk=('AppUser', 'AppUserId')),
    c('Type', 'tinyint', NN, k='1 test drive, 2 pick-up, 3 transport, 4 inspection, 5 other'),
    c('StartsAt', 'datetime2(0)', NN), c('EndsAt', 'datetime2(0)', NN), c('Description', 'nvarchar(300)'),
    c('Status', 'tinyint', NN, '1', k='1 planned, 2 done, 3 cancelled')],
    checks=[('Dates', 'EndsAt >= StartsAt'), ('Type', 'Type BETWEEN 1 AND 5'), ('Status', 'Status BETWEEN 1 AND 3')],
    idx=[('StartsAt',)])
t('CustomerInquiry', 'what a customer is looking for (vehicle matching)', [
    c('CustomerId', 'int', NN, fk=('Customer', 'CustomerId')), c('Brand', 'nvarchar(60)'), c('Model', 'nvarchar(80)'),
    c('YearFrom', 'smallint'), c('MaxBudget', M), c('MaxMileage', 'int'), c('Powertrain', 'tinyint'),
    c('Status', 'tinyint', NN, '1', k='1 open, 2 fulfilled, 3 closed'), c('InquiryDate', 'date', NN)],
    checks=[('Status', 'Status BETWEEN 1 AND 3')])
t('TradeIn', "sale with the customer's car taken in part-exchange", [
    c('SalesDocumentId', 'int', NN, fk=('SalesDocument', 'SalesDocumentId')), c('PurchaseId', 'int', NN, fk=('Purchase', 'PurchaseId')),
    c('TradeInValue', M, NN), c('AdditionalPayment', M, NN, '0')])
t('Complaint', 'after-sale complaints', [
    c('SalesDocumentId', 'int', NN, fk=('SalesDocument', 'SalesDocumentId')), c('CustomerId', 'int', NN, fk=('Customer', 'CustomerId')),
    c('ReportedDate', 'date', NN), c('Description', 'nvarchar(1000)', NN),
    c('Basis', 'tinyint', NN, k='1 statutory warranty, 2 guarantee, 3 other'),
    c('Status', 'tinyint', NN, '1', k='1 new, 2 in review, 3 accepted, 4 rejected'),
    c('HandlingCost', M), c('Decision', 'nvarchar(500)')],
    checks=[('Basis', 'Basis BETWEEN 1 AND 3'), ('Status', 'Status BETWEEN 1 AND 4')])
t('Settlement', 'receivables and payables', [
    c('CustomerId', 'int', fk=('Customer', 'CustomerId')), c('ServiceProviderId', 'int', fk=('ServiceProvider', 'ServiceProviderId')),
    c('VehicleId', 'int', fk=('Vehicle', 'VehicleId')), c('Direction', 'tinyint', NN, k='1 receivable, 2 payable'),
    c('Amount', M, NN), c('CurrencyCode', 'char(3)', NN, "'PLN'"), c('DueDate', 'date', NN),
    c('SourceDocument', 'nvarchar(60)'), c('IsSettled', 'bit', NN, '0')],
    checks=[('Direction', 'Direction IN (1, 2)'),
            ('OneParty', '(CustomerId IS NOT NULL AND ServiceProviderId IS NULL) OR (CustomerId IS NULL AND ServiceProviderId IS NOT NULL)')],
    idx=[('DueDate',)])
t('Payment', 'incoming and outgoing payments for settlements', [
    c('SettlementId', 'int', NN, fk=('Settlement', 'SettlementId')), c('PaymentDate', 'date', NN), c('Amount', M, NN),
    c('Method', 'tinyint', NN, k='1 cash, 2 transfer, 3 card'), c('IsDeposit', 'bit', NN, '0'), c('Description', 'nvarchar(200)')],
    checks=[('Method', 'Method BETWEEN 1 AND 3'), ('Amount', 'Amount > 0')])
t('CashTransaction', 'cash desk (KP = cash in, KW = cash out)', [
    c('BranchId', 'int', NN, fk=('Branch', 'BranchId')), c('AppUserId', 'int', NN, fk=('AppUser', 'AppUserId')),
    c('TransactionDate', 'date', NN), c('Kind', 'char(2)', NN, k='KP, KW'), c('Number', 'varchar(30)', NN),
    c('Amount', M, NN), c('Title', 'nvarchar(200)', NN)],
    checks=[('Kind', "Kind IN ('KP', 'KW')"), ('Amount', 'Amount > 0')], uq=[('Number',)])
t('FixedCost', 'company overheads allocated to vehicles', [
    c('BranchId', 'int', NN, fk=('Branch', 'BranchId')), c('CostCategoryId', 'int', NN, fk=('CostCategory', 'CostCategoryId')),
    c('Name', 'nvarchar(100)', NN), c('MonthlyAmount', M, NN),
    c('AllocationMethod', 'tinyint', NN, '1', k='1 evenly per vehicle in stock, 2 by days in stock'),
    c('ValidFrom', 'date', NN), c('ValidTo', 'date')],
    checks=[('Method', 'AllocationMethod IN (1, 2)'), ('Dates', 'ValidTo IS NULL OR ValidTo >= ValidFrom')])
t('SalesTarget', 'monthly branch targets', [
    c('BranchId', 'int', NN, fk=('Branch', 'BranchId')), c('TargetYear', 'smallint', NN), c('TargetMonth', 'tinyint', NN),
    c('VehicleCount', 'smallint', NN), c('TargetProfit', M, NN)],
    checks=[('Month', 'TargetMonth BETWEEN 1 AND 12')], uq=[('BranchId', 'TargetYear', 'TargetMonth')])
t('Notification', 'notification centre', [
    c('AppUserId', 'int', NN, fk=('AppUser', 'AppUserId')),
    c('Type', 'tinyint', NN, k='1 deadline, 2 price alert, 3 payment, 4 system'),
    c('Message', 'nvarchar(500)', NN), c('Link', 'nvarchar(200)'), c('IsRead', 'bit', NN, '0'), c('IsEmailed', 'bit', NN, '0')],
    checks=[('Type', 'Type BETWEEN 1 AND 4')])

seen = set()
for tb in T:
    for col in tb['cols']:
        if col[5]:
            assert col[5][0] in seen, (tb['name'], col[5])
            assert PK[col[5][0]] == col[5][1], (tb['name'], col[5])
    seen.add(tb['name'])

out = []; w = out.append
nofk = [tb['name'] for tb in T if not any(col[5] for col in tb['cols'])]
fk = [tb['name'] for tb in T if any(col[5] for col in tb['cols'])]
w("/* ============================================================================")
w("   AutoHandel - db/001_schema.sql")
w(f"   Full database schema: {len(T)} tables. Generated by db/generate_schema.py.")
w("   Idempotent: safe to run more than once.")
w("   Conventions: PK <Table>Id, FK <Role>Id, IsActive/CreatedAt/UpdatedAt in every table")
w("   (except AuditLog), RowVersion in tables edited concurrently, money decimal(12,2),")
w("   exchange rates decimal(10,4) here, widened to decimal(12,6) by db/101_widen_exchange_rates.sql,")
w("   timestamps in UTC. Fixed code lists: tinyint + CHECK,")
w("   mapped to C# enums (values in comments). Polish legal terms kept: Nip, Pesel, Pcc, Ksef.")
w("   Run: sqlcmd -S localhost -E -C -d AutoHandel -i db/001_schema.sql")
w("   ============================================================================ */")
w("IF DB_ID(N'AutoHandel') IS NULL CREATE DATABASE AutoHandel;")
w("GO"); w("USE AutoHandel;"); w("GO"); w("SET ANSI_NULLS ON; SET QUOTED_IDENTIFIER ON;"); w("GO")
w(f"-- Tables without foreign keys ({len(nofk)}): {', '.join(nofk)}")
w(f"-- Tables with foreign keys ({len(fk)}): {', '.join(fk)}")
w("")
for tb in T:
    n = tb['name']
    w(f"/* ---------- {n}: {tb['desc']} ---------- */")
    w(f"IF OBJECT_ID(N'dbo.{n}', N'U') IS NULL"); w("BEGIN"); w(f"CREATE TABLE dbo.{n} (")
    lines = [(f"    {tb['pk']:<26}{tb['pktype']} IDENTITY(1,1) NOT NULL", '')]
    for (cn, typ, null, d, k, f) in tb['cols']:
        s = f"    {cn:<26}{typ} {'NULL' if null else 'NOT NULL'}"
        if d is not None: s += f" CONSTRAINT DF_{n}_{cn} DEFAULT {d}"
        lines.append((s, k))
    if tb['tech']:
        lines.append((f"    {'IsActive':<26}bit NOT NULL CONSTRAINT DF_{n}_IsActive DEFAULT 1", ''))
        lines.append((f"    {'CreatedAt':<26}datetime2(0) NOT NULL CONSTRAINT DF_{n}_CreatedAt DEFAULT SYSUTCDATETIME()", ''))
        lines.append((f"    {'UpdatedAt':<26}datetime2(0) NULL", ''))
    if tb['version']:
        lines.append((f"    {'RowVersion':<26}rowversion NOT NULL", ''))
    lines.append((f"    CONSTRAINT PK_{n} PRIMARY KEY ({tb['pk']})", ''))
    for (cn, typ, null, d, k, f) in tb['cols']:
        if f:
            casc = ' ON DELETE CASCADE' if len(f) > 2 and f[2] else ''
            role = '' if cn == f[1] else '_' + cn[:-2]
            lines.append((f"    CONSTRAINT FK_{n}_{f[0]}{role} FOREIGN KEY ({cn}) REFERENCES dbo.{f[0]} ({f[1]}){casc}", ''))
    for (cn, expr) in tb['checks']:
        lines.append((f"    CONSTRAINT CK_{n}_{cn} CHECK ({expr})", ''))
    for i, (txt, kom) in enumerate(lines):
        w(txt + (',' if i < len(lines) - 1 else '') + (f"  -- {kom}" if kom else ''))
    w(");"); w("END;"); w("GO")
    def ix(kind, cols, filt=''):
        name = f"{kind}_{n}_{'_'.join(cols)}"
        w(f"IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'{name}' AND object_id = OBJECT_ID(N'dbo.{n}'))")
        w(f"    CREATE {'UNIQUE ' if kind == 'UQ' else ''}INDEX {name} ON dbo.{n} ({', '.join(cols)}){filt};")
    if n == 'Vehicle': ix('UQ', ['Vin'], ' WHERE IsActive = 1')
    for u in tb['uq']: ix('UQ', list(u))
    for cn, typ, null, d, k, f in tb['cols']:
        if f: ix('IX', [cn])
    for i in tb['idx']: ix('IX', list(i))
    w("GO"); w("")
w("DECLARE @count int = (SELECT COUNT(*) FROM sys.tables WHERE is_ms_shipped = 0);")
w("PRINT N'AutoHandel schema ready. Tables: ' + CAST(@count AS nvarchar(10));")
w("GO")
target = os.environ.get('SCHEMA_OUT') or os.path.join(os.path.dirname(os.path.abspath(__file__)), '001_schema.sql')
open(target, 'w', encoding='utf-8').write("\n".join(out) + "\n")
print(len(T), 'tables; without FK', len(nofk), '; with FK', len(fk))
