using System.Net;
using System.Net.Http.Json;
using ApiPractice.Shared;

namespace ApiPractice.Tests;

public static class ApiTests
{
    private class NotStarted : Exception;

    private static int _passed, _failed, _todo;
    private static bool _useSolution;

    public static async Task<int> RunAsync(string? filter, bool useSolution)
    {
        _useSolution = useSolution;
        if (filter is null or "stores") await Stores();
        if (filter is null or "values") await Values();
        if (filter is null or "orders") await Orders();
        Console.WriteLine($"\nPassed {_passed}, failed {_failed}, not started {_todo}");
        return _failed == 0 && _passed + _todo > 0 ? 0 : 1;
    }

    // Each check gets a fresh application (and fresh data) on a random free port.
    private static async Task Check(string name, Func<HttpClient, IServiceProvider, Task> test)
    {
        try
        {
            await using var app = AppFactory.Create(_useSolution, quiet: true);
            app.Urls.Add("http://127.0.0.1:0");
            await app.StartAsync();
            using var client = new HttpClient { BaseAddress = new Uri(app.Urls.First()), Timeout = TimeSpan.FromSeconds(5) };
            await test(client, app.Services);
            _passed++; Console.WriteLine($"  PASS  {name}");
        }
        catch (NotStarted) { _todo++; Console.WriteLine($"  TODO  {name}"); }
        catch (Exception ex) { _failed++; Console.WriteLine($"  FAIL  {name}  ->  {ex.Message.Split('\n')[0]}"); }
    }

    private static async Task<HttpResponseMessage> Send(HttpClient client, HttpMethod method, string url,
        object? body = null, string? country = null, string? requestId = null)
    {
        var request = new HttpRequestMessage(method, url);
        if (body is not null) request.Content = JsonContent.Create(body);
        if (country is not null) request.Headers.Add("X-Country-Code", country);
        if (requestId is not null) request.Headers.Add("X-Request-Id", requestId);
        var response = await client.SendAsync(request);
        if (response.StatusCode == HttpStatusCode.NotImplemented) throw new NotStarted();
        return response;
    }

    private static void Expect(HttpResponseMessage r, int status, string label = "")
    {
        if ((int)r.StatusCode != status) throw new Exception($"{label} expected {status} but got {(int)r.StatusCode}".Trim());
    }

    private static void Calls(IServiceProvider services, params string[] expected)
    {
        var actual = ((InMemoryStoreRepository)services.GetRequiredService<IStoreRepository>()).Calls;
        if (!actual.SequenceEqual(expected))
            throw new Exception($"repository calls: expected [{string.Join(", ", expected)}] but got [{string.Join(", ", actual)}]");
    }

