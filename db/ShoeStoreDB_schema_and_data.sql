-- ===================================================================
-- База данных ShoeStoreDB (ООО «Обувь») — структура и данные
-- СУБД: Microsoft SQL Server (T-SQL), 3НФ
-- ===================================================================

USE master;
GO

IF DB_ID(N'ShoeStoreDB') IS NOT NULL
BEGIN
    ALTER DATABASE [ShoeStoreDB] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE [ShoeStoreDB];
END
GO

CREATE DATABASE [ShoeStoreDB] COLLATE Cyrillic_General_CI_AS;
GO

USE [ShoeStoreDB];
GO

CREATE TABLE [dbo].[UserRoles] (
    [RoleId] INT IDENTITY(1,1) NOT NULL,
    [RoleName] NVARCHAR(50) NOT NULL,
    CONSTRAINT [PK_UserRoles] PRIMARY KEY ([RoleId]),
    CONSTRAINT [UQ_UserRoles_RoleName] UNIQUE ([RoleName])
);
GO

CREATE TABLE [dbo].[AccountUsers] (
    [AccountId] INT IDENTITY(1,1) NOT NULL,
    [RoleId] INT NOT NULL,
    [Surname] NVARCHAR(100) NOT NULL,
    [GivenName] NVARCHAR(100) NOT NULL,
    [Patronymic] NVARCHAR(100) NULL,
    [EmailLogin] NVARCHAR(150) NOT NULL,
    [PassCode] NVARCHAR(255) NOT NULL,
    CONSTRAINT [PK_AccountUsers] PRIMARY KEY ([AccountId]),
    CONSTRAINT [UQ_AccountUsers_EmailLogin] UNIQUE ([EmailLogin]),
    CONSTRAINT [FK_AccountUsers_UserRoles] FOREIGN KEY ([RoleId]) REFERENCES [dbo].[UserRoles] ([RoleId])
);
GO

CREATE TABLE [dbo].[MeasureUnits] (
    [UnitId] INT IDENTITY(1,1) NOT NULL,
    [UnitTitle] NVARCHAR(20) NOT NULL,
    CONSTRAINT [PK_MeasureUnits] PRIMARY KEY ([UnitId]),
    CONSTRAINT [UQ_MeasureUnits_UnitTitle] UNIQUE ([UnitTitle])
);
GO

CREATE TABLE [dbo].[Vendors] (
    [VendorId] INT IDENTITY(1,1) NOT NULL,
    [VendorName] NVARCHAR(100) NOT NULL,
    CONSTRAINT [PK_Vendors] PRIMARY KEY ([VendorId]),
    CONSTRAINT [UQ_Vendors_VendorName] UNIQUE ([VendorName])
);
GO

CREATE TABLE [dbo].[Brands] (
    [BrandId] INT IDENTITY(1,1) NOT NULL,
    [BrandName] NVARCHAR(100) NOT NULL,
    CONSTRAINT [PK_Brands] PRIMARY KEY ([BrandId]),
    CONSTRAINT [UQ_Brands_BrandName] UNIQUE ([BrandName])
);
GO

CREATE TABLE [dbo].[ShoeCategories] (
    [CategoryId] INT IDENTITY(1,1) NOT NULL,
    [CategoryName] NVARCHAR(100) NOT NULL,
    CONSTRAINT [PK_ShoeCategories] PRIMARY KEY ([CategoryId]),
    CONSTRAINT [UQ_ShoeCategories_CategoryName] UNIQUE ([CategoryName])
);
GO

CREATE TABLE [dbo].[ShoeSizes] (
    [SizeId] INT IDENTITY(1,1) NOT NULL,
    [SizeNumber] DECIMAL(4,1) NOT NULL,
    CONSTRAINT [PK_ShoeSizes] PRIMARY KEY ([SizeId]),
    CONSTRAINT [UQ_ShoeSizes_SizeNumber] UNIQUE ([SizeNumber]),
    CONSTRAINT [CK_ShoeSizes_SizeNumber] CHECK ([SizeNumber] > 0)
);
GO

