# EF Core and data access

<details><summary><b>1. What are DbContext and DbSet?</b></summary>

`DbContext` is a unit of work and session with the database; `DbSet<T>` represents a table and is the query root. Register as scoped. Not thread-safe.

**Example**

```csharp
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Order> Orders => Set<Order>();
}
builder.Services.AddDbContext<AppDbContext>(o => o.UseSqlServer(connectionString));
```
**Steps:** define the context, register it, inject it where needed.
</details>

<details><summary><b>2. Change tracking?</b></summary>

Loaded entities are tracked with states `Added`, `Modified`, `Deleted`, `Unchanged`, `Detached`. `SaveChanges` generates SQL for the changes, in one transaction. Use `AsNoTracking()` for read-only queries.

**Example**

```csharp
var user = await db.Users.FindAsync(1);   // Unchanged
user!.Name = "Bob";                       // detected as Modified
await db.SaveChangesAsync();              // UPDATE Users SET Name = 'Bob' WHERE Id = 1
```

**Steps:** (1) load and track. (2) Change a property. (3) EF compares with the original and updates only what changed.
</details>

<details><summary><b>3. Eager, explicit, lazy loading?</b></summary>

Eager: `Include(o => o.Items).ThenInclude(i => i.Product)`. Explicit: `context.Entry(o).Collection(x => x.Items).LoadAsync()`. Lazy: loads on property access (needs proxies), easy source of N+1.

**Example**

```csharp
var orders = await db.Orders.Include(o => o.Items).ToListAsync();        // eager
var order = await db.Orders.FirstAsync();
await db.Entry(order).Collection(o => o.Items).LoadAsync();              // explicit
```
**Steps:** eager fetches with the parent; explicit fetches later, when you ask.
</details>

<details><summary><b>4. What is N+1 and how do you fix it?</b></summary>

One query for N parents, then one per parent for children. Fix with `Include` or, better for reads, a projection:

```csharp
var result = await db.Orders
    .Where(o => o.CustomerId == id)
    .Select(o => new OrderDto(o.Id, o.Items.Sum(i => i.Quantity * i.UnitPrice)))
    .ToListAsync();
```

**Problem first:**
```csharp
foreach (var order in await db.Orders.ToListAsync())                    // 1 query
    await db.Entry(order).Collection(o => o.Items).LoadAsync();         // + N queries
```
**Fix steps:** select exactly what you need in one query, as above; the database computes the sum.
</details>

<details><summary><b>5. AsSplitQuery?</b></summary>

Several collection `Include`s in one query multiply rows (cartesian explosion). Split queries load them separately, at the cost of extra round trips and consistency between them.

**Example**

```csharp
var blogs = await db.Blogs.Include(b => b.Posts).Include(b => b.Tags).AsSplitQuery().ToListAsync();
```
**Steps:** 10 posts and 5 tags give 50 rows per blog in one join; split queries return 10 + 5.
</details>

<details><summary><b>6. Migrations?</b></summary>

`dotnet ef migrations add Name`, `dotnet ef database update`. In production generate a reviewed SQL script or a migration bundle rather than migrating at app start.

**Example**

```bash
dotnet ef migrations add AddUserEmail      # 1. generate from the model change
dotnet ef migrations script --idempotent   # 2. review the SQL
dotnet ef database update                  # 3. apply
```

**Steps:** change the model, generate, review, apply.
</details>

<details><summary><b>7. Concurrency control?</b></summary>

Optimistic: a `rowversion`/concurrency token is added to the `WHERE`; if no row matches, `DbUpdateConcurrencyException`. Pessimistic: lock rows while working. Optimistic suits web apps.

**Example**

```csharp
public class Product { public int Id { get; set; } public int Stock { get; set; } [Timestamp] public byte[] Version { get; set; } = []; }
try { await db.SaveChangesAsync(); }
catch (DbUpdateConcurrencyException) { /* reload and retry, or return 409 */ }
```
**Steps:** two users read version 1; the first save makes it 2; the second update finds no row with version 1 and throws.
</details>

