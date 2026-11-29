# SQL practice (SQLite, already on your Mac)

1. Write your query under the comment in `answers/NN.sql`.
2. `./check.sh NN` shows pass/fail with the expected and actual rows. `./check.sh` checks all.
3. Reference queries are in `solutions/`.

Column names do not matter; column order and row order do.

## Schema

- **Departments**(Id, Name)
- **Employees**(Id, Name, Salary, HireDate, DepartmentId?, ManagerId?)
- **Customers**(Id, Name, Email, Country)
- **Products**(Id, Name, Category, Price)
- **Orders**(Id, CustomerId, OrderDate, Status: Paid / Pending / Cancelled)
- **OrderItems**(OrderId, ProductId, Quantity, UnitPrice)

To explore: `sqlite3 -header -column /tmp/prep.db < setup.sql` then `sqlite3 -header -column /tmp/prep.db`

## SQLite here vs SQL Server in the interview

| Need | SQLite | SQL Server (T-SQL) |
|---|---|---|
| First N rows | `LIMIT 3` | `SELECT TOP (3)` |
| Paging | `LIMIT 10 OFFSET 20` | `ORDER BY x OFFSET 20 ROWS FETCH NEXT 10 ROWS ONLY` |
| Year-month | `substr(d,1,7)` | `FORMAT(d,'yyyy-MM')` |
| Current time | `datetime('now')` | `SYSUTCDATETIME()` |
| Null fallback | `COALESCE` / `IFNULL` | `COALESCE` / `ISNULL` |
| Concatenate | `a \|\| b` | `CONCAT(a,b)` or `a + b` |
| Recursive CTE | `WITH RECURSIVE` | `WITH` |
| Integer average | `AVG` returns decimal | `AVG(int)` returns an **int** (cast first) |
| Auto id | `INTEGER PRIMARY KEY` | `IDENTITY(1,1)` or a sequence |

## LeetCode equivalents

Similar questions with different tables. Choose the MS SQL Server option there to practise T-SQL.

| Ours | LeetCode |
|---|---|
| Q03 | [175. combine-two-tables](https://leetcode.com/problems/combine-two-tables/) |
| Q08 | [181. employees-earning-more-than-their-managers](https://leetcode.com/problems/employees-earning-more-than-their-managers/) |
| Q09 | [176. second-highest-salary](https://leetcode.com/problems/second-highest-salary/) |
| Q10 | [177. nth-highest-salary](https://leetcode.com/problems/nth-highest-salary/) |
| Q11 | [184. department-highest-salary](https://leetcode.com/problems/department-highest-salary/) |
| Q13 | [182. duplicate-emails](https://leetcode.com/problems/duplicate-emails/) |
| Q14 | [196. delete-duplicate-emails](https://leetcode.com/problems/delete-duplicate-emails/) |
| Q15 | [183. customers-who-never-order](https://leetcode.com/problems/customers-who-never-order/) |

Extra practice: [178. rank-scores](https://leetcode.com/problems/rank-scores/), [185. department-top-three-salaries](https://leetcode.com/problems/department-top-three-salaries/).
