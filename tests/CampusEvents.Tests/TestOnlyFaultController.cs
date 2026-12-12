using Microsoft.AspNetCore.Mvc;

namespace CampusEvents.Tests;

[ApiController]
[Route("__test-only/fault")]
public sealed class TestOnlyFaultController : ControllerBase
{
    [HttpGet]
    public IActionResult Index()
    {
        throw new InvalidOperationException("sensitive-detail-xyz");
    }
}
