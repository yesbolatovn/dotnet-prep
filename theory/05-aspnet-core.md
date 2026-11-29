# ASP.NET Core and REST

## Pipeline and hosting

<details><summary><b>1. What is middleware? Why does order matter?</b></summary>

Components that handle the request in sequence; each can act before and after calling `next`, or short-circuit. Typical order: exception handler, HSTS/HTTPS redirect, static files, routing, CORS, authentication, authorization, endpoints. Authorization before authentication would see an anonymous user. `Use` continues the chain, `Run` ends it, `Map` branches.

```csharp
app.Use(async (context, next) =>
{
    var watch = Stopwatch.StartNew();
    await next(context);
    logger.LogInformation("{Path} took {Ms} ms", context.Request.Path, watch.ElapsedMilliseconds);
});
```

**Steps for the example:** (1) start a timer when the request arrives. (2) `next` runs the rest of the pipeline. (3) After it returns, log the duration.
</details>

<details><summary><b>2. Middleware vs filters?</b></summary>

Middleware sees every request and knows nothing about MVC. Filters run inside MVC and see action arguments and results. Filter order: authorization, resource, (model binding), action, exception, result.

**Example**

```csharp
public class LogActionFilter(ILogger<LogActionFilter> logger) : IActionFilter
{
    public void OnActionExecuting(ActionExecutingContext c) =>
        logger.LogInformation("args: {Count}", c.ActionArguments.Count);
    public void OnActionExecuted(ActionExecutedContext c) { }
}
// builder.Services.AddControllers(o => o.Filters.Add<LogActionFilter>());
```
**Steps:** model binding fills the arguments, the filter sees them, then the action runs. Middleware could not see them.
</details>

<details><summary><b>3. Kestrel?</b></summary>

The cross-platform web server built in. Often placed behind a reverse proxy or load balancer (IIS, Nginx, cloud gateway).

**Example**

```text
Client -> Nginx (TLS, load balancing) -> Kestrel -> middleware -> endpoint
```
**Steps:** the proxy accepts the public connection and forwards to Kestrel, which builds the `HttpContext`.
</details>

## Dependency injection

<details><summary><b>4. Service lifetimes? (certain to be asked)</b></summary>

- **Transient:** new instance every time requested.
- **Scoped:** one per request (scope). `DbContext` is scoped.
- **Singleton:** one for the application; must be thread-safe.

**Example**

```csharp
builder.Services.AddTransient<IEmailFormatter, EmailFormatter>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddSingleton<IClock, SystemClock>();
```
**Steps and runnable demo:** [10-dependency-injection.md](10-dependency-injection.md).
</details>

<details><summary><b>5. What is a captive dependency?</b></summary>

A singleton taking a scoped service in its constructor keeps it forever, sharing a `DbContext` across requests. Scope validation (on in Development) throws. Fix: inject `IServiceScopeFactory` and create a scope, or use `IDbContextFactory<T>`.

**Example**

```csharp
builder.Services.AddSingleton<ReportCache>();   // lives forever
builder.Services.AddScoped<AppDbContext>();     // lives per request
class ReportCache(AppDbContext db) { }          // wrong: keeps one context forever
```
**Steps:** the singleton is built once, captures a context, and every later request shares it.
</details>

<details><summary><b>6. Several implementations of one interface?</b></summary>

Injecting `IEnumerable<IThing>` gives all; injecting `IThing` gives the last registered. .NET 8 adds keyed services: `AddKeyedScoped<IThing, A>("a")` and `[FromKeyedServices("a")]`.

**Example**

```csharp
builder.Services.AddScoped<INotifier, EmailNotifier>();
builder.Services.AddScoped<INotifier, SmsNotifier>();
class Alerts(IEnumerable<INotifier> all)
{
    public void Send(string text) { foreach (var n in all) n.Send(text); }
}
```
**Steps:** register both, ask for the collection, call each.
</details>

## Configuration, logging, errors

<details><summary><b>7. How does configuration work?</b></summary>

