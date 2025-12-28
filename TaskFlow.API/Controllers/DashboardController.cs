using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.Application.Interfaces;

namespace TaskFlow.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _dashboardService;

    public DashboardController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("RetrieveOrganization")]
    public IActionResult RetrieveOrganization()
    {
        var organization = _dashboardService.RetrieveOrganization();
        return Ok(organization);
    }

    [HttpGet("ValidateUserDetails")]
    public IActionResult ValidateUserDetails()
    {
        return Ok();
    }
}