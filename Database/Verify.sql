-- Run in SQL Server Management Studio or Azure Data Studio after initialization.
SELECT N'Accounts total' AS CheckName, COUNT_BIG(*) AS Result FROM dbo.Accounts;
SELECT Role AS CheckName, COUNT_BIG(*) AS Result FROM dbo.Accounts GROUP BY Role ORDER BY Role;
SELECT N'Products total' AS CheckName, COUNT_BIG(*) AS Result FROM dbo.Products;
SELECT N'Products with image references' AS CheckName, COUNT_BIG(*) AS Result
FROM dbo.Products WHERE Image IS NOT NULL AND LTRIM(RTRIM(Image)) <> N'';
SELECT N'Distinct referenced image files' AS CheckName, COUNT_BIG(DISTINCT Image) AS Result
FROM dbo.Products WHERE Image IS NOT NULL AND LTRIM(RTRIM(Image)) <> N'';
SELECT N'Products missing image reference' AS CheckName, COUNT_BIG(*) AS Result
FROM dbo.Products WHERE Image IS NULL OR LTRIM(RTRIM(Image)) = N'';
SELECT N'Orders total' AS CheckName, COUNT_BIG(*) AS Result FROM dbo.Orders;
SELECT Status AS CheckName, COUNT_BIG(*) AS Result FROM dbo.Orders GROUP BY Status ORDER BY Status;
