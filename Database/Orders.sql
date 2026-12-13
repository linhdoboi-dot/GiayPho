-- Applied automatically when the local SQLite database starts. ProductStore creates and seeds Products first.
CREATE TABLE IF NOT EXISTS Accounts (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Email TEXT NOT NULL COLLATE NOCASE UNIQUE,
    DisplayName TEXT NOT NULL,
    PasswordHash TEXT NOT NULL,
    Role TEXT NOT NULL CHECK (Role IN ('Admin', 'User'))
);

CREATE TABLE IF NOT EXISTS Orders (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    OrderNumber TEXT NOT NULL UNIQUE,
    CustomerName TEXT NOT NULL,
    CustomerEmail TEXT NOT NULL,
    CreatedAt TEXT NOT NULL,
    TotalAmount INTEGER NOT NULL CHECK (TotalAmount >= 0),
    Status TEXT NOT NULL CHECK (Status IN ('New', 'Shipped', 'Paid', 'Cancelled'))
);

CREATE TABLE IF NOT EXISTS OrderItems (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    OrderId INTEGER NOT NULL REFERENCES Orders(Id) ON DELETE CASCADE,
    ProductId INTEGER NULL REFERENCES Products(Id) ON DELETE SET NULL,
    ProductName TEXT NOT NULL,
    Size INTEGER NULL CHECK (Size IS NULL OR Size BETWEEN 30 AND 50),
    UnitPrice INTEGER NOT NULL CHECK (UnitPrice >= 0),
    Quantity INTEGER NOT NULL CHECK (Quantity BETWEEN 1 AND 99)
);

CREATE INDEX IF NOT EXISTS IX_Orders_CreatedAt ON Orders(CreatedAt);
CREATE INDEX IF NOT EXISTS IX_Orders_Status_CreatedAt ON Orders(Status, CreatedAt);
CREATE INDEX IF NOT EXISTS IX_OrderItems_OrderId ON OrderItems(OrderId);

-- Idempotent demonstration data: one sample order for each of the last ten local dates.
-- Revenue is reported for Paid and Shipped orders; New and Cancelled are excluded.
WITH SampleOrders(DayOffset, Status, CustomerName, CustomerEmail, ProductId, Size, Quantity) AS (
    SELECT 0, 'New',       'Nguyễn Minh Anh', 'minhanh@giaypho.local', 1, 39, 1 UNION ALL
    SELECT 1, 'Paid',      'Trần Gia Bảo',    'giabao@giaypho.local',  2, 40, 2 UNION ALL
    SELECT 2, 'Shipped',   'Lê Thu Hà',       'thuha@giaypho.local',   3, 38, 1 UNION ALL
    SELECT 3, 'Cancelled', 'Phạm Quốc Huy',   'quochuy@giaypho.local', 4, 41, 1 UNION ALL
    SELECT 4, 'Paid',      'Võ Khánh Linh',   'khanhlinh@giaypho.local', 5, 37, 2 UNION ALL
    SELECT 5, 'New',       'Nguyễn Minh Anh', 'minhanh@giaypho.local', 6, 40, 1 UNION ALL
    SELECT 6, 'Shipped',   'Trần Gia Bảo',    'giabao@giaypho.local',  7, 42, 1 UNION ALL
    SELECT 7, 'Paid',      'Lê Thu Hà',       'thuha@giaypho.local',   8, 39, 2 UNION ALL
    SELECT 8, 'Cancelled', 'Phạm Quốc Huy',   'quochuy@giaypho.local', 9, 40, 1 UNION ALL
    SELECT 9, 'New',       'Võ Khánh Linh',   'khanhlinh@giaypho.local', 10, 41, 1
)
INSERT INTO Orders (OrderNumber, CustomerName, CustomerEmail, CreatedAt, TotalAmount, Status)
SELECT
    'GP-DEMO-' || strftime('%Y%m%d', date('now', 'localtime', printf('-%d days', sample.DayOffset))) || '-' || sample.DayOffset,
    sample.CustomerName,
    sample.CustomerEmail,
    strftime('%Y-%m-%dT12:00:00', date('now', 'localtime', printf('-%d days', sample.DayOffset))),
    product.Price * sample.Quantity,
    sample.Status
FROM SampleOrders AS sample
JOIN Products AS product ON product.Id = sample.ProductId
WHERE NOT EXISTS (
    SELECT 1 FROM Orders AS existing
    WHERE existing.OrderNumber = 'GP-DEMO-' || strftime('%Y%m%d', date('now', 'localtime', printf('-%d days', sample.DayOffset))) || '-' || sample.DayOffset
);

WITH SampleOrders(DayOffset, ProductId, Size, Quantity) AS (
    SELECT 0, 1, 39, 1 UNION ALL
    SELECT 1, 2, 40, 2 UNION ALL
    SELECT 2, 3, 38, 1 UNION ALL
    SELECT 3, 4, 41, 1 UNION ALL
    SELECT 4, 5, 37, 2 UNION ALL
    SELECT 5, 6, 40, 1 UNION ALL
    SELECT 6, 7, 42, 1 UNION ALL
    SELECT 7, 8, 39, 2 UNION ALL
    SELECT 8, 9, 40, 1 UNION ALL
    SELECT 9, 10, 41, 1
)
INSERT INTO OrderItems (OrderId, ProductId, ProductName, Size, UnitPrice, Quantity)
SELECT
    orderRow.Id,
    product.Id,
    product.Name,
    sample.Size,
    product.Price,
    sample.Quantity
FROM SampleOrders AS sample
JOIN Products AS product ON product.Id = sample.ProductId
JOIN Orders AS orderRow ON orderRow.OrderNumber =
    'GP-DEMO-' || strftime('%Y%m%d', date('now', 'localtime', printf('-%d days', sample.DayOffset))) || '-' || sample.DayOffset
WHERE NOT EXISTS (
    SELECT 1 FROM OrderItems AS existing WHERE existing.OrderId = orderRow.Id
);
