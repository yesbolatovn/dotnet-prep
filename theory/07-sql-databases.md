# SQL and database theory (examples are SQL Server style)

## Querying

<details><summary><b>1. Join types?</b></summary>

`INNER`: matches only. `LEFT`/`RIGHT`: all of one side, NULLs where unmatched. `FULL`: all of both. `CROSS`: every combination. Self join: a table with itself (employee/manager).

**Example**

```sql
SELECT e.Name, d.Name FROM Employees e INNER JOIN Departments d ON d.Id = e.DepartmentId;
SELECT e.Name, d.Name FROM Employees e LEFT JOIN Departments d ON d.Id = e.DepartmentId;
```
**Steps:** the first drops an employee without a department; the second keeps them with NULL.
</details>

<details><summary><b>2. WHERE vs HAVING?</b></summary>

`WHERE` filters rows before grouping; `HAVING` filters groups after, and can use aggregates.

**Example**

```sql
SELECT DepartmentId, COUNT(*) FROM Employees
WHERE Salary > 50000          -- 1. filter rows
GROUP BY DepartmentId         -- 2. group
HAVING COUNT(*) >= 3;         -- 3. filter groups
```

**Steps:** rows are filtered, then grouped, then small groups are removed.
</details>

<details><summary><b>3. Logical order of execution?</b></summary>

`FROM`/`JOIN`, `WHERE`, `GROUP BY`, `HAVING`, `SELECT` (window functions here), `DISTINCT`, `ORDER BY`, `OFFSET/LIMIT`. That is why a `SELECT` alias cannot be used in `WHERE`.

**Example**

```sql
SELECT Salary * 12 AS Yearly FROM Employees
WHERE Salary * 12 > 1000000   -- "WHERE Yearly > ..." fails: alias does not exist yet
ORDER BY Yearly;              -- works: ORDER BY runs after SELECT
```

**Steps:** `WHERE` runs before `SELECT`, `ORDER BY` after it.
</details>

<details><summary><b>4. NULL behaviour?</b></summary>

`NULL = NULL` is unknown; use `IS NULL`. `COUNT(*)` counts rows, `COUNT(col)` skips NULLs; `AVG`/`SUM` ignore NULLs. **`NOT IN` with a NULL in the subquery returns no rows**; prefer `NOT EXISTS`.

**Example**

```sql
SELECT Name FROM Departments
WHERE Id NOT IN (SELECT DepartmentId FROM Employees);      -- empty if any DepartmentId is NULL

SELECT Name FROM Departments d
WHERE NOT EXISTS (SELECT 1 FROM Employees e WHERE e.DepartmentId = d.Id);  -- correct
```
**Steps:** `x NOT IN (1, NULL)` means `x <> 1 AND x <> NULL`; the second part is unknown, so no row passes.
</details>

<details><summary><b>5. Filter in ON vs WHERE with a LEFT JOIN?</b></summary>

A condition on the right table in `WHERE` removes the NULL rows, turning it into an inner join. Put it in `ON`.

**Example**

```sql
SELECT c.Name, o.Id FROM Customers c
LEFT JOIN Orders o ON o.CustomerId = c.Id AND o.Status = 'Paid';   -- all customers
```
**Steps:** match only paid orders, then keep customers with no match. Moving the condition to `WHERE` removes them.
</details>

<details><summary><b>6. UNION vs UNION ALL?</b></summary>

`UNION` removes duplicates (extra work); `UNION ALL` keeps them.

**Example**

```sql
SELECT 1 UNION SELECT 1;       -- one row
SELECT 1 UNION ALL SELECT 1;   -- two rows
```

**Steps:** `UNION` compares rows and removes repeats; `UNION ALL` just appends.
</details>

<details><summary><b>7. ROW_NUMBER vs RANK vs DENSE_RANK?</b></summary>

For salaries 200, 150, 150, 100: ROW_NUMBER 1,2,3,4; RANK 1,2,2,4; DENSE_RANK 1,2,2,3.

**Example**

```sql
SELECT Name, Salary,
       ROW_NUMBER() OVER (ORDER BY Salary DESC) AS rn,
       RANK()       OVER (ORDER BY Salary DESC) AS rnk,
       DENSE_RANK() OVER (ORDER BY Salary DESC) AS dr
FROM Employees;
```
**Steps:** add `PARTITION BY DepartmentId` to restart the numbering per department.
</details>

<details><summary><b>8. CTE vs subquery vs temp table vs view?</b></summary>

