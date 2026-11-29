using System.Text.RegularExpressions;
using ApiPractice.Shared;
using Microsoft.AspNetCore.Mvc;

namespace ApiPractice.Solutions;

[ApiController]
[Route("stores")]
public partial class StoresController(IStoreRepository repository) : ControllerBase
{
    private const string CountryHeader = "X-Country-Code";
    private static readonly HashSet<string> Supported = new(StringComparer.OrdinalIgnoreCase) { "US", "GB", "DE", "KZ" };

    // \A and \z anchor the whole string ($ would accept a trailing newline).
    [GeneratedRegex(@"\A[^@\s]+@[^@\s.]+(\.[^@\s.]+)+\z")]
    private static partial Regex Email();

    [HttpGet]
    public async Task<IActionResult> GetStores()
    {
        if (CheckCountry(out var country) is { } error) return error;
        return Ok(await repository.GetByCountryAsync(country));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetStore(int id)
    {
        if (CheckCountry(out var country) is { } error) return error;
        var store = await repository.GetByIdAsync(id);
        if (store is null) return NotFound();
        if (store.CountryCode != country) return StatusCode(StatusCodes.Status403Forbidden);
        return Ok(store);
    }

    [HttpPost("{id:int}/customers")]
    public async Task<IActionResult> CreateCustomer(int id, CreateCustomerRequest request)
    {
        // 1. cheap checks first: no repository calls
        if (CheckCountry(out var country) is { } error) return error;
        if (string.IsNullOrWhiteSpace(request.Name)) return BadRequest("Name is required.");
        if (request.Email is null || !Email().IsMatch(request.Email)) return BadRequest("Email is invalid.");

        // 2. then data access, stopping at the first failure
        var store = await repository.GetByIdAsync(id);
        if (store is null) return NotFound();
        if (store.CountryCode != country) return StatusCode(StatusCodes.Status403Forbidden);
        if (await repository.CustomerExistsAsync(id, request.Email)) return BadRequest("Email already registered.");

        return Ok(await repository.AddCustomerAsync(id, request.Name, request.Email));
    }

    // Returns null when the header is fine. Note: Forbid() needs an authentication scheme,
    // so a plain 403 status code is used instead.
    private IActionResult? CheckCountry(out string country)
    {
        country = Request.Headers[CountryHeader].ToString().Trim().ToUpperInvariant();
        if (country.Length == 0) return Unauthorized();
        return Supported.Contains(country) ? null : StatusCode(StatusCodes.Status403Forbidden);
    }
}
