/* ============================================================================
   Чудо Обувь — база данных DE2027 (строгая версия)
   ----------------------------------------------------------------------------
   Назначение : создание БД, таблиц, ключей, ограничений и заполнение данными.
   СУБД       : Microsoft SQL Server 2016 и новее
   Кодировка  : UTF-8 с BOM
   Запуск     : SSMS — открыть файл и нажать F5
                sqlcmd -S .\SQLEXPRESS -E -i DE2027.sql
   ВНИМАНИЕ   : скрипт ПЕРЕСОЗДАЁТ объекты dbo.* в базе DE2027.

   Отличия от исходного DE2027.txt:
   - OrderItems без Size: размер берётся из ProductStock по StockID (3НФ);
   - обязательные внешние ключи переведены в NOT NULL;
   - добавлены UNIQUE-ограничения на справочники;
   - OrderItems: UNIQUE (OrderID, StockID), ON DELETE CASCADE по OrderID;
   - ProductStock.Price — NOT NULL;
   - представлений нет: каталог и суммы заказов считаются в C#.
   ============================================================================ */

USE [master];
GO

IF DB_ID(N'DE2027') IS NULL
    CREATE DATABASE [DE2027];
GO

USE [DE2027];
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

BEGIN TRANSACTION;

/* ----------------------------------------------------------------------------
   1. Удаление старых представлений и таблиц
   ---------------------------------------------------------------------------- */
-- Представления были в первой версии схемы. Удаляем их, чтобы повторный
-- запуск скрипта на старой базе не оставлял лишние объекты.
IF OBJECT_ID(N'dbo.View_Orders', N'V') IS NOT NULL DROP VIEW dbo.View_Orders;
IF OBJECT_ID(N'dbo.View_OrderDetails', N'V') IS NOT NULL DROP VIEW dbo.View_OrderDetails;
IF OBJECT_ID(N'dbo.View_ProductCatalog', N'V') IS NOT NULL DROP VIEW dbo.View_ProductCatalog;

IF OBJECT_ID(N'dbo.OrderItems', N'U') IS NOT NULL DROP TABLE dbo.OrderItems;
IF OBJECT_ID(N'dbo.Orders', N'U') IS NOT NULL DROP TABLE dbo.Orders;
IF OBJECT_ID(N'dbo.ProductStock', N'U') IS NOT NULL DROP TABLE dbo.ProductStock;
IF OBJECT_ID(N'dbo.Products', N'U') IS NOT NULL DROP TABLE dbo.Products;
IF OBJECT_ID(N'dbo.Subcategory', N'U') IS NOT NULL DROP TABLE dbo.Subcategory;
IF OBJECT_ID(N'dbo.Category', N'U') IS NOT NULL DROP TABLE dbo.Category;
IF OBJECT_ID(N'dbo.Manufacturers', N'U') IS NOT NULL DROP TABLE dbo.Manufacturers;
IF OBJECT_ID(N'dbo.Users', N'U') IS NOT NULL DROP TABLE dbo.Users;
IF OBJECT_ID(N'dbo.Roles', N'U') IS NOT NULL DROP TABLE dbo.Roles;

/* ----------------------------------------------------------------------------
   2. Таблицы
   ---------------------------------------------------------------------------- */

-- Таблица №1. Роли пользователей.
CREATE TABLE dbo.Roles
(
    RoleID   int           IDENTITY (1, 1) NOT NULL,
    RoleName nvarchar (50) NOT NULL,
    CONSTRAINT PK_Roles PRIMARY KEY (RoleID),
    CONSTRAINT UQ_Roles_RoleName UNIQUE (RoleName)
);

-- Таблица №2. Пользователи. Вход в приложение — по Login, без пароля.
CREATE TABLE dbo.Users
(
    UserID     int           IDENTITY (1, 1) NOT NULL,
    LastName   nvarchar (100) NOT NULL,
    FirstName  nvarchar (100) NOT NULL,
    Patronymic nvarchar (100) NOT NULL,
    Login      nvarchar (50)  NOT NULL,
    RoleID     int            NOT NULL,
    CONSTRAINT PK_Users PRIMARY KEY (UserID),
    CONSTRAINT UQ_Users_Login UNIQUE (Login),
    CONSTRAINT FK_Users_Roles FOREIGN KEY (RoleID)
        REFERENCES dbo.Roles (RoleID)
);

-- Таблица №3. Категории (пол/целевая аудитория).
CREATE TABLE dbo.Category
(
    CategoryID   int           IDENTITY (1, 1) NOT NULL,
    CategoryName nvarchar (100) NOT NULL,
    CONSTRAINT PK_Category PRIMARY KEY (CategoryID),
    CONSTRAINT UQ_Category_CategoryName UNIQUE (CategoryName)
);