CTE: named subquery for one statement, can be recursive, not necessarily materialized. Temp table: real storage with statistics and indexes, good for reused intermediate results. Table variable: limited statistics. View: stored query; an indexed view stores data.

**Example**

```sql
WITH HighPaid AS (SELECT * FROM Employees WHERE Salary > 100000)  -- 1. name a result
SELECT DepartmentId, COUNT(*) FROM HighPaid GROUP BY DepartmentId; -- 2. use it

SELECT * INTO #HighPaid FROM Employees WHERE Salary > 100000;      -- temp table
```

**Steps:** a CTE lives for one statement; a temp table lasts for the session and can be reused.
</details>

<details><summary><b>9. DELETE vs TRUNCATE vs DROP?</b></summary>

`DELETE`: chosen rows, logged per row, fires triggers. `TRUNCATE`: all rows, minimal logging, resets identity. `DROP`: removes the table.

**Example**

```sql
DELETE FROM Logs WHERE CreatedAt < '2026-01-01';  -- some rows
TRUNCATE TABLE Logs;                              -- all rows
DROP TABLE Logs;                                  -- table gone
```

**Steps:** go from the narrowest effect to the widest, and add `WHERE` only to `DELETE`.
</details>

<details><summary><b>10. Stored procedure vs function vs trigger?</b></summary>

Procedure: may modify data, use transactions, called with `EXEC`. Function: returns a value or table, usable in queries, no side effects. Trigger: runs automatically on data changes; powerful but hidden.

**Example**

```sql
CREATE PROCEDURE GetOrders @CustomerId INT AS
BEGIN
    SELECT * FROM Orders WHERE CustomerId = @CustomerId;
END
GO
EXEC GetOrders @CustomerId = 1;
```
**Steps:** create once with parameters, call with `EXEC`.
</details>

## Design

<details><summary><b>11. Primary key, unique, foreign key?</b></summary>

Primary key: unique, not null, one per table. Unique constraint: several allowed (SQL Server permits one NULL). Foreign key: referential integrity; not automatically indexed in SQL Server.

**Example**

```sql
CREATE TABLE Orders (
    Id INT IDENTITY PRIMARY KEY,
    Number VARCHAR(20) NOT NULL UNIQUE,
    CustomerId INT NOT NULL REFERENCES Customers(Id)
);
CREATE INDEX IX_Orders_CustomerId ON Orders(CustomerId);
```
**Steps:** identity key, unique business number, foreign key, then index it for joins.
</details>

<details><summary><b>12. Normalization?</b></summary>

- **1NF:** atomic values, no repeating groups.
- **2NF:** no column depends on only part of a composite key.
- **3NF:** no column depends on another non-key column.

Denormalize deliberately for read speed. Many-to-many needs a junction table.

**Example**

```text
Bad:    Orders(Id, CustomerName, CustomerEmail, Products = "pen,book")
Better: Customers(Id, Name, Email)
        Orders(Id, CustomerId)
        OrderItems(OrderId, ProductId, Quantity)
```
**Steps:** (1) one value per cell. (2) Move repeated customer data to its own table. (3) Link by id.
</details>

## Indexes and performance

<details><summary><b>13. Clustered vs non-clustered index?</b></summary>

Clustered: the table's rows are stored in key order (one per table). Non-clustered: separate B-tree pointing to rows (many). Indexes speed reads and slow writes.

**Example**

```sql
CREATE CLUSTERED INDEX IX_Logs_Date ON Logs(CreatedAt);        -- table without a clustered PK
CREATE NONCLUSTERED INDEX IX_Users_Email ON Users(Email);
```
**Steps of a lookup:** search the Email tree, get the clustered key, then fetch the row.
</details>

<details><summary><b>14. Composite and covering indexes?</b></summary>

`(LastName, FirstName)` helps searches on `LastName` or both, not `FirstName` alone (leftmost prefix). A covering index contains all needed columns (`INCLUDE`), avoiding key lookups.

**Example**

```sql
CREATE INDEX IX_Emp ON Employees(LastName, FirstName) INCLUDE (Salary);
SELECT FirstName, Salary FROM Employees WHERE LastName = 'Kim';   -- answered from the index
```

**Steps:** (1) seek to `LastName`. (2) Read `FirstName` from the key and `Salary` from the included column. (3) The table is not touched.
</details>

<details><summary><b>15. Why might an index not be used?</b></summary>

Function on the column (`WHERE YEAR(OrderDate)=2026`; write a range instead), leading wildcard `LIKE '%abc'`, type conversion, low selectivity, stale statistics.