CREATE TABLE [dbo].[CategorySizeGrids] (
    [CategoryId] INT NOT NULL,
    [SizeId] INT NOT NULL,
    CONSTRAINT [PK_CategorySizeGrids] PRIMARY KEY ([CategoryId], [SizeId]),
    CONSTRAINT [FK_CategorySizeGrids_ShoeCategories] FOREIGN KEY ([CategoryId]) REFERENCES [dbo].[ShoeCategories] ([CategoryId]) ON DELETE CASCADE,
    CONSTRAINT [FK_CategorySizeGrids_ShoeSizes] FOREIGN KEY ([SizeId]) REFERENCES [dbo].[ShoeSizes] ([SizeId])
);
GO

CREATE TABLE [dbo].[FootwearCatalog] (
    [ProductId] INT IDENTITY(1,1) NOT NULL,
    [SkuCode] NVARCHAR(20) NOT NULL,
    [ProductTitle] NVARCHAR(100) NOT NULL,
    [UnitId] INT NOT NULL,
    [UnitPrice] DECIMAL(10,2) NOT NULL,
    [VendorId] INT NOT NULL,
    [BrandId] INT NOT NULL,
    [CategoryId] INT NOT NULL,
    [DiscountPercent] TINYINT NOT NULL CONSTRAINT [DF_FootwearCatalog_DiscountPercent] DEFAULT (0),
    [FullDescription] NVARCHAR(1000) NULL,
    [ImageFile] NVARCHAR(255) NULL,
    CONSTRAINT [PK_FootwearCatalog] PRIMARY KEY ([ProductId]),
    CONSTRAINT [UQ_FootwearCatalog_SkuCode] UNIQUE ([SkuCode]),
    CONSTRAINT [CK_FootwearCatalog_UnitPrice] CHECK ([UnitPrice] >= 0),
    CONSTRAINT [CK_FootwearCatalog_DiscountPercent] CHECK ([DiscountPercent] BETWEEN 0 AND 100),
    CONSTRAINT [FK_FootwearCatalog_MeasureUnits] FOREIGN KEY ([UnitId]) REFERENCES [dbo].[MeasureUnits] ([UnitId]),
    CONSTRAINT [FK_FootwearCatalog_Vendors] FOREIGN KEY ([VendorId]) REFERENCES [dbo].[Vendors] ([VendorId]),
    CONSTRAINT [FK_FootwearCatalog_Brands] FOREIGN KEY ([BrandId]) REFERENCES [dbo].[Brands] ([BrandId]),
    CONSTRAINT [FK_FootwearCatalog_ShoeCategories] FOREIGN KEY ([CategoryId]) REFERENCES [dbo].[ShoeCategories] ([CategoryId])
);
GO

CREATE TABLE [dbo].[WarehouseBalances] (
    [BalanceId] INT IDENTITY(1,1) NOT NULL,
    [ProductId] INT NOT NULL,
    [SizeId] INT NOT NULL,
    [AvailableQty] INT NOT NULL CONSTRAINT [DF_WarehouseBalances_AvailableQty] DEFAULT (0),
    CONSTRAINT [PK_WarehouseBalances] PRIMARY KEY ([BalanceId]),
    CONSTRAINT [UQ_WarehouseBalances_Product_Size] UNIQUE ([ProductId], [SizeId]),
    CONSTRAINT [CK_WarehouseBalances_AvailableQty] CHECK ([AvailableQty] >= 0),
    CONSTRAINT [FK_WarehouseBalances_FootwearCatalog] FOREIGN KEY ([ProductId]) REFERENCES [dbo].[FootwearCatalog] ([ProductId]) ON DELETE CASCADE,
    CONSTRAINT [FK_WarehouseBalances_ShoeSizes] FOREIGN KEY ([SizeId]) REFERENCES [dbo].[ShoeSizes] ([SizeId])
);
GO