-- Таблица №4. Подкатегории (тип изделия).
-- Одно название может встречаться в разных категориях,
-- поэтому уникальность — по паре (CategoryID, NameSubcategory).
CREATE TABLE dbo.Subcategory
(
    SubcategoryID   int           IDENTITY (1, 1) NOT NULL,
    NameSubcategory nvarchar (100) NOT NULL,
    CategoryID      int           NOT NULL,
    CONSTRAINT PK_Subcategory PRIMARY KEY (SubcategoryID),
    CONSTRAINT UQ_Subcategory_Category_Name UNIQUE (CategoryID, NameSubcategory),
    CONSTRAINT FK_Subcategory_Category FOREIGN KEY (CategoryID)
        REFERENCES dbo.Category (CategoryID)
);

-- Таблица №5. Производители.
CREATE TABLE dbo.Manufacturers
(
    ManufacturerID int           IDENTITY (1, 1) NOT NULL,
    Name           nvarchar (150) NOT NULL,
    CONSTRAINT PK_Manufacturers PRIMARY KEY (ManufacturerID),
    CONSTRAINT UQ_Manufacturers_Name UNIQUE (Name)
);

-- Таблица №6. Карточки товаров.
CREATE TABLE dbo.Products
(
    ProductID      int           IDENTITY (1, 1) NOT NULL,
    ManufacturerID int           NOT NULL,
    Name           nvarchar (200) NOT NULL,
    Description    nvarchar (MAX) NOT NULL,
    ImagePath      nvarchar (260) NULL,
    Composition    nvarchar (MAX) NULL,
    SubcategoryID  int           NOT NULL,
    CONSTRAINT PK_Products PRIMARY KEY (ProductID),
    CONSTRAINT FK_Products_Manufacturers FOREIGN KEY (ManufacturerID)
        REFERENCES dbo.Manufacturers (ManufacturerID),
    CONSTRAINT FK_Products_Subcategory FOREIGN KEY (SubcategoryID)
        REFERENCES dbo.Subcategory (SubcategoryID)
);

-- Таблица №7. Остатки по размерам.
CREATE TABLE dbo.ProductStock
(
    StockID   int            IDENTITY (1, 1) NOT NULL,
    ProductID int            NOT NULL,
    Size      decimal (3, 1) NOT NULL,
    Quantity  int            NOT NULL,
    Price     decimal (18, 2) NOT NULL,
    CONSTRAINT PK_ProductStock PRIMARY KEY (StockID),
    CONSTRAINT UQ_ProductStock_Product_Size UNIQUE (ProductID, Size),
    CONSTRAINT CK_ProductStock_Quantity CHECK (Quantity >= 0),
    CONSTRAINT CK_ProductStock_Size CHECK (Size > 0),
    CONSTRAINT CK_ProductStock_Price CHECK (Price >= 0),
    CONSTRAINT FK_ProductStock_Products FOREIGN KEY (ProductID)
        REFERENCES dbo.Products (ProductID)
);

-- Таблица №8. Заказы.
CREATE TABLE dbo.Orders
(
    OrderID   int  IDENTITY (1, 1) NOT NULL,
    DataOrder date NOT NULL,
    UserID    int  NOT NULL,
    CONSTRAINT PK_Orders PRIMARY KEY (OrderID),
    CONSTRAINT FK_Orders_Users FOREIGN KEY (UserID)
        REFERENCES dbo.Users (UserID)
);

-- Таблица №9. Позиции заказа.
-- Размер здесь не хранится: он определяется через StockID → ProductStock.Size.
CREATE TABLE dbo.OrderItems
(
    OrderItemID int IDENTITY (1, 1) NOT NULL,
    OrderID     int NOT NULL,
    StockID     int NOT NULL,
    [Count]     int NOT NULL,
    CONSTRAINT PK_OrderItems PRIMARY KEY (OrderItemID),
    CONSTRAINT UQ_OrderItems_Order_Stock UNIQUE (OrderID, StockID),
    CONSTRAINT CK_OrderItems_Count CHECK ([Count] > 0),
    CONSTRAINT FK_OrderItems_Orders FOREIGN KEY (OrderID)
        REFERENCES dbo.Orders (OrderID) ON DELETE CASCADE,
    CONSTRAINT FK_OrderItems_ProductStock FOREIGN KEY (StockID)
        REFERENCES dbo.ProductStock (StockID)
);

-- Индексы по внешним ключам.
CREATE INDEX IX_Users_RoleID ON dbo.Users (RoleID);
CREATE INDEX IX_Subcategory_CategoryID ON dbo.Subcategory (CategoryID);
CREATE INDEX IX_Products_ManufacturerID ON dbo.Products (ManufacturerID);
CREATE INDEX IX_Products_SubcategoryID ON dbo.Products (SubcategoryID);
CREATE INDEX IX_ProductStock_ProductID ON dbo.ProductStock (ProductID);
CREATE INDEX IX_Orders_UserID ON dbo.Orders (UserID);
CREATE INDEX IX_OrderItems_StockID ON dbo.OrderItems (StockID);

