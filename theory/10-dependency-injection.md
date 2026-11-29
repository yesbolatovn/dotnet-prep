# Dependency injection (DI) in depth

**To run any example:** `dotnet new web -o ~/try-di`, replace `Program.cs` with the code, then `dotnet run`.

## What is it?

A class **receives** the objects it needs instead of creating them itself. The **container** (`IServiceCollection` to register, `IServiceProvider` to resolve) creates and connects them.

Why: loose coupling, easy testing, one place to change an implementation, managed lifetimes and disposal.

Interview one-liner: *"DI is how I apply the dependency inversion principle: classes depend on interfaces, and the container supplies the implementations through the constructor."*

## Example 1: from tight coupling to DI

Without DI, `OrderService` cannot be tested without sending real email:

```csharp
public class OrderService
{
    private readonly SmtpSender _sender = new SmtpSender();   // hard-wired
}
```

With DI:

```csharp
var services = new ServiceCollection();
services.AddTransient<IMessageSender, EmailSender>();   // step 3
services.AddTransient<OrderService>();

using var provider = services.BuildServiceProvider();   // step 4
var orders = provider.GetRequiredService<OrderService>();
orders.Place("Book");

public interface IMessageSender                          // step 1
{
    void Send(string text);
}

public class EmailSender : IMessageSender
{
    public void Send(string text) => Console.WriteLine($"Email: {text}");
}

public class OrderService(IMessageSender sender)          // step 2
{
    public void Place(string item) => sender.Send($"Order placed: {item}");
}
```

Output: `Email: Order placed: Book`

**Steps**
1. Define an interface for what is needed (`IMessageSender`).
2. Ask for it in the constructor. `OrderService` does not know which class it gets.
3. Register: "when someone needs `IMessageSender`, create an `EmailSender`".
4. Build the provider and resolve the top object. The container sees the constructor, creates `EmailSender` first, then `OrderService`.

To switch to SMS you change **one registration line**. In a test you pass a fake: `new OrderService(new FakeSender())`.

## Example 2: see the three lifetimes

```csharp
var services = new ServiceCollection();
services.AddTransient<TransientId>();
services.AddScoped<ScopedId>();
services.AddSingleton<SingletonId>();
using var provider = services.BuildServiceProvider();

for (int request = 1; request <= 2; request++)                 // step 1
{
    using var scope = provider.CreateScope();
    var sp = scope.ServiceProvider;
    for (int i = 0; i < 2; i++)                                // step 2
        Console.WriteLine($"request {request}: " +
            $"transient {sp.GetRequiredService<TransientId>().Id}, " +
            $"scoped {sp.GetRequiredService<ScopedId>().Id}, " +
            $"singleton {sp.GetRequiredService<SingletonId>().Id}");
}

public abstract class HasId
{
    private static int _next;
    public int Id { get; } = Interlocked.Increment(ref _next);  // step 3
}
public class TransientId : HasId;
public class ScopedId : HasId;
public class SingletonId : HasId;
```

Output:
```
request 1: transient 1, scoped 2, singleton 3
request 1: transient 4, scoped 2, singleton 3
request 2: transient 5, scoped 6, singleton 3
request 2: transient 7, scoped 6, singleton 3
```

**Steps**
1. Each loop creates a scope. In ASP.NET Core the framework does this once per HTTP request.
2. Resolve each service twice inside the scope.
3. Every new instance takes the next number, so equal numbers mean the same object.

Result: **transient** changes every time, **scoped** is the same within a request, **singleton** never changes.

| Lifetime | Typical use |
|---|---|
| Transient | light, stateless helpers |
| Scoped | `DbContext`, per-request data |
| Singleton | caches, configuration, clients that are thread-safe |

## In an ASP.NET Core app

```csharp
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<IGreeter, Greeter>();   // register BEFORE Build

var app = builder.Build();
app.MapGet("/hello/{name}", (string name, IGreeter greeter) => greeter.Greet(name));
app.Run();

public interface IGreeter { string Greet(string name); }
public class Greeter : IGreeter { public string Greet(string name) => $"Hello, {name}"; }
```

**Steps:** register on `builder.Services`, build the app, then list the service as a parameter (minimal API) or constructor argument (controller). Open `/hello/Ann` on the address shown in the console.

## Follow-up questions

<details><summary><b>Constructor, property or method injection?</b></summary>

Constructor injection is the default: dependencies are visible and the object is never half-built. The built-in container does not do property injection. Method injection: parameters of minimal API handlers, middleware `InvokeAsync`, or `[FromServices]`.
</details>

<details><summary><b>Captive dependency: what is it?</b></summary>

A singleton holding a scoped service. The scoped object then lives forever. Fix: inject `IServiceScopeFactory`:

```csharp
public class CleanupJob(IServiceScopeFactory factory)
{
    public void Run()
    {
        using var scope = factory.CreateScope();                       // 1. new scope
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>(); // 2. fresh DbContext
        // 3. work; the scope disposes the DbContext at the end
    }
}
```
</details>

<details><summary><b>What is the Service Locator anti-pattern?</b></summary>

Passing `IServiceProvider` around and calling `GetService` inside business code. Dependencies become hidden and errors appear at run time.
</details>

<details><summary><b>Who disposes services?</b></summary>

The container disposes the `IDisposable` instances it created, when their scope (or the application, for singletons) ends. It does not dispose an instance you created and registered yourself.
</details>

<details><summary><b>A constructor has nine dependencies. Problem?</b></summary>

Usually the class does too much (single responsibility). Split it.
</details>

<details><summary><b>What if a dependency is not registered or is circular?</b></summary>

Resolving throws `InvalidOperationException`. In Development, ASP.NET Core validates registrations at build time, so you see it on startup.
</details>