Providers are layered, later ones win: `appsettings.json`, `appsettings.{Environment}.json`, user secrets (Development), environment variables, command line. Bind with the options pattern: `IOptions<T>` (read once), `IOptionsSnapshot<T>` (per request), `IOptionsMonitor<T>` (singleton with change notifications). Never commit secrets; use a secret store.

**Example**

```json
{ "Smtp": { "Host": "localhost", "Port": 25 } }
```
```csharp
class SmtpOptions { public string Host { get; set; } = ""; public int Port { get; set; } }
builder.Services.Configure<SmtpOptions>(builder.Configuration.GetSection("Smtp"));
class Mailer(IOptions<SmtpOptions> options) { string Host => options.Value.Host; }
```
**Steps:** put values in settings, bind the section to a class, inject it. The environment variable `Smtp__Host` overrides the file.
</details>

<details><summary><b>8. Logging good practice?</b></summary>

Use `ILogger<T>` with structured templates (`"Order {OrderId} failed"`), not string interpolation. Correct levels, a correlation id, no secrets or personal data.

**Example**

```csharp
logger.LogWarning("Order {OrderId} failed after {Attempts} attempts", id, attempts);
```
**Steps:** the template stays constant and the values are stored as fields, so you can search all logs for `OrderId = 42`.
</details>

<details><summary><b>9. Global error handling?</b></summary>

`IExceptionHandler` (.NET 8) or `UseExceptionHandler`, returning **ProblemDetails** (RFC 9457). Never return stack traces in production.

**Example**

```csharp
public class GlobalHandler(ILogger<GlobalHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext ctx, Exception ex, CancellationToken ct)
    {
        logger.LogError(ex, "Unhandled");                       // 1. log
        ctx.Response.StatusCode = 500;                          // 2. status
        await ctx.Response.WriteAsJsonAsync(
            new ProblemDetails { Title = "Server error", Status = 500 }, ct); // 3. safe body
        return true;                                            // 4. handled
    }
}
// builder.Services.AddExceptionHandler<GlobalHandler>(); builder.Services.AddProblemDetails();
// app.UseExceptionHandler();
```

**Steps:** (1) an exception escapes the endpoint. (2) The middleware calls the handler. (3) It logs, sets 500 and writes a safe body.
</details>

## Controllers, binding, validation

<details><summary><b>10. What does [ApiController] do?</b></summary>

Requires attribute routing, infers binding sources, and returns **400 automatically** when model validation fails, before your action runs. Non-nullable reference properties are treated as required when nullable is enabled. This matters if another check (such as 401 for a header) should come first.

**Example**

```csharp
public record CreateUser([Required] string? Name, [Range(18, 120)] int Age);
[HttpPost] public IActionResult Create(CreateUser user) => Ok();
```
**Steps:** send `{ "age": 5 }`: binding runs, validation fails twice, the framework returns 400 and `Create` never runs.
</details>

<details><summary><b>11. Binding sources?</b></summary>

`[FromRoute]`, `[FromQuery]`, `[FromBody]` (one per action), `[FromHeader]`, `[FromForm]`, `[FromServices]`.

**Example**

```csharp
[HttpPut("{id}")]
public IActionResult Update([FromRoute] int id, [FromQuery] bool notify,
    [FromHeader(Name = "X-User")] string user, [FromBody] UpdateOrder body) => NoContent();
```
**Steps:** for `PUT /orders/5?notify=true`, `id` comes from the path, `notify` from the query, `user` from the header, `body` from the JSON.
</details>

<details><summary><b>12. Validation options?</b></summary>

Data annotations, `IValidatableObject`, FluentValidation, or manual checks. Database rules (unique, foreign key) are still needed.

**Example**

```csharp
public class Booking : IValidatableObject
{
    public DateTime From { get; set; }
    public DateTime To { get; set; }
    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (To <= From) yield return new ValidationResult("To must be after From", [nameof(To)]);
    }
}
```
**Steps:** use it for rules that compare several properties.
</details>

