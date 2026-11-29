-- Q02 [Basic] Name of each employee and department name. Only employees that have a department. Order by employee name.

SELECT e.Name, d.Name
FROM Employees e
JOIN Departments d ON d.Id = e.DepartmentId
ORDER BY e.Name;