    private static async Task Stores()
    {
        Console.WriteLine("Stores");
        var valid = new CreateCustomerRequest("Bob", "bob@example.com");

        await Check("missing header -> 401, no calls", async (c, s) =>
        {
            Expect(await Send(c, HttpMethod.Get, "/stores"), 401, "list:");
            Expect(await Send(c, HttpMethod.Get, "/stores/1"), 401, "get:");
            Expect(await Send(c, HttpMethod.Post, "/stores/1/customers", valid), 401, "post:");
            Calls(s);
        });
        await Check("missing header wins over invalid body -> 401", async (c, s) =>
        {
            Expect(await Send(c, HttpMethod.Post, "/stores/1/customers", new { }), 401);
            Calls(s);
        });
        await Check("unsupported country -> 403, no calls", async (c, s) =>
        {
            Expect(await Send(c, HttpMethod.Get, "/stores", country: "XX"), 403);
            Calls(s);
        });
        await Check("list returns only that country (header case ignored)", async (c, s) =>
        {
            var r = await Send(c, HttpMethod.Get, "/stores", country: "us");
            Expect(r, 200);
            var stores = await r.Content.ReadFromJsonAsync<List<Store>>();
            if (stores!.Count != 2) throw new Exception($"expected 2 stores, got {stores.Count}");
            Calls(s, "GetByCountry");
        });
        await Check("get store -> 200 with one call", async (c, s) =>
        {
            var r = await Send(c, HttpMethod.Get, "/stores/3", country: "KZ");
            Expect(r, 200);
            if ((await r.Content.ReadFromJsonAsync<Store>())!.Name != "Almaty") throw new Exception("wrong store");
            Calls(s, "GetById");
        });
        await Check("unknown store -> 404", async (c, _) => Expect(await Send(c, HttpMethod.Get, "/stores/99", country: "US"), 404));
        await Check("store of another country -> 403", async (c, _) => Expect(await Send(c, HttpMethod.Get, "/stores/3", country: "US"), 403));

        await Check("invalid emails -> 400, no calls", async (c, s) =>
        {
            string?[] bad = [null, "", "abc", "a@b", "@b.com", "a@", "a@@b.com", "a b@c.com", "a@b..com", "a@.com", "a@b.com.", "Ann <a@b.com>", "a@b.com\n"];
            foreach (var email in bad)
                Expect(await Send(c, HttpMethod.Post, "/stores/1/customers", new CreateCustomerRequest("Bob", email), "US"), 400,
                    $"email {System.Text.Json.JsonSerializer.Serialize(email)}:");
            Calls(s);
        });
        await Check("blank name -> 400, no calls", async (c, s) =>
        {
            Expect(await Send(c, HttpMethod.Post, "/stores/1/customers", new CreateCustomerRequest(" ", "bob@example.com"), "US"), 400);
            Calls(s);
        });
        await Check("create -> 200 with customer, three calls", async (c, s) =>
        {
            var r = await Send(c, HttpMethod.Post, "/stores/1/customers", new CreateCustomerRequest("Bob", "first.last+tag@sub.example.co"), "US");
            Expect(r, 200);
            var customer = await r.Content.ReadFromJsonAsync<Customer>();
            if (customer!.Name != "Bob" || customer.StoreId != 1) throw new Exception("wrong customer in body");
            Calls(s, "GetById", "CustomerExists", "AddCustomer");
        });
        await Check("create in unknown store -> 404, one call", async (c, s) =>
        {
            Expect(await Send(c, HttpMethod.Post, "/stores/99/customers", valid, "US"), 404);
            Calls(s, "GetById");
        });
        await Check("create in another country's store -> 403", async (c, s) =>
        {
            Expect(await Send(c, HttpMethod.Post, "/stores/3/customers", valid, "US"), 403);
            Calls(s, "GetById");
        });
        await Check("duplicate email (any case) -> 400, nothing added", async (c, s) =>
        {
            Expect(await Send(c, HttpMethod.Post, "/stores/1/customers", new CreateCustomerRequest("Ann", "ANN@example.com"), "US"), 400);
            Calls(s, "GetById", "CustomerExists");
        });
    }

    private static async Task Values()
    {
        Console.WriteLine("Values");

        async Task Page(HttpClient c, string query, IEnumerable<int> expected)
        {
            var r = await Send(c, HttpMethod.Get, "/values" + query);
            Expect(r, 200, query);
            if (!r.Headers.TryGetValues("X-TOTAL-COUNT", out var total) || total.Single() != "53")
                throw new Exception("X-TOTAL-COUNT should be 53");
            var actual = await r.Content.ReadFromJsonAsync<int[]>();
            if (!actual!.SequenceEqual(expected))
                throw new Exception($"{query} expected [{string.Join(",", expected)}] got [{string.Join(",", actual!)}]");
        }

        await Check("defaults: first 10 ascending", (c, _) => Page(c, "", Enumerable.Range(1, 10)));
        await Check("second page", (c, _) => Page(c, "?page=2&count=5", Enumerable.Range(6, 5)));
        await Check("descending, case ignored", (c, _) => Page(c, "?order=DESC&count=3", [53, 52, 51]));
        await Check("last partial page", (c, _) => Page(c, "?page=6&count=10", [51, 52, 53]));
        await Check("past the end -> empty", (c, _) => Page(c, "?page=100", []));
        await Check("huge page does not overflow", (c, _) => Page(c, "?page=2147483647&count=100", []));
        await Check("bad parameters -> 400", async (c, _) =>
        {
            foreach (var q in new[] { "page=0", "page=-1", "count=0", "count=101", "order=up", "page=abc", "count=1.5" })
                Expect(await Send(c, HttpMethod.Get, "/values?" + q), 400, q);
        });
    }

