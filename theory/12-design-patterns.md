# Design patterns with examples

**To run any example:** `dotnet new console -o ~/try-patterns`, replace `Program.cs` with the code, then `dotnet run`.

Three families: **creational** (how objects are made), **structural** (how they are composed), **behavioural** (how they talk).

For each, be able to say: the problem, the solution, and where you saw it in .NET.

## Singleton (creational): exactly one instance

```csharp
Console.WriteLine(ReferenceEquals(Config.Instance, Config.Instance)); // True

public sealed class Config
{
    private static readonly Lazy<Config> _instance = new(() => new Config()); // 2
    public static Config Instance => _instance.Value;                        // 3
    private Config() { }                                                     // 1
}
```

**Steps:** (1) private constructor so nobody else can create it; (2) `Lazy<T>` creates it once, thread-safely, on first use; (3) expose it through a static property. Downside: global state, hard to test. In ASP.NET Core use `AddSingleton`.

## Factory (creational): choose the class in one place

```csharp
Console.WriteLine(NotifierFactory.Create("sms").Send("Hi"));   // SMS: Hi

public interface INotifier { string Send(string text); }        // 1
public class EmailNotifier : INotifier { public string Send(string t) => $"Email: {t}"; }  // 2
public class SmsNotifier : INotifier { public string Send(string t) => $"SMS: {t}"; }

public static class NotifierFactory                             // 3
{
    public static INotifier Create(string channel) => channel switch
    {
        "email" => new EmailNotifier(),
        "sms" => new SmsNotifier(),
        _ => throw new ArgumentException($"Unknown channel {channel}")
    };
}
```

**Steps:** (1) common interface; (2) concrete classes; (3) one method decides which to build. Callers never use `new` on concrete types. In .NET: `ILoggerFactory`, `IHttpClientFactory`.

## Builder (creational): construct step by step

```csharp
var mail = new EmailBuilder().To("ann@example.com").Subject("Report").Build();
Console.WriteLine(mail);   // Email { To = ann@example.com, Subject = Report }

public record Email(string To, string Subject);

public class EmailBuilder
{
    private string _to = "", _subject = "";
    public EmailBuilder To(string to) { _to = to; return this; }            // 1
    public EmailBuilder Subject(string s) { _subject = s; return this; }
    public Email Build() => _to.Length == 0                                 // 2
        ? throw new InvalidOperationException("Recipient is required")
        : new Email(_to, _subject);
}
```

**Steps:** (1) each method sets one part and returns `this` for chaining; (2) `Build` validates and creates. In .NET: `StringBuilder`, `WebApplication.CreateBuilder`.

## Strategy (behavioural): swap the algorithm

```csharp
var cart = new Checkout(new PercentDiscount(10));
Console.WriteLine(cart.Total(200m));                 // 180
Console.WriteLine(new Checkout(new NoDiscount()).Total(200m)); // 200

public interface IDiscount { decimal Apply(decimal price); }          // 1
public class NoDiscount : IDiscount { public decimal Apply(decimal p) => p; }
public class PercentDiscount(int percent) : IDiscount                 // 2
{
    public decimal Apply(decimal p) => p - p * percent / 100;
}
public class Checkout(IDiscount discount)                             // 3
{
    public decimal Total(decimal price) => discount.Apply(price);
}
```

**Steps:** (1) interface for the varying behaviour; (2) one class per variant; (3) the user receives one. A new discount needs no change in `Checkout` (open/closed).

## Decorator (structural): add behaviour without editing

```csharp
IRepository repo = new CachingRepository(new SlowRepository());   // 3
Console.WriteLine(repo.Get(1));   // prints "loading 1", then Item 1
Console.WriteLine(repo.Get(1));   // only Item 1 (cached)

public interface IRepository { string Get(int id); }              // 1

public class SlowRepository : IRepository
{
    public string Get(int id) { Console.WriteLine($"loading {id}"); return $"Item {id}"; }
}

public class CachingRepository(IRepository inner) : IRepository   // 2
{
    private readonly Dictionary<int, string> _cache = new();
    public string Get(int id) =>
        _cache.TryGetValue(id, out var hit) ? hit : _cache[id] = inner.Get(id);
}
```

**Steps:** (1) one interface; (2) the decorator implements it and wraps another; (3) stack them. In .NET: `GZipStream` around `FileStream`, `HttpClient` delegating handlers.

## Adapter (structural): make an incompatible class fit

```csharp
ITemperature sensor = new SensorAdapter(new OldSensor());
Console.WriteLine(sensor.Celsius());   // 100

public class OldSensor { public double Fahrenheit() => 212; }   // existing, cannot change
public interface ITemperature { double Celsius(); }             // what our code expects
public class SensorAdapter(OldSensor old) : ITemperature
{
    public double Celsius() => (old.Fahrenheit() - 32) * 5 / 9; // translate
}
```

**Steps:** define the interface you want, wrap the old class, convert inside.

## Observer (behavioural): notify subscribers

```csharp
var shop = new Shop();
shop.OrderPlaced += id => Console.WriteLine($"email for {id}");   // 2
shop.OrderPlaced += id => Console.WriteLine($"audit for {id}");
shop.Place(7);

public class Shop
{
    public event Action<int>? OrderPlaced;                        // 1
    public void Place(int id) => OrderPlaced?.Invoke(id);         // 3
}
```

**Steps:** (1) publisher declares an event; (2) subscribers attach; (3) publisher raises it without knowing who listens. Unsubscribe (`-=`) to avoid leaks.

## Chain of responsibility (behavioural): the middleware idea

```csharp
Func<string, string> handler = request => $"handled {request}";   // 1. last link

handler = Wrap(handler, "auth");                                  // 2. wrap it
handler = Wrap(handler, "log");
Console.WriteLine(handler("GET /"));   // log > auth > handled GET /

static Func<string, string> Wrap(Func<string, string> next, string name) =>
    request => $"{name} > {next(request)}";                       // 3. do work, call next
```

**Steps:** each link does something and passes to the next, or stops. ASP.NET Core middleware works this way: the **last one wrapped runs first**.

## Repository and Unit of Work

```csharp
public interface IOrderRepository
{
    Task<Order?> FindAsync(int id);
    void Add(Order order);
}
public interface IUnitOfWork
{
    Task SaveChangesAsync();
}
```

**Steps:** the service asks the repository for objects, changes them, then calls `SaveChangesAsync` once so all changes commit together. With EF Core, `DbSet` and `DbContext` already play these roles.

## CQRS and Mediator

```csharp
var handler = new CreateUserHandler();
Console.WriteLine(handler.Handle(new CreateUser("Ann")));   // 1

public record CreateUser(string Name);                      // command: changes data
public record GetUser(int Id);                              // query: only reads

public class CreateUserHandler
{
    private int _lastId;
    public int Handle(CreateUser command) => ++_lastId;
}
```

**Steps:** each request is a small object with its own handler. A mediator library (MediatR) finds the handler, so the controller only calls `mediator.Send(command)`.

## Quick check

<details><summary><b>Strategy vs Factory?</b></summary>

Factory is about **creating** the right object; Strategy is about **behaving** differently. They are often used together.
</details>

<details><summary><b>Decorator vs inheritance?</b></summary>

Decorators combine at run time in any order without a class for every combination.
</details>

<details><summary><b>Which pattern have you used? (prepare your own answer)</b></summary>

Pick two from your real work: the problem, why that pattern, and what it cost.
</details>