<details><summary><b>13. Controllers vs Minimal APIs?</b></summary>

Minimal APIs: less ceremony, fast, endpoint filters (`app.MapGet("/x/{id}", (int id) => ...)`). Controllers: conventions, MVC filters, model binding features, suits large APIs. Both are fine.

**Example**

```csharp
// minimal API
app.MapGet("/users/{id:int}", async (int id, IUsers users) =>
    await users.FindAsync(id) is { } user ? Results.Ok(user) : Results.NotFound());
```
**Steps:** route gives `id`, DI gives `users`, the result chooses the status code.
</details>

<details><summary><b>14. Why DTOs instead of entities?</b></summary>

Avoid over-posting (client sets `IsAdmin`), leaking data, serialization cycles, and coupling the API contract to the database.

**Example**

```csharp
public record UserDto(int Id, string Name);   // no PasswordHash, no IsAdmin
var dto = new UserDto(user.Id, user.Name);
```
**Steps:** load the entity, copy only the safe fields, return the DTO.
</details>

## REST

<details><summary><b>15. Verbs and idempotency?</b></summary>

`GET` read (safe), `POST` create or process (**not** idempotent), `PUT` replace (idempotent), `PATCH` partial update (not necessarily idempotent), `DELETE` remove (idempotent).

**Example**

```http
POST   /orders        -> 201, twice creates two orders
PUT    /orders/5      -> same result if sent twice
DELETE /orders/5      -> 204, then 404; the state is the same
```

**Steps:** ask what happens if the client retries: if nothing new changes, the operation is idempotent.
</details>

<details><summary><b>16. Status codes to know</b></summary>

200 OK, 201 Created (with `Location`), 202 Accepted, 204 No Content, 301/302 redirect, 304 Not Modified, 400 bad input, **401 not authenticated**, **403 authenticated but not allowed**, 404 not found, 409 conflict, 412 precondition failed, 415 unsupported media type, 422 semantically invalid, 429 too many requests, 500 server error, 502 bad gateway, 503 unavailable, 504 gateway timeout.

**Example**

```text
No token                      -> 401
Valid token, not an admin     -> 403
Order 999 does not exist      -> 404
Paying an already paid order  -> 409
```

**Steps:** check in order: who are you, may you do this, does it exist, does its state allow it.
</details>

<details><summary><b>17. Good API design?</b></summary>

Nouns and plural resources (`/stores/1/customers`), correct verbs and codes, pagination, filtering, versioning, consistent errors, idempotency keys for retried payments, OpenAPI documentation.

**Example**

```http
GET /api/v1/stores/1/customers?page=2&count=20&sort=name
```
**Steps:** version, resource, parent id, child collection, then paging and sorting as query parameters.
</details>

## Security

<details><summary><b>18. Authentication vs authorization?</b></summary>

Who you are vs what you may do. Configure `AddAuthentication(...)`, then `[Authorize]`, roles, claims or **policies**.

**Example**

```csharp
[Authorize]                       // must be logged in
[Authorize(Roles = "Admin")]      // must have the role
builder.Services.AddAuthorization(o => o.AddPolicy("Adult", p => p.RequireClaim("adult", "true")));
```
**Steps:** authentication builds the user from the token or cookie; authorization checks it against the rule.
</details>

<details><summary><b>19. How does JWT work?</b></summary>

`header.payload.signature`, base64url. The server verifies signature, issuer, audience and expiry, with no session lookup. The payload is **readable**, not encrypted. Revocation is hard, so use short-lived access tokens plus refresh tokens.

**Example**

```text
1. Client sends name and password to /login
2. Server checks them and returns a signed token
3. Client sends: Authorization: Bearer <token>
4. Server validates signature and expiry, reads the claims
```

**Steps:** the server keeps no session; each request proves itself with the signature.
</details>

<details><summary><b>20. OAuth 2.0 vs OpenID Connect?</b></summary>

OAuth 2.0 is delegated authorization (access tokens). OIDC adds authentication on top (ID token). Web and mobile clients use authorization code flow with PKCE; services use client credentials.

