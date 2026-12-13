-- SQL Server demo data. Executed idempotently after EF Core creates the schema.
IF NOT EXISTS (SELECT 1 FROM dbo.Products)
BEGIN
    SET IDENTITY_INSERT dbo.Products ON;
    INSERT INTO dbo.Products (Id, Name, Category, Description, OldPrice, Price, Image, Brand, Gender)
    VALUES
        (1, N'Metro Sand', N'Lifestyle', N'Giày tông cát, dễ phối cùng quần jeans.', 990000, 890000, N'street.jpg', N'Nike', N'Chưa cập nhật'),
        (2, N'Pace Cloud', N'Chạy bộ', N'Giày chạy bộ tông sáng cho các buổi chạy hằng ngày.', 1340000, 1190000, N'run.jpg', N'Puma', N'Chưa cập nhật'),
        (3, N'Court Chalk', N'Lifestyle', N'Sneaker trắng với kiểu dáng cổ thấp.', 1190000, 990000, N'classic.jpg', N'Nike', N'Chưa cập nhật'),
        (4, N'Campus Color', N'Lifestyle', N'Giày phối nhiều màu cho trang phục thường ngày.', 890000, 790000, N'court.jpg', N'Khác', N'Chưa cập nhật'),
        (5, N'City High', N'Lifestyle', N'Giày cổ cao cho phong cách đường phố.', 1240000, 1090000, N'daily.jpg', N'Nike', N'Chưa cập nhật'),
        (6, N'Red Sprint', N'Chạy bộ', N'Giày chạy bộ màu đỏ nổi bật.', 1490000, 1290000, N'hero.jpg', N'Nike', N'Chưa cập nhật'),
        (7, N'Sunset Street', N'Lifestyle', N'Sneaker phối cam và vàng.', 1350000, 1250000, N's07.jpg', N'Nike', N'Chưa cập nhật'),
        (8, N'Trail Olive', N'Chạy bộ', N'Giày chạy bộ màu xanh ô liu.', 1540000, 1390000, N's08.jpg', N'New Balance', N'Chưa cập nhật'),
        (9, N'Mono Black', N'Lifestyle', N'Sneaker đen với điểm nhấn trắng.', 1250000, 1050000, N's09.jpg', N'Nike', N'Chưa cập nhật'),
        (10, N'Skate Burgundy', N'Lifestyle', N'Giày cổ thấp màu đỏ rượu.', 950000, 850000, N's10.jpg', N'Vans', N'Chưa cập nhật'),
        (11, N'Wave Blue', N'Lifestyle', N'Sneaker phối xanh và hồng.', 1640000, 1490000, N's11.jpg', N'Adidas', N'Chưa cập nhật'),
        (12, N'Derby Walnut', N'Giày tây', N'Giày tây nâu với dây buộc.', 1790000, 1590000, N's12.jpg', N'Khác', N'Chưa cập nhật'),
        (13, N'Cloud Mint', N'Chạy bộ', N'Giày chạy bộ trắng phối màu pastel.', 1250000, 1150000, N's13.jpg', N'New Balance', N'Chưa cập nhật'),
        (14, N'Shadow Knit', N'Chạy bộ', N'Giày chạy bộ tông xám đen.', 1340000, 1190000, N's14.jpg', N'Adidas', N'Chưa cập nhật'),
        (15, N'Indoor Strike', N'Tập luyện', N'Giày thể thao phối đen, trắng và đỏ.', 1190000, 990000, N's15.jpg', N'Jordan', N'Chưa cập nhật'),
        (16, N'Pastel Ice', N'Lifestyle', N'Sneaker trắng phối màu pastel.', 1450000, 1350000, N's16.jpg', N'Nike', N'Chưa cập nhật'),
        (17, N'Tempo Orange', N'Chạy bộ', N'Giày chạy bộ trắng với điểm nhấn cam.', 1600000, 1450000, N's17.jpg', N'Nike', N'Chưa cập nhật'),
        (18, N'Tempo Sunrise', N'Chạy bộ', N'Giày chạy bộ đế phối cam.', 1690000, 1490000, N's18.jpg', N'Nike', N'Chưa cập nhật'),
        (19, N'Block Orange', N'Lifestyle', N'Sneaker đen cam với các mảng màu tương phản.', 1390000, 1290000, N's19.jpg', N'Nike', N'Chưa cập nhật'),
        (20, N'Suede Cream', N'Lifestyle', N'Giày cổ thấp tông kem.', 1070000, 920000, N's20.jpg', N'Khác', N'Chưa cập nhật'),
        (21, N'Varsity Red', N'Lifestyle', N'Sneaker cổ cao phối đỏ và đen.', 1990000, 1790000, N's21.webp', N'Jordan', N'Chưa cập nhật'),
        (22, N'Track Graphite', N'Tập luyện', N'Giày thể thao tông xám với điểm nhấn đỏ.', 1220000, 1120000, N's22.jpg', N'Jordan', N'Chưa cập nhật'),
        (23, N'Bounce Violet', N'Chạy bộ', N'Giày chạy bộ phối tím và hồng.', 1700000, 1550000, N's23.jpg', N'Nike', N'Chưa cập nhật'),
        (24, N'Oxford Cognac', N'Giày tây', N'Giày tây tông nâu cognac.', 1890000, 1690000, N's24.jpg', N'Khác', N'Chưa cập nhật'),
        (25, N'Canvas Ivory', N'Lifestyle', N'Giày vải cổ cao tông trắng ngà.', 850000, 750000, N's25.jpg', N'Nike', N'Chưa cập nhật'),
        (26, N'Canvas Cherry', N'Lifestyle', N'Giày vải cổ cao màu đỏ.', 970000, 820000, N's26.jpg', N'Converse', N'Chưa cập nhật'),
        (27, N'Retro Off White', N'Lifestyle', N'Sneaker trắng ngà với điểm nhấn đỏ.', 1220000, 1020000, N's27.webp', N'Khác', N'Chưa cập nhật'),
        (28, N'Blush Avenue', N'Lifestyle', N'Sneaker phối kem và hồng nhạt.', 1180000, 1080000, N's28.jpg', N'Puma', N'Chưa cập nhật'),
        (29, N'Retro High Red', N'Lifestyle', N'Giày cổ cao phối đỏ, đen và trắng.', 1800000, 1650000, N's29.jpg', N'Jordan', N'Chưa cập nhật'),
        (30, N'Volt Dash', N'Chạy bộ', N'Giày chạy bộ màu xanh neon.', 1720000, 1520000, N's30.jpg', N'Nike', N'Chưa cập nhật');
    SET IDENTITY_INSERT dbo.Products OFF;

    INSERT INTO dbo.ProductSizes (ProductId, Size)
    SELECT product.Id, sizeValue.Size
    FROM dbo.Products AS product
    CROSS JOIN (VALUES (36), (37), (38), (39), (40), (41), (42), (43), (44)) AS sizeValue(Size);
