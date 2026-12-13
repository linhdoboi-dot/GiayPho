-- SQL Server schema equivalent to GiayPhoDbContext. The application creates this schema with EF Core EnsureCreated.
CREATE TABLE dbo.Products
(
    Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Products PRIMARY KEY,
    Name nvarchar(200) NOT NULL,
    Category nvarchar(80) NOT NULL,
    Description nvarchar(max) NOT NULL,
    OldPrice int NOT NULL,
    Price int NOT NULL,
    Image nvarchar(260) NOT NULL,
    Brand nvarchar(100) NOT NULL,
    Gender nvarchar(30) NOT NULL,
    CONSTRAINT CK_Products_OldPrice CHECK (OldPrice > 0),
    CONSTRAINT CK_Products_Price CHECK (Price > 0 AND Price <= OldPrice)
);

CREATE TABLE dbo.ProductSizes
(
    ProductId int NOT NULL,
    Size int NOT NULL,
    CONSTRAINT PK_ProductSizes PRIMARY KEY (ProductId, Size),
    CONSTRAINT CK_ProductSizes_Size CHECK (Size BETWEEN 30 AND 50),
    CONSTRAINT FK_ProductSizes_Products_ProductId FOREIGN KEY (ProductId)
        REFERENCES dbo.Products(Id) ON DELETE CASCADE
);

CREATE TABLE dbo.Accounts
(
    Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Accounts PRIMARY KEY,
    Email nvarchar(254) COLLATE Latin1_General_100_CI_AS NOT NULL,
    DisplayName nvarchar(80) NOT NULL,
    PasswordHash nvarchar(512) NOT NULL,
    Role nvarchar(10) NOT NULL,
    CONSTRAINT CK_Accounts_Role CHECK (Role IN (N'Admin', N'User'))
);
CREATE UNIQUE INDEX UX_Accounts_Email ON dbo.Accounts(Email);

CREATE TABLE dbo.Orders
(
    Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Orders PRIMARY KEY,
    OrderNumber nvarchar(40) NOT NULL,
    CustomerName nvarchar(80) NOT NULL,
    CustomerEmail nvarchar(254) NOT NULL,
    CreatedAt datetime2 NOT NULL,
    TotalAmount bigint NOT NULL,
    Status nvarchar(20) NOT NULL,
    CONSTRAINT CK_Orders_TotalAmount CHECK (TotalAmount >= 0),
    CONSTRAINT CK_Orders_Status CHECK (Status IN (N'New', N'Shipped', N'Paid', N'Cancelled'))
);
CREATE UNIQUE INDEX UX_Orders_OrderNumber ON dbo.Orders(OrderNumber);
CREATE INDEX IX_Orders_CreatedAt ON dbo.Orders(CreatedAt);
CREATE INDEX IX_Orders_Status_CreatedAt ON dbo.Orders(Status, CreatedAt);

CREATE TABLE dbo.OrderItems
(
    Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_OrderItems PRIMARY KEY,
    OrderId int NOT NULL,
    ProductId int NULL,
    ProductName nvarchar(200) NOT NULL,
    Size int NULL,
    UnitPrice int NOT NULL,
    Quantity int NOT NULL,
    CONSTRAINT CK_OrderItems_Size CHECK (Size IS NULL OR Size BETWEEN 30 AND 50),
    CONSTRAINT CK_OrderItems_UnitPrice CHECK (UnitPrice >= 0),
    CONSTRAINT CK_OrderItems_Quantity CHECK (Quantity BETWEEN 1 AND 99),
    CONSTRAINT FK_OrderItems_Orders_OrderId FOREIGN KEY (OrderId)
        REFERENCES dbo.Orders(Id) ON DELETE CASCADE,
    CONSTRAINT FK_OrderItems_Products_ProductId FOREIGN KEY (ProductId)
        REFERENCES dbo.Products(Id) ON DELETE SET NULL
);
CREATE INDEX IX_OrderItems_OrderId ON dbo.OrderItems(OrderId);
