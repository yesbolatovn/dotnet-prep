# Collections and LINQ

## Collections

| Type | Access / search | Add | Use for |
|---|---|---|---|
| `T[]` | index O(1), search O(n) | fixed size | known length |
| `List<T>` | index O(1), search O(n) | O(1) amortized; insert in middle O(n) | default list |
| `LinkedList<T>` | O(n) | O(1) at a known node | LRU cache |
| `Dictionary<K,V>` | key O(1) average | O(1) average | lookup |
| `SortedDictionary<K,V>` | O(log n) | O(log n) | ordered keys |
| `HashSet<T>` | O(1) average | O(1) average | uniqueness, membership |
| `SortedSet<T>` | O(log n) | O(log n) | ordered unique, min/max |
| `Stack<T>` / `Queue<T>` | top/front O(1) | O(1) | LIFO / FIFO |
| `PriorityQueue<TE,TP>` | min O(1) | O(log n) | top-k, Dijkstra |

<details><summary><b>1. How does a Dictionary work?</b></summary>

The key's `GetHashCode` picks a bucket; `Equals` finds the exact key among collisions. It resizes as it fills. Average O(1), worst case O(n) with bad hashes. Do not mutate a key's hashed fields after inserting it.

**Example**

```csharp
var ages = new Dictionary<string, int> { ["Ann"] = 30 };
if (ages.TryGetValue("Ann", out var age)) Console.WriteLine(age);   // 30
```
**Steps:** hash "Ann", go to its bucket, compare keys with `Equals`, return the value.
</details>

<details><summary><b>2. Array vs List?</b></summary>

`List<T>` wraps an array and, when full, allocates a bigger one (doubling) and copies. Set `Capacity` if you know the size.

**Example**

```csharp
var list = new List<int>(capacity: 2);
list.Add(1); list.Add(2);
list.Add(3);   // full: new array of 4, copy, then add
```

**Steps:** two items fit; the third forces a bigger array and a copy.
</details>

<details><summary><b>3. IEnumerable vs ICollection vs IList vs IReadOnlyList?</b></summary>

`IEnumerable`: iterate only. `ICollection`: plus `Count`, `Add`, `Remove`. `IList`: plus index. `IReadOnlyList`: count and index, no mutation through that interface. Accept the weakest type you need; return something that does not let callers break your state.

**Example**

```csharp
class Team
{
    private readonly List<string> _members = new();
    public IReadOnlyList<string> Members => _members;      // read only for callers
    public void Add(string name) => _members.Add(name);    // changes go through here
}
```

**Steps:** keep the real list private, expose a read-only view, change it only through your own methods.
</details>

## LINQ

<details><summary><b>4. Deferred vs immediate execution?</b></summary>

`Where`, `Select`, `OrderBy`, `GroupBy` build a query; it runs when enumerated, and runs **again** each time. `ToList`, `ToArray`, `Count`, `Sum`, `First`, `Any` execute immediately.

**Example**

```csharp
var numbers = new List<int> { 1, 2, 3 };
var big = numbers.Where(n => n > 1);    // 1. nothing runs
numbers.Add(4);                         // 2. source changes
Console.WriteLine(big.Count());         // 3. runs now: 3
```

**Steps:** building the query stores the rule only; enumeration applies it to the current list.
</details>

<details><summary><b>5. IEnumerable vs IQueryable? (very common)</b></summary>

`IEnumerable` runs delegates in memory. `IQueryable` builds an **expression tree** that the provider translates (to SQL), so filtering happens in the database. Calling `AsEnumerable()`/`ToList()` too early loads the whole table and filters in the app.

**Example**

```csharp
var slow = db.Users.AsEnumerable().Where(u => u.Age > 18);  // loads ALL rows, filters in memory
var fast = db.Users.Where(u => u.Age > 18);                 // SQL gets WHERE Age > 18
```
**Steps:** check the generated SQL with `fast.ToQueryString()`.
</details>

<details><summary><b>6. First, FirstOrDefault, Single, SingleOrDefault?</b></summary>

