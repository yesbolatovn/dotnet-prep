using ApiPractice.Shared;
using Microsoft.AspNetCore.Mvc;

namespace ApiPractice.Exercises;

[ApiController]
[Route("stores")]
public class StoresController(IStoreRepository repository) : ControllerBase
{
    private readonly IStoreRepository _repository = repository;

    [HttpGet]
    public async Task<IActionResult> GetStores()
    {
        await Task.CompletedTask;     // remove when you implement
        return StatusCode(501);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetStore(int id)
    {
        await Task.CompletedTask;
        return StatusCode(501);
    }

    [HttpPost("{id:int}/customers")]
    public async Task<IActionResult> CreateCustomer(int id, CreateCustomerRequest request)
    {
        await Task.CompletedTask;
        return StatusCode(501);
    }
}
