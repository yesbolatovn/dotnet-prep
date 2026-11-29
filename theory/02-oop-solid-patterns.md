# OOP, SOLID, design patterns

## OOP

<details><summary><b>1. The four pillars?</b></summary>

- **Encapsulation:** hide state behind members that protect invariants.
- **Abstraction:** expose what a thing does, not how.
- **Inheritance:** reuse and specialize a base type.
- **Polymorphism:** one call, behaviour chosen by the actual object (virtual/override, interfaces). Overloading is the compile-time kind.

**Example**

```csharp
abstract class Shape { public abstract double Area(); }        // abstraction
class Circle(double r) : Shape                                 // inheritance
{
    private readonly double _r = r;                            // encapsulation
    public override double Area() => Math.PI * _r * _r;        // polymorphism
}
Shape s = new Circle(1);
Console.WriteLine(s.Area());   // 3.14159...
```
**Steps:** callers know only `Shape`; the radius is hidden; the actual object decides which `Area` runs.
</details>

<details><summary><b>2. Abstract class vs interface?</b></summary>

An abstract class can hold state, constructors and shared code; a class inherits only one. An interface is a contract; a class can implement many. Interfaces may have default implementations (C# 8) but no instance fields. Choose an interface for a capability, an abstract class for shared base behaviour in an "is-a" family.

**Example**

```csharp
interface IFlyable { void Fly(); }                 // capability
abstract class Animal(string name)                 // shared base
{
    public string Name { get; } = name;
    public abstract string Sound();
}
class Duck() : Animal("Duck"), IFlyable
{
    public override string Sound() => "Quack";
    public void Fly() => Console.WriteLine("flap");
}
```
**Steps:** `Duck` inherits state from one class and promises abilities through any number of interfaces.
</details>

<details><summary><b>3. virtual, override, new, sealed?</b></summary>

`override` replaces a `virtual` member: the **runtime** type decides. `new` hides it: the **compile-time** type of the variable decides. `sealed` stops further inheritance or overriding.

**Example**

```csharp
class A { public virtual string V() => "A"; public string N() => "A"; }
class B : A { public override string V() => "B"; public new string N() => "B"; }
A x = new B();
Console.WriteLine(x.V() + x.N());   // BA
```
**Steps:** `V` is chosen by the object (`B`); `N` by the variable type (`A`).
</details>

<details><summary><b>4. Access modifiers?</b></summary>

`public`, `private`, `protected`, `internal` (same assembly), `protected internal` (assembly **or** derived), `private protected` (derived **and** same assembly), `file` (same source file, types only). Class members default to `private`, top-level types to `internal`.

**Example**

```csharp
public class Account
{
    private decimal _balance;                      // only this class
    protected void Log(string m) { }               // this class and subclasses
    internal int InternalId;                       // this assembly
    public void Deposit(decimal amount)            // everyone
    {
        if (amount <= 0) throw new ArgumentException("amount");
        _balance += amount;
    }
}
```
**Steps:** the field is private, so the rule in `Deposit` cannot be bypassed.
</details>

<details><summary><b>5. Composition over inheritance?</b></summary>

Build behaviour from injected parts instead of deep hierarchies. Less coupling, easy to swap and test. Inheritance only when the subtype can fully stand in for the base.

**Example**

```csharp
// Instead of: class EmailOrderService : OrderService
class OrderService(INotifier notifier, IDiscount discount) { }
```
**Steps:** pass in the parts. Changing email to SMS swaps one object, with no new subclass per combination.
</details>

<details><summary><b>6. static classes and constructors?</b></summary>

A static class cannot be instantiated and holds only static members. A static constructor runs once, automatically, before first use of the type, and is thread-safe.

**Example**

```csharp
static class IdGenerator
{
    private static int _last;
    static IdGenerator() => _last = 1000;                       // runs once, first use
    public static int Next() => Interlocked.Increment(ref _last);
}
IdGenerator.Next();   // 1001
```
**Steps:** first call triggers the static constructor, then the method runs. `Interlocked` keeps it thread-safe.
</details>

## SOLID (always give an example)

<details><summary><b>7. Explain SOLID.</b></summary>

- **S**ingle responsibility: one reason to change. An `OrderService` should not also format emails.
- **O**pen/closed: add behaviour without editing tested code. A new `IDiscountRule` class instead of another `switch` case.
- **L**iskov substitution: subtypes keep the base contract. A `Square : Rectangle` whose width setter also changes height breaks it.
- **I**nterface segregation: small focused interfaces. Do not force a printer to implement `Fax()`.
- **D**ependency inversion: depend on abstractions. The service takes `IOrderRepository`, not `SqlOrderRepository`.

**Example**

Open/closed, before and after:
```csharp
// before: every new type edits this method
decimal Fee(string type) => type == "card" ? 2 : type == "cash" ? 0 : 1;

// after: a new type is a new class
interface IPayment { decimal Fee { get; } }
class Card : IPayment { public decimal Fee => 2; }
class Cash : IPayment { public decimal Fee => 0; }
decimal FeeOf(IPayment p) => p.Fee;
```
**Steps:** find the branch that keeps growing, define an interface, move each branch into a class.
</details>

<details><summary><b>8. Dependency inversion vs dependency injection vs IoC?</b></summary>

Inversion is the design principle. Injection is the technique of passing dependencies in (usually through the constructor). An IoC container creates and wires them.

**Example**

```csharp
class Report(IClock clock) { }                 // inversion + injection
services.AddSingleton<IClock, SystemClock>();  // container
```
**Steps:** depend on `IClock`, receive it in the constructor, let the container choose the class. More in [10-dependency-injection.md](10-dependency-injection.md).
</details>

<details><summary><b>9. DRY, KISS, YAGNI?</b></summary>

Do not duplicate knowledge; keep it simple; do not build what is not needed yet.

**Example:** the same VAT formula in three controllers: move it to one method (DRY). A plugin system "for later" with one implementation: leave it out (YAGNI).

**Steps:** look for repeated knowledge and for code that serves no current requirement.
</details>

## Patterns

<details><summary><b>10. Singleton: implement it thread-safely.</b></summary>

```csharp
public sealed class Clock
{
    private static readonly Lazy<Clock> _instance = new(() => new Clock());
    public static Clock Instance => _instance.Value;
    private Clock() { }
}
```
In ASP.NET Core prefer `AddSingleton`: testable and no hidden global state.

**Steps:** private constructor blocks `new`; `Lazy<T>` creates the instance once, safely, on first access; `Instance` returns it.
</details>

<details><summary><b>11. Factory and Strategy?</b></summary>

**Factory** decides which concrete object to create. **Strategy** swaps an algorithm behind one interface.

```csharp
public interface IShippingCost { decimal For(decimal weight); }
public class Standard : IShippingCost { public decimal For(decimal w) => w * 1m; }
public class Express  : IShippingCost { public decimal For(decimal w) => w * 2.5m; }
```

**Steps:** define the interface, write one class per algorithm, let the caller receive an `IShippingCost`. A factory such as `type == "express" ? new Express() : new Standard()` picks which one.
</details>

<details><summary><b>12. Repository and Unit of Work? Do you need them with EF Core?</b></summary>

Repository hides data access behind a collection-like interface; Unit of Work commits several changes as one transaction. `DbSet` and `DbContext` already are these. An extra repository helps to keep queries in one place and isolate the domain, but a generic one often just hides useful EF features. Say it is a trade-off.

**Example**

```csharp
db.Orders.Add(order);          // 1. register changes
stock.Quantity -= 1;           // 2. another change
await db.SaveChangesAsync();   // 3. both commit, or neither
```

**Steps:** the context records both changes in memory; `SaveChangesAsync` writes them in one transaction.
</details>

<details><summary><b>13. Decorator, Adapter, Facade?</b></summary>

**Decorator** adds behaviour around the same interface (caching or logging repository; `Stream` wrappers). **Adapter** converts one interface to another. **Facade** gives a simple entry point to a complex subsystem.

**Example**

```csharp
using Stream file = File.Create("a.gz");
using var zip = new GZipStream(file, CompressionMode.Compress);   // decorator
zip.Write("hello"u8);
```
**Steps:** the zip stream is a `Stream` wrapping a `Stream`; it compresses, then passes bytes on.
</details>

<details><summary><b>14. Observer, Mediator, Builder?</b></summary>

**Observer:** subscribers are notified of changes (C# events, `IObservable<T>`). **Mediator:** objects talk through a mediator (MediatR; note that recent versions use a commercial license). **Builder:** construct complex objects step by step (`WebApplication.CreateBuilder`).

**Example**

```csharp
button.Click += (s, e) => Save();                 // observer
await mediator.Send(new CreateOrder(5));          // mediator
var app = WebApplication.CreateBuilder(args).Build();  // builder
```
**Steps and full examples:** [12-design-patterns.md](12-design-patterns.md).
</details>

<details><summary><b>15. Which patterns are already in ASP.NET Core?</b></summary>

Middleware pipeline = chain of responsibility. DI container = IoC. `ILoggerFactory`, `IHttpClientFactory` = factory. `IOptions<T>` = options pattern. Filters = cross-cutting hooks around actions.

**Example**

```csharp
app.Use(async (ctx, next) => { /* before */ await next(ctx); /* after */ });  // chain
builder.Services.Configure<SmtpOptions>(builder.Configuration.GetSection("Smtp")); // options
```
**Steps:** each middleware handles and passes on; configuration values are bound to a typed class you inject as `IOptions<SmtpOptions>`.
</details>

<details><summary><b>16. CQRS?</b></summary>

Separate the write model (commands) from the read model (queries). It can be just separate classes over one database; separate stores add eventual consistency and complexity.

**Example**

```csharp
record CreateOrder(int ProductId);        // command: writes through the domain model
record GetOrderSummary(int OrderId);      // query: reads a flat DTO directly
```
**Steps:** the command validates and saves; the query only projects data; each has its own handler.
</details>
