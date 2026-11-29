-- Q04 [Basic] Names of departments with no employees.

SELECT d.Name
FROM Departments d
WHERE NOT EXISTS (SELECT 1 FROM Employees e WHERE e.DepartmentId = d.Id);
