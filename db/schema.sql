-- Скрипт базы данных ООО «ВелосипедДрайв»
-- СУБД: Microsoft SQL Server
IF DB_ID(N'DB_BikeDrive') IS NOT NULL
BEGIN
    ALTER DATABASE DB_BikeDrive SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE DB_BikeDrive;
END
GO
CREATE DATABASE DB_BikeDrive;
GO
USE DB_BikeDrive;
GO

CREATE TABLE Role (
    RoleId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Name   NVARCHAR(50) NOT NULL UNIQUE
);

CREATE TABLE [User] (
    UserId   INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    RoleId   INT           NOT NULL,
    FullName NVARCHAR(150) NOT NULL,
    Login    NVARCHAR(100) NOT NULL UNIQUE,
    Password NVARCHAR(50)  NOT NULL,
    CONSTRAINT FK_User_Role FOREIGN KEY (RoleId) REFERENCES Role(RoleId)
);

CREATE TABLE Category (
    CategoryId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Name       NVARCHAR(100) NOT NULL UNIQUE
);

CREATE TABLE Manufacturer (
    ManufacturerId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Name           NVARCHAR(100) NOT NULL UNIQUE
);

CREATE TABLE Supplier (
    SupplierId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Name       NVARCHAR(100) NOT NULL UNIQUE
);

CREATE TABLE Product (
    ProductId      INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Article        NVARCHAR(20)  NOT NULL UNIQUE,
    Name           NVARCHAR(250) NOT NULL,
    Unit           NVARCHAR(20)  NOT NULL,
    Price          DECIMAL(10,2) NOT NULL CHECK (Price >= 0),
    SupplierId     INT           NOT NULL,
    ManufacturerId INT           NOT NULL,
    CategoryId     INT           NOT NULL,
    Discount       INT           NOT NULL CHECK (Discount BETWEEN 0 AND 100),
    StockQuantity  INT           NOT NULL CHECK (StockQuantity >= 0),
    Description    NVARCHAR(1000) NULL,
    Photo          NVARCHAR(255) NULL,
    CONSTRAINT FK_Product_Supplier     FOREIGN KEY (SupplierId)     REFERENCES Supplier(SupplierId),
    CONSTRAINT FK_Product_Manufacturer FOREIGN KEY (ManufacturerId) REFERENCES Manufacturer(ManufacturerId),
    CONSTRAINT FK_Product_Category     FOREIGN KEY (CategoryId)     REFERENCES Category(CategoryId)
);

CREATE TABLE PickupPoint (
    PickupPointId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Address       NVARCHAR(200) NOT NULL UNIQUE
);

CREATE TABLE OrderStatus (
    OrderStatusId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Name          NVARCHAR(50) NOT NULL UNIQUE
);

CREATE TABLE [Order] (
    OrderId       INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    OrderDate     DATE NOT NULL,
    DeliveryDate  DATE NOT NULL,
    PickupPointId INT  NOT NULL,
    UserId        INT  NOT NULL,
    ReceiveCode   INT  NOT NULL,
    OrderStatusId INT  NOT NULL,
    CONSTRAINT FK_Order_PickupPoint FOREIGN KEY (PickupPointId) REFERENCES PickupPoint(PickupPointId),
    CONSTRAINT FK_Order_User        FOREIGN KEY (UserId)        REFERENCES [User](UserId),
    CONSTRAINT FK_Order_Status      FOREIGN KEY (OrderStatusId) REFERENCES OrderStatus(OrderStatusId)
);

-- Состав заказа: при удалении заказа его позиции удаляются каскадно,
-- товар из заказа удалить нельзя (нет каскада по ProductId)
CREATE TABLE OrderItem (
    OrderItemId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    OrderId     INT NOT NULL,
    ProductId   INT NOT NULL,
    Quantity    INT NOT NULL CHECK (Quantity > 0),
    CONSTRAINT UQ_OrderItem UNIQUE (OrderId, ProductId),
    CONSTRAINT FK_OrderItem_Order   FOREIGN KEY (OrderId)   REFERENCES [Order](OrderId) ON DELETE CASCADE,
    CONSTRAINT FK_OrderItem_Product FOREIGN KEY (ProductId) REFERENCES Product(ProductId)
);
GO

INSERT INTO Role (Name) VALUES
(N'Авторизированный клиент'),
(N'Менеджер'),
(N'Администратор');
GO

