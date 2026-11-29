using ApiPractice.Shared;
using Microsoft.AspNetCore.Mvc;

namespace ApiPractice.Solutions;

[ApiController]
[Route("values")]
public class ValuesController(IValueRepository repository) : ControllerBase
{
    [HttpGet]
    public IActionResult Get([FromQuery] int page = 1, [FromQuery] int count = 10, [FromQuery] string order = "asc")
    {
        if (page < 1) return BadRequest("page must be at least 1.");
        if (count is < 1 or > 100) return BadRequest("count must be between 1 and 100.");

        bool descending = order.Equals("desc", StringComparison.OrdinalIgnoreCase);
        if (!descending && !order.Equals("asc", StringComparison.OrdinalIgnoreCase))
            return BadRequest("order must be asc or desc.");

        var all = repository.GetAll().ToList();
        Response.Headers["X-TOTAL-COUNT"] = all.Count.ToString();

        var sorted = descending ? all.OrderDescending() : all.Order();
        // long avoids int overflow for a huge page number
        int skip = (int)Math.Min((page - 1L) * count, all.Count);
        return Ok(sorted.Skip(skip).Take(count));
    }
}
