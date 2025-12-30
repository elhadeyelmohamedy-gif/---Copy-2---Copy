-- إنشاء جداول السلة في قاعدة البيانات
USE [BasetDB]
GO

-- إنشاء جدول السلة
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Carts]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Carts](
        [CartID] [int] IDENTITY(1,1) NOT NULL,
        [PhoneNumber] [nvarchar](20) NOT NULL,
        [CreatedDate] [datetime] NULL DEFAULT (getdate()),
        [ModifiedDate] [datetime] NULL DEFAULT (getdate()),
        [IsActive] [bit] NULL DEFAULT ((1)),
        PRIMARY KEY CLUSTERED ([CartID] ASC),
        CONSTRAINT [UQ_Carts_PhoneNumber] UNIQUE NONCLUSTERED ([PhoneNumber] ASC)
    )
    PRINT N'تم إنشاء جدول Carts'
END
ELSE
    PRINT N'جدول Carts موجود بالفعل'
GO

-- إنشاء جدول عناصر السلة
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[CartItems]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[CartItems](
        [CartItemID] [int] IDENTITY(1,1) NOT NULL,
        [CartID] [int] NOT NULL,
        [ProductID] [int] NOT NULL,
        [Quantity] [int] NOT NULL DEFAULT ((1)),
        [Price] [decimal](18, 2) NOT NULL,
        [AddedDate] [datetime] NULL DEFAULT (getdate()),
        PRIMARY KEY CLUSTERED ([CartItemID] ASC),
        FOREIGN KEY([CartID]) REFERENCES [dbo].[Carts] ([CartID]) ON DELETE CASCADE,
        FOREIGN KEY([ProductID]) REFERENCES [dbo].[Products] ([ProductID])
    )
    PRINT N'تم إنشاء جدول CartItems'
END
ELSE
    PRINT N'جدول CartItems موجود بالفعل'
GO

-- إنشاء فهرس لتحسين الأداء
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_CartItems_CartID_ProductID')
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX [IX_CartItems_CartID_ProductID] ON [dbo].[CartItems]
    (
        [CartID] ASC,
        [ProductID] ASC
    )
    PRINT N'تم إنشاء فهرس IX_CartItems_CartID_ProductID'
END
ELSE
    PRINT N'فهرس IX_CartItems_CartID_ProductID موجود بالفعل'
GO

-- عرض الجداول المنشأة
SELECT 
    TABLE_NAME,
    TABLE_TYPE
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_NAME IN ('Carts', 'CartItems')
ORDER BY TABLE_NAME;

PRINT N'تم إنشاء جداول السلة بنجاح!'
