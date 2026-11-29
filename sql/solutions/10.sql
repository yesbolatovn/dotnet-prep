-- Q10 [Classic] The 3rd highest distinct salary.
-- Similar: LeetCode 177 https://leetcode.com/problems/nth-highest-salary/

SELECT Salary FROM (
  SELECT Salary, DENSE_RANK() OVER (ORDER BY Salary DESC) AS rnk FROM Employees
) t
WHERE rnk = 3
LIMIT 1;        -- SQL Server: SELECT TOP 1 ...
