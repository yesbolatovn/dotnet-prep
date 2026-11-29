-- Q07 [Basic] Each employee name with their manager's name ('-' if none). Order by employee name.

SELECT e.Name, COALESCE(m.Name, '-')
FROM Employees e
LEFT JOIN Employees m ON m.Id = e.ManagerId
ORDER BY e.Name;