`First`: throws if none. `FirstOrDefault`: default if none. `Single`: throws unless exactly one. `SingleOrDefault`: default if none, throws if more than one. `Find` (EF) checks tracked entities first, then queries by key.

**Example**

```csharp
var n = new[] { 1, 2, 2 };
n.First(x => x == 2);              // 2
n.FirstOrDefault(x => x == 9);     // 0
n.Single(x => x == 1);             // 1
// n.Single(x => x == 2);          // throws: two matches
```

**Steps:** pick by what you expect: at least one, maybe none, or exactly one.
</details>

<details><summary><b>7. Any() vs Count() &gt; 0?</b></summary>

`Any` stops at the first item (`EXISTS` in SQL); `Count` may walk everything.

**Example**

```csharp
if (orders.Any(o => o.IsPaid)) { }        // stops at the first paid order
if (orders.Count(o => o.IsPaid) > 0) { }  // checks every order
```

**Steps:** `Any` returns as soon as one item matches; `Count` must finish before comparing.
</details>

<details><summary><b>8. Select vs SelectMany?</b></summary>

`Select` maps one to one. `SelectMany` flattens: all items of all orders.

**Example**

```csharp
var orders = new[] { new[] { "pen", "book" }, new[] { "mug" } };
orders.Select(o => o.Length);   // 2, 1
orders.SelectMany(o => o);      // pen, book, mug
```

**Steps:** `Select` returns one result per order; `SelectMany` opens each order and returns its items.
</details>

## Write these from memory

Given `record Emp(string Name, string Dept, int Salary);` and `List<Emp> emps`:

<details><summary><b>Average salary per department, highest first</b></summary>

```csharp
emps.GroupBy(e => e.Dept)
    .Select(g => new { Dept = g.Key, Avg = g.Average(e => e.Salary) })
    .OrderByDescending(x => x.Avg);
```

**Steps:** (1) `GroupBy` makes one group per department. (2) `Select` computes each average. (3) Sort descending.
</details>

<details><summary><b>Second highest distinct salary</b></summary>

```csharp
emps.Select(e => e.Salary).Distinct().OrderDescending().Skip(1).FirstOrDefault();
```

**Steps:** take salaries, remove repeats, sort high to low, skip the first, take the next (0 if none).
</details>

<details><summary><b>Top earner in each department</b></summary>

```csharp
emps.GroupBy(e => e.Dept).Select(g => g.MaxBy(e => e.Salary));
```

**Steps:** group by department, then `MaxBy` returns the whole employee with the highest salary.
</details>

<details><summary><b>Word frequency, top 3</b></summary>

```csharp
text.Split(' ', StringSplitOptions.RemoveEmptyEntries)
    .GroupBy(w => w.ToLowerInvariant())
    .OrderByDescending(g => g.Count()).ThenBy(g => g.Key)
    .Take(3)
    .Select(g => (g.Key, g.Count()));
```

**Steps:** split into words, group ignoring case, sort by count then word, keep three.
</details>

<details><summary><b>Join employees with departments; left join too</b></summary>

```csharp
// record Dept(string Code, string Title);
var inner = emps.Join(depts, e => e.Dept, d => d.Code, (e, d) => new { e.Name, d.Title });

var left = from e in emps
           join d in depts on e.Dept equals d.Code into matches
           from d in matches.DefaultIfEmpty()
           select new { e.Name, Title = d?.Title ?? "None" };
```

**Steps:** inner join keeps matches only. For the left join, `into matches` collects each employee's departments and `DefaultIfEmpty` keeps employees with none.
</details>

<details><summary><b>Page 3 with 10 per page; build a lookup by name</b></summary>

```csharp
emps.OrderBy(e => e.Name).Skip(20).Take(10);
var byName = emps.ToDictionary(e => e.Name);   // throws on duplicate keys
var byDept = emps.ToLookup(e => e.Dept);       // many values per key
```

**Steps:** order first so pages are stable, skip `(page - 1) * size`, take `size`.
</details>
