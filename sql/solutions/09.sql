-- Q09 [Classic] The second highest DISTINCT salary in the company.
-- Similar: LeetCode 176 https://leetcode.com/problems/second-highest-salary/

SELECT MAX(Salary) FROM Employees
WHERE Salary < (SELECT MAX(Salary) FROM Employees);