INSERT INTO [User] (RoleId, FullName, Login, Password) VALUES
(3, N'Никифорова Весения Николаевна', N'94d5ous@gmail.com', N'uzWC67'),
(3, N'Сазонов Руслан Германович', N'uth4iz@mail.com', N'2L6KZG'),
(3, N'Одинцов Серафим Артёмович', N'5d4zbu@tutanota.com', N'rwVDh9'),
(2, N'Ситдикова Елена Анатольевна', N'ptec8ym@yahoo.com', N'LdNyos'),
(2, N'Ворсин Петр Евгеньевич', N'1qz4kw@mail.com', N'gynQMT'),
(2, N'Старикова Елена Павловна', N'4np6se@mail.com', N'AtnDjr'),
(1, N'Никифорова Анна Семеновна', N'yzls62@outlook.com', N'JlFRCZ'),
(1, N'Стелина Евгения Петровна', N'1diph5e@tutanota.com', N'8ntwUp'),
(1, N'Михайлюк Анна Вячеславовна', N'tjde7c@yahoo.com', N'YOyhfR'),
(1, N'Степанов Михаил Артёмович', N'wpmrc3do@tutanota.com', N'RSbvHv');
GO

INSERT INTO Category (Name) VALUES
(N'Велосипед взрослый горный'),
(N'Велосипед городской подростковый'),
(N'Велосипед городской взрослый'),
(N'Велосипед детский горный'),
(N'Велосипед детский городской');
GO

INSERT INTO Manufacturer (Name) VALUES
(N'Slash'),
(N'Shimano'),
(N'Skill bike'),
(N'NEXT'),
(N'Aero'),
(N'Fizard'),
(N'kari');
GO

INSERT INTO Supplier (Name) VALUES
(N'ВелоСтрана'),
(N'ЯндексМаркет'),
(N'Скилс'),
(N'ПерспективаГрупп'),
(N'kari');
GO

INSERT INTO Product (Article, Name, Unit, Price, SupplierId, ManufacturerId, CategoryId, Discount, StockQuantity, Description, Photo) VALUES
(N'А112Т4', N'Велосипед взрослый горный Slash Stream 27.5 колеса (2025) 17" Черный (162-172 см)', N'шт.', 19775, 1, 1, 1, 30, 15, N'Горный велосипед Slash Stream 27.5 (2025) – легкий и надежный компаньон для поездок по пересеченной местности. Мощные шатуны интенсивно передают усилия мышц на вал каретки.', N'images\1.jpg'),
(N'G843H5', N'Велосипед взрослый горный Slash Stream 27.5 колеса (2025) 19" Синий (172-182 см)', N'шт.', 19791, 1, 1, 1, 30, 9, N'В комплектацию включены дисковые механические тормоза RPT DSC-310. Особый упор разработчики рамы данной модели сделали на увеличение прочности мест наибольшей нагрузки.', N'images\2.jpg'),
(N'D325D4', N'Велосипед городской подростковый серый', N'шт.', 9919, 2, 2, 2, 5, 12, N'Городской подростковый велосипед - идеальный выбор для активного образа жизни! Откройте для себя комфорт и свободу передвижения с нашим стильным городским велосипедом.', N'images\3.jpg'),
(N'S432T5', N'Велосипед Skill Bike 3051, городской, 21 скорость, сталь, 29" колеса, черно-красный', N'шт.', 16442, 3, 3, 3, 15, 15, N'SKILL BIKE модель 3051 - горный велосипед на спицах, обеспечивающий уверенную и комфортную езду как по городским улицам, так и по горной местности.', N'images\4.jpg'),
(N'F325D4', N'Велосипед Skillbike 3052, горный, складной, рама 17 дюймов, колеса 26 дюймов, 21 скорость', N'шт.', 17985, 3, 3, 1, 18, 50, N'SKILL BIKE модель 3052 - велосипед складной, предназначен для тех, кто ценит комфорт, стиль и максимальную мобильность. Горный велосипед легко помещается в багажник и идеально подходит для активных поездок в городской суете.', N'images\5.jpg'),
(N'G432G6', N'Велосипед Skill Bike 3053, горный, двухподвесный, рама 17 дюймов, колеса 26 дюймов, 21 скорость', N'шт.', 17621, 3, 3, 1, 20, 0, N'SKILL BIKE модель 3053 - горный велосипед на литых дисках, имеет амортизаторы как на переднем, так и на заднем колесе.', N'images\6.jpg'),
(N'H542F5', N'Велосипед MILANO M300, горный, для взрослых, 26", 7 скоростей', N'шт.', 13509, 4, 4, 1, 4, 5, N'Горный велосипед MILANO M300 с диаметром колес 26 дюйма подойдет для подростков и взрослых, без усилий позволит преодолевать любые непроходимые каменистые поверхности и зоны бездорожья.', N'images\7.jpg'),
(N'C346F5', N'Горный велосипед скоростной, колёса 24", рама - 14", черно-красный', N'шт.', 15212, 4, 5, 4, 5, 4, N'Горный велосипед – это надежный и стильный выбор для любителей активного отдыха. Удобное седло из искусственной кожи и наличие подножки добавляют удобства во время поездок.', N'images\8.jpg'),
(N'F256G6', N'26" Велосипед Fizard, 15" алюминий, дисковые тормоза, 21 скорость, серый', N'шт.', 15126, 4, 6, 4, 25, 3, N'Горный велосипед Fizard — надёжный универсальный маунтинбайк для города и бездорожья.', N'images\9.jpg'),
(N'J532V5', N'Велосипед двухколесный детский 14 дюймов, со светящимися колесами, черный', N'шт.', 6417, 5, 7, 5, 8, 6, N'Велосипед двухколесный детский 14 дюймов от Kari - это надежный и безопасный транспорт для вашего ребенка.', NULL);
GO