**Example**

```sql
WHERE YEAR(OrderDate) = 2026                                     -- scan
WHERE OrderDate >= '2026-01-01' AND OrderDate < '2027-01-01'     -- seek
```
**Steps:** keep the column bare and move the calculation to the constants.
</details>

<details><summary><b>16. How do you optimize a slow query?</b></summary>

Look at the actual execution plan (scans, key lookups, bad estimates), `SET STATISTICS IO ON`, add or adjust indexes, select only needed columns, avoid `SELECT *`, check parameter sniffing and locking.

**Example:** a query reads 2 million rows to return 10. (1) The plan shows a table scan. (2) It filters on `CustomerId` and sorts by `OrderDate`. (3) Add an index on `(CustomerId, OrderDate)`. (4) The plan shows a seek; compare logical reads.

**Steps:** read the plan, find the costly operator, index for it, compare before and after.
</details>

## Transactions

<details><summary><b>17. ACID?</b></summary>

Atomicity (all or nothing), Consistency (rules hold), Isolation (concurrent transactions do not corrupt each other), Durability (committed stays).

**Example**

```sql
BEGIN TRANSACTION;
INSERT INTO Orders (CustomerId) VALUES (1);
UPDATE Products SET Stock = Stock - 1 WHERE Id = 5;
COMMIT;    -- both saved; ROLLBACK would undo both
```

**Steps:** (1) begin. (2) Make both changes. (3) Commit to keep them together.
</details>

<details><summary><b>18. Isolation levels and anomalies?</b></summary>

| Level | Dirty read | Non-repeatable read | Phantom |
|---|---|---|---|
| Read Uncommitted | yes | yes | yes |
| Read Committed (SQL Server default) | no | yes | yes |
| Repeatable Read | no | no | yes |
| Serializable | no | no | no |

Snapshot isolation uses row versions so readers do not block writers.

**Example**

```sql
SET TRANSACTION ISOLATION LEVEL REPEATABLE READ;
BEGIN TRANSACTION;
SELECT Balance FROM Accounts WHERE Id = 1;   -- others cannot change this row until COMMIT
COMMIT;
```
**Dirty read example:** T1 updates without committing, T2 reads the new value, T1 rolls back.

**Steps:** choose the level, read, and the lock protects that row until the transaction ends.
</details>

<details><summary><b>19. Deadlocks in the database?</b></summary>

Two transactions wait on each other; the server kills one (error 1205). Access tables in the same order, keep transactions short, index well, retry.

**Example**

```text
T1: updates Accounts row 1, then wants row 2
T2: updates Accounts row 2, then wants row 1
```
**Fix steps:** always update the lower id first, keep transactions short, retry on error 1205.
</details>

<details><summary><b>20. Transfer money safely</b></summary>

```sql
BEGIN TRY
    BEGIN TRANSACTION;
    UPDATE Accounts SET Balance = Balance - @amount WHERE Id = @from AND Balance >= @amount;
    IF @@ROWCOUNT = 0 THROW 50001, 'Insufficient funds', 1;
    UPDATE Accounts SET Balance = Balance + @amount WHERE Id = @to;
    IF @@ROWCOUNT = 0 THROW 50002, 'Unknown account', 1;
    COMMIT;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    THROW;
END CATCH
```

**Steps:** (1) start a transaction. (2) Subtract only if the balance is enough, checking the row count. (3) Add to the target. (4) Commit; any error rolls both back.
</details>

<details><summary><b>21. SQL vs NoSQL?</b></summary>

Relational: schema, joins, strong transactions. NoSQL (document, key-value, column, graph): flexible schema, horizontal scaling, modelled around access patterns. CAP: during a network partition choose consistency or availability.

**Example**

```json
{ "id": 1, "customer": "Ann", "items": [ { "product": "pen", "qty": 2 } ] }
```
**Steps:** a document store keeps the order and items together for one read; a relational database splits them into tables and joins.
</details>

<details><summary><b>22. Partitioning, sharding, replication?</b></summary>

Partitioning splits a table within a server; sharding splits data across servers; replication copies data for availability and read scaling (with possible lag).

**Example**

```text
Partitioning: Orders_2025 and Orders_2026 inside one server
Sharding:     customers 1-1M on server A, the rest on server B
Replication:  writes go to the primary, reports read from a replica
```

**Steps:** first split within one server, then copy for reads, and shard only when one server cannot hold the writes.
</details>
