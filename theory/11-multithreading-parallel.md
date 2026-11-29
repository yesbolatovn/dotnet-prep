# Multithreading (многопоточность) and parallel programming

**To run any example:** `dotnet new console -o ~/try-threads`, replace `Program.cs` with the code, then `dotnet run`.

## Vocabulary

| Term | Meaning | Use for |
|---|---|---|
| Process | a running program with its own memory | |
| Thread (поток) | a path of execution inside a process; threads share memory | |
| Thread pool | reusable threads managed by .NET | most work |
| Multithreading | several threads in one process | |
| Concurrency | several tasks in progress, maybe taking turns | |
| Parallelism | tasks running at the same instant on several cores | **CPU-bound** work |
| Asynchrony | waiting without blocking a thread | **I/O-bound** work |

First question to ask: **am I computing or waiting?** Computing: `Parallel` / PLINQ. Waiting: `async`/`await`.

## 1. Creating a thread

```csharp
var worker = new Thread(() =>
{
    Console.WriteLine("worker started");
    Thread.Sleep(200);
    Console.WriteLine("worker finished");
});

worker.Start();                 // step 1
worker.Join();                  // step 2
Console.WriteLine("main done"); // step 3
```

**Steps**
1. `Start` begins running the delegate on a new OS thread.
2. `Join` blocks the main thread until the worker ends.
3. Prints last because of the `Join`.

Today you rarely create threads yourself. Use `Task.Run`, which takes a thread from the pool and can return a result:

```csharp
Task<int> task = Task.Run(() => Enumerable.Range(1, 100).Sum()); // 1. queued to the pool
Console.WriteLine("main continues");                             // 2. not blocked
Console.WriteLine(await task);                                   // 3. 5050
```

## 2. Race condition and how to fix it

```csharp
int unsafeCount = 0, interlocked = 0, locked = 0;
object gate = new();

Parallel.For(0, 1_000_000, _ =>
{
    unsafeCount++;                        // 1. broken
    Interlocked.Increment(ref interlocked); // 2. atomic
    lock (gate) { locked++; }             // 3. one thread at a time
});

Console.WriteLine($"{unsafeCount} {interlocked} {locked}");
```

Typical output: a first number **below** 1000000 (different every run), then `1000000 1000000`.

**Steps**
1. `++` is read, add, write. Two threads read the same value and one update is lost.
2. `Interlocked` does it as one CPU operation. Best for counters.
3. `lock` protects a block (a critical section). Use it when several things must change together.

## 3. Async lock with SemaphoreSlim

`await` is not allowed inside `lock`.

```csharp
var gate = new SemaphoreSlim(2);                  // 1. at most two at a time
var tasks = Enumerable.Range(1, 5).Select(async id =>
{
    await gate.WaitAsync();                       // 2. wait for a free slot
    try
    {
        Console.WriteLine($"start {id}");
        await Task.Delay(200);
        Console.WriteLine($"end {id}");
    }
    finally { gate.Release(); }                   // 3. always give it back
});
await Task.WhenAll(tasks);                        // 4. wait for all five
```

**Steps:** create with a limit, wait, work inside `try`, release in `finally`. With a limit of 1 it is an async lock.

## 4. Data parallelism (CPU-bound)

```csharp
static bool IsPrime(int n)
{
    if (n < 2) return false;
    for (int d = 2; d * d <= n; d++)
        if (n % d == 0) return false;
    return true;
}

var numbers = Enumerable.Range(1, 200_000);

int sequential = numbers.Count(IsPrime);              // 1. one core
int parallel = numbers.AsParallel().Count(IsPrime);   // 2. PLINQ, many cores

int total = 0;
Parallel.ForEach(numbers, n =>                        // 3. parallel loop
{
    if (IsPrime(n)) Interlocked.Increment(ref total); // 4. shared state needs protection
});

Console.WriteLine($"{sequential} {parallel} {total}"); // 17984 17984 17984
```

