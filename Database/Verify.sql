-- Run against App_Data/products.db with: sqlite3 App_Data/products.db < Database/Verify.sql
SELECT 'Accounts total' AS CheckName, COUNT(*) AS Result FROM Accounts;
SELECT Role AS CheckName, COUNT(*) AS Result FROM Accounts GROUP BY Role ORDER BY Role;
SELECT 'Products total' AS CheckName, COUNT(*) AS Result FROM Products;
SELECT 'Products with image references' AS CheckName, COUNT(*) AS Result
FROM Products WHERE Image IS NOT NULL AND trim(Image) <> '';
SELECT 'Distinct referenced image files' AS CheckName, COUNT(DISTINCT Image) AS Result
FROM Products WHERE Image IS NOT NULL AND trim(Image) <> '';
SELECT 'Products missing image reference' AS CheckName, COUNT(*) AS Result
FROM Products WHERE Image IS NULL OR trim(Image) = '';
SELECT 'Orders total' AS CheckName, COUNT(*) AS Result FROM Orders;
SELECT Status AS CheckName, COUNT(*) AS Result FROM Orders GROUP BY Status ORDER BY Status;