/* ----------------------------------------------------------------------------
   3. Заполнение справочников и таблиц
   ---------------------------------------------------------------------------- */
-- 3.1. Роли
SET IDENTITY_INSERT dbo.Roles ON;
INSERT INTO dbo.Roles (RoleID, RoleName) VALUES
    (1, N'Администратор'),
    (2, N'Менеджер'),
    (3, N'Авторизованный пользователь');
SET IDENTITY_INSERT dbo.Roles OFF;
-- 3.2. Пользователи (20 человек, 3 роли)
SET IDENTITY_INSERT dbo.Users ON;
INSERT INTO dbo.Users (UserID, LastName, FirstName, Patronymic, Login, RoleID) VALUES
    (1, N'Иванов', N'Иван', N'Сергеевич', N'isivanov', 1),
    (2, N'Петров', N'Пётр', N'Алексеевич', N'papetrov', 2),
    (3, N'Сидорова', N'Анна', N'Дмитриевна', N'asidorova', 3),
    (4, N'Кузнецова', N'Екатерина', N'Андреевна', N'ekuznetsova', 2),
    (5, N'Смирнов', N'Дмитрий', N'Владимирович', N'dsmirnov', 3),
    (6, N'Попов', N'Алексей', N'Николаевич', N'apopov', 1),
    (7, N'Васильева', N'Ольга', N'Игоревна', N'ovasileva', 3),
    (8, N'Соколов', N'Павел', N'Викторович', N'psokolov', 2),
    (9, N'Михайлова', N'Татьяна', N'Юрьевна', N'tmikhailova', 3),
    (10, N'Новикова', N'Наталья', N'Сергеевна', N'nnovikova', 2),
    (11, N'Фёдоров', N'Андрей', N'Максимович', N'afedorov', 1),
    (12, N'Морозов', N'Сергей', N'Павлович', N'smorozov', 3),
    (13, N'Волкова', N'Юлия', N'Александровна', N'jvolkova', 2),
    (14, N'Алексеев', N'Артём', N'Евгеньевич', N'aalekseev', 3),
    (15, N'Лебедева', N'Ирина', N'Владимировна', N'ilebedeva', 3),
    (16, N'Егоров', N'Никита', N'Денисович', N'negorov', 2),
    (17, N'Павлова', N'Елена', N'Петровна', N'epavlova', 3),
    (18, N'Козлов', N'Роман', N'Олегович', N'rkozlov', 1),
    (19, N'Степанова', N'Виктория', N'Романовна', N'vstepanova', 2),
    (20, N'Николаев', N'Владимир', N'Иванович', N'vnikolaev', 3);
SET IDENTITY_INSERT dbo.Users OFF;
-- 3.3. Категории
SET IDENTITY_INSERT dbo.Category ON;
INSERT INTO dbo.Category (CategoryID, CategoryName) VALUES
    (1, N'Детская обувь'),
    (2, N'Женская обувь'),
    (3, N'Мужская обувь');
SET IDENTITY_INSERT dbo.Category OFF;
-- 3.4. Подкатегории (11 связок «категория — тип изделия»)
SET IDENTITY_INSERT dbo.Subcategory ON;
INSERT INTO dbo.Subcategory (SubcategoryID, NameSubcategory, CategoryID) VALUES
    (1, N'Кроссовки', 1),
    (2, N'Сапоги', 1),
    (3, N'Босоножки', 1),
    (4, N'Туфли', 1),
    (5, N'Сапоги', 2),
    (6, N'Босоножки', 2),
    (7, N'Туфли', 2),
    (8, N'Кроссовки', 2),
    (9, N'Кроссовки', 3),
    (10, N'Туфли', 3),
    (11, N'Ботинки', 3);
SET IDENTITY_INSERT dbo.Subcategory OFF;
-- 3.5. Производители
SET IDENTITY_INSERT dbo.Manufacturers ON;
INSERT INTO dbo.Manufacturers (ManufacturerID, Name) VALUES
    (1, N'Малыш-Спорт'),
    (2, N'Топ-Топ'),
    (3, N'Лапушка'),
    (4, N'Тёплые ножки'),
    (5, N'Северята'),
    (6, N'Весна'),
    (7, N'Здоровый шаг'),
    (8, N'Карапуз'),
    (9, N'Маленький франт'),
    (10, N'Барбари'),
    (11, N'Твой комфорт'),
    (12, N'Стиль и комфорт'),
    (13, N'Кожевенные традиции'),
    (14, N'Модный силуэт'),
    (15, N'Азимут'),
    (16, N'Берестов');
