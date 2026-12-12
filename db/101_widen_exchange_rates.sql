/* ============================================================================
   AutoHandel – db/101_widen_exchange_rates.sql
   Widens exchange-rate columns from decimal(10,4) to decimal(12,6).
   Why: NBP table A quotes JPY per 1 unit with 6 decimals (e.g. 0.024677). With 4 decimals it was
   stored as 0.0247, which gives ~56 zł error on a 2.45 M JPY car. 6 decimals also fit HUF, KRW etc.
   Columns: Purchase.NbpRate, VehicleCost.NbpRate, SalesDocument.NbpRate.
   SQL Server cannot change the type of a column that has a DEFAULT or CHECK constraint,
   so for Purchase they are dropped and created again with the same names and rules.
   Idempotent: each column is changed only while its scale is still 4.
   Note: the header of 001_schema.sql still says "exchange rates decimal(10,4)". 001 is released and is not
   edited, so that line is out of date: after this script every rate column is decimal(12,6).
   Requires: 001_schema.sql. Run before 003_demo_data.sql (demo data uses 6-decimal rates).
   Run: sqlcmd -S localhost -E -C -d AutoHandel -i db/101_widen_exchange_rates.sql
   ============================================================================ */
USE AutoHandel;
GO
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

BEGIN TRANSACTION;

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.Purchase') AND name = N'NbpRate' AND scale = 4)
BEGIN
    ALTER TABLE dbo.Purchase DROP CONSTRAINT CK_Purchase_Rate;
    ALTER TABLE dbo.Purchase DROP CONSTRAINT DF_Purchase_NbpRate;
    ALTER TABLE dbo.Purchase ALTER COLUMN NbpRate decimal(12,6) NOT NULL;
    ALTER TABLE dbo.Purchase ADD CONSTRAINT DF_Purchase_NbpRate DEFAULT 1 FOR NbpRate;
    ALTER TABLE dbo.Purchase ADD CONSTRAINT CK_Purchase_Rate CHECK (NbpRate > 0);
END;

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.VehicleCost') AND name = N'NbpRate' AND scale = 4)
    ALTER TABLE dbo.VehicleCost ALTER COLUMN NbpRate decimal(12,6) NULL;

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.SalesDocument') AND name = N'NbpRate' AND scale = 4)
    ALTER TABLE dbo.SalesDocument ALTER COLUMN NbpRate decimal(12,6) NULL;

COMMIT TRANSACTION;
PRINT 'Exchange-rate columns: decimal(12,6).';
GO
