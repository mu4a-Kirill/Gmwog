USE [master]
GO
/****** Объект:  Database [GmwogDb]    Дата создания скрипта: 19.12.2026 11:57:50 ******/ 
CREATE DATABASE [GmwogDb]
 CONTAINMENT = NONE
 ON  PRIMARY 
( NAME = N'GmwogDb', FILENAME = N'C:\Program Files\Microsoft SQL Server\MSSQL16.SQLEXPRESS\MSSQL\DATA\GmwogDb.mdf' , SIZE = 8192KB , MAXSIZE = UNLIMITED, FILEGROWTH = 65536KB )
 LOG ON 
( NAME = N'GmwogDb_log', FILENAME = N'C:\Program Files\Microsoft SQL Server\MSSQL16.SQLEXPRESS\MSSQL\DATA\GmwogDb_log.ldf' , SIZE = 8192KB , MAXSIZE = 2048GB , FILEGROWTH = 65536KB )
 WITH CATALOG_COLLATION = DATABASE_DEFAULT, LEDGER = OFF
GO
ALTER DATABASE [GmwogDb] SET COMPATIBILITY_LEVEL = 160
GO
IF (1 = FULLTEXTSERVICEPROPERTY('IsFullTextInstalled'))
begin
EXEC [GmwogDb].[dbo].[sp_fulltext_database] @action = 'enable'
end
GO
ALTER DATABASE [GmwogDb] SET ANSI_NULL_DEFAULT OFF 
GO
ALTER DATABASE [GmwogDb] SET ANSI_NULLS OFF 
GO
ALTER DATABASE [GmwogDb] SET ANSI_PADDING OFF 
GO
ALTER DATABASE [GmwogDb] SET ANSI_WARNINGS OFF 
GO
ALTER DATABASE [GmwogDb] SET ARITHABORT OFF 
GO
ALTER DATABASE [GmwogDb] SET AUTO_CLOSE ON 
GO
ALTER DATABASE [GmwogDb] SET AUTO_SHRINK OFF 
GO
ALTER DATABASE [GmwogDb] SET AUTO_UPDATE_STATISTICS ON 
GO
ALTER DATABASE [GmwogDb] SET CURSOR_CLOSE_ON_COMMIT OFF 
GO
ALTER DATABASE [GmwogDb] SET CURSOR_DEFAULT  GLOBAL 
GO
ALTER DATABASE [GmwogDb] SET CONCAT_NULL_YIELDS_NULL OFF 
GO
ALTER DATABASE [GmwogDb] SET NUMERIC_ROUNDABORT OFF 
GO
ALTER DATABASE [GmwogDb] SET QUOTED_IDENTIFIER OFF 
GO
ALTER DATABASE [GmwogDb] SET RECURSIVE_TRIGGERS OFF 
GO
ALTER DATABASE [GmwogDb] SET  ENABLE_BROKER 
GO
ALTER DATABASE [GmwogDb] SET AUTO_UPDATE_STATISTICS_ASYNC OFF 
GO
ALTER DATABASE [GmwogDb] SET DATE_CORRELATION_OPTIMIZATION OFF 
GO
ALTER DATABASE [GmwogDb] SET TRUSTWORTHY OFF 
GO
ALTER DATABASE [GmwogDb] SET ALLOW_SNAPSHOT_ISOLATION OFF 
GO
ALTER DATABASE [GmwogDb] SET PARAMETERIZATION SIMPLE 
GO
ALTER DATABASE [GmwogDb] SET READ_COMMITTED_SNAPSHOT OFF 
GO
ALTER DATABASE [GmwogDb] SET HONOR_BROKER_PRIORITY OFF 
GO
ALTER DATABASE [GmwogDb] SET RECOVERY SIMPLE 
GO
ALTER DATABASE [GmwogDb] SET  MULTI_USER 
GO
ALTER DATABASE [GmwogDb] SET PAGE_VERIFY CHECKSUM  
GO
ALTER DATABASE [GmwogDb] SET DB_CHAINING OFF 
GO
ALTER DATABASE [GmwogDb] SET FILESTREAM( NON_TRANSACTED_ACCESS = OFF ) 
GO
ALTER DATABASE [GmwogDb] SET TARGET_RECOVERY_TIME = 60 SECONDS 
GO
ALTER DATABASE [GmwogDb] SET DELAYED_DURABILITY = DISABLED 
GO
ALTER DATABASE [GmwogDb] SET ACCELERATED_DATABASE_RECOVERY = OFF  
GO
ALTER DATABASE [GmwogDb] SET QUERY_STORE = ON
GO
ALTER DATABASE [GmwogDb] SET QUERY_STORE (OPERATION_MODE = READ_WRITE, CLEANUP_POLICY = (STALE_QUERY_THRESHOLD_DAYS = 30), DATA_FLUSH_INTERVAL_SECONDS = 900, INTERVAL_LENGTH_MINUTES = 60, MAX_STORAGE_SIZE_MB = 1000, QUERY_CAPTURE_MODE = AUTO, SIZE_BASED_CLEANUP_MODE = AUTO, MAX_PLANS_PER_QUERY = 200, WAIT_STATS_CAPTURE_MODE = ON)
GO
USE [GmwogDb]
GO
/****** Объект:  Table [dbo].[CartItems]    Дата создания скрипта: 19.12.2026 11:57:51 ******/ 
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[CartItems](
	[UserId] [int] NOT NULL,
	[ProductId] [int] NOT NULL,
	[Quantity] [int] NOT NULL,
	[AddedAt] [datetime2](0) NOT NULL,
	[UpdatedAt] [datetime2](0) NOT NULL,
 CONSTRAINT [PK_CartItems] PRIMARY KEY CLUSTERED 
(
	[UserId] ASC,
	[ProductId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Объект:  Table [dbo].[Categories]    Дата создания скрипта: 19.12.2026 11:57:51 ******/ 
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Categories](
	[CategoryId] [int] IDENTITY(1,1) NOT NULL,
	[Name] [nvarchar](100) NOT NULL,
	[Description] [nvarchar](500) NULL,
 CONSTRAINT [PK_Categories] PRIMARY KEY CLUSTERED 
(
	[CategoryId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Объект:  Table [dbo].[Favorites]    Дата создания скрипта: 19.12.2026 11:57:51 ******/ 
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Favorites](
	[UserId] [int] NOT NULL,
	[ProductId] [int] NOT NULL,
	[AddedAt] [datetime2](0) NOT NULL,
 CONSTRAINT [PK_Favorites] PRIMARY KEY CLUSTERED 
(
	[UserId] ASC,
	[ProductId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Объект:  Table [dbo].[OrderItems]    Дата создания скрипта: 19.12.2026 11:57:51 ******/ 
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[OrderItems](
	[OrderItemId] [int] IDENTITY(1,1) NOT NULL,
	[OrderId] [int] NOT NULL,
	[ProductId] [int] NOT NULL,
	[ProductName] [nvarchar](200) NOT NULL,
	[Quantity] [int] NOT NULL,
	[UnitPrice] [decimal](18, 2) NOT NULL,
 CONSTRAINT [PK_OrderItems] PRIMARY KEY CLUSTERED 
(
	[OrderItemId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Объект:  Table [dbo].[Orders]    Дата создания скрипта: 19.12.2026 11:57:51 ******/ 
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Orders](
	[OrderId] [int] IDENTITY(1,1) NOT NULL,
	[UserId] [int] NOT NULL,
	[OrderStatusId] [int] NOT NULL,
	[CreatedAt] [datetime2](0) NOT NULL,
	[ReceivingMethod] [varchar](20) NOT NULL,
	[DeliveryAddress] [nvarchar](300) NULL,
	[PickupPointId] [int] NULL,
	[TotalAmount] [decimal](18, 2) NOT NULL,
 CONSTRAINT [PK_Orders] PRIMARY KEY CLUSTERED 
(
	[OrderId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Объект:  Table [dbo].[OrderStatuses]    Дата создания скрипта: 19.12.2026 11:57:51 ******/ 
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[OrderStatuses](
	[OrderStatusId] [int] IDENTITY(1,1) NOT NULL,
	[Code] [varchar](30) NOT NULL,
	[Name] [nvarchar](100) NOT NULL,
 CONSTRAINT [PK_OrderStatuses] PRIMARY KEY CLUSTERED 
(
	[OrderStatusId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Объект:  Table [dbo].[PickupPoints]    Дата создания скрипта: 19.12.2026 11:57:51 ******/ 
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[PickupPoints](
	[PickupPointId] [int] IDENTITY(1,1) NOT NULL,
	[Name] [nvarchar](150) NOT NULL,
	[Address] [nvarchar](300) NOT NULL,
	[IsActive] [bit] NOT NULL,
 CONSTRAINT [PK_PickupPoints] PRIMARY KEY CLUSTERED 
(
	[PickupPointId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Объект:  Table [dbo].[Products]    Дата создания скрипта: 19.12.2026 11:57:51 ******/ 
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Products](
	[ProductId] [int] IDENTITY(1,1) NOT NULL,
	[CategoryId] [int] NOT NULL,
	[Name] [nvarchar](200) NOT NULL,
	[Description] [nvarchar](2000) NOT NULL,
	[Price] [decimal](18, 2) NOT NULL,
	[ImagePath] [nvarchar](260) NOT NULL,
	[StockQuantity] [int] NOT NULL,
	[UnitsPerPackage] [int] NULL,
	[IsAvailable] [bit] NOT NULL,
	[CreatedAt] [datetime2](0) NOT NULL,
	[UpdatedAt] [datetime2](0) NOT NULL,
 CONSTRAINT [PK_Products] PRIMARY KEY CLUSTERED 
(
	[ProductId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Объект:  Table [dbo].[Reviews]    Дата создания скрипта: 19.12.2026 11:57:51 ******/ 
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Reviews](
	[ReviewId] [int] IDENTITY(1,1) NOT NULL,
	[ProductId] [int] NOT NULL,
	[UserId] [int] NOT NULL,
	[Rating] [tinyint] NOT NULL,
	[ReviewText] [nvarchar](2000) NOT NULL,
	[CreatedAt] [datetime2](0) NOT NULL,
	[UpdatedAt] [datetime2](0) NOT NULL,
 CONSTRAINT [PK_Reviews] PRIMARY KEY CLUSTERED 
(
	[ReviewId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Объект:  Table [dbo].[Roles]    Дата создания скрипта: 19.12.2026 11:57:51 ******/ 
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Roles](
	[RoleId] [int] IDENTITY(1,1) NOT NULL,
	[Code] [varchar](20) NOT NULL,
	[Name] [nvarchar](50) NOT NULL,
 CONSTRAINT [PK_Roles] PRIMARY KEY CLUSTERED 
(
	[RoleId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Объект:  Table [dbo].[Users]    Дата создания скрипта: 19.12.2026 11:57:51 ******/ 
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Users](
	[UserId] [int] IDENTITY(1,1) NOT NULL,
	[Login] [nvarchar](50) NOT NULL,
	[PasswordHash] [nvarchar](512) NOT NULL,
	[RoleId] [int] NOT NULL,
	[CreatedAt] [datetime2](0) NOT NULL,
 CONSTRAINT [PK_Users] PRIMARY KEY CLUSTERED 
(
	[UserId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
INSERT [dbo].[CartItems] ([UserId], [ProductId], [Quantity], [AddedAt], [UpdatedAt]) VALUES (3, 2, 1, CAST(N'2026-12-18T23:18:12.0000000' AS DateTime2), CAST(N'2026-12-18T23:18:12.0000000' AS DateTime2))
GO
SET IDENTITY_INSERT [dbo].[Categories] ON 

INSERT [dbo].[Categories] ([CategoryId], [Name], [Description]) VALUES (1, N'Электроника', N'Клавиатуры, мыши, наушники и другая техника')
INSERT [dbo].[Categories] ([CategoryId], [Name], [Description]) VALUES (2, N'Аксессуары', N'Кабели и полезные дополнения')
INSERT [dbo].[Categories] ([CategoryId], [Name], [Description]) VALUES (3, N'Канцелярия', N'Тетради, стикеры и другие мелочи')
INSERT [dbo].[Categories] ([CategoryId], [Name], [Description]) VALUES (4, N'Для дома', N'Небольшие товары для дома и рабочего места')
SET IDENTITY_INSERT [dbo].[Categories] OFF
GO
SET IDENTITY_INSERT [dbo].[OrderItems] ON 

INSERT [dbo].[OrderItems] ([OrderItemId], [OrderId], [ProductId], [ProductName], [Quantity], [UnitPrice]) VALUES (3, 2, 2, N'Мышь GMWOG M2', 1, CAST(1490.00 AS Decimal(18, 2)))
SET IDENTITY_INSERT [dbo].[OrderItems] OFF
GO
SET IDENTITY_INSERT [dbo].[Orders] ON 

INSERT [dbo].[Orders] ([OrderId], [UserId], [OrderStatusId], [CreatedAt], [ReceivingMethod], [DeliveryAddress], [PickupPointId], [TotalAmount]) VALUES (2, 3, 1, CAST(N'2026-12-18T23:18:21.0000000' AS DateTime2), N'Pickup', NULL, 1, CAST(1490.00 AS Decimal(18, 2)))
SET IDENTITY_INSERT [dbo].[Orders] OFF
GO
SET IDENTITY_INSERT [dbo].[OrderStatuses] ON 

INSERT [dbo].[OrderStatuses] ([OrderStatusId], [Code], [Name]) VALUES (1, N'Created', N'Оформлен')
INSERT [dbo].[OrderStatuses] ([OrderStatusId], [Code], [Name]) VALUES (2, N'Processing', N'В обработке')
INSERT [dbo].[OrderStatuses] ([OrderStatusId], [Code], [Name]) VALUES (3, N'Shipped', N'Передан в доставку')
INSERT [dbo].[OrderStatuses] ([OrderStatusId], [Code], [Name]) VALUES (4, N'Ready', N'Готов к выдаче')
INSERT [dbo].[OrderStatuses] ([OrderStatusId], [Code], [Name]) VALUES (5, N'Received', N'Получен')
INSERT [dbo].[OrderStatuses] ([OrderStatusId], [Code], [Name]) VALUES (6, N'Cancelled', N'Отменён')
SET IDENTITY_INSERT [dbo].[OrderStatuses] OFF
GO
SET IDENTITY_INSERT [dbo].[PickupPoints] ON 

INSERT [dbo].[PickupPoints] ([PickupPointId], [Name], [Address], [IsActive]) VALUES (1, N'ПВЗ Центральный', N'г. Москва, ул. Тверская, д. 10', 1)
INSERT [dbo].[PickupPoints] ([PickupPointId], [Name], [Address], [IsActive]) VALUES (2, N'ПВЗ Северный', N'г. Москва, ул. Сущёвская, д. 21', 1)
INSERT [dbo].[PickupPoints] ([PickupPointId], [Name], [Address], [IsActive]) VALUES (3, N'ПВЗ Южный', N'г. Москва, ул. Вавилова, д. 15', 1)
INSERT [dbo].[PickupPoints] ([PickupPointId], [Name], [Address], [IsActive]) VALUES (4, N'пвз клад', N'хуево кукуево', 0)
SET IDENTITY_INSERT [dbo].[PickupPoints] OFF
GO
SET IDENTITY_INSERT [dbo].[Products] ON 

INSERT [dbo].[Products] ([ProductId], [CategoryId], [Name], [Description], [Price], [ImagePath], [StockQuantity], [UnitsPerPackage], [IsAvailable], [CreatedAt], [UpdatedAt]) VALUES (1, 1, N'Клавиатура GMWOG K87', N'Компактная механическая клавиатура с русской раскладкой.', CAST(3490.00 AS Decimal(18, 2)), N'images/products/keyboard.png', 8, NULL, 1, CAST(N'2026-12-18T21:31:04.0000000' AS DateTime2), CAST(N'2026-12-18T21:31:04.0000000' AS DateTime2))
INSERT [dbo].[Products] ([ProductId], [CategoryId], [Name], [Description], [Price], [ImagePath], [StockQuantity], [UnitsPerPackage], [IsAvailable], [CreatedAt], [UpdatedAt]) VALUES (2, 1, N'Мышь GMWOG M2', N'Беспроводная мышь с регулируемым разрешением сенсора.', CAST(1490.00 AS Decimal(18, 2)), N'images/products/mouse.png', 14, NULL, 1, CAST(N'2026-12-18T21:31:04.0000000' AS DateTime2), CAST(N'2026-12-18T23:18:21.0000000' AS DateTime2))
INSERT [dbo].[Products] ([ProductId], [CategoryId], [Name], [Description], [Price], [ImagePath], [StockQuantity], [UnitsPerPackage], [IsAvailable], [CreatedAt], [UpdatedAt]) VALUES (3, 1, N'Наушники GMWOG H5', N'Закрытые наушники с микрофоном и регулируемым оголовьем.', CAST(2590.00 AS Decimal(18, 2)), N'images/products/headphones.png', 6, NULL, 1, CAST(N'2026-12-18T21:31:04.0000000' AS DateTime2), CAST(N'2026-12-18T21:31:04.0000000' AS DateTime2))
INSERT [dbo].[Products] ([ProductId], [CategoryId], [Name], [Description], [Price], [ImagePath], [StockQuantity], [UnitsPerPackage], [IsAvailable], [CreatedAt], [UpdatedAt]) VALUES (4, 2, N'Кабель USB-C, 2 шт.', N'Упаковка из двух кабелей USB-C длиной один метр.', CAST(450.00 AS Decimal(18, 2)), N'images/products/usb-cable.png', 30, 2, 1, CAST(N'2026-12-18T21:31:04.0000000' AS DateTime2), CAST(N'2026-12-18T22:32:33.0000000' AS DateTime2))
INSERT [dbo].[Products] ([ProductId], [CategoryId], [Name], [Description], [Price], [ImagePath], [StockQuantity], [UnitsPerPackage], [IsAvailable], [CreatedAt], [UpdatedAt]) VALUES (5, 3, N'Тетради GMWOG, 5 шт.', N'Упаковка из пяти тетрадей по 48 листов в клетку.', CAST(120.00 AS Decimal(18, 2)), N'images/products/notebooks.png', 50, 5, 1, CAST(N'2026-12-18T21:31:04.0000000' AS DateTime2), CAST(N'2026-12-18T21:31:04.0000000' AS DateTime2))
INSERT [dbo].[Products] ([ProductId], [CategoryId], [Name], [Description], [Price], [ImagePath], [StockQuantity], [UnitsPerPackage], [IsAvailable], [CreatedAt], [UpdatedAt]) VALUES (6, 3, N'Наклейки GMWOG, 10 шт.', N'Набор из десяти виниловых наклеек.', CAST(99.90 AS Decimal(18, 2)), N'images/products/stickers.png', 100, 10, 1, CAST(N'2026-12-18T21:31:04.0000000' AS DateTime2), CAST(N'2026-12-18T21:31:04.0000000' AS DateTime2))
INSERT [dbo].[Products] ([ProductId], [CategoryId], [Name], [Description], [Price], [ImagePath], [StockQuantity], [UnitsPerPackage], [IsAvailable], [CreatedAt], [UpdatedAt]) VALUES (7, 4, N'Настольная лампа GMWOG L1', N'Светодиодная лампа с регулировкой яркости.', CAST(790.00 AS Decimal(18, 2)), N'images/products/lamp.png', 0, NULL, 1, CAST(N'2026-12-18T21:31:04.0000000' AS DateTime2), CAST(N'2026-12-18T21:31:04.0000000' AS DateTime2))
INSERT [dbo].[Products] ([ProductId], [CategoryId], [Name], [Description], [Price], [ImagePath], [StockQuantity], [UnitsPerPackage], [IsAvailable], [CreatedAt], [UpdatedAt]) VALUES (8, 4, N'Кружка GMWOG', N'Керамическая кружка объёмом 330 мл.', CAST(390.00 AS Decimal(18, 2)), N'images/products/mug.png', 12, NULL, 1, CAST(N'2026-12-18T21:31:04.0000000' AS DateTime2), CAST(N'2026-12-18T21:31:04.0000000' AS DateTime2))
SET IDENTITY_INSERT [dbo].[Products] OFF
GO
SET IDENTITY_INSERT [dbo].[Roles] ON 

INSERT [dbo].[Roles] ([RoleId], [Code], [Name]) VALUES (1, N'User', N'Пользователь')
INSERT [dbo].[Roles] ([RoleId], [Code], [Name]) VALUES (2, N'Admin', N'Администратор')
SET IDENTITY_INSERT [dbo].[Roles] OFF
GO
SET IDENTITY_INSERT [dbo].[Users] ON 

INSERT [dbo].[Users] ([UserId], [Login], [PasswordHash], [RoleId], [CreatedAt]) VALUES (1, N'admin', N'AEhwKEF6i+V9EJSRK2OPikNOgLZ+Ork1uhUUMsi8F0sYlxvUISvHvanHDjE8t+Hr5A==', 2, CAST(N'2026-12-18T22:31:25.0000000' AS DateTime2))
INSERT [dbo].[Users] ([UserId], [Login], [PasswordHash], [RoleId], [CreatedAt]) VALUES (3, N'test', N'AAN1aJGYh4fIMtqdh3xOxtZl9CeO3Xa+dWCR7Mh1t54+xe8X79yGQ0B26O9nAgfu/A==', 1, CAST(N'2026-12-18T23:17:57.0000000' AS DateTime2))
SET IDENTITY_INSERT [dbo].[Users] OFF
GO
SET ANSI_PADDING ON
GO
/****** Объект:  Index [UQ_Categories_Name]    Дата создания скрипта: 19.12.2026 11:57:52 ******/ 
ALTER TABLE [dbo].[Categories] ADD  CONSTRAINT [UQ_Categories_Name] UNIQUE NONCLUSTERED 
(
	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Объект:  Index [UQ_OrderItems_Order_Product]    Дата создания скрипта: 19.12.2026 11:57:52 ******/ 
ALTER TABLE [dbo].[OrderItems] ADD  CONSTRAINT [UQ_OrderItems_Order_Product] UNIQUE NONCLUSTERED 
(
	[OrderId] ASC,
	[ProductId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Объект:  Index [IX_Orders_User_CreatedAt]    Дата создания скрипта: 19.12.2026 11:57:52 ******/ 
CREATE NONCLUSTERED INDEX [IX_Orders_User_CreatedAt] ON [dbo].[Orders]
(
	[UserId] ASC,
	[CreatedAt] DESC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Объект:  Index [UQ_OrderStatuses_Code]    Дата создания скрипта: 19.12.2026 11:57:52 ******/ 
ALTER TABLE [dbo].[OrderStatuses] ADD  CONSTRAINT [UQ_OrderStatuses_Code] UNIQUE NONCLUSTERED 
(
	[Code] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Объект:  Index [UQ_OrderStatuses_Name]    Дата создания скрипта: 19.12.2026 11:57:52 ******/ 
ALTER TABLE [dbo].[OrderStatuses] ADD  CONSTRAINT [UQ_OrderStatuses_Name] UNIQUE NONCLUSTERED 
(
	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Объект:  Index [UQ_PickupPoints_Address]    Дата создания скрипта: 19.12.2026 11:57:52 ******/ 
ALTER TABLE [dbo].[PickupPoints] ADD  CONSTRAINT [UQ_PickupPoints_Address] UNIQUE NONCLUSTERED 
(
	[Address] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Объект:  Index [IX_Products_Category_Price]    Дата создания скрипта: 19.12.2026 11:57:52 ******/ 
CREATE NONCLUSTERED INDEX [IX_Products_Category_Price] ON [dbo].[Products]
(
	[CategoryId] ASC,
	[Price] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Объект:  Index [IX_Products_Name]    Дата создания скрипта: 19.12.2026 11:57:52 ******/ 
CREATE NONCLUSTERED INDEX [IX_Products_Name] ON [dbo].[Products]
(
	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Объект:  Index [UQ_Reviews_Product_User]    Дата создания скрипта: 19.12.2026 11:57:52 ******/ 
ALTER TABLE [dbo].[Reviews] ADD  CONSTRAINT [UQ_Reviews_Product_User] UNIQUE NONCLUSTERED 
(
	[ProductId] ASC,
	[UserId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Объект:  Index [IX_Reviews_Product]    Дата создания скрипта: 19.12.2026 11:57:52 ******/ 
CREATE NONCLUSTERED INDEX [IX_Reviews_Product] ON [dbo].[Reviews]
(
	[ProductId] ASC
)
INCLUDE([Rating]) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Объект:  Index [UQ_Roles_Code]    Дата создания скрипта: 19.12.2026 11:57:52 ******/ 
ALTER TABLE [dbo].[Roles] ADD  CONSTRAINT [UQ_Roles_Code] UNIQUE NONCLUSTERED 
(
	[Code] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Объект:  Index [UQ_Roles_Name]    Дата создания скрипта: 19.12.2026 11:57:52 ******/ 
ALTER TABLE [dbo].[Roles] ADD  CONSTRAINT [UQ_Roles_Name] UNIQUE NONCLUSTERED 
(
	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Объект:  Index [UQ_Users_Login]    Дата создания скрипта: 19.12.2026 11:57:52 ******/ 
ALTER TABLE [dbo].[Users] ADD  CONSTRAINT [UQ_Users_Login] UNIQUE NONCLUSTERED 
(
	[Login] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
ALTER TABLE [dbo].[CartItems] ADD  CONSTRAINT [DF_CartItems_AddedAt]  DEFAULT (sysutcdatetime()) FOR [AddedAt]
GO
ALTER TABLE [dbo].[CartItems] ADD  CONSTRAINT [DF_CartItems_UpdatedAt]  DEFAULT (sysutcdatetime()) FOR [UpdatedAt]
GO
ALTER TABLE [dbo].[Favorites] ADD  CONSTRAINT [DF_Favorites_AddedAt]  DEFAULT (sysutcdatetime()) FOR [AddedAt]
GO
ALTER TABLE [dbo].[Orders] ADD  CONSTRAINT [DF_Orders_CreatedAt]  DEFAULT (sysutcdatetime()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[PickupPoints] ADD  CONSTRAINT [DF_PickupPoints_IsActive]  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[Products] ADD  CONSTRAINT [DF_Products_StockQuantity]  DEFAULT ((0)) FOR [StockQuantity]
GO
ALTER TABLE [dbo].[Products] ADD  CONSTRAINT [DF_Products_IsAvailable]  DEFAULT ((1)) FOR [IsAvailable]
GO
ALTER TABLE [dbo].[Products] ADD  CONSTRAINT [DF_Products_CreatedAt]  DEFAULT (sysutcdatetime()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[Products] ADD  CONSTRAINT [DF_Products_UpdatedAt]  DEFAULT (sysutcdatetime()) FOR [UpdatedAt]
GO
ALTER TABLE [dbo].[Reviews] ADD  CONSTRAINT [DF_Reviews_CreatedAt]  DEFAULT (sysutcdatetime()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[Reviews] ADD  CONSTRAINT [DF_Reviews_UpdatedAt]  DEFAULT (sysutcdatetime()) FOR [UpdatedAt]
GO
ALTER TABLE [dbo].[Users] ADD  CONSTRAINT [DF_Users_CreatedAt]  DEFAULT (sysutcdatetime()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[CartItems]  WITH CHECK ADD  CONSTRAINT [FK_CartItems_Products] FOREIGN KEY([ProductId])
REFERENCES [dbo].[Products] ([ProductId])
GO
ALTER TABLE [dbo].[CartItems] CHECK CONSTRAINT [FK_CartItems_Products]
GO
ALTER TABLE [dbo].[CartItems]  WITH CHECK ADD  CONSTRAINT [FK_CartItems_Users] FOREIGN KEY([UserId])
REFERENCES [dbo].[Users] ([UserId])
GO
ALTER TABLE [dbo].[CartItems] CHECK CONSTRAINT [FK_CartItems_Users]
GO
ALTER TABLE [dbo].[Favorites]  WITH CHECK ADD  CONSTRAINT [FK_Favorites_Products] FOREIGN KEY([ProductId])
REFERENCES [dbo].[Products] ([ProductId])
GO
ALTER TABLE [dbo].[Favorites] CHECK CONSTRAINT [FK_Favorites_Products]
GO
ALTER TABLE [dbo].[Favorites]  WITH CHECK ADD  CONSTRAINT [FK_Favorites_Users] FOREIGN KEY([UserId])
REFERENCES [dbo].[Users] ([UserId])
GO
ALTER TABLE [dbo].[Favorites] CHECK CONSTRAINT [FK_Favorites_Users]
GO
ALTER TABLE [dbo].[OrderItems]  WITH CHECK ADD  CONSTRAINT [FK_OrderItems_Orders] FOREIGN KEY([OrderId])
REFERENCES [dbo].[Orders] ([OrderId])
GO
ALTER TABLE [dbo].[OrderItems] CHECK CONSTRAINT [FK_OrderItems_Orders]
GO
ALTER TABLE [dbo].[OrderItems]  WITH CHECK ADD  CONSTRAINT [FK_OrderItems_Products] FOREIGN KEY([ProductId])
REFERENCES [dbo].[Products] ([ProductId])
GO
ALTER TABLE [dbo].[OrderItems] CHECK CONSTRAINT [FK_OrderItems_Products]
GO
ALTER TABLE [dbo].[Orders]  WITH CHECK ADD  CONSTRAINT [FK_Orders_OrderStatuses] FOREIGN KEY([OrderStatusId])
REFERENCES [dbo].[OrderStatuses] ([OrderStatusId])
GO
ALTER TABLE [dbo].[Orders] CHECK CONSTRAINT [FK_Orders_OrderStatuses]
GO
ALTER TABLE [dbo].[Orders]  WITH CHECK ADD  CONSTRAINT [FK_Orders_PickupPoints] FOREIGN KEY([PickupPointId])
REFERENCES [dbo].[PickupPoints] ([PickupPointId])
GO
ALTER TABLE [dbo].[Orders] CHECK CONSTRAINT [FK_Orders_PickupPoints]
GO
ALTER TABLE [dbo].[Orders]  WITH CHECK ADD  CONSTRAINT [FK_Orders_Users] FOREIGN KEY([UserId])
REFERENCES [dbo].[Users] ([UserId])
GO
ALTER TABLE [dbo].[Orders] CHECK CONSTRAINT [FK_Orders_Users]
GO
ALTER TABLE [dbo].[Products]  WITH CHECK ADD  CONSTRAINT [FK_Products_Categories] FOREIGN KEY([CategoryId])
REFERENCES [dbo].[Categories] ([CategoryId])
GO
ALTER TABLE [dbo].[Products] CHECK CONSTRAINT [FK_Products_Categories]
GO
ALTER TABLE [dbo].[Reviews]  WITH CHECK ADD  CONSTRAINT [FK_Reviews_Products] FOREIGN KEY([ProductId])
REFERENCES [dbo].[Products] ([ProductId])
GO
ALTER TABLE [dbo].[Reviews] CHECK CONSTRAINT [FK_Reviews_Products]
GO
ALTER TABLE [dbo].[Reviews]  WITH CHECK ADD  CONSTRAINT [FK_Reviews_Users] FOREIGN KEY([UserId])
REFERENCES [dbo].[Users] ([UserId])
GO
ALTER TABLE [dbo].[Reviews] CHECK CONSTRAINT [FK_Reviews_Users]
GO
ALTER TABLE [dbo].[Users]  WITH CHECK ADD  CONSTRAINT [FK_Users_Roles] FOREIGN KEY([RoleId])
REFERENCES [dbo].[Roles] ([RoleId])
GO
ALTER TABLE [dbo].[Users] CHECK CONSTRAINT [FK_Users_Roles]
GO
ALTER TABLE [dbo].[CartItems]  WITH CHECK ADD  CONSTRAINT [CK_CartItems_Quantity] CHECK  (([Quantity]>(0)))
GO
ALTER TABLE [dbo].[CartItems] CHECK CONSTRAINT [CK_CartItems_Quantity]
GO
ALTER TABLE [dbo].[OrderItems]  WITH CHECK ADD  CONSTRAINT [CK_OrderItems_ProductName_NotEmpty] CHECK  ((nullif(ltrim(rtrim([ProductName])),N'') IS NOT NULL))
GO
ALTER TABLE [dbo].[OrderItems] CHECK CONSTRAINT [CK_OrderItems_ProductName_NotEmpty]
GO
ALTER TABLE [dbo].[OrderItems]  WITH CHECK ADD  CONSTRAINT [CK_OrderItems_Quantity] CHECK  (([Quantity]>(0)))
GO
ALTER TABLE [dbo].[OrderItems] CHECK CONSTRAINT [CK_OrderItems_Quantity]
GO
ALTER TABLE [dbo].[OrderItems]  WITH CHECK ADD  CONSTRAINT [CK_OrderItems_UnitPrice] CHECK  (([UnitPrice]>(0)))
GO
ALTER TABLE [dbo].[OrderItems] CHECK CONSTRAINT [CK_OrderItems_UnitPrice]
GO
ALTER TABLE [dbo].[Orders]  WITH CHECK ADD  CONSTRAINT [CK_Orders_ReceivingData] CHECK  (([ReceivingMethod]='Pickup' AND [PickupPointId] IS NOT NULL AND [DeliveryAddress] IS NULL OR [ReceivingMethod]='Delivery' AND [PickupPointId] IS NULL AND nullif(ltrim(rtrim([DeliveryAddress])),N'') IS NOT NULL))
GO
ALTER TABLE [dbo].[Orders] CHECK CONSTRAINT [CK_Orders_ReceivingData]
GO
ALTER TABLE [dbo].[Orders]  WITH CHECK ADD  CONSTRAINT [CK_Orders_ReceivingMethod] CHECK  (([ReceivingMethod]='Delivery' OR [ReceivingMethod]='Pickup'))
GO
ALTER TABLE [dbo].[Orders] CHECK CONSTRAINT [CK_Orders_ReceivingMethod]
GO
ALTER TABLE [dbo].[Orders]  WITH CHECK ADD  CONSTRAINT [CK_Orders_TotalAmount] CHECK  (([TotalAmount]>(0)))
GO
ALTER TABLE [dbo].[Orders] CHECK CONSTRAINT [CK_Orders_TotalAmount]
GO
ALTER TABLE [dbo].[PickupPoints]  WITH CHECK ADD  CONSTRAINT [CK_PickupPoints_Address_NotEmpty] CHECK  ((nullif(ltrim(rtrim([Address])),N'') IS NOT NULL))
GO
ALTER TABLE [dbo].[PickupPoints] CHECK CONSTRAINT [CK_PickupPoints_Address_NotEmpty]
GO
ALTER TABLE [dbo].[PickupPoints]  WITH CHECK ADD  CONSTRAINT [CK_PickupPoints_Name_NotEmpty] CHECK  ((nullif(ltrim(rtrim([Name])),N'') IS NOT NULL))
GO
ALTER TABLE [dbo].[PickupPoints] CHECK CONSTRAINT [CK_PickupPoints_Name_NotEmpty]
GO
ALTER TABLE [dbo].[Products]  WITH CHECK ADD  CONSTRAINT [CK_Products_Name_NotEmpty] CHECK  ((nullif(ltrim(rtrim([Name])),N'') IS NOT NULL))
GO
ALTER TABLE [dbo].[Products] CHECK CONSTRAINT [CK_Products_Name_NotEmpty]
GO
ALTER TABLE [dbo].[Products]  WITH CHECK ADD  CONSTRAINT [CK_Products_Price] CHECK  (([Price]>(0)))
GO
ALTER TABLE [dbo].[Products] CHECK CONSTRAINT [CK_Products_Price]
GO
ALTER TABLE [dbo].[Products]  WITH CHECK ADD  CONSTRAINT [CK_Products_StockQuantity] CHECK  (([StockQuantity]>=(0)))
GO
ALTER TABLE [dbo].[Products] CHECK CONSTRAINT [CK_Products_StockQuantity]
GO
ALTER TABLE [dbo].[Products]  WITH CHECK ADD  CONSTRAINT [CK_Products_UnitsPerPackage] CHECK  (([UnitsPerPackage] IS NULL OR [UnitsPerPackage]>(0)))
GO
ALTER TABLE [dbo].[Products] CHECK CONSTRAINT [CK_Products_UnitsPerPackage]
GO
ALTER TABLE [dbo].[Reviews]  WITH CHECK ADD  CONSTRAINT [CK_Reviews_Rating] CHECK  (([Rating]>=(1) AND [Rating]<=(5)))
GO
ALTER TABLE [dbo].[Reviews] CHECK CONSTRAINT [CK_Reviews_Rating]
GO
ALTER TABLE [dbo].[Reviews]  WITH CHECK ADD  CONSTRAINT [CK_Reviews_Text_NotEmpty] CHECK  ((nullif(ltrim(rtrim([ReviewText])),N'') IS NOT NULL))
GO
ALTER TABLE [dbo].[Reviews] CHECK CONSTRAINT [CK_Reviews_Text_NotEmpty]
GO
USE [master]
GO
ALTER DATABASE [GmwogDb] SET  READ_WRITE 
GO