SET IDENTITY_INSERT dbo.Manufacturers OFF;
-- 3.6. Товары (31 карточка)
SET IDENTITY_INSERT dbo.Products ON;
INSERT INTO dbo.Products (ProductID, ManufacturerID, Name, Description, ImagePath, Composition, SubcategoryID) VALUES
    (1, 1, N'Кроссовки детские «Звёздочка» экокожа', N'Кроссовки детские «Звёздочка» экокожа. Производитель: ООО «Малыш-Спорт», г. Смоленск', N'IMG_KS_195217.png', N'Верх — экокожа (полиуретан на хлопковой основе), подкладка — хлопок 100%, подошва — ПВХ', 1),
    (2, 2, N'Кроссовки детские «Гонщик» экокожа', N'Кроссовки детские «Гонщик» экокожа. Производитель: Фабрика «Топ-Топ», г. Киров', N'IMG_KS_195213.png', N'Верх — экокожа (микрофибра), подкладка — текстиль сетчатый (полиэстер), подошва — термопластичная резина (ТЭП)', 1),
    (3, 3, N'Кроссовки детские «Радуга» экокожа перфорированная', N'Кроссовки детские «Радуга» экокожа перфорированная. Производитель: ИП Смирнова Л.В. (бренд «Лапушка»), г. Вологда', N'IMG_KS_195222.png', N'Верх — экокожа перфорированная, вставки — нейлон, стелька — ортопедическая с латексной подушкой, подошва — ЭВА', 1),
    (4, 4, N'Сапожки детские «Снежинка» зимние на меху', N'Сапожки детские «Снежинка» зимние на меху. Производитель: ООО «Тёплые ножки», г. Новосибирск', N'IMG_KB_185501.png', N'Верх — экокожа морозостойкая, утеплитель — искусственный мех (акрил 70%, полиэстер 30%), подкладка — флис, подошва — термоэластопласт (ТЭП)', 2),
    (5, 5, N'Сапожки детские «Медвежонок» демисезонные непромокаемые', N'Сапожки детские «Медвежонок» демисезонные непромокаемые. Производитель: Компания «Северята», г. Архангельск', N'IMG_KB_164816.png', N'Верх — плащёвая ткань с водоотталкивающей пропиткой (полиэстер 100%), отделка — экокожа, подкладка — микрофибра, мембрана — AirTex, подошва — резина', 2),
    (6, 6, N'Сапожки детские «Принцесса» кожаные', N'Сапожки детские «Принцесса» кожаные. Производитель: Мастерская «Весна», г. Тула', N'IMG_KB_164811.png', N'Верх — натуральная кожа (КРС), подкладка — шерсть натуральная (70%), байка (30%), стелька — войлочная, подошва — полиуретан', 2),
    (7, 7, N'Сандалии детские «Пчёлка» ортопедические летние', N'Сандалии детские «Пчёлка» ортопедические летние. Производитель: ООО «Здоровый шаг», г. Воронеж', N'IMG_KSd_195207.png', N'Верх — нубук натуральный, подкладка — кожа растительного дубления, стелька — анатомическая с супинатором (латекс + пробка), подошва — каучук', 3),
    (8, 8, N'Сандалии детские «Морячок» текстильные с фиксатором', N'Сандалии детские «Морячок» текстильные с фиксатором. Производитель: ИП Кузнецов А.Д. (бренд «Карапуз»), г. Краснодар', N'IMG_KSd_185508.png', N'Верх — джинсовая ткань (хлопок 100%), окантовка — искусственная кожа, подкладка — хлопок, подошва — ЭВА лёгкая', 3),
    (9, 9, N'Туфли детские «Бантик» лаковые праздничные', N'Туфли детские «Бантик» лаковые праздничные. Производитель: Дом обуви «Маленький франт», г. Москва', N'IMG_KSho_185512.png', N'Верх — искусственная лаковая кожа (ПВХ), носок усиленный — термопластичный полиуретан, подкладка — кожа искусственная дышащая, стелька — анатомическая с амортизацией, подошва — полиуретан', 4),
    (10, 10, N'Сапоги зимние натуральная кожа', N'Сапоги женские зимние, нескользящая, устойчивая подошва, натуральный мех. Производитель: Дом обуви «Барбари», г. Новороссийск', N'IMG_WB_170905.png', N'Верх — натуральная кожа, подкладка — евромех, натуральный мех, текстильный утеплитель, подошва — резина', 5),
    (11, 10, N'Сапоги осенние натуральная кожа', N'Сапоги женские демисезонные из высококачественной натуральной кожи. Производитель: Дом обуви «Барбари», г. Новороссийск', N'IMG_WB_170859.png', N'Верх — натуральная кожа, подкладка — текстильный утеплитель, стелька — текстиль, подошва — ТПР', 5),
    (12, 11, N'Сапоги трубы демисезонные замшевые', N'Сапоги женские демисезонные замшевые. Производитель: ОАО «Твой комфорт», г. Ярославль', N'IMG_WB_170906.png', N'Верх — натуральная замша, утепленные, тракторная подошва, стелька — байка, подошва — резина', 5),
    (13, 12, N'Босоножки «Песчаный берег» коричневые', N'Коричневая кожаная модель с открытым носком, боковой пряжкой и закрытым каблуком. Производитель: ИП «Стиль и комфорт», г. Санкт-Петербург', N'IMG_WSd_174332.png', N'Верх — 100% козья кожа, подкладка — 100% кожа; подошва: 100% кожа', 6),
    (14, 13, N'Женские босоножки «Черный кофе» со скульптурным каблуком', N'Открытый носок и ремешок со сборной пряжкой, низкий каблук и резиновая подошва гарантируют комфорт. Производитель: ЗАО «Кожевенные традиции», г. Вятка', N'IMG_WSd_185156.png', N'Верх — кожа собственного производств, подкладка — кожа; подошва: резина', 6),
    (15, 14, N'Босоножки женские «Летний бриз»', N'Босоножки женские кожаные белые, регулируемый ремешок, закрытый каблук и кожаная подошва. Производитель: ООО «Модный силуэт», г. Кострома', N'IMG_WSd_185551.png', N'Верх — натуральная кожа, подкладка — натуральная кожа, подошва — кожа', 6),
    (16, 14, N'Демисезонные туфли натуральная кожа', N'Комфортные лаконичные лодочки, классический дизайна с современными акцентами. Производитель: ООО «Модный силуэт», г. Кострома', N'IMG_WSho_174409.png', N'Верх — натуральная овечья кожа, подкладка и стелька — натуральная овечья кожа, подошва — резина', 7),
    (17, 13, N'Туфли женские натуральная кожа с металлическими вставками', N'Стильные туфли для весеннего и летнего сезона. Производитель: ЗАО «Кожевенные традиции», г. Вятка', N'IMG_WSho_185202.png', N'Верх — натуральная телячьей кожа, металлическая пряжка, подкладка и стелька— натуральная овечья кожа, подошва — резина', 7),
    (18, 12, N'Туфли классические лодочки натуральная кожа', N'Модель из натуральной кожи, классический острый носок и изящная шпилька. Производитель: ИП «Стиль и комфорт», г. Санкт-Петербург', N'IMG_WSho_185545.png', N'Верх — натуральная кожа, подкладка и стелька — натуральная кожа, подошва — тунит', 7),
    (19, 2, N'Кроссовки белые с оранжевым и красным', N'Многослойный верх из кожи и текстиля. Производитель: Фабрика «Топ-Топ», г. Киров', N'IMG_WS_174110.png', N'Верх — 70% кожа, 30% текстиль, подкладка — текстиль, подошва — резина', 8),
    (20, 2, N'Кроссовки летние кожаные', N'Уверенность на каждом шагу. Материал обеспечивает долговечность и комфорт при носке. Производитель: Фабрика «Топ-Топ», г. Киров', N'IMG_WS_185528.png', N'Верх — 87% кожа, 11% текстиль, 2% синтетика; подкладка: 100% текстиль; подошва: резина, пластик', 8),
    (21, 12, N'Кроссовки кожаные', N'Кроссовки женские из натуральной кожи. Производитель: ИП «Стиль и комфорт», г. Санкт-Петербург', N'IMG_WS_185535.png', N'Верх — натуральная кожа, подкладка — кожа, подошва — полиуретан', 8),
    (22, 12, N'Кроссовки «Стиль и комфорт»', N'Кроссовки женские из натуральной кожи и синтетических материалов, сетчатые вставки. Производитель: ИП «Стиль и комфорт», г. Санкт-Петербург', N'IMG_WS_185538.png', N'Верх — 70% кожа, 20% полиамид, 10% полиуретан; подкладка — текстиль, подошва — ТПУ', 8),
    (23, 15, N'Кроссовки для бега «Драйв»', N'Сочетание стиля, комфорта и современных технологий. Производитель: Фабрика «Азимут», г. Санкт-Петербург', N'IMG_MS_185531.png', N'Верх — сетка, подкладка — текстиль, подошва — резина', 9),
    (24, 15, N'Кроссовки «Азимут Бег»', N'Универсальный выбор для повседневного использования. Производитель: Фабрика «Азимут», г. Санкт-Петербург', N'IMG_MS_185532.png', N'Верх — 6% кожа, 29% текстиль, 15% полимерные материалы; подкладка — 100% текстиль; подошва — полимерные материалы, резина', 9),
    (25, 2, N'Кроссовки', N'Кроссовки для мужчин, идеальное сочетание стиля и комфорта. Производитель: Фабрика «Топ-Топ», г. Киров', N'IMG_MS_185533.png', N'Верх — 56% кожа, 29% текстиль, 15% полимерные материалы; подкладка — 100% текстиль; подошва — полимерные материалы, резина', 9),
    (26, 10, N'Черные туфли в классическом стиле — база для деловых образов', N'Модель выполнена из натуральной кожи, на резиновой подошве. Производитель: Дом обуви «Барбари», г. Новороссийск', N'IMG_MSho_190514.png', N'Верх — натуральная кожа, подкладка — текстиль, стелька — натуральная кожа, подошва — резина', 10),
    (27, 16, N'Туфли мужские светлые классика демисезонные', N'Туфли на низком каблуке кожаные', N'IMG_MSho_190518.png', N'Верх — натуральная кожа, подкладка — текстиль, стелька — натуральная кожа, подошва — ТЭП', 10),
    (28, 16, N'Туфли из натуральной кожи', N'Модель выполнена из натуральной кожи, на резиновой подошве, поддеживает классический и деловой стиль образов. Производитель: Дом обуви «Берестов», г. Москва', N'IMG_MSho_191612.png', N'Верх — натуральная кожа, подкладка — натуральная кожа, стелька — натуральная кожа, подошва — резина', 10),
    (29, 10, N'Ботинки мужские демисезонные', N'Ботинки из натуральной кожи темно-коричневого и черного цвета на шнурках. Производитель: Дом обуви «Берестов», г. Москва', N'IMG_MB_174349.png', N'Верх — натуральная кожа, подкладка — текстиль, подошва — искусственный материал', 11),
    (30, 13, N'Ботинки черные из натуральной кожи', N'Ботинки представляют баланс традиций и современности. Выполнены из натуральной кожи насыщенного черного цвета. Производитель: ЗАО «Кожевенные традиции», г. Вятка', N'IMG_MB_191200.png', N'Верх — натуральная кожа, подкладка — ворсин, стелька — ворсин, подошва — тунит', 11),
    (31, 10, N'Ботинки зимние классические', N'Выбор на каждый день — натуральная кожа, натуральный мех. Производитель: Дом обуви «Барбари», г. Новороссийск', N'IMG_MB_191205.png', N'Верх — натуральная кожа, подкладка — натуральный мех, стелька — натуральный мех, подошва — ТЭП', 11);
