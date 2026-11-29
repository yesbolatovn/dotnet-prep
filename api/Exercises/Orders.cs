using ApiPractice.Shared;
using Microsoft.AspNetCore.Mvc;

namespace ApiPractice.Exercises;

public class OrdersSetup : IOrdersSetup
{
    public void AddServices(IServiceCollection services)
    {
        // TODO: register your order store / service with the right lifetime
    }

    public void UseMiddleware(WebApplication app)
    {
        // TODO: add the X-Request-Id middleware
    }
}

[ApiController]
[Route("orders")]
public class OrdersController : ControllerBase
{
    // TODO: inject your store and add the four endpoints. This placeholder can be replaced.
    [HttpPost]
    public IActionResult Create(CreateOrderRequest request) => StatusCode(501);
}
