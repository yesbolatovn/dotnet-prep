-- Q05 [Basic] For EVERY department: name and number of employees. Order by count descending, then name.

SELECT d.Name, COUNT(e.Id) AS Cnt
FROM Departments d
LEFT JOIN Employees e ON e.DepartmentId = d.Id
GROUP BY d.Id, d.Name
ORDER BY Cnt DESC, d.Name;
-- COUNT(*) would give 1 for an empty department.