SET IDENTITY_INSERT dbo.Products OFF;
-- 3.7. Остатки по размерам (92 строк). Price заполнен ценой товара
SET IDENTITY_INSERT dbo.ProductStock ON;
INSERT INTO dbo.ProductStock (StockID, ProductID, Size, Quantity, Price) VALUES
    (1, 1, 20.0, 20, 2190),
    (2, 1, 21.0, 20, 2190),
    (3, 1, 22.0, 20, 2190),
    (4, 1, 23.0, 20, 2190),
    (5, 1, 24.0, 20, 2190),
    (6, 1, 25.0, 20, 2190),
    (7, 2, 33.0, 2, 2490),
    (8, 2, 34.0, 2, 2490),
    (9, 3, 19.0, 30, 1990),
    (10, 3, 20.0, 30, 1990),
    (11, 4, 19.0, 15, 3490),
    (12, 4, 20.0, 15, 3490),
    (13, 5, 21.0, 5, 3190),
    (14, 5, 22.0, 5, 3190),
    (15, 5, 23.0, 5, 3190),
    (16, 6, 18.0, 4, 4290),
    (17, 6, 19.0, 4, 4290),
    (18, 6, 20.0, 4, 4290),
    (19, 7, 21.0, 4, 2790),
    (20, 7, 22.0, 4, 2790),
    (21, 7, 23.0, 4, 2790),
    (22, 7, 24.0, 4, 2790),
    (23, 8, 27.0, 7, 1690),
    (24, 8, 28.0, 7, 1690),
    (25, 8, 29.0, 7, 1690),
    (26, 8, 30.0, 7, 1690),
    (27, 9, 18.0, 7, 2390),
    (28, 9, 19.0, 7, 2390),
    (29, 9, 20.0, 7, 2390),
    (30, 10, 36.0, 12, 25000),
    (31, 10, 37.0, 12, 25000),
    (32, 11, 39.0, 2, 15000),
    (33, 11, 40.0, 2, 15000),
    (34, 12, 37.0, 5, 17000),
    (35, 12, 39.0, 5, 17000),
    (36, 12, 40.0, 5, 17000),
    (37, 13, 36.0, 10, 7500),
    (38, 13, 37.0, 10, 7500),
    (39, 13, 38.0, 10, 7500),
    (40, 13, 39.0, 10, 7500),
    (41, 13, 40.0, 10, 7500),
    (42, 14, 35.0, 3, 5600),
    (43, 15, 37.0, 23, 7130),
    (44, 15, 39.0, 23, 7130),
    (45, 15, 40.0, 23, 7130),
    (46, 16, 36.0, 25, 12340),
    (47, 16, 37.0, 25, 12340),
    (48, 16, 38.0, 25, 12340),
    (49, 17, 36.0, 4, 7757),
    (50, 17, 38.0, 4, 7757),
    (51, 17, 39.0, 4, 7757),
    (52, 17, 40.0, 4, 7757),
    (53, 18, 35.0, 9, 7550),
    (54, 18, 38.0, 9, 7550),
    (55, 19, 35.0, 2, 9450),
    (56, 19, 36.0, 2, 9450),
    (57, 20, 37.0, 5, 8565),
    (58, 20, 37.5, 5, 8565),
    (59, 20, 38.0, 5, 8565),
    (60, 20, 38.5, 5, 8565),
    (61, 21, 35.0, 16, 8765),
    (62, 21, 36.0, 16, 8765),
    (63, 21, 38.0, 16, 8765),
    (64, 21, 39.0, 16, 8765),
    (65, 22, 35.0, 3, 7795),
    (66, 22, 38.0, 3, 7795),
    (67, 23, 41.5, 18, 6550),
    (68, 23, 42.0, 18, 6550),
    (69, 23, 42.5, 18, 6550),
    (70, 23, 43.0, 18, 6550),
    (71, 24, 38.0, 50, 7890),
    (72, 24, 38.5, 50, 7890),
    (73, 24, 39.0, 50, 7890),
    (74, 24, 39.5, 50, 7890),
    (75, 24, 40.0, 50, 7890),
    (76, 24, 41.0, 50, 7890),
    (77, 25, 41.0, 3, 9567),
    (78, 25, 42.0, 3, 9567),
    (79, 25, 44.0, 3, 9567),
    (80, 26, 40.0, 23, 24569),
    (81, 26, 41.0, 23, 24569),
    (82, 26, 43.0, 23, 24569),
    (83, 27, 42.0, 15, 10155),
    (84, 27, 43.0, 15, 10155),
    (85, 27, 44.0, 15, 10155),
    (86, 28, 44.0, 3, 25625),
    (87, 29, 41.0, 1, 21500),
    (88, 29, 42.0, 1, 21500),
    (89, 30, 42.0, 20, 14567),
    (90, 30, 43.0, 20, 14567),
    (91, 31, 41.0, 30, 15670),
    (92, 31, 42.0, 30, 15670);
