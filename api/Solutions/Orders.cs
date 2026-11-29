using System.Collections.Concurrent;
using ApiPractice.Shared;
using Microsoft.AspNetCore.Mvc;

namespace ApiPractice.Solutions;

public class OrdersSetup : IOrdersSetup
{
    // Singleton: the data lives in memory, so one instance must serve all requests.
    public void AddServices(IServiceCollection services) => services.AddSingleton<OrderStore>();

    public void UseMiddleware(WebApplication app) => app.Use(async (context, next) =>
    {
        var id = context.Request.Headers["X-Request-Id"].ToString();
        if (id.Length == 0) id = Guid.NewGuid().ToString("N");
        context.Response.Headers["X-Request-Id"] = id;   // set BEFORE the response starts
        await next();
    });
}

public enum PayResult { Paid, NotFound, AlreadyPaid }

public class OrderStore
{
    private readonly ConcurrentDictionary<int, Order> _orders = new();
    private int _lastId;

    public Order Add(string customer, decimal amount)
    {
        var order = new Order(Interlocked.Increment(ref _lastId), customer, amount, false);
        _orders[order.Id] = order;
        return order;
    }

    public Order? Find(int id) => _orders.GetValueOrDefault(id);

    public bool Remove(int id) => _orders.TryRemove(id, out _);

    // TryUpdate is a compare-and-swap: only one of two parallel payments can win.
    public PayResult Pay(int id, out Order? paid)
    {
        paid = null;
        while (_orders.TryGetValue(id, out var current))
        {
            if (current.IsPaid) return PayResult.AlreadyPaid;
            var updated = current with { IsPaid = true };
            if (_orders.TryUpdate(id, updated, current)) { paid = updated; return PayResult.Paid; }
        }
        return PayResult.NotFound;
    }
}

[ApiController]
[Route("orders")]
public class OrdersController(OrderStore store) : ControllerBase
{
    [HttpPost]
    public IActionResult Create(CreateOrderRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Customer)) return BadRequest("Customer is required.");
        if (request.Amount <= 0) return BadRequest("Amount must be positive.");
        var order = store.Add(request.Customer, request.Amount);
        return Created($"/orders/{order.Id}", order);
    }

    [HttpGet("{id:int}")]
    public IActionResult Get(int id) => store.Find(id) is { } order ? Ok(order) : NotFound();

    [HttpPost("{id:int}/pay")]
    public IActionResult Pay(int id) => store.Pay(id, out var paid) switch
    {
        PayResult.Paid => Ok(paid),
        PayResult.AlreadyPaid => Conflict("Order is already paid."),
        _ => NotFound()
    };

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id) => store.Remove(id) ? NoContent() : NotFound();
}
