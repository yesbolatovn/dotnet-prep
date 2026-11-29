-- Q03 [Basic] ALL employees with department name, showing 'None' when there is no department. Order by employee name.
-- Similar: LeetCode 175 https://leetcode.com/problems/combine-two-tables/

SELECT e.Name, COALESCE(d.Name, 'None')
FROM Employees e
LEFT JOIN Departments d ON d.Id = e.DepartmentId
ORDER BY e.Name;