SET IDENTITY_INSERT dbo.ProductStock OFF;
-- 3.8. Заказы (10 шт.)
SET IDENTITY_INSERT dbo.Orders ON;
INSERT INTO dbo.Orders (OrderID, DataOrder, UserID) VALUES
    (1, '20260402', 3),
    (2, '20260405', 17),
    (3, '20260408', 7),
    (4, '20260412', 15),
    (5, '20260418', 12),
    (6, '20260422', 9),
    (7, '20260425', 14),
    (8, '20260428', 20),
    (9, '20260505', 5),
    (10, '20260508', 17);
SET IDENTITY_INSERT dbo.Orders OFF;
-- 3.9. Позиции заказов (30 строк)
SET IDENTITY_INSERT dbo.OrderItems ON;
INSERT INTO dbo.OrderItems (OrderItemID, OrderID, StockID, [Count]) VALUES
    (1, 1, 1, 1),
    (2, 1, 20, 1),
    (3, 2, 30, 1),
    (4, 2, 39, 1),
    (5, 3, 34, 1),
    (6, 3, 57, 1),
    (7, 3, 65, 1),
    (8, 4, 50, 1),
    (9, 4, 48, 1),
    (10, 4, 44, 1),
    (11, 4, 62, 1),
    (12, 4, 32, 1),
    (13, 5, 77, 1),
    (14, 5, 87, 1),
    (15, 5, 73, 1),
    (16, 6, 80, 1),
    (17, 6, 89, 1),
    (18, 6, 91, 1),
    (19, 7, 16, 1),
    (20, 7, 2, 2),
    (21, 7, 24, 1),
    (22, 8, 86, 1),
    (23, 8, 75, 3),
    (24, 8, 70, 2),
    (25, 9, 7, 1),
    (26, 9, 14, 2),
    (27, 10, 53, 1),
    (28, 10, 43, 1),
    (29, 10, 46, 1),
    (30, 10, 61, 2);