CREATE TABLE [dbo].[PickupLocations] (
    [LocationId] INT IDENTITY(1,1) NOT NULL,
    [ZipCode] CHAR(6) NOT NULL,
    [CityName] NVARCHAR(100) NOT NULL,
    [StreetName] NVARCHAR(150) NOT NULL,
    [HouseNumber] NVARCHAR(20) NULL,
    CONSTRAINT [PK_PickupLocations] PRIMARY KEY ([LocationId]),
    CONSTRAINT [CK_PickupLocations_ZipCode] CHECK ([ZipCode] LIKE '[0-9][0-9][0-9][0-9][0-9][0-9]')
);
GO

CREATE TABLE [dbo].[OrderStates] (
    [StateId] INT IDENTITY(1,1) NOT NULL,
    [StateName] NVARCHAR(50) NOT NULL,
    CONSTRAINT [PK_OrderStates] PRIMARY KEY ([StateId]),
    CONSTRAINT [UQ_OrderStates_StateName] UNIQUE ([StateName])
);
GO

CREATE TABLE [dbo].[CustomerOrders] (
    [OrderId] INT IDENTITY(1,1) NOT NULL,
    [OrderNumber] INT NOT NULL,
    [AccountId] INT NOT NULL,
    [LocationId] INT NOT NULL,
    [StateId] INT NOT NULL,
    [CreatedDate] DATE NOT NULL,
    [DeliveryDate] DATE NOT NULL,
    [PickupPin] INT NOT NULL,
    CONSTRAINT [PK_CustomerOrders] PRIMARY KEY ([OrderId]),
    CONSTRAINT [UQ_CustomerOrders_OrderNumber] UNIQUE ([OrderNumber]),
    CONSTRAINT [CK_CustomerOrders_Dates] CHECK ([DeliveryDate] >= [CreatedDate]),
    CONSTRAINT [FK_CustomerOrders_AccountUsers] FOREIGN KEY ([AccountId]) REFERENCES [dbo].[AccountUsers] ([AccountId]),
    CONSTRAINT [FK_CustomerOrders_PickupLocations] FOREIGN KEY ([LocationId]) REFERENCES [dbo].[PickupLocations] ([LocationId]),
    CONSTRAINT [FK_CustomerOrders_OrderStates] FOREIGN KEY ([StateId]) REFERENCES [dbo].[OrderStates] ([StateId])
);
GO

CREATE TABLE [dbo].[OrderProducts] (
    [OrderProductId] INT IDENTITY(1,1) NOT NULL,
    [OrderId] INT NOT NULL,
    [ProductId] INT NOT NULL,
    [OrderQty] INT NOT NULL,
    CONSTRAINT [PK_OrderProducts] PRIMARY KEY ([OrderProductId]),
    CONSTRAINT [UQ_OrderProducts_Order_Product] UNIQUE ([OrderId], [ProductId]),
    CONSTRAINT [CK_OrderProducts_OrderQty] CHECK ([OrderQty] > 0),
    CONSTRAINT [FK_OrderProducts_CustomerOrders] FOREIGN KEY ([OrderId]) REFERENCES [dbo].[CustomerOrders] ([OrderId]) ON DELETE CASCADE,
    CONSTRAINT [FK_OrderProducts_FootwearCatalog] FOREIGN KEY ([ProductId]) REFERENCES [dbo].[FootwearCatalog] ([ProductId])
);
GO

BEGIN TRANSACTION;

SET IDENTITY_INSERT [dbo].[UserRoles] ON;
INSERT INTO [dbo].[UserRoles] ([RoleId], [RoleName]) VALUES
    (1, N'Администратор'),
    (2, N'Менеджер'),
    (3, N'Авторизованный клиент');
SET IDENTITY_INSERT [dbo].[UserRoles] OFF;

