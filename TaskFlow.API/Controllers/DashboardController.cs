using Microsoft.AspNetCore.Mvc;
using TaskFlow.Application.Interfaces;

namespace TaskFlow.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _dashboardService;
    public DashboardController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    [HttpGet("RetrieveOrganization")]
    public IActionResult RetrieveOrganization()
    {
        var organization = _dashboardService.RetrieveOrganization();
        return Ok(organization);
    }
}