-- Q24 [Window] Latest order (of any status) per customer that has orders: customer name, order id, date. Order by name.

SELECT Name, Id, OrderDate FROM (
  SELECT c.Name, o.Id, o.OrderDate,
         ROW_NUMBER() OVER (PARTITION BY c.Id ORDER BY o.OrderDate DESC, o.Id DESC) AS rn
  FROM Customers c JOIN Orders o ON o.CustomerId = c.Id
) t
WHERE rn = 1
ORDER BY Name;