**Example**

```text
"Sign in with Google":
1. App redirects the user to Google with a PKCE challenge
2. User logs in and consents
3. Google redirects back with a code
4. App exchanges code + verifier for an ID token (who) and access token (what)
```

**Steps:** the code alone is useless to a thief without the verifier.
</details>

<details><summary><b>21. CORS, CSRF, XSS, SQL injection?</b></summary>

- **CORS:** a browser rule; the server lists which other origins may read responses. Not a server-side security barrier.
- **CSRF:** another site makes the browser send your cookies. Antiforgery tokens, SameSite cookies.
- **XSS:** injected script. Encode output, use Content-Security-Policy.
- **SQL injection:** always parameterize.

**Example**

```csharp
// injectable
var sql = "SELECT * FROM Users WHERE Name = '" + name + "'";   // name = ' OR 1=1 --
// safe
command.CommandText = "SELECT * FROM Users WHERE Name = @name";
command.Parameters.Add(new SqlParameter("@name", name));
```
**Steps:** a parameter is sent as data, never as SQL text.
</details>

<details><summary><b>22. How are passwords stored?</b></summary>

Slow salted hashes (PBKDF2, bcrypt, Argon2), never encryption or plain SHA. ASP.NET Core Identity has this built in.

**Example**

```csharp
var hasher = new PasswordHasher<User>();
user.PasswordHash = hasher.HashPassword(user, password);                       // register
var result = hasher.VerifyHashedPassword(user, user.PasswordHash, attempt);    // login
```
**Steps:** hash with a random salt, store only the hash, verify the attempt against it.
</details>

## Performance and operations

<details><summary><b>23. Caching options?</b></summary>

`IMemoryCache` (per instance), `IDistributedCache` (Redis), `HybridCache` (both, with stampede protection), output caching, HTTP cache headers and ETags. Decide expiry and invalidation.

**Example**

```csharp
var product = await cache.GetOrCreateAsync($"product:{id}", async entry =>
{
    entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);
    return await repository.FindAsync(id);
});
```
**Steps:** look up the key; on a miss load, store with expiry, return.
</details>

<details><summary><b>24. Why IHttpClientFactory?</b></summary>

`new HttpClient()` per call exhausts sockets; one static client forever can miss DNS changes (unless `PooledConnectionLifetime` is set). The factory pools handlers and lets you add retries and timeouts (Polly / resilience handler).

**Example**

```csharp
builder.Services.AddHttpClient<GitHubClient>(c => c.BaseAddress = new Uri("https://api.github.com"));
class GitHubClient(HttpClient http) { }
```
**Steps:** register a typed client; the factory supplies an `HttpClient` with a pooled handler.
</details>

<details><summary><b>25. Background work, health checks, rate limiting?</b></summary>

`BackgroundService` / `IHostedService`; `AddHealthChecks` with liveness and readiness endpoints; built-in rate limiting middleware (`AddRateLimiter`).

**Example**

```csharp
builder.Services.AddRateLimiter(o => o.AddFixedWindowLimiter("api", w =>
    { w.PermitLimit = 100; w.Window = TimeSpan.FromMinutes(1); }));
app.UseRateLimiter();
app.MapGet("/data", () => "ok").RequireRateLimiting("api");
app.MapHealthChecks("/health");   // after builder.Services.AddHealthChecks()
```
**Steps:** the 101st request within a window is rejected (503 by default; set `RejectionStatusCode = 429`).
</details>

<details><summary><b>26. An endpoint is slow. What do you do?</b></summary>

Measure first (logs, tracing, APM). Check database: N+1, missing index, over-fetching. Check external calls, blocking on async, payload size and allocations. Then fix, cache, paginate, and measure again.

**Example:** `GET /orders` takes 4 s. (1) The trace shows 101 SQL queries. (2) That is N+1. (3) Replace with one projection and add paging. (4) Measure again.

**Steps:** measure, find the cause, change one thing, measure again.
</details>
