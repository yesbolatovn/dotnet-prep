-- Q17 [Shop] Total PAID revenue per customer name, highest first. Only customers with paid orders.

SELECT c.Name, SUM(i.Quantity * i.UnitPrice) AS Revenue
FROM Customers c
JOIN Orders o ON o.CustomerId = c.Id AND o.Status = 'Paid'
JOIN OrderItems i ON i.OrderId = o.Id
GROUP BY c.Id, c.Name
ORDER BY Revenue DESC;
