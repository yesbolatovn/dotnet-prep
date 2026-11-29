# C# and type system

Say your answer **out loud** first, then open it.

## Types and memory

<details><summary><b>1. Value types vs reference types?</b></summary>

A value type (`struct`, `int`, `bool`, `enum`, `DateTime`) variable holds the data itself; assignment copies it. A reference type (`class`, `string`, array, delegate, `record class`) variable holds a reference; assignment copies the reference, so both see the same object. Where it lives is a different matter: a value type inside a class lives on the heap with that object. "Structs are always on the stack" is wrong.

**Example**

```csharp
int a = 1; int b = a; b = 2;                       // a is still 1
var x = new List<int> { 1 }; var y = x; y.Add(2);  // x.Count is 2
```
**Steps:** (1) `b = a` copies the number. (2) `y = x` copies only the reference, so both names point to one list.
</details>

<details><summary><b>2. Boxing and unboxing?</b></summary>

Boxing copies a value type into a heap object (`object o = 5;`, or casting a struct to an interface). Unboxing copies it back and needs the exact type: `(long)o` throws if `o` boxes an `int`. It costs allocations; generics (`List<int>` instead of `ArrayList`) avoid it.

**Example**

```csharp
int n = 5;
object o = n;       // box
int back = (int)o;  // unbox
```
**Steps:** (1) a value lives in `n`. (2) Boxing allocates a heap object and copies 5 into it. (3) Unboxing checks the type and copies it out.
</details>

<details><summary><b>3. class vs struct vs record?</b></summary>

- `class`: reference type, reference equality by default, inheritance.
- `struct`: value type, no inheritance (can implement interfaces), good for small immutable values.
- `record` (class): reference type with compiler-generated **value equality**, `ToString`, `with` copies; positional properties are `init`-only.
- `record struct`: value type with the same conveniences; positional properties are mutable unless `readonly record struct`.

`with` is a shallow copy.

**Example**

```csharp
record Person(string Name, int Age);
var a = new Person("Ann", 30);
var b = new Person("Ann", 30);
Console.WriteLine(a == b);           // True: same values
var older = a with { Age = 31 };     // a is unchanged
```
**Steps:** (1) two separate objects. (2) A record compares their contents; a class would print `False`. (3) `with` copies and changes one property.
</details>

<details><summary><b>4. Why is string immutable, and when use StringBuilder?</b></summary>

Every "change" creates a new string. Immutability makes strings thread-safe, safe as dictionary keys and internable. Concatenating in a loop is O(n²) copying, so use `StringBuilder`. For a few fixed parts, `+` or interpolation is fine.

**Example**

```csharp
var sb = new StringBuilder();
for (int i = 0; i < 3; i++) sb.Append(i).Append(';');
string result = sb.ToString();   // "0;1;2;"
```
**Steps:** (1) create one buffer. (2) Append into it without creating a new string each time. (3) Build the final string once.
</details>

<details><summary><b>5. == vs Equals vs ReferenceEquals?</b></summary>

`ReferenceEquals`: same object. `Equals`: virtual, a type can define value equality. `==`: resolved at **compile time** from the static types; `string` overloads it to compare content, but with both sides typed `object` it compares references. If you override `Equals`, override `GetHashCode`: equal objects must give equal hash codes, otherwise `Dictionary`/`HashSet` break.

**Example**

```csharp
class Money(int amount)
{
    public int Amount { get; } = amount;
    public override bool Equals(object? o) => o is Money m && m.Amount == Amount;
    public override int GetHashCode() => Amount.GetHashCode();
}
var set = new HashSet<Money> { new(5) };
Console.WriteLine(set.Contains(new Money(5)));   // True
```
**Steps:** (1) the set uses `GetHashCode` to find a bucket. (2) It uses `Equals` to confirm. Without both overrides it prints `False`.
</details>

<details><summary><b>6. const vs readonly vs static readonly?</b></summary>

