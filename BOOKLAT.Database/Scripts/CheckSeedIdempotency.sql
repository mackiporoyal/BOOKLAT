SELECT 'Sections' AS TableName, COUNT(*) AS [RowCount] FROM Sections
UNION ALL
SELECT 'Categories', COUNT(*) FROM Categories
UNION ALL
SELECT 'Staffs', COUNT(*) FROM Staffs;

SELECT * FROM Sections;
SELECT * FROM Categories;
SELECT Id, Username, FirstName, LastName, Role, PasswordHash, IsActive FROM Staffs;