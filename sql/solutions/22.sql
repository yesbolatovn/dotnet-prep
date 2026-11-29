-- Q22 [Window] Month, paid revenue and running total of revenue.

WITH m AS (
  SELECT substr(o.OrderDate, 1, 7) AS Month, SUM(i.Quantity * i.UnitPrice) AS Revenue
  FROM Orders o JOIN OrderItems i ON i.OrderId = o.Id
  WHERE o.Status = 'Paid'
  GROUP BY substr(o.OrderDate, 1, 7)
)
SELECT Month, Revenue, SUM(Revenue) OVER (ORDER BY Month)
FROM m ORDER BY Month;
