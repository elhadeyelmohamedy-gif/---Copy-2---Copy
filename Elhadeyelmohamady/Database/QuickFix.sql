-- حل سريع لمشكلة قاعدة البيانات
-- شغل هذا الاستعلام في LocalDB

-- التأكد من قاعدة البيانات
USE [master]
GO

-- إنشاء قاعدة البيانات إذا لم تكن موجودة
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'BasetDB')
BEGIN
    CREATE DATABASE [BasetDB]
END
GO

USE [BasetDB]
GO

-- التأكد من وجود الجداول وإنشاؤها إذا لم تكن موجودة
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Categories]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Categories](
        [CategoryID] [int] IDENTITY(1,1) NOT NULL,
        [CategoryName] [nvarchar](100) NOT NULL,
        [Description] [nvarchar](255) NULL,
        [IsActive] [bit] NULL DEFAULT ((1)),
        [CreatedDate] [datetime] NULL DEFAULT (getdate()),
        [ModifiedDate] [datetime] NULL,
        PRIMARY KEY CLUSTERED ([CategoryID] ASC)
    )
END
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Products]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Products](
        [ProductID] [int] IDENTITY(1,1) NOT NULL,
        [ProductName] [nvarchar](100) NOT NULL,
        [SKU] [nvarchar](50) NULL,
        [Barcode] [nvarchar](50) NULL,
        [Description] [nvarchar](max) NULL,
        [CategoryID] [int] NULL,
        [PurchasePrice] [decimal](18, 2) NULL DEFAULT ((0)),
        [SellingPrice] [decimal](18, 2) NULL DEFAULT ((0)),
        [DiscountPrice] [decimal](18, 2) NULL DEFAULT ((0)),
        [VATRate] [decimal](5, 2) NULL DEFAULT ((15.00)),
        [StockQuantity] [int] NULL DEFAULT ((0)),
        [MinStockLevel] [int] NULL DEFAULT ((5)),
        [ImageURL] [nvarchar](255) NULL,
        [IsActive] [bit] NULL DEFAULT ((1)),
        [CreatedDate] [datetime] NULL DEFAULT (getdate()),
        [ModifiedDate] [datetime] NULL,
        PRIMARY KEY CLUSTERED ([ProductID] ASC),
        FOREIGN KEY([CategoryID]) REFERENCES [dbo].[Categories] ([CategoryID])
    )
END
GO

-- إدراج البيانات الأساسية إذا لم تكن موجودة
IF NOT EXISTS (SELECT 1 FROM Categories)
BEGIN
    INSERT [dbo].[Categories] ([CategoryName], [Description], [IsActive], [CreatedDate]) VALUES 
    (N'جرانيت', N'جرانيت طبيعي وصناعي', 1, GETDATE()),
    (N'رخام', N' وصناعي', 1, GETDATE()),
    (N'زيوت السيارات', N'زيوت ومواد تشحيم السيارات', 1, GETDATE()),
    (N'إكسسوارات السيارات', N' وإكسسوارات السيارات', 1, GETDATE()),
    (N'تحف', N'ملمعات جلد و فرش و ورنيش', 1, GETDATE()),
    (N'مايكا', N'مايكا', 1, GETDATE()),
    (N'متنوع', N'منتجات متنوعة', 1, GETDATE())
END
GO

IF NOT EXISTS (SELECT 1 FROM Products)
BEGIN
    INSERT [dbo].[Products] ([ProductName], [SKU], [Description], [CategoryID], [PurchasePrice], [SellingPrice], [StockQuantity], [IsActive], [CreatedDate]) VALUES 
    (N'رخام جلالة', N'MAR-GAL-001', N'رخام جلالة طبيعي عالي الجودة', 2, 280.00, 350.00, 50, 1, GETDATE()),
    (N'جرانيت اسوان', N'GRA-ASW-001', N'جرانيت أسوان طبيعي أسود', 1, 400.00, 500.00, 30, 1, GETDATE()),
    (N'ماء موبيل', N'OIL-MOB-001', N'ماء تبريد السيارة', 3, 75.00, 95.00, 100, 1, GETDATE()),
    (N'زيت موبيل 10000', N'OIL-MOB-002', N'زيت موبيل 10000 للمحركات', 3, 220.00, 280.00, 75, 1, GETDATE()),
    (N'طقم دواسات سيارة', N'ACC-PED-001', N'طقم دواسات سيارة عالي الجودة', 4, 150.00, 200.00, 25, 1, GETDATE())
END
GO

PRINT N'تم إنشاء قاعدة البيانات والبيانات الأساسية بنجاح'

-- عرض النتائج
SELECT COUNT(*) as ProductCount FROM Products;
SELECT COUNT(*) as CategoryCount FROM Categories;
