-- Q26 [Harder] One row per department name with headcount hired before 2022 and from 2022 on (conditional aggregation). Only departments with employees. Order by name.

SELECT d.Name,
       SUM(CASE WHEN e.HireDate <  '2022-01-01' THEN 1 ELSE 0 END) AS Before2022,
       SUM(CASE WHEN e.HireDate >= '2022-01-01' THEN 1 ELSE 0 END) AS From2022
FROM Departments d JOIN Employees e ON e.DepartmentId = d.Id
GROUP BY d.Id, d.Name
ORDER BY d.Name;
