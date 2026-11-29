-- Q01 [Basic] Names and salaries of employees earning more than 100000, highest first, then by name.

SELECT Name, Salary FROM Employees WHERE Salary > 100000 ORDER BY Salary DESC, Name;
