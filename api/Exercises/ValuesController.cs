using ApiPractice.Shared;
using Microsoft.AspNetCore.Mvc;

namespace ApiPractice.Exercises;

[ApiController]
[Route("values")]
public class ValuesController(IValueRepository repository) : ControllerBase
{
    private readonly IValueRepository _repository = repository;

    [HttpGet]
    public IActionResult Get()
    {
        return StatusCode(501);
    }
}
