# Async and concurrency (asked very often)

<details><summary><b>1. What does async/await actually do?</b></summary>

The compiler turns the method into a state machine. At an `await` on an unfinished task, the method returns to its caller and **frees the thread**; the rest runs as a continuation when the task completes. `async` does not create a new thread. During pure I/O no thread waits at all.

**Example**

```csharp
async Task<int> LengthAsync(HttpClient http)
{
    var text = await http.GetStringAsync("https://example.com"); // 2
    return text.Length;                                          // 3
}
```
**Steps:** (1) the method starts on the caller's thread. (2) The request is not finished, so the thread is released. (3) When the response arrives, a thread continues the method.
</details>

<details><summary><b>2. Concurrency vs parallelism vs asynchrony?</b></summary>

Concurrency: several things in progress at once. Parallelism: several things executing at the same instant on multiple cores (CPU-bound: `Parallel.ForEach`, PLINQ). Asynchrony: not blocking while waiting (I/O-bound: `await`).

**Example**

```csharp
await Task.WhenAll(CallA(), CallB());                    // asynchrony: waiting together
Parallel.ForEach(images, image => Resize(image));        // parallelism: cores computing
```
**Steps:** first ask whether the work waits or computes, then choose.
</details>

<details><summary><b>3. Task vs Thread?</b></summary>

A `Thread` is an OS execution unit, expensive to create. A `Task` represents a future result; it may run on a thread-pool thread or use none (I/O). Use tasks.

**Example**

```csharp
var thread = new Thread(() => Console.WriteLine("own OS thread")); thread.Start();
Task<int> task = Task.Run(() => 42);   // pool thread, returns a value
int result = await task;
```

**Steps:** `Thread` needs `Start` and returns nothing; `Task.Run` queues to the pool and `await` gives you the value.
</details>

<details><summary><b>4. Why avoid .Result and .Wait()?</b></summary>

They block a thread. With a single-threaded `SynchronizationContext` (WPF, WinForms, classic ASP.NET) they can **deadlock**: the continuation needs the blocked thread. ASP.NET Core has no such context, but blocking still causes thread-pool starvation. Use async all the way.

**Example**

```csharp
var bad = GetDataAsync().Result;     // blocks this thread
var good = await GetDataAsync();     // releases it
```
**Deadlock steps (UI app):** (1) the UI thread blocks on `.Result`. (2) The task finishes and wants to resume on the UI thread. (3) That thread is blocked, so both wait forever.
</details>

<details><summary><b>5. async void?</b></summary>

The caller cannot await it, and an exception cannot be caught by the caller and usually crashes the process. Only for event handlers.

**Example**

```csharp
async void Bad()  { await Task.Delay(1); throw new Exception(); }   // cannot be caught outside
async Task Good() { await Task.Delay(1); throw new Exception(); }

try { await Good(); } catch (Exception) { /* caught */ }
```
**Steps:** `Good` returns a task that stores the exception; `await` rethrows it.
</details>

<details><summary><b>6. ConfigureAwait(false)?</b></summary>

"Do not resume on the captured context." Useful in library code. It makes no practical difference in ASP.NET Core application code.

**Example**

```csharp
// inside a reusable library
var json = await http.GetStringAsync(url).ConfigureAwait(false);
```
**Steps:** the rest of the method runs on any pool thread instead of returning to the caller's context.
</details>

<details><summary><b>7. Run several calls at once?</b></summary>

```csharp
var userTask = GetUserAsync(id);
var ordersTask = GetOrdersAsync(id);
await Task.WhenAll(userTask, ordersTask);
var (user, orders) = (userTask.Result, ordersTask.Result);  // safe: already completed
```
Awaiting one before starting the next is sequential. `WhenAny` returns the first to finish. With `WhenAll`, `await` rethrows only the first exception; all are in `task.Exception`. **One `DbContext` cannot run two queries in parallel.**

**Steps:** (1) start both without awaiting. (2) Await them together. (3) Read the results. Two 1-second calls take about 1 second, not 2.
</details>

<details><summary><b>8. How to limit how many run at once?</b></summary>

```csharp
await Parallel.ForEachAsync(ids, new ParallelOptions { MaxDegreeOfParallelism = 5 },
    async (id, ct) => await ProcessAsync(id, ct));
```
Or a `SemaphoreSlim(5)` with `WaitAsync` and `Release` in `finally`.

**Steps:** the loop takes ids, runs at most 5 bodies at once, and starts the next as one finishes.
</details>

<details><summary><b>9. Cancellation?</b></summary>

Cooperative: pass a `CancellationToken` down, give it to async APIs, call `ThrowIfCancellationRequested` in loops. In ASP.NET Core an action parameter of type `CancellationToken` fires when the client disconnects. `CancellationTokenSource(TimeSpan)` gives a timeout.

**Example**

```csharp
[HttpGet]
public async Task<IActionResult> Get(CancellationToken ct)
{
    var users = await db.Users.ToListAsync(ct);   // cancelled if the client leaves
    return Ok(users);
}
```
**Steps:** the framework supplies the token, you pass it to EF, EF cancels the query.
</details>

<details><summary><b>10. Task.Run in a web request?</b></summary>

