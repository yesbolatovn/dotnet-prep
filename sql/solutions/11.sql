-- Q11 [Classic] Highest paid employee(s) of each department: department, employee, salary. Include ties. Order by department, employee.
-- Similar: LeetCode 184 https://leetcode.com/problems/department-highest-salary/

SELECT Dept, Name, Salary FROM (
  SELECT d.Name AS Dept, e.Name, e.Salary,
         RANK() OVER (PARTITION BY d.Id ORDER BY e.Salary DESC) AS rnk
  FROM Employees e JOIN Departments d ON d.Id = e.DepartmentId
) t
WHERE rnk = 1
ORDER BY Dept, Name;
