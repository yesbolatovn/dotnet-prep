-- Q27 [Harder] Everyone who reports to Bob, directly or indirectly (recursive CTE). Order by name.

WITH RECURSIVE reports AS (          -- SQL Server: omit the word RECURSIVE
  SELECT Id, Name FROM Employees WHERE ManagerId = (SELECT Id FROM Employees WHERE Name = 'Bob')
  UNION ALL
  SELECT e.Id, e.Name FROM Employees e JOIN reports r ON e.ManagerId = r.Id
)
SELECT Name FROM reports ORDER BY Name;
