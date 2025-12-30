-- اختبار إضافة منتج بفئة جديدة
USE [BasetDB]
GO

-- عرض الفئات الحالية
PRINT N'=== الفئات الحالية ==='
SELECT CategoryID, CategoryName FROM Categories ORDER BY CategoryName;

-- إضافة فئة جديدة
PRINT N''
PRINT N'=== إضافة فئة جديدة: "أدوات كهربائية" ==='
INSERT INTO Categories (CategoryName, Description, IsActive, CreatedDate)
VALUES (N'أدوات كهربائية', N'أدوات ومعدات كهربائية', 1, GETDATE());

-- إضافة منتج بالفئة الجديدة
PRINT N''
PRINT N'=== إضافة منتج بالفئة الجديدة ==='
DECLARE @CategoryID INT = (SELECT CategoryID FROM Categories WHERE CategoryName = N'أدوات كهربائية');

INSERT INTO Products (ProductName, SKU, Description, CategoryID, PurchasePrice, SellingPrice, StockQuantity, IsActive, CreatedDate)
VALUES (
    N'مثقاب كهربائي',
    N'ELE-DRI-001',
    N'مثقاب كهربائي عالي الجودة 500 واط',
    @CategoryID,
    150.00,
    220.00,
    10,
    1,
    GETDATE()
);

-- عرض النتائج
PRINT N''
PRINT N'=== النتائج النهائية ==='
SELECT COUNT(*) as TotalCategories FROM Categories;
SELECT COUNT(*) as TotalProducts FROM Products;

-- عرض آخر منتج مضاف
SELECT TOP 1
    p.ProductID,
    p.ProductName,
    p.SKU,
    p.SellingPrice,
    c.CategoryName,
    p.CreatedDate
FROM Products p
LEFT JOIN Categories c ON p.CategoryID = c.CategoryID
ORDER BY p.ProductID DESC;

PRINT N'تم إضافة الفئة والمنتج بنجاح!'
