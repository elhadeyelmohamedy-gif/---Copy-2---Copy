-- البحث عن جميع قواعد البيانات المتاحة
PRINT N'=== جميع قواعد البيانات المتاحة ==='
SELECT 
    name as DatabaseName,
    database_id,
    create_date,
    collation_name
FROM sys.databases 
ORDER BY name;

PRINT N''
PRINT N'=== البحث عن قواعد البيانات التي تحتوي على جدول Products ==='

-- البحث في جميع قواعد البيانات عن جدول Products
DECLARE @sql NVARCHAR(MAX) = '';
DECLARE @dbname NVARCHAR(128);

DECLARE db_cursor CURSOR FOR 
SELECT name FROM sys.databases 
WHERE state = 0 -- ONLINE
AND name NOT IN ('master', 'tempdb', 'model', 'msdb');

OPEN db_cursor;
FETCH NEXT FROM db_cursor INTO @dbname;

WHILE @@FETCH_STATUS = 0
BEGIN
    SET @sql = 'USE [' + @dbname + ']; 
    IF EXISTS (SELECT 1 FROM sys.tables WHERE name = ''Products'')
    BEGIN
        SELECT ''' + @dbname + ''' as DatabaseName, COUNT(*) as ProductCount FROM Products;
    END';
    
    BEGIN TRY
        EXEC sp_executesql @sql;
    END TRY
    BEGIN CATCH
        -- تجاهل الأخطاء
    END CATCH
    
    FETCH NEXT FROM db_cursor INTO @dbname;
END

CLOSE db_cursor;
DEALLOCATE db_cursor;

PRINT N''
PRINT N'=== تفاصيل قاعدة البيانات BasetDB ==='
USE BasetDB;
SELECT 
    DB_NAME() as CurrentDatabase,
    GETDATE() as CurrentTime;

SELECT 
    TABLE_NAME,
    TABLE_TYPE
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_NAME;

PRINT N''
PRINT N'=== عينة من المنتجات في BasetDB ==='
SELECT TOP 5
    ProductID,
    ProductName,
    SellingPrice,
    StockQuantity,
    IsActive,
    CreatedDate
FROM Products
ORDER BY ProductID DESC;
