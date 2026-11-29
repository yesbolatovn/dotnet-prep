-- Q14 [Classic] Write a SELECT returning the ids of duplicate-email customers that should be deleted, keeping the lowest id per email.
-- Similar: LeetCode 196 https://leetcode.com/problems/delete-duplicate-emails/

SELECT Id FROM (
  SELECT Id, ROW_NUMBER() OVER (PARTITION BY Email ORDER BY Id) AS rn FROM Customers
) t
WHERE rn > 1;
