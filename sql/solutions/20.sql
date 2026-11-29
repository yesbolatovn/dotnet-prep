-- Q20 [Shop] Top 3 products by quantity sold in paid orders: name, quantity. Ties broken by name.

SELECT p.Name, SUM(i.Quantity) AS Qty
FROM OrderItems i
JOIN Orders o ON o.Id = i.OrderId AND o.Status = 'Paid'
JOIN Products p ON p.Id = i.ProductId
GROUP BY p.Id, p.Name
ORDER BY Qty DESC, p.Name
LIMIT 3;        -- SQL Server: SELECT TOP (3)