SET IDENTITY_INSERT [dbo].[AccountUsers] ON;
INSERT INTO [dbo].[AccountUsers] ([AccountId], [RoleId], [Surname], [GivenName], [Patronymic], [EmailLogin], [PassCode]) VALUES
    (1, 1, N'Никифорова', N'Весения', N'Николаевна', N'94d5ous@gmail.com', N'uzWC67'),
    (2, 1, N'Сазонов', N'Руслан', N'Германович', N'uth4iz@mail.com', N'2L6KZG'),
    (3, 1, N'Одинцов', N'Серафим', N'Артёмович', N'yzls62@outlook.com', N'JlFRCZ'),
    (4, 2, N'Степанов', N'Михаил', N'Артёмович', N'1diph5e@tutanota.com', N'8ntwUp'),
    (5, 2, N'Ворсин', N'Петр', N'Евгеньевич', N'tjde7c@yahoo.com', N'YOyhfR'),
    (6, 2, N'Старикова', N'Елена', N'Павловна', N'wpmrc3do@tutanota.com', N'RSbvHv'),
    (7, 3, N'Михайлюк', N'Анна', N'Вячеславовна', N'5d4zbu@tutanota.com', N'rwVDh9'),
    (8, 3, N'Ситдикова', N'Елена', N'Анатольевна', N'ptec8ym@yahoo.com', N'LdNyos'),
    (9, 3, N'Ворсин', N'Петр', N'Евгеньевич', N'1qz4kw@mail.com', N'gynQMT'),
    (10, 3, N'Старикова', N'Елена', N'Павловна', N'4np6se@mail.com', N'AtnDjr'),
    (11, 3, N'Тестовый', N'Клиент', NULL, N'user', N'user123'),
    (12, 2, N'Тестовый', N'Менеджер', NULL, N'manager', N'manager123'),
    (13, 1, N'Тестовый', N'Администратор', NULL, N'admin', N'admin123');
SET IDENTITY_INSERT [dbo].[AccountUsers] OFF;

SET IDENTITY_INSERT [dbo].[MeasureUnits] ON;
INSERT INTO [dbo].[MeasureUnits] ([UnitId], [UnitTitle]) VALUES
    (1, N'шт.');
SET IDENTITY_INSERT [dbo].[MeasureUnits] OFF;

SET IDENTITY_INSERT [dbo].[Vendors] ON;
INSERT INTO [dbo].[Vendors] ([VendorId], [VendorName]) VALUES
    (1, N'Kari'),
    (2, N'Обувь для вас');
SET IDENTITY_INSERT [dbo].[Vendors] OFF;

SET IDENTITY_INSERT [dbo].[Brands] ON;
INSERT INTO [dbo].[Brands] ([BrandId], [BrandName]) VALUES
    (1, N'Kari'),
    (2, N'Marco Tozzi'),
    (3, N'Рос'),
    (4, N'Rieker'),
    (5, N'Alessio Nesca'),
    (6, N'CROSBY');
SET IDENTITY_INSERT [dbo].[Brands] OFF;

SET IDENTITY_INSERT [dbo].[ShoeCategories] ON;
INSERT INTO [dbo].[ShoeCategories] ([CategoryId], [CategoryName]) VALUES
    (1, N'Женская обувь'),
    (2, N'Мужская обувь');
SET IDENTITY_INSERT [dbo].[ShoeCategories] OFF;

SET IDENTITY_INSERT [dbo].[ShoeSizes] ON;
INSERT INTO [dbo].[ShoeSizes] ([SizeId], [SizeNumber]) VALUES
    (1, 36.0),
    (2, 36.5),
    (3, 37.0),
    (4, 37.5),
    (5, 38.0),
    (6, 38.5),
    (7, 39.0),
    (8, 39.5),
    (9, 40.0),
    (10, 40.5),
    (11, 41.0),
    (12, 41.5),
    (13, 42.0),
    (14, 42.5),
    (15, 43.0),
    (16, 43.5),
    (17, 44.0),
    (18, 44.5),
    (19, 45.0);
SET IDENTITY_INSERT [dbo].[ShoeSizes] OFF;

INSERT INTO [dbo].[CategorySizeGrids] ([CategoryId], [SizeId]) VALUES
    (1, 1),
    (1, 2),
    (1, 3),
    (1, 4),
    (1, 5),
    (1, 6),
    (1, 7),
    (1, 8),
    (1, 9),
    (1, 10),
    (1, 11),
    (2, 9),
    (2, 10),
    (2, 11),
    (2, 12),
    (2, 13),
    (2, 14),
    (2, 15),
    (2, 16),
    (2, 17),
    (2, 18),
    (2, 19);

