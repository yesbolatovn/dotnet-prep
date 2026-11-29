namespace ApiPractice.Shared;

public record Store(int Id, string Name, string CountryCode);
public record Customer(int Id, int StoreId, string Name, string Email);

// Nullable on purpose: see question 3 in TASKS.md.
public record CreateCustomerRequest(string? Name, string? Email);

public interface IStoreRepository
{
    Task<IReadOnlyList<Store>> GetByCountryAsync(string countryCode);  // upper-case code
    Task<Store?> GetByIdAsync(int id);
    Task<bool> CustomerExistsAsync(int storeId, string email);        // ignores case
    Task<Customer> AddCustomerAsync(int storeId, string name, string email);
}

public class InMemoryStoreRepository : IStoreRepository
{
    private readonly List<Store> _stores = [new(1, "Austin", "US"), new(2, "Boston", "US"), new(3, "Almaty", "KZ")];
    private readonly List<Customer> _customers = [new(1, 1, "Ann", "ann@example.com")];

    // Every repository call is recorded so the tests can check for unnecessary ones.
    public List<string> Calls { get; } = new();

    public Task<IReadOnlyList<Store>> GetByCountryAsync(string countryCode)
    {
        Calls.Add("GetByCountry");
        return Task.FromResult<IReadOnlyList<Store>>(_stores.Where(s => s.CountryCode == countryCode).ToList());
    }

    public Task<Store?> GetByIdAsync(int id)
    {
        Calls.Add("GetById");
        return Task.FromResult(_stores.FirstOrDefault(s => s.Id == id));
    }

    public Task<bool> CustomerExistsAsync(int storeId, string email)
    {
        Calls.Add("CustomerExists");
        return Task.FromResult(_customers.Any(c => c.StoreId == storeId && string.Equals(c.Email, email, StringComparison.OrdinalIgnoreCase)));
    }

    public Task<Customer> AddCustomerAsync(int storeId, string name, string email)
    {
        Calls.Add("AddCustomer");
        var customer = new Customer(_customers.Count + 1, storeId, name, email);
        _customers.Add(customer);
        return Task.FromResult(customer);
    }
}