    private static async Task Orders()
    {
        Console.WriteLine("Orders");
        var valid = new CreateOrderRequest("Ann", 10.5m);

        async Task<Order> Create(HttpClient c)
        {
            var r = await Send(c, HttpMethod.Post, "/orders", valid);
            Expect(r, 201, "create:");
            return (await r.Content.ReadFromJsonAsync<Order>())!;
        }

        await Check("create -> 201 with Location, then readable", async (c, _) =>
        {
            var r = await Send(c, HttpMethod.Post, "/orders", valid);
            Expect(r, 201);
            var order = (await r.Content.ReadFromJsonAsync<Order>())!;
            if (r.Headers.Location?.ToString() != $"/orders/{order.Id}") throw new Exception("wrong Location header");
            Expect(await Send(c, HttpMethod.Get, $"/orders/{order.Id}"), 200, "get:");
        });
        await Check("validation -> 400", async (c, _) =>
        {
            Expect(await Send(c, HttpMethod.Post, "/orders", new CreateOrderRequest("", 1)), 400, "blank customer:");
            Expect(await Send(c, HttpMethod.Post, "/orders", new CreateOrderRequest("Ann", 0)), 400, "zero amount:");
        });
        await Check("unknown id -> 404", async (c, _) =>
        {
            await Create(c);
            Expect(await Send(c, HttpMethod.Get, "/orders/999"), 404, "get:");
            Expect(await Send(c, HttpMethod.Post, "/orders/999/pay"), 404, "pay:");
            Expect(await Send(c, HttpMethod.Delete, "/orders/999"), 404, "delete:");
        });
        await Check("pay once -> 200, twice -> 409", async (c, _) =>
        {
            var order = await Create(c);
            var r = await Send(c, HttpMethod.Post, $"/orders/{order.Id}/pay");
            Expect(r, 200);
            if (!(await r.Content.ReadFromJsonAsync<Order>())!.IsPaid) throw new Exception("isPaid should be true");
            Expect(await Send(c, HttpMethod.Post, $"/orders/{order.Id}/pay"), 409);
        });
        await Check("delete -> 204, then 404", async (c, _) =>
        {
            var order = await Create(c);
            Expect(await Send(c, HttpMethod.Delete, $"/orders/{order.Id}"), 204);
            Expect(await Send(c, HttpMethod.Get, $"/orders/{order.Id}"), 404);
        });
        await Check("200 parallel creates give unique ids", async (c, _) =>
        {
            var orders = await Task.WhenAll(Enumerable.Range(0, 200).Select(_ => Create(c)));
            if (orders.Select(o => o.Id).Distinct().Count() != 200) throw new Exception("duplicate ids");
        });
        await Check("X-Request-Id is echoed or generated", async (c, _) =>
        {
            await Send(c, HttpMethod.Post, "/orders", valid);   // reports TODO while not implemented
            var echoed = await Send(c, HttpMethod.Get, "/orders/1", requestId: "abc-123");
            if (!echoed.Headers.TryGetValues("X-Request-Id", out var a) || a.Single() != "abc-123") throw new Exception("not echoed");
            var generated = await Send(c, HttpMethod.Get, "/orders/1");
            if (!generated.Headers.TryGetValues("X-Request-Id", out var b) || b.Single().Length == 0) throw new Exception("not generated");
        });
    }
}
