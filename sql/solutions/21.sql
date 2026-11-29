-- Q21 [Shop] Paid revenue per month ('YYYY-MM'), in month order.

SELECT substr(o.OrderDate, 1, 7) AS Month, SUM(i.Quantity * i.UnitPrice)
FROM Orders o JOIN OrderItems i ON i.OrderId = o.Id
WHERE o.Status = 'Paid'
GROUP BY Month
ORDER BY Month;
-- SQL Server: FORMAT(o.OrderDate,'yyyy-MM') or YEAR()/MONTH()