INSERT INTO PickupPoint (Address) VALUES
(N'420151, г. Лесной, ул. Вишневая, 32'),
(N'125061, г. Лесной, ул. Подгорная, 8'),
(N'630370, г. Лесной, ул. Шоссейная, 24'),
(N'400562, г. Лесной, ул. Зеленая, 32'),
(N'614510, г. Лесной, ул. Маяковского, 47'),
(N'410542, г. Лесной, ул. Светлая, 46'),
(N'620839, г. Лесной, ул. Цветочная, 8'),
(N'443890, г. Лесной, ул. Коммунистическая, 1'),
(N'603379, г. Лесной, ул. Спортивная, 46'),
(N'603721, г. Лесной, ул. Гоголя, 41'),
(N'410172, г. Лесной, ул. Северная, 13'),
(N'614611, г. Лесной, ул. Молодежная, 50'),
(N'454311, г.Лесной, ул. Новая, 19'),
(N'660007, г.Лесной, ул. Октябрьская, 19'),
(N'603036, г. Лесной, ул. Садовая, 4'),
(N'394060, г.Лесной, ул. Фрунзе, 43'),
(N'410661, г. Лесной, ул. Школьная, 50'),
(N'625590, г. Лесной, ул. Коммунистическая, 20'),
(N'625683, г. Лесной, ул. 8 Марта'),
(N'450983, г.Лесной, ул. Комсомольская, 26'),
(N'394782, г. Лесной, ул. Чехова, 3'),
(N'603002, г. Лесной, ул. Дзержинского, 28'),
(N'450558, г. Лесной, ул. Набережная, 30'),
(N'344288, г. Лесной, ул. Чехова, 1'),
(N'614164, г.Лесной, ул. Степная, 30'),
(N'394242, г. Лесной, ул. Коммунистическая, 43'),
(N'660540, г. Лесной, ул. Солнечная, 25'),
(N'125837, г. Лесной, ул. Шоссейная, 40'),
(N'125703, г. Лесной, ул. Партизанская, 49'),
(N'625283, г. Лесной, ул. Победы, 46'),
(N'614753, г. Лесной, ул. Полевая, 35'),
(N'426030, г. Лесной, ул. Маяковского, 44'),
(N'450375, г. Лесной ул. Клубная, 44'),
(N'625560, г. Лесной, ул. Некрасова, 12'),
(N'630201, г. Лесной, ул. Комсомольская, 17'),
(N'190949, г. Лесной, ул. Мичурина, 26');
GO

INSERT INTO OrderStatus (Name) VALUES
(N'Новый'),
(N'Завершен');
GO

SET IDENTITY_INSERT [Order] ON;
GO

INSERT INTO [Order] (OrderId, OrderDate, DeliveryDate, PickupPointId, UserId, ReceiveCode, OrderStatusId) VALUES
(1, '2023-02-27', '2023-04-20', 1, 10, 901, 1),
(2, '2022-09-28', '2023-04-21', 11, 1, 902, 1),
(3, '2023-03-21', '2023-04-22', 2, 2, 903, 1),
(4, '2023-02-20', '2023-04-23', 11, 3, 904, 2),
(5, '2023-03-17', '2023-04-24', 2, 10, 905, 2),
(6, '2023-03-01', '2023-04-25', 15, 1, 906, 2),
(7, '2023-02-28', '2023-04-26', 3, 2, 907, 2),
(8, '2023-03-31', '2023-04-27', 19, 3, 908, 1),
(9, '2023-04-02', '2023-04-28', 5, 10, 909, 1),
(10, '2023-04-03', '2023-04-29', 19, 10, 910, 1);
GO

SET IDENTITY_INSERT [Order] OFF;
GO

INSERT INTO OrderItem (OrderId, ProductId, Quantity) VALUES
(1, 1, 2),
(1, 2, 2),
(2, 2, 1),
(2, 1, 1),
(3, 3, 10),
(3, 4, 10),
(4, 5, 5),
(4, 3, 4),
(5, 6, 20),
(5, 7, 20),
(6, 1, 2),
(6, 2, 2),
(7, 8, 3),
(7, 9, 3),
(8, 5, 1),
(8, 6, 1),
(9, 10, 5),
(9, 9, 1),
(10, 9, 5),
(10, 10, 5);
GO