`const`: compile-time value, implicitly static, copied into calling assemblies (they must be rebuilt to see a change). `readonly`: assigned at declaration or in the constructor, per instance. `static readonly`: one per type, computed at run time. `readonly` on a reference only freezes the reference, not the object.

**Example**

```csharp
class Settings
{
    public const int MaxRetries = 3;                         // fixed at compile time
    public static readonly DateTime StartedAt = DateTime.UtcNow; // set once at run time
    public readonly List<string> Tags = new();
}
```
**Steps:** `MaxRetries` is copied into callers; `StartedAt` is computed on first use; `Tags = new List<string>()` later is an error, but `Tags.Add("x")` is allowed.
</details>

<details><summary><b>7. ref, out, in?</b></summary>

All pass by reference. `ref`: must be initialized by the caller, read and write. `out`: the method must assign it. `in`: read-only reference, avoids copying a large struct. Without these, a reference type passes **the reference by value**: you can mutate the object, but reassigning the parameter does not affect the caller.

**Example**

```csharp
static void Double(ref int x) => x *= 2;
int v = 5;
Double(ref v);                               // v is 10
if (int.TryParse("42", out int number)) { }  // number is 42
```
**Steps:** (1) `ref` gives the method the variable itself. (2) `out` lets a method return a second value: success as the return, the number through the parameter.
</details>

<details><summary><b>8. Nullable value types and nullable reference types?</b></summary>

`int?` is `Nullable<int>`, a real runtime type with `HasValue`/`Value`. `string?` is only a compile-time annotation that drives warnings; nothing is enforced at run time. Operators: `?.`, `??`, `??=`, `!` (silences the warning).

**Example**

```csharp
int? age = null;
int shown = age ?? 0;              // 0
string? name = null;
int length = name?.Length ?? -1;   // -1
```
**Steps:** (1) `??` supplies a fallback for null. (2) `?.` stops at null instead of throwing, then `??` applies.
</details>

<details><summary><b>9. var vs dynamic vs object?</b></summary>

`var`: static type inferred at compile time. `object`: static type `object`, needs casts. `dynamic`: binding happens at run time, errors appear at run time.

**Example**

```csharp
var a = 5;       // int, fixed
object b = 5;    // needs (int)b before arithmetic
dynamic c = 5;
c = "text";      // allowed; members are checked at run time
```
**Steps:** try `a = "text"`: compile error. `c.Foo()` compiles but throws at run time.
</details>

## Garbage collection

<details><summary><b>10. How does the GC work?</b></summary>

It traces from roots (stack references, statics, handles) and reclaims unreachable objects, usually compacting the heap. Generations: **0** new, **1** buffer, **2** long-lived; survivors are promoted and young generations are collected far more often. Objects of about 85,000 bytes or more go to the **Large Object Heap**, collected with gen 2. Cycles are not a problem.

**Example**

```csharp
void Work()
{
    var temp = new byte[1000];    // 1. allocated in generation 0
}                                 // 2. no references remain
// 3. a later gen 0 collection reclaims it
static List<byte[]> Cache = new(); // anything added here stays reachable and gets promoted
```
**Steps:** allocate, become unreachable, collected. Objects that survive move to gen 1, then gen 2.
</details>

<details><summary><b>11. IDisposable vs finalizer?</b></summary>

`Dispose` releases resources (files, sockets, DB connections) **deterministically**; use `using` / `await using`. A finalizer (`~Type()`) runs later at an unpredictable time, only as a safety net for unmanaged resources, and makes the object survive an extra collection. The dispose pattern calls `GC.SuppressFinalize(this)`. Prefer `SafeHandle` to writing finalizers.

**Example**

```csharp
using (var file = new StreamWriter("log.txt"))
{
    file.WriteLine("hello");
}   // Dispose runs here, even after an exception
```
**Steps:** (1) open the file. (2) Use it. (3) Leaving the block calls `Dispose`, which flushes and closes. The compiler writes a `try/finally` for you.
</details>

<details><summary><b>12. Can .NET have memory leaks?</b></summary>