SET IDENTITY_INSERT [dbo].[FootwearCatalog] ON;
INSERT INTO [dbo].[FootwearCatalog] ([ProductId], [SkuCode], [ProductTitle], [UnitId], [UnitPrice], [VendorId], [BrandId], [CategoryId], [DiscountPercent], [FullDescription], [ImageFile]) VALUES
    (1, N'А112Т4', N'Ботинки', 1, 4990.0, 1, 1, 1, 3, N'Женские Ботинки демисезонные kari', N'1.png'),
    (2, N'F635R4', N'Ботинки', 1, 3244.0, 2, 2, 1, 2, N'Ботинки Marco Tozzi женские демисезонные, размер 39, цвет бежевый', N'2.png'),
    (3, N'H782T5', N'Туфли', 1, 4499.0, 1, 1, 2, 4, N'Туфли kari мужские классика MYZ21AW-450A, размер 43, цвет: черный', N'3.png'),
    (4, N'G783F5', N'Ботинки', 1, 5900.0, 1, 3, 2, 2, N'Мужские ботинки Рос-Обувь кожаные с натуральным мехом', N'4.png'),
    (5, N'J384T6', N'Ботинки', 1, 3800.0, 2, 4, 2, 2, N'B3430/14 Полуботинки мужские Rieker', N'5.png'),
    (6, N'D572U8', N'Кроссовки', 1, 4100.0, 2, 3, 2, 3, N'129615-4 Кроссовки мужские', N'6.png'),
    (7, N'F572H7', N'Туфли', 1, 2700.0, 1, 2, 1, 2, N'Туфли Marco Tozzi женские летние, размер 39, цвет черный', N'7.png'),
    (8, N'D329H3', N'Полуботинки', 1, 1890.0, 2, 5, 1, 4, N'Полуботинки Alessio Nesca женские 3-30797-47, размер 37, цвет: бордовый', N'8.png'),
    (9, N'B320R5', N'Туфли', 1, 4300.0, 1, 4, 1, 2, N'Туфли Rieker женские демисезонные, размер 41, цвет коричневый', N'9.jpg'),
    (10, N'G432E4', N'Туфли', 1, 2800.0, 1, 1, 1, 3, N'Туфли kari женские TR-YR-413017, размер 37, цвет: черный', N'10.jpg'),
    (11, N'S213E3', N'Полуботинки', 1, 2156.0, 2, 6, 2, 3, N'407700/01-01 Полуботинки мужские CROSBY', NULL),
    (12, N'E482R4', N'Полуботинки', 1, 1800.0, 1, 1, 1, 2, N'Полуботинки kari женские MYZ20S-149, размер 41, цвет: черный', NULL),
    (13, N'S634B5', N'Кеды', 1, 5500.0, 2, 6, 2, 3, N'Кеды Caprice мужские демисезонные, размер 42, цвет черный', NULL),
    (14, N'K345R4', N'Полуботинки', 1, 2100.0, 2, 6, 2, 2, N'407700/01-02 Полуботинки мужские CROSBY', NULL),
    (15, N'O754F4', N'Туфли', 1, 5400.0, 2, 4, 1, 4, N'Туфли женские демисезонные Rieker артикул 55073-68/37', NULL),
    (16, N'G531F4', N'Ботинки', 1, 6600.0, 1, 1, 1, 12, N'Ботинки женские зимние ROMER арт. 893167-01 Черный', NULL),
    (17, N'J542F5', N'Тапочки', 1, 500.0, 1, 1, 2, 13, N'Тапочки мужские Арт.70701-55-67син р.41', NULL),
    (18, N'B431R5', N'Ботинки', 1, 2700.0, 2, 4, 2, 2, N'Мужские кожаные ботинки/мужские ботинки', NULL),
    (19, N'P764G4', N'Туфли', 1, 6800.0, 1, 6, 1, 15, N'Туфли женские, ARGO, размер 38', N'11.png'),
    (20, N'C436G5', N'Ботинки', 1, 10200.0, 1, 5, 1, 15, N'Ботинки женские, ARGO, размер 40', NULL),
    (21, N'F427R5', N'Ботинки', 1, 11800.0, 2, 4, 1, 15, N'Ботинки на молнии с декоративной пряжкой FRAU', NULL),
    (22, N'N457T5', N'Полуботинки', 1, 4600.0, 1, 6, 1, 3, N'Полуботинки Ботинки черные зимние, мех', NULL),
    (23, N'D364R4', N'Туфли', 1, 12400.0, 1, 1, 1, 16, N'Туфли Luiza Belly женские Kate-lazo черные из натуральной замши', NULL),
    (24, N'S326R5', N'Тапочки', 1, 9900.0, 2, 6, 2, 17, N'Мужские кожаные тапочки "Профиль С.Дали"', NULL),
    (25, N'L754R4', N'Полуботинки', 1, 1700.0, 1, 1, 1, 2, N'Полуботинки kari женские WB2020SS-26, размер 38, цвет: черный', NULL),
    (26, N'M542T5', N'Кроссовки', 1, 2800.0, 2, 4, 2, 18, N'Кроссовки мужские TOFA', NULL),
    (27, N'D268G5', N'Туфли', 1, 4399.0, 2, 4, 1, 3, N'Туфли Rieker женские демисезонные, размер 36, цвет коричневый', NULL),
    (28, N'T324F5', N'Сапоги', 1, 4699.0, 1, 6, 1, 2, N'Сапоги замша Цвет: синий', N'12.png'),
    (29, N'K358H6', N'Тапочки', 1, 599.0, 1, 4, 2, 20, N'Тапочки мужские син р.41', NULL),
    (30, N'H535R5', N'Ботинки', 1, 2300.0, 2, 4, 1, 2, N'Женские Ботинки демисезонные', NULL);