END;

IF NOT EXISTS (SELECT 1 FROM dbo.Orders)
BEGIN
    ;WITH SampleOrders(DayOffset, Status, CustomerName, CustomerEmail, ProductId, ShoeSize, Quantity) AS
    (
        SELECT * FROM (VALUES
            (0, N'New',       N'Nguyễn Minh Anh', N'minhanh@giaypho.local', 1, 39, 1),
            (1, N'Paid',      N'Trần Gia Bảo',    N'giabao@giaypho.local',  2, 40, 2),
            (2, N'Shipped',   N'Lê Thu Hà',       N'thuha@giaypho.local',   3, 38, 1),
            (3, N'Cancelled', N'Phạm Quốc Huy',   N'quochuy@giaypho.local', 4, 41, 1),
            (4, N'Paid',      N'Võ Khánh Linh',   N'khanhlinh@giaypho.local', 5, 37, 2),
            (5, N'New',       N'Nguyễn Minh Anh', N'minhanh@giaypho.local', 6, 40, 1),
            (6, N'Shipped',   N'Trần Gia Bảo',    N'giabao@giaypho.local',  7, 42, 1),
            (7, N'Paid',      N'Lê Thu Hà',       N'thuha@giaypho.local',   8, 39, 2),
            (8, N'Cancelled', N'Phạm Quốc Huy',   N'quochuy@giaypho.local', 9, 40, 1),
            (9, N'New',       N'Võ Khánh Linh',   N'khanhlinh@giaypho.local', 10, 41, 1)
        ) AS sample(DayOffset, Status, CustomerName, CustomerEmail, ProductId, ShoeSize, Quantity)
    )
    INSERT INTO dbo.Orders (OrderNumber, CustomerName, CustomerEmail, CreatedAt, TotalAmount, Status)
    SELECT
        N'GP-DEMO-' + CONVERT(char(8), DATEADD(day, -sample.DayOffset, CONVERT(date, GETDATE())), 112)
            + N'-' + CONVERT(nvarchar(3), sample.DayOffset),
        sample.CustomerName,
        sample.CustomerEmail,
        DATEADD(hour, 12, CONVERT(datetime2, DATEADD(day, -sample.DayOffset, CONVERT(date, GETDATE())))),
        CONVERT(bigint, product.Price) * sample.Quantity,
        sample.Status
    FROM SampleOrders AS sample
    INNER JOIN dbo.Products AS product ON product.Id = sample.ProductId;

    ;WITH SampleItems(DayOffset, ProductId, ShoeSize, Quantity) AS
    (
        SELECT * FROM (VALUES
            (0, 1, 39, 1), (1, 2, 40, 2), (2, 3, 38, 1), (3, 4, 41, 1), (4, 5, 37, 2),
            (5, 6, 40, 1), (6, 7, 42, 1), (7, 8, 39, 2), (8, 9, 40, 1), (9, 10, 41, 1)
        ) AS sample(DayOffset, ProductId, ShoeSize, Quantity)
    )
    INSERT INTO dbo.OrderItems (OrderId, ProductId, ProductName, Size, UnitPrice, Quantity)
    SELECT orderRow.Id, product.Id, product.Name, sample.ShoeSize, product.Price, sample.Quantity
    FROM SampleItems AS sample
    INNER JOIN dbo.Products AS product ON product.Id = sample.ProductId
    INNER JOIN dbo.Orders AS orderRow ON orderRow.OrderNumber =
        N'GP-DEMO-' + CONVERT(char(8), DATEADD(day, -sample.DayOffset, CONVERT(date, GETDATE())), 112)
            + N'-' + CONVERT(nvarchar(3), sample.DayOffset);
END;