SET IDENTITY_INSERT dbo.OrderItems OFF;

-- Счётчики IDENTITY выставляем на максимальные использованные значения
DBCC CHECKIDENT (N'dbo.Roles',          RESEED, 3) WITH NO_INFOMSGS;
DBCC CHECKIDENT (N'dbo.Users',          RESEED, 20) WITH NO_INFOMSGS;
DBCC CHECKIDENT (N'dbo.Category',       RESEED, 3) WITH NO_INFOMSGS;
DBCC CHECKIDENT (N'dbo.Subcategory',    RESEED, 11) WITH NO_INFOMSGS;
DBCC CHECKIDENT (N'dbo.Manufacturers',  RESEED, 16) WITH NO_INFOMSGS;
DBCC CHECKIDENT (N'dbo.Products',       RESEED, 31) WITH NO_INFOMSGS;
DBCC CHECKIDENT (N'dbo.ProductStock',   RESEED, 92) WITH NO_INFOMSGS;
DBCC CHECKIDENT (N'dbo.Orders',         RESEED, 10) WITH NO_INFOMSGS;
DBCC CHECKIDENT (N'dbo.OrderItems',     RESEED, 30) WITH NO_INFOMSGS;

COMMIT TRANSACTION;
GO

/* ----------------------------------------------------------------------------
   4. Проверка результата
   ---------------------------------------------------------------------------- */
