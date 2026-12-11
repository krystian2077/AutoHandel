/* ============================================================================
   AutoHandel - db/check_schema.sql
   Read-only summary of the schema (lab 1): counts of tables, foreign keys and indexes,
   then the tables without and with foreign keys.
   Run: sqlcmd -S localhost -E -C -d AutoHandel -i db/check_schema.sql
   ============================================================================ */
SET NOCOUNT ON;

-- 1. Totals
SELECT
    (SELECT COUNT(*) FROM sys.tables WHERE is_ms_shipped = 0)                  AS Tables,
    (SELECT COUNT(*) FROM sys.foreign_keys)                                    AS ForeignKeys,
    (SELECT COUNT(*) FROM sys.indexes i JOIN sys.tables t ON t.object_id = i.object_id
      WHERE i.type > 0 AND t.is_ms_shipped = 0)                                AS Indexes,
    (SELECT COUNT(*) FROM sys.tables t WHERE t.is_ms_shipped = 0
      AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys fk
                      WHERE fk.parent_object_id = t.object_id))                AS TablesWithoutFk,
    (SELECT COUNT(DISTINCT parent_object_id) FROM sys.foreign_keys)            AS TablesWithFk;

-- 2. Tables without foreign keys (dictionaries)
SELECT t.name AS TableWithoutFk
FROM sys.tables t
WHERE t.is_ms_shipped = 0
  AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys fk WHERE fk.parent_object_id = t.object_id)
ORDER BY t.name;

-- 3. Tables with foreign keys: how many and which parent tables they point to
SELECT
    OBJECT_NAME(fk.parent_object_id)                                           AS TableWithFk,
    COUNT(*)                                                                   AS ForeignKeys,
    STRING_AGG(OBJECT_NAME(fk.referenced_object_id), N', ')
        WITHIN GROUP (ORDER BY OBJECT_NAME(fk.referenced_object_id))           AS ParentTables
FROM sys.foreign_keys fk
GROUP BY fk.parent_object_id
ORDER BY TableWithFk;