SET IDENTITY_INSERT [dbo].[FootwearCatalog] OFF;

SET IDENTITY_INSERT [dbo].[WarehouseBalances] ON;
INSERT INTO [dbo].[WarehouseBalances] ([BalanceId], [ProductId], [SizeId], [AvailableQty]) VALUES
    (1, 1, 3, 2),
    (2, 1, 5, 4),
    (3, 1, 1, 10),
    (4, 1, 2, 5),
    (5, 2, 5, 5),
    (6, 2, 7, 8),
    (7, 2, 3, 5),
    (8, 2, 4, 5),
    (9, 3, 13, 2),
    (10, 3, 15, 3),
    (11, 3, 9, 5),
    (12, 3, 17, 5),
    (13, 4, 11, 3),
    (14, 4, 13, 5),
    (15, 4, 14, 5),
    (16, 4, 19, 5),
    (17, 5, 13, 6),
    (18, 5, 15, 10),
    (19, 5, 17, 5),
    (20, 5, 19, 10),
    (21, 6, 11, 2),
    (22, 6, 17, 4),
    (23, 6, 9, 5),
    (24, 6, 14, 10),
    (25, 7, 5, 6),
    (26, 7, 7, 8),
    (27, 7, 6, 5),
    (28, 7, 8, 5),
    (29, 8, 3, 4),
    (30, 8, 2, 5),
    (31, 8, 7, 10),
    (32, 9, 9, 2),
    (33, 9, 11, 4),
    (34, 9, 2, 10),
    (35, 9, 6, 10),
    (36, 10, 3, 10),
    (37, 10, 5, 5),
    (38, 10, 1, 5),
    (39, 10, 10, 10),
    (40, 11, 11, 3),
    (41, 11, 13, 3),
    (42, 11, 10, 10),
    (43, 11, 15, 5),
    (44, 12, 9, 6),
    (45, 12, 11, 8),
    (46, 12, 1, 5),
    (47, 12, 2, 10),
    (48, 13, 13, 0),
    (49, 13, 10, 5),
    (50, 13, 12, 10),
    (51, 14, 15, 3),
    (52, 14, 13, 10),
    (53, 14, 17, 5),
    (54, 15, 3, 9),
    (55, 15, 5, 9),
    (56, 15, 8, 5),
    (57, 15, 11, 10),
    (58, 16, 5, 4),
    (59, 16, 7, 5),
    (60, 16, 2, 5),
    (61, 16, 3, 5),
    (62, 17, 11, 0),
    (63, 17, 16, 10),
    (64, 17, 17, 5),
    (65, 18, 13, 5),
    (66, 18, 9, 5),
    (67, 18, 15, 5),
    (68, 19, 5, 10),
    (69, 19, 7, 5),
    (70, 19, 8, 10),
    (71, 19, 9, 5),
    (72, 20, 7, 4),
    (73, 20, 9, 5),
    (74, 20, 4, 5),
    (75, 20, 6, 10),
    (76, 21, 3, 5),
    (77, 21, 5, 6),
    (78, 21, 9, 5),
    (79, 21, 10, 10),
    (80, 22, 5, 6),
    (81, 22, 7, 7),
    (82, 22, 3, 10),
    (83, 22, 4, 10),
    (84, 23, 3, 5),
    (85, 23, 8, 10),
    (86, 23, 11, 5),
    (87, 24, 13, 7),
    (88, 24, 15, 8),
    (89, 24, 11, 5),
    (90, 24, 18, 5),
    (91, 25, 5, 7),
    (92, 25, 2, 5),
    (93, 25, 3, 10),
    (94, 26, 13, 3),
    (95, 26, 10, 10),
    (96, 26, 19, 10),
    (97, 27, 1, 6),
    (98, 27, 3, 6),
    (99, 27, 7, 5),
    (100, 27, 10, 5),
    (101, 28, 5, 5),
    (102, 28, 6, 10),
    (103, 28, 10, 5),
    (104, 29, 11, 2),
    (105, 29, 14, 5),
    (106, 29, 16, 10),
    (107, 30, 3, 3),
    (108, 30, 5, 4),
    (109, 30, 1, 5),
    (110, 30, 7, 5);