Yes, through objects that stay reachable: static collections that only grow, event handlers never unsubscribed, unbounded caches, long-lived services holding short-lived objects, undisposed timers. Find them with `dotnet-counters`, `dotnet-dump`, `dotnet-gcdump` or a profiler.

**Example**

```csharp
publisher.Changed += subscriber.OnChanged;   // publisher now references subscriber
// ... subscriber is no longer needed
publisher.Changed -= subscriber.OnChanged;   // without this line it is never collected
```
**Steps:** (1) subscribing creates a reference. (2) A long-lived publisher keeps the subscriber alive. (3) Unsubscribe, often in `Dispose`.
</details>

<details><summary><b>13. What is Span&lt;T&gt;?</b></summary>

A view over contiguous memory (array, stack memory, part of a string as `ReadOnlySpan<char>`) that slices without allocating. It is a `ref struct`: it cannot be a field of a class or live across an `await`. Use `Memory<T>` for that.

**Example**

```csharp
ReadOnlySpan<char> date = "2026-11-29";
int year = int.Parse(date[..4]);     // no substring allocated
int month = int.Parse(date[5..7]);
```
**Steps:** (1) view the string. (2) Slice a window. (3) Parse it directly. `Substring` would allocate new strings.
</details>

## Language features

<details><summary><b>14. Delegates, events, lambdas, closures?</b></summary>

A delegate is a type-safe method reference (`Func<>` returns a value, `Action<>` does not, `Predicate<T>` returns bool). An event wraps a delegate so outsiders can only `+=`/`-=`, not invoke or overwrite it. A closure is a lambda capturing outer **variables** (not values), extending their lifetime.

**Example**

```csharp
Func<int, int, int> add = (a, b) => a + b;   // 1. delegate holding a lambda
int factor = 10;
Func<int, int> scale = x => x * factor;      // 2. closure
factor = 100;
Console.WriteLine(scale(2));                 // 200
```
**Steps:** the closure reads `factor` when it **runs**, not when it was created.
</details>

<details><summary><b>15. Generics and constraints? Covariance?</b></summary>

Generics give type safety without boxing; the runtime keeps type information (reified, unlike Java erasure). Constraints: `where T : class, struct, new(), SomeBase, ISomething, notnull`. Covariance `out T`: `IEnumerable<string>` can be used as `IEnumerable<object>`. Contravariance `in T`: `Action<object>` can be used as `Action<string>`.

**Example**

```csharp
static T Max<T>(T a, T b) where T : IComparable<T> => a.CompareTo(b) >= 0 ? a : b;
Max(3, 7);           // 7
Max("a", "b");       // "b"
IEnumerable<object> items = new List<string>();   // covariance
```
**Steps:** (1) `T` is a placeholder type. (2) The constraint guarantees `CompareTo` exists. (3) The compiler infers `T` from the arguments.
</details>

<details><summary><b>16. Extension methods?</b></summary>

Static methods in a static class with `this` on the first parameter, callable as instance methods. LINQ is built this way. An instance method with the same signature wins. They cannot access private members.

**Example**

```csharp
public static class StringExtensions
{
    public static bool IsBlank(this string? s) => string.IsNullOrWhiteSpace(s);
}
"  ".IsBlank();   // true
```
**Steps:** static class, `this` on the first parameter, then call it like a member. The compiler turns it into `StringExtensions.IsBlank("  ")`.
</details>

<details><summary><b>17. Exception best practices. throw vs throw ex?</b></summary>

`throw;` keeps the original stack trace; `throw ex;` resets it. Catch only what you can handle, keep the original as `InnerException` when wrapping, do not use exceptions for normal flow (use `TryParse`), use `using`/`finally` for cleanup, and handle the rest globally. Exception filters: `catch (HttpRequestException ex) when (...)`.

**Example**

```csharp
try { Save(); }
catch (IOException ex)
{
    logger.LogError(ex, "Save failed");   // 1. record it
    throw;                                // 2. same stack trace
}
```
Wrapping: `throw new OrderException("Could not save", ex);` keeps the cause in `InnerException`.

