-- فحص المنتجات في قاعدة البيانات
USE [BasetDB]
GO

PRINT N'=== فحص قاعدة البيانات BasetDB ==='
PRINT N''

-- عرض معلومات قاعدة البيانات
SELECT 
    DB_NAME() as DatabaseName,
    GETDATE() as CurrentTime
PRINT N''

-- عدد المنتجات والفئات
PRINT N'=== إحصائيات الجداول ==='
SELECT 
    'Products' as TableName,
    COUNT(*) as RecordCount
FROM Products
UNION ALL
SELECT 
    'Categories' as TableName,
    COUNT(*) as RecordCount
FROM Categories
UNION ALL
SELECT 
    'Customers' as TableName,
    COUNT(*) as RecordCount
FROM Customers
PRINT N''

-- عرض جميع المنتجات مع الفئات
PRINT N'=== جميع المنتجات ==='
SELECT 
    p.ProductID,
    p.ProductName,
    p.SKU,
    p.SellingPrice,
    p.StockQuantity,
    c.CategoryName,
    p.IsActive,
    p.CreatedDate
FROM Products p
LEFT JOIN Categories c ON p.CategoryID = c.CategoryID
ORDER BY p.ProductID
PRINT N''

-- عرض جميع الفئات
PRINT N'=== جميع الفئات ==='
SELECT 
    CategoryID,
    CategoryName,
    Description,
    IsActive,
    CreatedDate
FROM Categories
ORDER BY CategoryID
PRINT N''

PRINT N'=== انتهى الفحص ==='
