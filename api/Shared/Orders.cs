namespace ApiPractice.Shared;

public record Order(int Id, string Customer, decimal Amount, bool IsPaid);
public record CreateOrderRequest(string? Customer, decimal Amount);

// The application calls these two methods. Your Exercises/Orders.cs (or the solution) implements them.
public interface IOrdersSetup
{
    void AddServices(IServiceCollection services);
    void UseMiddleware(WebApplication app);
}