Usually pointless: it just moves work from one pool thread to another. Use it in UI apps to keep the UI responsive. For background work in a server use a `BackgroundService` with a queue (`Channel<T>`) or a message broker.

**Example**

```csharp
var channel = Channel.CreateUnbounded<int>();      // registered as a singleton
await channel.Writer.WriteAsync(orderId);          // request: enqueue and return 202
// BackgroundService:
await foreach (var id in channel.Reader.ReadAllAsync(stoppingToken)) await ProcessAsync(id);
```
**Steps:** the request only queues; a long-running service does the work. An in-memory queue is lost on restart.
</details>

<details><summary><b>11. ValueTask?</b></summary>

Avoids allocating a `Task` when the result is often available synchronously. Await it only once, do not block on it. Default to `Task`.

**Example**

```csharp
ValueTask<int> GetAsync(int id) =>
    _cache.TryGetValue(id, out var v) ? new ValueTask<int>(v) : new ValueTask<int>(LoadAsync(id));
```
**Steps:** cache hit returns the value with no `Task` allocation; a miss wraps the real task.
</details>

## Thread safety

<details><summary><b>12. What is a race condition? Fix count++.</b></summary>

The result depends on timing. `count++` is read, add, write, so updates get lost. Fix with `Interlocked.Increment(ref count)`, or `lock`.

**Example**

```csharp
int count = 0;
Parallel.For(0, 1000, _ => Interlocked.Increment(ref count));   // always 1000
```
**Lost update with `count++`:** A reads 5, B reads 5, both write 6.

**Steps:** each iteration increments atomically, so no update can slip between the read and the write.
</details>

<details><summary><b>13. lock, Monitor, Mutex, SemaphoreSlim?</b></summary>

`lock` = `Monitor.Enter/Exit` in try/finally; one thread, one process. Lock on a private dedicated object (or `System.Threading.Lock` in .NET 9+), never `this`, a `Type` or a string. You **cannot `await` inside `lock`**; use `SemaphoreSlim(1,1)`. `Mutex` works across processes. `ReaderWriterLockSlim` allows many readers or one writer.

**Example**

```csharp
private readonly object _gate = new();
private decimal _balance;
public bool Withdraw(decimal amount)
{
    lock (_gate)
    {
        if (_balance < amount) return false;   // check
        _balance -= amount;                    // and act, with nobody in between
        return true;
    }
}
```
**Async version:** `await gate.WaitAsync(); try { ... } finally { gate.Release(); }`

**Steps:** (1) take the lock. (2) Check the balance. (3) Subtract. (4) Leaving the block releases the lock.
</details>

<details><summary><b>14. What is a deadlock and how do you avoid it?</b></summary>

Two threads each hold a lock the other needs. Take locks in a consistent order, keep critical sections small, do not call unknown code inside a lock, use timeouts.

**Example**

```text
Thread 1: lock(A) ... waits for B
Thread 2: lock(B) ... waits for A
```
**Fix steps:** agree on an order (always A, then B), so thread 2 waits at A while holding nothing.
</details>

<details><summary><b>15. Concurrent collections?</b></summary>

`ConcurrentDictionary`, `ConcurrentQueue`, `ConcurrentBag`, `BlockingCollection`, `Channel<T>`. Each operation is safe, but "check then add" as two calls is not: use `GetOrAdd`, `AddOrUpdate`, `TryUpdate`. The `GetOrAdd` factory may run more than once.

**Example**

```csharp
var hits = new ConcurrentDictionary<string, int>();
hits.AddOrUpdate("home", 1, (key, old) => old + 1);   // safe in one call
```
**Steps:** if the key is missing, store 1; otherwise replace the old value with old + 1, retrying if another thread changed it.
</details>

<details><summary><b>16. Is a lock enough with several server instances?</b></summary>

No. In-process locks protect one process. Use database constraints, optimistic concurrency (row version), transactions, or a distributed lock.

**Example**

```sql
UPDATE Products SET Stock = Stock - 1 WHERE Id = @id AND Stock > 0;
```
**Steps:** the database checks and changes in one statement. If 0 rows are affected, it was sold out, whichever server asked.
</details>

<details><summary><b>17. volatile and memory visibility?</b></summary>

`volatile` stops certain reordering and caching of reads/writes, but does not make compound operations atomic. Prefer `lock` or `Interlocked`.

**Example**

```csharp
private volatile bool _stop;
void Worker() { while (!_stop) { /* work */ } }
void Stop() => _stop = true;    // the worker is guaranteed to see it
```
In real code prefer a `CancellationToken`.

**Steps:** (1) the worker loops while the flag is false. (2) Another thread sets it. (3) The worker sees the new value and exits.
</details>

<details><summary><b>18. IAsyncEnumerable?</b></summary>

Async streaming: `await foreach (var row in GetRowsAsync())`. Items arrive as produced, without loading everything first.

**Example**

```csharp
static async IAsyncEnumerable<int> CountAsync()
{
    for (int i = 1; i <= 3; i++) { await Task.Delay(100); yield return i; }
}
await foreach (var n in CountAsync()) Console.WriteLine(n);   // 1, 2, 3 as they arrive
```

**Steps:** (1) the consumer asks for the next item. (2) The producer waits, then yields one. (3) The loop body runs. (4) Repeat.
</details>