PRINT N'------------------------------------------------------------------';
PRINT N'База данных DE2027 создана и заполнена.';
PRINT N'------------------------------------------------------------------';

SELECT TableName, [Rows]
FROM
(
    SELECT N'Roles'         AS TableName, COUNT_BIG(*) AS [Rows], 1 AS SortOrder FROM dbo.Roles
    UNION ALL SELECT N'Users',         COUNT_BIG(*), 2 FROM dbo.Users
    UNION ALL SELECT N'Category',      COUNT_BIG(*), 3 FROM dbo.Category
    UNION ALL SELECT N'Subcategory',   COUNT_BIG(*), 4 FROM dbo.Subcategory
    UNION ALL SELECT N'Manufacturers', COUNT_BIG(*), 5 FROM dbo.Manufacturers
    UNION ALL SELECT N'Products',      COUNT_BIG(*), 6 FROM dbo.Products
    UNION ALL SELECT N'ProductStock',  COUNT_BIG(*), 7 FROM dbo.ProductStock
    UNION ALL SELECT N'Orders',        COUNT_BIG(*), 8 FROM dbo.Orders
    UNION ALL SELECT N'OrderItems',    COUNT_BIG(*), 9 FROM dbo.OrderItems
) AS t
ORDER BY SortOrder;

-- Проверка целостности связей (пустой результат = нарушений нет).
DBCC CHECKCONSTRAINTS WITH ALL_CONSTRAINTS;

-- Каталог: базовые данные для первых строк. Скидку, статус и строку
-- размеров приложение считает в C#.
SELECT TOP (10)
    p.ProductID,
    p.Name AS ProductName,
    m.Name AS ManufacturerName,
    c.CategoryName,
    MIN(ps.Price) AS Price,
    SUM(ps.Quantity) AS TotalQuantity
FROM dbo.Products AS p
INNER JOIN dbo.Manufacturers AS m ON m.ManufacturerID = p.ManufacturerID
INNER JOIN dbo.Subcategory AS s ON s.SubcategoryID = p.SubcategoryID
INNER JOIN dbo.Category AS c ON c.CategoryID = s.CategoryID
INNER JOIN dbo.ProductStock AS ps ON ps.ProductID = p.ProductID
GROUP BY p.ProductID, p.Name, m.Name, c.CategoryName
ORDER BY p.Name;

-- Заказы: первые строки.
SELECT TOP (10)
    o.OrderID,
    o.DataOrder,
    u.LastName + N' ' + u.FirstName + N' ' + u.Patronymic AS CustomerFIO,
    COUNT(oi.OrderItemID) AS Positions
FROM dbo.Orders AS o
INNER JOIN dbo.Users AS u ON u.UserID = o.UserID
LEFT JOIN dbo.OrderItems AS oi ON oi.OrderID = o.OrderID
GROUP BY o.OrderID, o.DataOrder, u.LastName, u.FirstName, u.Patronymic
ORDER BY o.DataOrder DESC, o.OrderID DESC;

-- Состав заказа №4. Сумма показана без скидки: скидку приложение
-- рассчитывает по дате заказа.
SELECT
    oi.OrderID,
    oi.OrderItemID,
    p.Name AS ProductName,
    m.Name AS ManufacturerName,
    c.CategoryName,
    ps.Size,
    oi.[Count],
    ps.Price AS BasePrice,
    CAST(oi.[Count] * ps.Price AS decimal(18, 2)) AS LineTotalWithoutDiscount
FROM dbo.OrderItems AS oi
INNER JOIN dbo.ProductStock AS ps ON ps.StockID = oi.StockID
INNER JOIN dbo.Products AS p ON p.ProductID = ps.ProductID
INNER JOIN dbo.Manufacturers AS m ON m.ManufacturerID = p.ManufacturerID
INNER JOIN dbo.Subcategory AS s ON s.SubcategoryID = p.SubcategoryID
INNER JOIN dbo.Category AS c ON c.CategoryID = s.CategoryID
WHERE oi.OrderID = 4
ORDER BY oi.OrderItemID;
GO
