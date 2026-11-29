-- Q16 [Shop] Each order id with its total (quantity * unit price). Order by id.

SELECT OrderId, SUM(Quantity * UnitPrice)
FROM OrderItems
GROUP BY OrderId
ORDER BY OrderId;