SET IDENTITY_INSERT [dbo].[WarehouseBalances] OFF;

SET IDENTITY_INSERT [dbo].[PickupLocations] ON;
INSERT INTO [dbo].[PickupLocations] ([LocationId], [ZipCode], [CityName], [StreetName], [HouseNumber]) VALUES
    (1, N'420151', N'Лесной', N'ул. Вишневая', N'32'),
    (2, N'125061', N'Лесной', N'ул. Подгорная', N'8'),
    (3, N'630370', N'Лесной', N'ул. Шоссейная', N'24'),
    (4, N'400562', N'Лесной', N'ул. Зеленая', N'32'),
    (5, N'614510', N'Лесной', N'ул. Маяковского', N'47'),
    (6, N'410542', N'Лесной', N'ул. Светлая', N'46'),
    (7, N'620839', N'Лесной', N'ул. Цветочная', N'8'),
    (8, N'443890', N'Лесной', N'ул. Коммунистическая', N'1'),
    (9, N'603379', N'Лесной', N'ул. Спортивная', N'46'),
    (10, N'603721', N'Лесной', N'ул. Гоголя', N'41'),
    (11, N'410172', N'Лесной', N'ул. Северная', N'13'),
    (12, N'614611', N'Лесной', N'ул. Молодежная', N'50'),
    (13, N'454311', N'Лесной', N'ул. Новая', N'19'),
    (14, N'660007', N'Лесной', N'ул. Октябрьская', N'19'),
    (15, N'603036', N'Лесной', N'ул. Садовая', N'4'),
    (16, N'394060', N'Лесной', N'ул. Фрунзе', N'43'),
    (17, N'410661', N'Лесной', N'ул. Школьная', N'50'),
    (18, N'625590', N'Лесной', N'ул. Коммунистическая', N'20'),
    (19, N'625683', N'Лесной', N'ул. 8 Марта', NULL),
    (20, N'450983', N'Лесной', N'ул. Комсомольская', N'26'),
    (21, N'394782', N'Лесной', N'ул. Чехова', N'3'),
    (22, N'603002', N'Лесной', N'ул. Дзержинского', N'28'),
    (23, N'450558', N'Лесной', N'ул. Набережная', N'30'),
    (24, N'344288', N'Лесной', N'ул. Чехова', N'1'),
    (25, N'614164', N'Лесной', N'ул. Степная', N'30'),
    (26, N'394242', N'Лесной', N'ул. Коммунистическая', N'43'),
    (27, N'660540', N'Лесной', N'ул. Солнечная', N'25'),
    (28, N'125837', N'Лесной', N'ул. Шоссейная', N'40'),
    (29, N'125703', N'Лесной', N'ул. Партизанская', N'49'),
    (30, N'625283', N'Лесной', N'ул. Победы', N'46'),
    (31, N'614753', N'Лесной', N'ул. Полевая', N'35'),
    (32, N'426030', N'Лесной', N'ул. Маяковского', N'44'),
    (33, N'450375', N'Лесной', N'ул. Клубная', N'44'),
    (34, N'625560', N'Лесной', N'ул. Некрасова', N'12'),
    (35, N'630201', N'Лесной', N'ул. Комсомольская', N'17'),
    (36, N'190949', N'Лесной', N'ул. Мичурина', N'26');
