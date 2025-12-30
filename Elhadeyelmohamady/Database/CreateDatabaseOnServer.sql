-- إنشاء قاعدة البيانات على السيرفر DESKTOP-DG7VSOO
USE [master]
GO

-- حذف قاعدة البيانات إذا كانت موجودة
IF EXISTS (SELECT name FROM sys.databases WHERE name = N'BasetDB')
BEGIN
    ALTER DATABASE [BasetDB] SET SINGLE_USER WITH ROLLBACK IMMEDIATE
    DROP DATABASE [BasetDB]
END
GO

-- إنشاء قاعدة البيانات الجديدة
CREATE DATABASE [BasetDB]
GO

USE [BasetDB]
GO

-- إنشاء جدول الفئات
CREATE TABLE [dbo].[Categories](
    [CategoryID] [int] IDENTITY(1,1) NOT NULL,
    [CategoryName] [nvarchar](100) NOT NULL,
    [Description] [nvarchar](255) NULL,
    [IsActive] [bit] NULL DEFAULT ((1)),
    [CreatedDate] [datetime] NULL DEFAULT (getdate()),
    [ModifiedDate] [datetime] NULL,
    PRIMARY KEY CLUSTERED ([CategoryID] ASC)
)
GO

-- إنشاء جدول العملاء
CREATE TABLE [dbo].[Customers](
    [CustomerID] [int] IDENTITY(1,1) NOT NULL,
    [CustomerName] [nvarchar](100) NOT NULL,
    [PhoneNumber] [nvarchar](20) NOT NULL,
    [Email] [nvarchar](100) NULL,
    [Address] [nvarchar](255) NULL,
    [City] [nvarchar](50) NULL,
    [Country] [nvarchar](50) NULL DEFAULT (N'جمهورية مصر العربية'),
    [PostalCode] [nvarchar](20) NULL,
    [VATNumber] [nvarchar](50) NULL,
    [Notes] [nvarchar](max) NULL,
    [IsActive] [bit] NULL DEFAULT ((1)),
    [CreatedDate] [datetime] NULL DEFAULT (getdate()),
    [ModifiedDate] [datetime] NULL,
    [cus_password] [nvarchar](50) NULL,
    PRIMARY KEY CLUSTERED ([CustomerID] ASC),
    CONSTRAINT [UQ_Customers_PhoneNumber] UNIQUE NONCLUSTERED ([PhoneNumber] ASC)
)
GO

-- إنشاء جدول المنتجات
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
GO

-- إنشاء جدول الطلبات
CREATE TABLE [dbo].[Orders](
    [OrderID] [int] IDENTITY(1,1) NOT NULL,
    [CustomerID] [int] NULL,
    [OrderDate] [datetime] NULL DEFAULT (getdate()),
    [DeliveryDate] [datetime] NULL,
    [Status] [nvarchar](50) NULL DEFAULT (N'جديد'),
    [TotalAmount] [decimal](18, 2) NULL DEFAULT ((0)),
    [VATAmount] [decimal](18, 2) NULL DEFAULT ((0)),
    [DiscountAmount] [decimal](18, 2) NULL DEFAULT ((0)),
    [NetAmount] [decimal](18, 2) NULL DEFAULT ((0)),
    [PaymentMethod] [nvarchar](50) NULL,
    [PaymentStatus] [nvarchar](50) NULL DEFAULT (N'غير مدفوع'),
    [Notes] [nvarchar](max) NULL,
    [CreatedDate] [datetime] NULL DEFAULT (getdate()),
    [ModifiedDate] [datetime] NULL,
    PRIMARY KEY CLUSTERED ([OrderID] ASC),
    FOREIGN KEY([CustomerID]) REFERENCES [dbo].[Customers] ([CustomerID])
)
GO

-- إنشاء جدول تفاصيل الطلبات
CREATE TABLE [dbo].[OrderDetails](
    [OrderDetailID] [int] IDENTITY(1,1) NOT NULL,
    [OrderID] [int] NULL,
    [ProductID] [int] NULL,
    [Quantity] [int] NOT NULL DEFAULT ((1)),
    [UnitPrice] [decimal](18, 2) NOT NULL DEFAULT ((0)),
    [VATRate] [decimal](5, 2) NULL DEFAULT ((15.00)),
    [VATAmount] [decimal](18, 2) NULL DEFAULT ((0)),
    [DiscountAmount] [decimal](18, 2) NULL DEFAULT ((0)),
    [TotalAmount] [decimal](18, 2) NULL DEFAULT ((0)),
    PRIMARY KEY CLUSTERED ([OrderDetailID] ASC),
    FOREIGN KEY([OrderID]) REFERENCES [dbo].[Orders] ([OrderID]),
    FOREIGN KEY([ProductID]) REFERENCES [dbo].[Products] ([ProductID])
)
GO

-- إنشاء جدول الفواتير
CREATE TABLE [dbo].[Invoices](
    [InvoiceID] [int] IDENTITY(1,1) NOT NULL,
    [OrderID] [int] NULL,
    [InvoiceNumber] [nvarchar](50) NOT NULL,
    [InvoiceDate] [datetime] NULL DEFAULT (getdate()),
    [DueDate] [datetime] NULL,
    [TotalAmount] [decimal](18, 2) NULL DEFAULT ((0)),
    [VATAmount] [decimal](18, 2) NULL DEFAULT ((0)),
    [DiscountAmount] [decimal](18, 2) NULL DEFAULT ((0)),
    [NetAmount] [decimal](18, 2) NULL DEFAULT ((0)),
    [PaidAmount] [decimal](18, 2) NULL DEFAULT ((0)),
    [RemainingAmount] [decimal](18, 2) NULL DEFAULT ((0)),
    [PaymentStatus] [nvarchar](50) NULL DEFAULT (N'غير مدفوع'),
    [QRCode] [nvarchar](max) NULL,
    [PIH] [nvarchar](max) NULL,
    [Notes] [nvarchar](max) NULL,
    [CreatedDate] [datetime] NULL DEFAULT (getdate()),
    [ModifiedDate] [datetime] NULL,
    PRIMARY KEY CLUSTERED ([InvoiceID] ASC),
    FOREIGN KEY([OrderID]) REFERENCES [dbo].[Orders] ([OrderID])
)
GO

PRINT N'تم إنشاء قاعدة البيانات وجداولها بنجاح على السيرفر'
