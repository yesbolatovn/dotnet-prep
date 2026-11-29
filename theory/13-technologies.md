# Technologies in the .NET ecosystem

For each: what it is, when to use it, an example. You need to know **what problem it solves**. Claim hands-on experience only where you have it.

The snippets here show the shape of the API and need the NuGet package named; they are not complete programs.

## Web and communication

### gRPC (`Grpc.AspNetCore`)
Fast service-to-service calls using binary Protocol Buffers over HTTP/2.

```protobuf
service Greeter { rpc SayHello (HelloRequest) returns (HelloReply); }
message HelloRequest { string name = 1; }
message HelloReply   { string text = 1; }
```
**Steps:** describe the contract in `.proto`, the build generates C# classes, implement the server method, call it with the generated client. Use inside your system; browsers need gRPC-Web.

### SignalR (built into ASP.NET Core)
Real-time server push (chat, live dashboards); uses WebSockets with fallbacks.

```csharp
public class ChatHub : Hub
{
    public Task Send(string message) => Clients.All.SendAsync("Receive", message);
}
// Program.cs: builder.Services.AddSignalR();  app.MapHub<ChatHub>("/chat");
```
**Steps:** client connects to `/chat`, calls `Send`, the hub pushes `Receive` to every connected client. Several servers need a backplane (Redis).

### GraphQL (Hot Chocolate)
One endpoint; the client chooses the fields: `{ user(id: 1) { name orders { total } } }`. Avoids over- and under-fetching; caching and query cost control are harder than with REST.

### OpenAPI / Swagger
Machine-readable API description used for documentation and client generation. **Steps:** `AddOpenApi()` and `MapOpenApi()` (.NET 9+), or Swashbuckle on earlier versions.

## Data

### Dapper (`Dapper`)
```csharp
var users = await connection.QueryAsync<User>(
    "SELECT Id, Name FROM Users WHERE Country = @country", new { country = "KZ" });
```
**Steps:** write SQL, pass parameters as an object (safe from injection), get mapped objects.

### Redis (`StackExchange.Redis`)
In-memory key-value store: cache, sessions, rate limits, distributed locks.

```csharp
var cached = await db.StringGetAsync($"product:{id}");          // 1. look in the cache
if (cached.HasValue) return JsonSerializer.Deserialize<Product>((string)cached!);

var product = await repository.FindAsync(id);                   // 2. miss: load from DB
await db.StringSetAsync($"product:{id}",                        // 3. store with expiry
    JsonSerializer.Serialize(product), TimeSpan.FromMinutes(5));
return product;
```
This is the **cache-aside** pattern. On update, delete the key.

## Messaging

### RabbitMQ / Azure Service Bus vs Kafka
- **RabbitMQ, Service Bus:** a message queue. A consumer takes a message and acknowledges it; then it is gone. Good for tasks and commands.
- **Kafka:** a durable log split into partitions. Consumers track their position and can re-read. Good for high-volume event streams.

Example flow with **MassTransit** (a library over brokers; check its license for the version you use):

```csharp
public record OrderPlaced(int OrderId);

public class SendReceipt : IConsumer<OrderPlaced>
{
    public Task Consume(ConsumeContext<OrderPlaced> context)
    {
        Console.WriteLine($"receipt for {context.Message.OrderId}");
        return Task.CompletedTask;
    }
}
// producer: await publishEndpoint.Publish(new OrderPlaced(42));
```
**Steps:** the API saves the order, publishes an event, responds at once; the consumer works later. Make consumers **idempotent**: messages can repeat. Failed messages go to a dead-letter queue.

## Background jobs

### BackgroundService (built in)
```csharp
public class Heartbeat(ILogger<Heartbeat> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(30));  // 1. schedule
        while (await timer.WaitForNextTickAsync(stoppingToken))         // 2. wait
            logger.LogInformation("alive");                             // 3. work
    }
}
// Program.cs: builder.Services.AddHostedService<Heartbeat>();
```
**Hangfire** or **Quartz.NET** add persistence, retries, schedules and a dashboard.

## Common libraries

### FluentValidation
```csharp
public class UserValidator : AbstractValidator<User>
{
    public UserValidator()
    {
        RuleFor(u => u.Name).NotEmpty();
        RuleFor(u => u.Age).InclusiveBetween(18, 120);
    }
}
```
**Steps:** declare rules, call `validator.Validate(user)`, return 400 with `result.Errors`.

### MediatR
```csharp
public record GetUser(int Id) : IRequest<User>;
public class GetUserHandler(IUsers users) : IRequestHandler<GetUser, User>
{
    public Task<User> Handle(GetUser request, CancellationToken ct) => users.FindAsync(request.Id, ct);
}
// controller: var user = await mediator.Send(new GetUser(5));
```
**Steps:** request object, one handler, `Send` finds it. Recent versions are commercially licensed.

### Mapping (AutoMapper, Mapperly)
Copies entity to DTO. AutoMapper configures at run time (recent versions are commercial); Mapperly generates the code at compile time; hand-written mapping is also fine.

### Polly / resilience
```csharp
builder.Services.AddHttpClient<WeatherClient>()
       .AddStandardResilienceHandler();   // Microsoft.Extensions.Http.Resilience
```
**Steps:** every call gets timeouts, retries with backoff, and a circuit breaker. Be careful retrying non-idempotent requests.

### Logging and monitoring
**Serilog** (structured logs), **OpenTelemetry** (traces, metrics), viewed in Seq, Grafana, Application Insights.

```csharp
logger.LogInformation("Order {OrderId} paid by {UserId}", orderId, userId);
```
**Steps:** named placeholders become searchable fields.

## Testing

**xUnit / NUnit** (tests), **Moq / NSubstitute** (mocks), **WebApplicationFactory** (in-memory API tests), **Testcontainers** (real database in Docker).

```csharp
public class ApiTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task Health_returns_ok()
    {
        var client = factory.CreateClient();              // 1. app runs in memory
        var response = await client.GetAsync("/health");  // 2. real HTTP pipeline
        response.EnsureSuccessStatusCode();               // 3. assert
    }
}
```

## Deployment

### Docker
```dockerfile
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
RUN dotnet publish -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
ENTRYPOINT ["dotnet", "MyApi.dll"]
```
**Steps:** the large SDK image compiles; only the published output is copied into the small runtime image. `docker build -t myapi .` then `docker run -p 8080:8080 myapi`.

### Also worth one sentence each
- **Kubernetes:** runs and scales containers.
- **CI/CD:** GitHub Actions, Azure DevOps, GitLab CI.
- **Cloud:** Azure App Service, Functions, Service Bus, Key Vault (or AWS equivalents).
- **Blazor:** web UI in C#. **MAUI:** cross-platform desktop and mobile.
- **.NET Aspire:** local orchestration and observability for distributed apps.
- **API gateway (YARP, Ocelot):** one entry point for routing, auth, rate limits.
- **Identity providers:** ASP.NET Core Identity, Keycloak, Microsoft Entra ID.
