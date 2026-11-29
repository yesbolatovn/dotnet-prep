-- Q18 [Shop] EVERY customer with the number of paid orders (0 included). Order by name.

SELECT c.Name, COUNT(o.Id)
FROM Customers c
LEFT JOIN Orders o ON o.CustomerId = c.Id AND o.Status = 'Paid'
GROUP BY c.Id, c.Name
ORDER BY c.Name;
-- Putting o.Status = 'Paid' in WHERE would drop customers with zero orders.
