-- Q28 [Harder] Products whose price is above the average price of their category. Order by name.

SELECT p.Name FROM Products p
WHERE p.Price > (SELECT AVG(x.Price) FROM Products x WHERE x.Category = p.Category)
ORDER BY p.Name;