**Steps:** (1) `Save` throws. (2) The catch logs it with context. (3) `throw;` passes it up unchanged.
</details>

<details><summary><b>18. What happens when you compile and run C#?</b></summary>

Roslyn compiles to **IL** plus metadata in an assembly. The **CLR** loads it and the **JIT** compiles methods to native code on first use (tiered compilation re-optimizes hot ones). **Native AOT** compiles ahead of time: faster start, smaller footprint, limited reflection.

**Example**

```bash
dotnet build      # C# -> IL in MyApp.dll
dotnet MyApp.dll  # CLR loads it, JIT produces machine code as methods are called
```
**Steps:** source, Roslyn, IL, CLR, JIT, native code.
</details>

<details><summary><b>19. Reflection and attributes?</b></summary>

Attributes are metadata attached to code; reflection reads metadata and invokes members at run time. Used by serializers, DI, model binding, test runners. It is slower and unfriendly to trimming; **source generators** move that work to compile time.

**Example**

```csharp
[Obsolete("Use NewMethod")]
static void OldMethod() { }

foreach (var p in typeof(User).GetProperties())
    Console.WriteLine($"{p.Name}: {p.PropertyType.Name}");
```
**Steps:** (1) an attribute attaches metadata; the compiler reads this one and warns. (2) Reflection lists a type's properties at run time, as serializers do.
</details>

<details><summary><b>20. IEnumerable vs IEnumerator? What does yield do?</b></summary>

`IEnumerable` can produce an enumerator; `IEnumerator` has `Current` and `MoveNext`. `yield return` makes the compiler build a state machine that produces items lazily, one per `MoveNext`. Nothing runs until you enumerate.

**Example**

```csharp
static IEnumerable<int> Evens()
{
    for (int i = 0; ; i += 2) yield return i;
}
foreach (var n in Evens().Take(3)) Console.WriteLine(n);   // 0 2 4
```
**Steps:** (1) `Take` asks for one item. (2) The method runs to `yield return` and pauses. (3) It resumes on the next request, so an endless sequence is safe.
</details>

## Versions

<details><summary><b>21. .NET Framework vs .NET?</b></summary>

.NET Framework (4.8.x) is Windows-only and in maintenance. Modern .NET (Core, then 5+) is cross-platform, open source and much faster. .NET Standard was the shared API contract between them. Even versions are LTS.

**Example:** a Windows-only WebForms app needs .NET Framework 4.8. A new API that runs in a Linux container uses modern .NET. A library that must serve both targets `netstandard2.0`.

**Steps:** check where the code must run, then which libraries it needs, then pick the target framework.
</details>

<details><summary><b>22. Which recent features do you know?</b></summary>

- **C# 8-11:** nullable reference types, switch expressions, ranges `^1` / `..`, records, `init`, pattern matching, global usings, file-scoped namespaces, `required` members, raw strings, generic math.
- **C# 12 / .NET 8:** primary constructors on classes, collection expressions `[1, 2]`; keyed DI services, `IExceptionHandler`, `TimeProvider`, frozen collections.
- **C# 13 / .NET 9:** `params` collections, the `System.Threading.Lock` type; built-in OpenAPI document generation.
- **C# 14 / .NET 10 (current LTS, Nov 2025):** `field` keyword in properties, extension members, null-conditional assignment `a?.B = x`; EF Core 10 adds `LeftJoin`/`RightJoin` operators.

Only claim what you have used. .NET 8 and 9 support ended in November 2026, so mention upgrading to .NET 10 if asked. (The practice projects here target .NET 8 because that is what is installed.)

**Example**

```csharp
public class UserService(IUserRepository repo)   // primary constructor (C# 12)
{
    private readonly int[] _sizes = [10, 20, 50]; // collection expression (C# 12)
}
```
**Steps:** the constructor parameter is usable in the whole class; `[...]` creates the array from the target type.
</details>
