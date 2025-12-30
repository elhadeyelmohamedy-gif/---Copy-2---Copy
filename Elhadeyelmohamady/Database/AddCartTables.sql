-- ===================================================================
-- سكربت إضافة جداول السلة (Shopping Cart Tables)
-- تاريخ الإنشاء: 2025-01-12
-- الوصف: إنشاء جداول Carts و CartItems لحفظ سلة التسوق في قاعدة البيانات
-- ===================================================================

USE [BasetDB]
GO

PRINT N'بدء إنشاء جداول السلة...'
GO

-- ===================================================================
-- 1. إنشاء جدول السلة الرئيسي (Carts)
-- ===================================================================

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Carts]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Carts](
        [CartID] [int] IDENTITY(1,1) NOT NULL,
        [PhoneNumber] [nvarchar](20) NOT NULL,
        [CreatedDate] [datetime] NOT NULL DEFAULT (getdate()),
        [ModifiedDate] [datetime] NOT NULL DEFAULT (getdate()),
        [IsActive] [bit] NOT NULL DEFAULT ((1)),
        
        CONSTRAINT [PK_Carts] PRIMARY KEY CLUSTERED ([CartID] ASC),
        CONSTRAINT [UQ_Carts_PhoneNumber] UNIQUE NONCLUSTERED ([PhoneNumber] ASC)
    ) ON [PRIMARY]
    
    PRINT N'✅ تم إنشاء جدول Carts بنجاح'
END
ELSE
BEGIN
    PRINT N'⚠️  جدول Carts موجود بالفعل'
END
GO

-- ===================================================================
-- 2. إنشاء جدول عناصر السلة (CartItems)
-- ===================================================================

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[CartItems]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[CartItems](
        [CartItemID] [int] IDENTITY(1,1) NOT NULL,
        [CartID] [int] NOT NULL,
        [ProductID] [int] NOT NULL,
        [Quantity] [int] NOT NULL DEFAULT ((1)),
        [Price] [decimal](18, 2) NOT NULL,
        [AddedDate] [datetime] NOT NULL DEFAULT (getdate()),
        
        CONSTRAINT [PK_CartItems] PRIMARY KEY CLUSTERED ([CartItemID] ASC),
        CONSTRAINT [FK_CartItems_Carts] FOREIGN KEY([CartID]) REFERENCES [dbo].[Carts] ([CartID]) ON DELETE CASCADE,
        CONSTRAINT [FK_CartItems_Products] FOREIGN KEY([ProductID]) REFERENCES [dbo].[Products] ([ProductID]),
        CONSTRAINT [CK_CartItems_Quantity] CHECK ([Quantity] > 0),
        CONSTRAINT [CK_CartItems_Price] CHECK ([Price] >= 0)
    ) ON [PRIMARY]
    
    PRINT N'✅ تم إنشاء جدول CartItems بنجاح'
END
ELSE
BEGIN
    PRINT N'⚠️  جدول CartItems موجود بالفعل'
END
GO

-- ===================================================================
-- 3. إنشاء الفهارس لتحسين الأداء
-- ===================================================================

-- فهرس فريد لمنع تكرار المنتج في نفس السلة
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_CartItems_CartID_ProductID' AND object_id = OBJECT_ID('CartItems'))
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX [IX_CartItems_CartID_ProductID] ON [dbo].[CartItems]
    (
        [CartID] ASC,
        [ProductID] ASC
    )
    PRINT N'✅ تم إنشاء فهرس IX_CartItems_CartID_ProductID'
END
ELSE
BEGIN
    PRINT N'⚠️  فهرس IX_CartItems_CartID_ProductID موجود بالفعل'
END
GO

-- فهرس لتسريع البحث بالهاتف
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Carts_PhoneNumber' AND object_id = OBJECT_ID('Carts'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Carts_PhoneNumber] ON [dbo].[Carts]
    (
        [PhoneNumber] ASC
    )
    PRINT N'✅ تم إنشاء فهرس IX_Carts_PhoneNumber'
END
ELSE
BEGIN
    PRINT N'⚠️  فهرس IX_Carts_PhoneNumber موجود بالفعل'
END
GO

-- ===================================================================
-- 4. إضافة تعليقات على الجداول والأعمدة
-- ===================================================================

-- تعليقات جدول Carts
EXEC sys.sp_addextendedproperty 
    @name=N'MS_Description', 
    @value=N'جدول السلة الرئيسي - يحتوي على معلومات السلة لكل عميل', 
    @level0type=N'SCHEMA', @level0name=N'dbo', 
    @level1type=N'TABLE', @level1name=N'Carts'