**Steps:** split independent work across cores, and protect anything shared. Parallelism has overhead: for small or tiny work it can be **slower**. Measure. In a web server, heavy parallel loops take threads away from other requests.

## 5. Task parallelism (I/O-bound): run calls together

```csharp
static async Task<string> FetchAsync(string name)
{
    await Task.Delay(1000);          // stands for an HTTP or database call
    return name;
}

var watch = System.Diagnostics.Stopwatch.StartNew();

var a = FetchAsync("users");         // 1. starts, does not wait
var b = FetchAsync("orders");        // 2. starts while the first is running
var results = await Task.WhenAll(a, b); // 3. wait for both

Console.WriteLine(string.Join(", ", results));       // users, orders
Console.WriteLine(watch.ElapsedMilliseconds < 1800); // True: about 1 s, not 2 s
```

## 6. Producer and consumer with a Channel

```csharp
using System.Threading.Channels;

var channel = Channel.CreateBounded<int>(10);      // 1. queue with a size limit

var producer = Task.Run(async () =>
{
    for (int i = 1; i <= 5; i++)
        await channel.Writer.WriteAsync(i);        // 2. waits if the queue is full
    channel.Writer.Complete();                     // 3. "no more items"
});

var consumer = Task.Run(async () =>
{
    await foreach (var item in channel.Reader.ReadAllAsync()) // 4. take until completed
        Console.WriteLine($"processed {item}");
});

await Task.WhenAll(producer, consumer);
```

## 7. Cancellation

```csharp
using var cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(300)); // 1. time limit
try
{
    for (int i = 1; ; i++)
    {
        await Task.Delay(100, cts.Token);           // 2. pass the token down
        Console.WriteLine($"step {i}");
    }
}
catch (OperationCanceledException)                  // 3. handle cancellation
{
    Console.WriteLine("cancelled");
}
```

## 8. Deadlock

```csharp
object first = new(), second = new();

void Transfer(object x, object y)
{
    lock (x)
    {
        Thread.Sleep(50);
        lock (y) { Console.WriteLine("done"); }
    }
}

// Deadlock: Transfer(first, second) and Transfer(second, first) at the same time.
// Fix: every thread takes the locks in the SAME order.
var t1 = Task.Run(() => Transfer(first, second));
var t2 = Task.Run(() => Transfer(first, second));
await Task.WhenAll(t1, t2);
```

**Steps of the deadlock:** thread 1 takes `first`, thread 2 takes `second`, each waits for the other's lock forever. A consistent order breaks the circle.

## Synchronization tools: which one?

| Need | Tool |
|---|---|
| counter, flag swap | `Interlocked` |
| protect a block, no await | `lock` |
| protect a block with await, or limit concurrency | `SemaphoreSlim` |
| many readers, few writers | `ReaderWriterLockSlim` |
| across processes on one machine | `Mutex` (named) |
| signal another thread | `ManualResetEventSlim`, `TaskCompletionSource` |
| shared collections | `ConcurrentDictionary`, `Channel<T>` |
| several servers | database concurrency check or distributed lock |

## Follow-up questions

<details><summary><b>Foreground vs background thread?</b></summary>

The process stays alive while any foreground thread runs. Background threads (including pool threads) are stopped when the foreground ones finish.
</details>

<details><summary><b>What is thread-pool starvation?</b></summary>

All pool threads are blocked (often `.Result` or `.Wait()`), so queued work waits. Symptoms: slow responses with low CPU. Fix: async all the way.
</details>

<details><summary><b>What is thread safety and how can you avoid locks?</b></summary>

Correct behaviour when used by many threads. Avoid shared mutable state: immutable data, local variables, concurrent collections, message passing.
</details>

<details><summary><b>How do you handle an exception from a thread or task?</b></summary>

A task stores it and `await` rethrows it, so use `try/catch` around the `await`. An unhandled exception on a raw `Thread` terminates the process; catch inside the thread.
</details>

More short questions: [03-async-concurrency.md](03-async-concurrency.md).
