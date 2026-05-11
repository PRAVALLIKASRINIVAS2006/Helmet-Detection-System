using Microsoft.AspNetCore.Mvc;
using TrafficAI.API.Data;
using TrafficAI.API.Models;

namespace TrafficAI.API.Controllers
{

[ApiController]
[Route("api/[controller]")]

public class ViolationController : ControllerBase
{

private readonly TrafficDbContext _context;

public ViolationController(TrafficDbContext context)
{
_context = context;
}

[HttpPost]

public IActionResult SaveViolation(HelmetViolation violation)
{

violation.ViolationType = "No Helmet";

_context.Add(violation);

_context.SaveChanges();

return Ok(violation);

}

}
}