SET IDENTITY_INSERT [dbo].[PickupLocations] OFF;

SET IDENTITY_INSERT [dbo].[OrderStates] ON;
INSERT INTO [dbo].[OrderStates] ([StateId], [StateName]) VALUES
    (1, N'Завершен'),
    (2, N'Новый');
SET IDENTITY_INSERT [dbo].[OrderStates] OFF;

SET IDENTITY_INSERT [dbo].[CustomerOrders] ON;
INSERT INTO [dbo].[CustomerOrders] ([OrderId], [OrderNumber], [AccountId], [LocationId], [StateId], [CreatedDate], [DeliveryDate], [PickupPin]) VALUES
    (1, 1, 4, 1, 1, N'2025-02-27', N'2025-04-20', 901),
    (2, 2, 1, 11, 1, N'2022-09-28', N'2025-04-21', 902),
    (3, 3, 2, 2, 1, N'2025-03-21', N'2025-04-22', 903),
    (4, 4, 3, 11, 1, N'2025-02-20', N'2025-04-23', 904),
    (5, 5, 4, 2, 1, N'2025-03-17', N'2025-04-24', 905),
    (6, 6, 1, 15, 1, N'2025-03-01', N'2025-04-25', 906),
    (7, 7, 2, 3, 1, N'2025-02-28', N'2025-04-26', 907),
    (8, 8, 3, 19, 2, N'2025-03-31', N'2025-04-27', 908),
    (9, 9, 4, 5, 2, N'2025-04-02', N'2025-04-28', 909);
SET IDENTITY_INSERT [dbo].[CustomerOrders] OFF;

SET IDENTITY_INSERT [dbo].[OrderProducts] ON;
INSERT INTO [dbo].[OrderProducts] ([OrderProductId], [OrderId], [ProductId], [OrderQty]) VALUES
    (1, 1, 1, 2),
    (2, 1, 2, 2),
    (3, 2, 3, 1),
    (4, 2, 4, 1),
    (5, 3, 5, 10),
    (6, 3, 6, 10),
    (7, 4, 7, 5),
    (8, 4, 8, 4),
    (9, 5, 1, 2),
    (10, 5, 2, 2),
    (11, 6, 3, 1),
    (12, 6, 4, 1),
    (13, 7, 5, 10),
    (14, 7, 6, 10),
    (15, 8, 7, 5),
    (16, 8, 8, 4),
    (17, 9, 9, 5),
    (18, 9, 10, 1);
SET IDENTITY_INSERT [dbo].[OrderProducts] OFF;

COMMIT TRANSACTION;
GO
