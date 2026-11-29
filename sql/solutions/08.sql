-- Q08 [Basic] Employees who earn more than their manager. Order by name.
-- Similar: LeetCode 181 https://leetcode.com/problems/employees-earning-more-than-their-managers/

SELECT e.Name
FROM Employees e
JOIN Employees m ON m.Id = e.ManagerId
WHERE e.Salary > m.Salary
ORDER BY e.Name;
