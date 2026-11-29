-- Q19 [Shop] Products never ordered in a paid order. Order by name.

SELECT p.Name FROM Products p
WHERE NOT EXISTS (
  SELECT 1 FROM OrderItems i JOIN Orders o ON o.Id = i.OrderId
  WHERE i.ProductId = p.Id AND o.Status = 'Paid')
ORDER BY p.Name;
