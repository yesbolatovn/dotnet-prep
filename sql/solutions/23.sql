-- Q23 [Window] Month, paid revenue and difference from the previous month (NULL for the first).

WITH m AS (
  SELECT substr(o.OrderDate, 1, 7) AS Month, SUM(i.Quantity * i.UnitPrice) AS Revenue
  FROM Orders o JOIN OrderItems i ON i.OrderId = o.Id
  WHERE o.Status = 'Paid'
  GROUP BY substr(o.OrderDate, 1, 7)
)
SELECT Month, Revenue, Revenue - LAG(Revenue) OVER (ORDER BY Month)
FROM m ORDER BY Month;
