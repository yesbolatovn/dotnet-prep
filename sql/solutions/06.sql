-- Q06 [Basic] Departments whose average salary is above 100000: name and average.

SELECT d.Name, AVG(e.Salary)
FROM Departments d
JOIN Employees e ON e.DepartmentId = d.Id
GROUP BY d.Id, d.Name
HAVING AVG(e.Salary) > 100000;
