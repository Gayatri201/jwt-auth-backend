using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/dashboard")]
public class DashboardController : ControllerBase
{
    [Authorize]
    [HttpGet]
    public IActionResult GetDashboard()
    {
        return Ok(new
        {
            message = "Welcome to Dashboard",
            user = User.Identity.Name,
            date = DateTime.Now
        });
    }
}
