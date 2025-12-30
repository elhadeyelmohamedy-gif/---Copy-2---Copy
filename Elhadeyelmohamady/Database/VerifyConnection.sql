-- التحقق من الاتصال الصحيح بقاعدة البيانات
-- شغل هذا الاستعلام في أداة إدارة قاعدة البيانات

-- 1. التأكد من قاعدة البيانات الحالية
SELECT 
    DB_NAME() as CurrentDatabase,
    @@SERVERNAME as ServerName,
    GETDATE() as CurrentTime;

-- 2. التأكد من وجود قاعدة البيانات BasetDB
IF EXISTS (SELECT 1 FROM sys.databases WHERE name = 'BasetDB')
    PRINT N'✅ قاعدة البيانات BasetDB موجودة'
ELSE
    PRINT N'❌ قاعدة البيانات BasetDB غير موجودة'

-- 3. الانتقال إلى قاعدة البيانات الصحيحة
USE BasetDB;

-- 4. عرض عدد المنتجات
SELECT 
    COUNT(*) as TotalProducts,
    COUNT(CASE WHEN IsActive = 1 THEN 1 END) as ActiveProducts
FROM Products;

-- 5. عرض آخر 5 منتجات
SELECT TOP 5
    ProductID,
    ProductName,
    SellingPrice,
    StockQuantity,
    CreatedDate
FROM Products
ORDER BY ProductID DESC;

-- 6. عرض الفئات
SELECT COUNT(*) as TotalCategories FROM Categories;

PRINT N'إذا رأيت هذه البيانات، فأنت متصل بقاعدة البيانات الصحيحة!'