GO

EXEC sys.sp_addextendedproperty 
    @name=N'MS_Description', 
    @value=N'معرف السلة الفريد', 
    @level0type=N'SCHEMA', @level0name=N'dbo', 
    @level1type=N'TABLE', @level1name=N'Carts', 
    @level2type=N'COLUMN', @level2name=N'CartID'
GO

EXEC sys.sp_addextendedproperty 
    @name=N'MS_Description', 
    @value=N'رقم هاتف العميل', 
    @level0type=N'SCHEMA', @level0name=N'dbo', 
    @level1type=N'TABLE', @level1name=N'Carts', 
    @level2type=N'COLUMN', @level2name=N'PhoneNumber'
GO

-- تعليقات جدول CartItems
EXEC sys.sp_addextendedproperty 
    @name=N'MS_Description', 
    @value=N'جدول عناصر السلة - يحتوي على المنتجات المضافة لكل سلة', 
    @level0type=N'SCHEMA', @level0name=N'dbo', 
    @level1type=N'TABLE', @level1name=N'CartItems'
GO

EXEC sys.sp_addextendedproperty 
    @name=N'MS_Description', 
    @value=N'معرف عنصر السلة الفريد', 
    @level0type=N'SCHEMA', @level0name=N'dbo', 
    @level1type=N'TABLE', @level1name=N'CartItems', 
    @level2type=N'COLUMN', @level2name=N'CartItemID'
GO

EXEC sys.sp_addextendedproperty 
    @name=N'MS_Description', 
    @value=N'معرف السلة المرتبطة', 
    @level0type=N'SCHEMA', @level0name=N'dbo', 
    @level1type=N'TABLE', @level1name=N'CartItems', 
    @level2type=N'COLUMN', @level2name=N'CartID'
GO

EXEC sys.sp_addextendedproperty 
    @name=N'MS_Description', 
    @value=N'معرف المنتج', 
    @level0type=N'SCHEMA', @level0name=N'dbo', 
    @level1type=N'TABLE', @level1name=N'CartItems', 
    @level2type=N'COLUMN', @level2name=N'ProductID'
GO

EXEC sys.sp_addextendedproperty 
    @name=N'MS_Description', 
    @value=N'كمية المنتج في السلة', 
    @level0type=N'SCHEMA', @level0name=N'dbo', 
    @level1type=N'TABLE', @level1name=N'CartItems', 
    @level2type=N'COLUMN', @level2name=N'Quantity'
GO

EXEC sys.sp_addextendedproperty 
    @name=N'MS_Description', 
    @value=N'سعر المنتج وقت الإضافة للسلة', 
    @level0type=N'SCHEMA', @level0name=N'dbo', 
    @level1type=N'TABLE', @level1name=N'CartItems', 
    @level2type=N'COLUMN', @level2name=N'Price'
GO

-- ===================================================================
-- 5. عرض النتائج النهائية
-- ===================================================================

PRINT N''
PRINT N'====================================================================='
PRINT N'تم الانتهاء من إنشاء جداول السلة'
PRINT N'====================================================================='

-- عرض الجداول المنشأة
SELECT 
    TABLE_NAME as 'اسم الجدول',
    TABLE_TYPE as 'نوع الجدول'
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_NAME IN ('Carts', 'CartItems')
ORDER BY TABLE_NAME

-- عرض الفهارس المنشأة
SELECT 
    t.name as 'الجدول',
    i.name as 'اسم الفهرس',
    i.type_desc as 'نوع الفهرس'
FROM sys.indexes i
INNER JOIN sys.tables t ON i.object_id = t.object_id
WHERE t.name IN ('Carts', 'CartItems')
AND i.name IS NOT NULL
ORDER BY t.name, i.name

PRINT N''
PRINT N'✅ تم إنشاء جداول السلة بنجاح!'
PRINT N'📋 الجداول المنشأة:'
PRINT N'   - Carts: جدول السلة الرئيسي'
PRINT N'   - CartItems: جدول عناصر السلة'
PRINT N'🔍 الفهارس المنشأة:'
PRINT N'   - IX_CartItems_CartID_ProductID: فهرس فريد لمنع التكرار'
PRINT N'   - IX_Carts_PhoneNumber: فهرس لتسريع البحث بالهاتف'
PRINT N'🔗 العلاقات المنشأة:'
PRINT N'   - CartItems -> Carts (CASCADE DELETE)'
PRINT N'   - CartItems -> Products'
PRINT N''
GO
