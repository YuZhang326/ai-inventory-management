using Microsoft.AspNetCore.Mvc;

namespace AIInventory.API.Controllers;

[ApiController]
[Route("api/system")]
public class SystemController : ControllerBase
{
    [HttpGet("info")]
    public IActionResult GetInfo()
    {
        return Ok(new
        {
            Name = "AI-Powered Inventory Management System",
            Version = "0.1.0",
            Description = "An AI-powered inventory management system.",
            Status = "Running",
            Timestamp = DateTimeOffset.UtcNow
        });
    }
    
}