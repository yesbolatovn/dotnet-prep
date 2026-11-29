-- Q15 [Classic] Names of customers who never placed an order.
-- Similar: LeetCode 183 https://leetcode.com/problems/customers-who-never-order/

SELECT c.Name
FROM Customers c
LEFT JOIN Orders o ON o.CustomerId = c.Id
WHERE o.Id IS NULL
ORDER BY c.Name;
