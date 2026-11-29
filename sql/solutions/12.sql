-- Q12 [Classic] Employees earning above the average of their own department. Order by name.

SELECT Name FROM (
  SELECT Name, Salary, AVG(Salary) OVER (PARTITION BY DepartmentId) AS avg_salary
  FROM Employees WHERE DepartmentId IS NOT NULL
) t
WHERE Salary > avg_salary
ORDER BY Name;