<details><summary><b>8. Transactions?</b></summary>

One `SaveChanges` is already atomic. For several: `await using var tx = await db.Database.BeginTransactionAsync(); ... await tx.CommitAsync();`

**Example**

```csharp
await using var tx = await db.Database.BeginTransactionAsync();  // 1
db.Orders.Add(order);  await db.SaveChangesAsync();              // 2 (order.Id is now known)
db.Audit.Add(new Audit(order.Id));  await db.SaveChangesAsync(); // 3
await tx.CommitAsync();                                          // 4; dispose without commit rolls back
```

**Steps:** both saves happen inside one transaction, so a failure in the second also undoes the first.
</details>

<details><summary><b>9. Bulk updates?</b></summary>

`ExecuteUpdateAsync` / `ExecuteDeleteAsync` (EF Core 7+) run one statement without loading entities. They bypass the change tracker.

**Example**

```csharp
await db.Products.Where(p => p.Category == "Old")
    .ExecuteUpdateAsync(s => s.SetProperty(p => p.Price, p => p.Price * 0.9m));
```
**Steps:** one `UPDATE` statement, no rows loaded.
</details>

<details><summary><b>10. Raw SQL safely?</b></summary>

`FromSql($"SELECT * FROM Users WHERE Name = {name}")` parameterizes the interpolation. `FromSqlRaw` with string concatenation is injectable.

**Example**

```csharp
var users = await db.Users.FromSql($"SELECT * FROM Users WHERE Name = {name}").ToListAsync();
```
**Steps:** the interpolated value becomes a `DbParameter`.
</details>

<details><summary><b>11. EF Core vs Dapper?</b></summary>

EF Core: full ORM with tracking, migrations, LINQ. Dapper: thin mapper over your SQL, very predictable. Many projects use EF for writes and Dapper for hot reads.

**Example**

```csharp
var a = await db.Users.AsNoTracking().Where(u => u.Age > 18).ToListAsync();             // EF
var b = await connection.QueryAsync<User>("SELECT * FROM Users WHERE Age > @age", new { age = 18 }); // Dapper
```

**Steps:** EF builds the SQL from LINQ; with Dapper you write it and pass parameters.
</details>

<details><summary><b>12. Performance checklist?</b></summary>

Project only needed columns, `AsNoTracking`, filter and page in the database, avoid N+1, use async methods, index filtered/joined columns, log the generated SQL (`ToQueryString()`), consider compiled queries and `DbContext` pooling.

**Example**

```csharp
var page = await db.Orders.AsNoTracking()
    .Where(o => o.CustomerId == id)          // filter in SQL
    .OrderByDescending(o => o.Date)
    .Skip(20).Take(10)                       // page in SQL
    .Select(o => new { o.Id, o.Date })       // only needed columns
    .ToListAsync();                          // execute once
```

**Steps:** the whole chain becomes one SQL statement, sent at `ToListAsync`.
</details>

<details><summary><b>13. Code first vs database first? Relationships?</b></summary>

Code first: model drives migrations. Database first: scaffold from an existing schema. One-to-many with a foreign key; many-to-many uses a join table (EF Core 5+ can create it implicitly).

**Example**

```csharp
modelBuilder.Entity<Order>()
    .HasOne(o => o.Customer).WithMany(c => c.Orders).HasForeignKey(o => o.CustomerId);
```
**Steps:** each order has one customer, a customer has many orders, `CustomerId` is the foreign key.
</details>

<details><summary><b>14. Global query filters?</b></summary>

`modelBuilder.Entity<Order>().HasQueryFilter(o => !o.IsDeleted);` for soft delete or multi-tenancy. `IgnoreQueryFilters()` bypasses.

**Example**

```csharp
var visible = await db.Orders.ToListAsync();                       // adds WHERE IsDeleted = 0
var all = await db.Orders.IgnoreQueryFilters().ToListAsync();
```

**Steps:** the filter is applied to every query unless you switch it off.
</details>
