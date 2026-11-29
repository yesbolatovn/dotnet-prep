# Architecture, testing, tools

## Architecture

<details><summary><b>1. Layered vs Clean architecture?</b></summary>

Layered: presentation, business, data, each depending downward. Clean/onion: the domain is at the centre and depends on nothing; infrastructure implements interfaces defined inside. Good for complex domains, overkill for simple CRUD.

**Example**

```text
MyApp.Domain          entities, rules            (references nothing)
MyApp.Application     use cases, interfaces      -> Domain
MyApp.Infrastructure  EF Core, email             -> Application
MyApp.Api             controllers, DI wiring     -> Application, Infrastructure
```
**Steps of a request:** controller, use case, domain rule, repository interface, EF implementation.
</details>

<details><summary><b>2. Monolith vs microservices?</b></summary>

Monolith: one deployable, simple operations and transactions. Microservices: independent deployment and scaling with network failures, data consistency and observability costs. A modular monolith is a good start.

**Example:** a shop starts as one app with `Orders`, `Catalog`, `Billing` modules that talk through interfaces. When `Catalog` needs far more instances than the rest, it becomes a separate service.

**Steps:** keep module boundaries clean, measure which part is under load, extract only that one.
</details>

<details><summary><b>3. How do services communicate?</b></summary>

Synchronous: HTTP/REST, gRPC (binary Protocol Buffers over HTTP/2). Asynchronous: queues and events (RabbitMQ, Kafka, Azure Service Bus): decoupled, absorbs spikes, eventually consistent.

**Example**

```text
Sync:  Orders --HTTP--> Payments           (caller waits; fails if Payments is down)
Async: Orders --OrderPlaced--> queue --> Email, Stock   (caller continues)
```

**Steps:** ask whether the caller needs the answer now; if not, publish a message.
</details>

<details><summary><b>4. At-least-once delivery, outbox, saga?</b></summary>

Messages can arrive twice, so consumers must be **idempotent**. **Outbox:** save data and the event in one DB transaction, publish afterwards. **Saga:** a sequence of local transactions with compensating actions.

**Example**

```csharp
if (await db.ProcessedMessages.AnyAsync(m => m.Id == message.Id)) return;  // 1. seen it?
Apply(message);                                                            // 2. do the work
db.ProcessedMessages.Add(new(message.Id));                                 // 3. remember
await db.SaveChangesAsync();   // 4. work and mark commit together (unique key on Id)
```

**Steps:** check, apply, record and save together, so a second delivery does nothing.
</details>

<details><summary><b>5. Resilience patterns?</b></summary>

Timeouts, retries with exponential backoff and jitter (only idempotent operations), circuit breaker, bulkhead, fallback.

**Circuit breaker steps:** (1) closed: calls pass. (2) Too many failures: open, fail immediately. (3) After a pause: half-open, try one. (4) Success closes it again.
</details>

<details><summary><b>6. Design a URL shortener (typical mini system design)</b></summary>

Clarify load and requirements. `POST /links` and `GET /{code}` (301/302). Store code to URL with a unique index; code from base62 of a sequence or random with collision check. Cache hot codes in Redis. Stateless API instances behind a load balancer. Click analytics through a queue. Mention rate limiting and URL validation.

**Example**

```text
POST /links { "url": "https://..." }  -> next id 125 -> base62 "21" -> save -> return /21
GET  /21                              -> cache, else database -> 302 to the long URL
```

**Steps:** (1) generate an id. (2) Encode it. (3) Store the pair. (4) On visit, look up and redirect.
</details>

<details><summary><b>7. Scale vertically or horizontally?</b></summary>

Bigger machine vs more machines. Horizontal needs stateless services (session and cache outside the process) and a load balancer.

**Example**

```text
Before: 1 server, sessions in memory
After:  load balancer -> 3 API instances -> shared Redis (sessions) -> database
```
**Steps:** move state out, add instances, add the balancer and health checks.
</details>

## Testing

<details><summary><b>8. Unit, integration, end-to-end?</b></summary>

Unit: one piece in isolation, fast, many. Integration: real parts together (`WebApplicationFactory`, a real database in a container via Testcontainers). E2E: the whole system, few. This is the test pyramid.

**Example**

```text
Unit:        PriceCalculator gives 90 for 100 with 10% off
Integration: POST /orders saves a row in a real test database
End-to-end:  a browser logs in, buys an item, sees the confirmation
```

**Steps:** each level includes more real parts, so it is slower and you write fewer of them.
</details>

<details><summary><b>9. Write a unit test</b></summary>

xUnit with Moq, Arrange-Act-Assert:

```csharp
public class OrderServiceTests
{
    [Fact]
    public async Task Pay_UnknownOrder_ReturnsFalse()
    {
        var repo = new Mock<IOrderRepository>();
        repo.Setup(r => r.FindAsync(5)).ReturnsAsync((Order?)null);
        var service = new OrderService(repo.Object);

        var result = await service.PayAsync(5);

        Assert.False(result);
        repo.Verify(r => r.SaveAsync(It.IsAny<Order>()), Times.Never);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Create_NonPositiveAmount_Throws(decimal amount) =>
        Assert.Throws<ArgumentException>(() => new Order(amount));
}
```

**Steps:** Arrange: make the mock return no order. Act: call `PayAsync`. Assert: result is false and nothing was saved. `[Theory]` runs one test with several inputs.
</details>

<details><summary><b>10. Mock vs stub vs fake? What is testable code?</b></summary>

Stub returns canned data; mock also verifies interactions; fake is a working lightweight implementation. Testable code receives its dependencies (including time: `TimeProvider`) instead of creating them.

**Example**

```csharp
public class Greeter(TimeProvider time)
{
    public string Greet() => time.GetLocalNow().Hour < 12 ? "Good morning" : "Hello";
}
// production: TimeProvider.System
// test: FakeTimeProvider (package Microsoft.Extensions.TimeProvider.Testing) set to a chosen time
```
**Steps:** inject the clock instead of calling `DateTime.Now`, so the test controls the time.
</details>

<details><summary><b>11. TDD and coverage?</b></summary>

Red, green, refactor. Coverage shows what ran, not that it was verified.

**Example:** (1) Write `Assert.Equal(6, Calc.Add(2, 4))`; it fails because `Add` is missing. (2) Write the simplest `Add`. (3) Clean up while the test stays green.

**Steps:** red, green, refactor.
</details>

## Git, delivery, cloud

<details><summary><b>12. merge vs rebase? reset vs revert?</b></summary>

Merge keeps history and adds a merge commit; rebase replays your commits for a linear history (do not rebase shared branches). `reset` moves the branch pointer (rewrites history); `revert` adds a commit that undoes another (safe on shared branches). Also know `stash`, `cherry-pick`, and how to resolve conflicts.

**Example**

```bash
git switch -c feature/login     # 1. branch
git commit -am "Add login"      # 2. commit
git fetch && git rebase origin/main   # 3. update before the pull request
git revert <sha>                # undo a pushed commit safely
```

**Steps:** branch, commit, rebase on the latest main; use `revert` for anything already shared.
</details>

<details><summary><b>13. Docker basics?</b></summary>

Image: immutable package; container: running instance. Use a multi-stage build: SDK image to build and publish, smaller ASP.NET runtime image to run. Configure through environment variables.

**Example**

```bash
docker build -t myapi .
docker run -p 8080:8080 -e ConnectionStrings__Db="..." myapi
```
**Steps:** build the image, start a container, map the port, pass configuration as an environment variable. Dockerfile: [13-technologies.md](13-technologies.md).
</details>

<details><summary><b>14. Kubernetes basics?</b></summary>

Pod (containers), Deployment (replicas and rollouts), Service (stable address), Ingress, ConfigMap/Secret, liveness and readiness probes.

**Example**

```yaml
apiVersion: apps/v1
kind: Deployment
metadata: { name: myapi }
spec:
  replicas: 3
  selector: { matchLabels: { app: myapi } }
  template:
    metadata: { labels: { app: myapi } }
    spec:
      containers:
        - name: myapi
          image: myapi:1.0
```
**Steps:** ask for 3 copies; Kubernetes creates the pods and replaces any that die.
</details>

<details><summary><b>15. CI/CD?</b></summary>

Every push builds and tests; delivery promotes the same artifact through environments; deploy with rolling, blue-green or canary, with rollback.

**Example**

```yaml
on: [push]
jobs:
  build:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v4
      - uses: actions/setup-dotnet@v4
        with: { dotnet-version: 8.0.x }
      - run: dotnet test
```
**Steps:** on each push, get the code, install .NET, run the tests; a failure blocks the merge.
</details>

<details><summary><b>16. Observability?</b></summary>

Logs, metrics, distributed traces (OpenTelemetry), alerts, correlation ids.

**Example:** an alert shows errors rising (metric), the trace shows the slow call is to Payments, and the log with the same correlation id shows the exception.

**Steps:** the metric says something is wrong, the trace says where, the log says why.
</details>

<details><summary><b>17. Agile/Scrum?</b></summary>

Sprints, backlog, planning, daily stand-up, review, retrospective. Have a real example of your own role.

**Example:** in a two-week sprint you plan five stories, report progress daily, demo on the last day, and agree one improvement in the retrospective. Replace this with your own story.

**Steps:** plan, build, show, improve.
</details>
