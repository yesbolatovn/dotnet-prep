-- Q25 [Harder] Customers who bought (paid orders) BOTH a Hardware and a Software product.

SELECT c.Name
FROM Customers c
JOIN Orders o ON o.CustomerId = c.Id AND o.Status = 'Paid'
JOIN OrderItems i ON i.OrderId = o.Id
JOIN Products p ON p.Id = i.ProductId
WHERE p.Category IN ('Hardware', 'Software')
GROUP BY c.Id, c.Name
HAVING COUNT(DISTINCT p.Category) = 2
ORDER BY c.Name;
