-- Q13 [Classic] Email addresses used by more than one customer, with the count.
-- Similar: LeetCode 182 https://leetcode.com/problems/duplicate-emails/

SELECT Email, COUNT(*) FROM Customers GROUP BY Email HAVING COUNT(*) > 1;
