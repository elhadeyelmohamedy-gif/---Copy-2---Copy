-- ===================================================================
-- سكربت إضافة جدول إعدادات التوصيل
-- تاريخ الإنشاء: 2025-01-12
-- الوصف: إنشاء جدول DeliverySettings لإدارة رسوم التوصيل
-- ===================================================================

USE [BasetDB]
GO

PRINT N'بدء إنشاء جدول إعدادات التوصيل...'
GO

-- ===================================================================
-- 1. إنشاء جدول إعدادات التوصيل (DeliverySettings)
-- ===================================================================

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[DeliverySettings]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[DeliverySettings](
        [SettingID] [int] IDENTITY(1,1) NOT NULL,
        [SettingKey] [nvarchar](50) NOT NULL,
        [SettingValue] [nvarchar](255) NOT NULL,
        [Description] [nvarchar](500) NULL,
        [IsActive] [bit] NOT NULL DEFAULT ((1)),
        [CreatedDate] [datetime] NOT NULL DEFAULT (getdate()),
        [ModifiedDate] [datetime] NULL,
        
        CONSTRAINT [PK_DeliverySettings] PRIMARY KEY CLUSTERED ([SettingID] ASC),
        CONSTRAINT [UQ_DeliverySettings_Key] UNIQUE NONCLUSTERED ([SettingKey] ASC)
    ) ON [PRIMARY]
    
    PRINT N'✅ تم إنشاء جدول DeliverySettings بنجاح'
END
ELSE
BEGIN
    PRINT N'⚠️  جدول DeliverySettings موجود بالفعل'
END
GO

-- ===================================================================
-- 2. إدراج البيانات الافتراضية
-- ===================================================================

-- إعدادات رسوم التوصيل الافتراضية
IF NOT EXISTS (SELECT * FROM DeliverySettings WHERE SettingKey = 'DeliveryEnabled')
BEGIN
    INSERT INTO DeliverySettings (SettingKey, SettingValue, Description) 
    VALUES ('DeliveryEnabled', 'true', 'تفعيل خدمة التوصيل')
    PRINT N'✅ تم إضافة إعداد تفعيل التوصيل'
END

IF NOT EXISTS (SELECT * FROM DeliverySettings WHERE SettingKey = 'DeliveryNotice')
BEGIN
    INSERT INTO DeliverySettings (SettingKey, SettingValue, Description) 
    VALUES ('DeliveryNotice', 'رسوم التوصيل تختلف حسب المنطقة والكمية. سيتم تحديد الرسوم عند تأكيد الطلب.', 'تنويه رسوم التوصيل للعملاء')
    PRINT N'✅ تم إضافة تنويه رسوم التوصيل'
END

IF NOT EXISTS (SELECT * FROM DeliverySettings WHERE SettingKey = 'MinOrderForFreeDelivery')
BEGIN
    INSERT INTO DeliverySettings (SettingKey, SettingValue, Description) 
    VALUES ('MinOrderForFreeDelivery', '1000', 'الحد الأدنى للطلب للحصول على توصيل مجاني (بالجنيه المصري)')
    PRINT N'✅ تم إضافة الحد الأدنى للتوصيل المجاني'
END

IF NOT EXISTS (SELECT * FROM DeliverySettings WHERE SettingKey = 'DefaultDeliveryFee')
BEGIN
    INSERT INTO DeliverySettings (SettingKey, SettingValue, Description) 
    VALUES ('DefaultDeliveryFee', '50', 'رسوم التوصيل الافتراضية (بالجنيه المصري)')
    PRINT N'✅ تم إضافة رسوم التوصيل الافتراضية'
END

IF NOT EXISTS (SELECT * FROM DeliverySettings WHERE SettingKey = 'ContactForDelivery')
BEGIN
    INSERT INTO DeliverySettings (SettingKey, SettingValue, Description) 
    VALUES ('ContactForDelivery', 'للاستفسار عن رسوم التوصيل، يرجى التواصل معنا على الرقم: 01234567890', 'رسالة التواصل لرسوم التوصيل')
    PRINT N'✅ تم إضافة رسالة التواصل'
END

-- ===================================================================
-- 3. إنشاء فهرس لتحسين الأداء
-- ===================================================================

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_DeliverySettings_Key_Active' AND object_id = OBJECT_ID('DeliverySettings'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_DeliverySettings_Key_Active] ON [dbo].[DeliverySettings]
    (
        [SettingKey] ASC,
        [IsActive] ASC
    )
    PRINT N'✅ تم إنشاء فهرس IX_DeliverySettings_Key_Active'
END
ELSE
BEGIN
    PRINT N'⚠️  فهرس IX_DeliverySettings_Key_Active موجود بالفعل'
END
GO

-- ===================================================================
-- 4. إضافة تعليقات على الجدول والأعمدة
-- ===================================================================

EXEC sys.sp_addextendedproperty 
    @name=N'MS_Description', 
    @value=N'جدول إعدادات التوصيل - يحتوي على إعدادات رسوم التوصيل والتنويهات', 
    @level0type=N'SCHEMA', @level0name=N'dbo', 
    @level1type=N'TABLE', @level1name=N'DeliverySettings'
GO

EXEC sys.sp_addextendedproperty 
    @name=N'MS_Description', 
    @value=N'معرف الإعداد الفريد', 
    @level0type=N'SCHEMA', @level0name=N'dbo', 
    @level1type=N'TABLE', @level1name=N'DeliverySettings', 
    @level2type=N'COLUMN', @level2name=N'SettingID'
GO

EXEC sys.sp_addextendedproperty 
    @name=N'MS_Description', 
    @value=N'مفتاح الإعداد (فريد)', 
    @level0type=N'SCHEMA', @level0name=N'dbo', 
    @level1type=N'TABLE', @level1name=N'DeliverySettings', 
    @level2type=N'COLUMN', @level2name=N'SettingKey'
GO

EXEC sys.sp_addextendedproperty 
    @name=N'MS_Description', 
    @value=N'قيمة الإعداد', 
    @level0type=N'SCHEMA', @level0name=N'dbo', 
    @level1type=N'TABLE', @level1name=N'DeliverySettings', 
    @level2type=N'COLUMN', @level2name=N'SettingValue'
GO

-- ===================================================================
-- 5. عرض النتائج النهائية
-- ===================================================================

PRINT N''
PRINT N'====================================================================='
PRINT N'تم الانتهاء من إنشاء جدول إعدادات التوصيل'
PRINT N'====================================================================='

-- عرض الإعدادات المضافة
SELECT 
    SettingKey as 'مفتاح الإعداد',
    SettingValue as 'القيمة',
    Description as 'الوصف'
FROM DeliverySettings
WHERE IsActive = 1
ORDER BY SettingKey

PRINT N''
PRINT N'✅ تم إنشاء جدول إعدادات التوصيل بنجاح!'
PRINT N'📋 الإعدادات المضافة:'
PRINT N'   - DeliveryEnabled: تفعيل خدمة التوصيل'
PRINT N'   - DeliveryNotice: تنويه رسوم التوصيل'
PRINT N'   - MinOrderForFreeDelivery: الحد الأدنى للتوصيل المجاني'
PRINT N'   - DefaultDeliveryFee: رسوم التوصيل الافتراضية'
PRINT N'   - ContactForDelivery: رسالة التواصل'
PRINT N''
GO
