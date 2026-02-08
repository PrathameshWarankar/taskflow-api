using Microsoft.AspNetCore.Mvc;
using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.Models;

namespace TaskFlow.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BoardController : ControllerBase
{
    private readonly IBoardService _boardService;

    public BoardController(IBoardService boardService)
    {
        _boardService = boardService;
    }

    [HttpPost("Project/{projectName}")]
    public async Task<TaskFlowResponse> AddProject(string projectName)
    {
        try
        {
            var user = HttpContext.User;
            var tenantId = User.FindFirst("http://schemas.microsoft.com/identity/claims/tenantid")?.Value ?? string.Empty;

            await _boardService.AddProject(projectName, tenantId);

            return new TaskFlowResponse
            {
                IsSuccess = true,
            };
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred in AddProject: {ex.Message}");

            return new TaskFlowResponse
            {
                IsSuccess = false,
                Message = "An error occurred while processing the request. " + ex.Message
            };
        }
    }

    [HttpPost("TeamRole/{teamRole}")]
    public async Task<TaskFlowResponse> AddTeamRole(string teamRole)
    {
        try
        {
            var user = HttpContext.User;
            var tenantId = User.FindFirst("http://schemas.microsoft.com/identity/claims/tenantid")?.Value ?? string.Empty;

            await _boardService.AddTeamRole(teamRole, tenantId);

            return new TaskFlowResponse
            {
                IsSuccess = true,
            };
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred in AddTeamRole: {ex.Message}");

            return new TaskFlowResponse
            {
                IsSuccess = false,
                Message = "An error occurred while processing the request. " + ex.Message
            };
        }
    }
}
