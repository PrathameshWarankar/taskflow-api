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

    [HttpPut("ManageMembers")]
    public async Task<TaskFlowResponse> ManageMembers([FromBody] ManageMemberRequest request)
    {
        try
        {
            await _boardService.UpsertMemberDetails(request);

            return new TaskFlowResponse
            {
                IsSuccess = true,
            };
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred in ManageMembers: {ex.Message}");

            return new TaskFlowResponse
            {
                IsSuccess = false,
                Message = "An error occurred while processing the request. " + ex.Message
            };
        }
    }

    [HttpGet("AllUsers")]
    public async Task<GetApiResponse> AllUsers()
    {
        try
        {
            var result = await _boardService.AllUsers();

            return result;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred in AllUsers: {ex.Message}");

            return new GetApiResponse
            {
                IsSuccess = false,
                Message = "An error occurred while processing the request. " + ex.Message
            };
        }
    }

    [HttpGet("AllProjects")]
    public async Task<GetApiResponse> AllProjects()
    {
        try
        {
            var result = await _boardService.AllProjects();

            return result;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred in AllProjects: {ex.Message}");

            return new GetApiResponse
            {
                IsSuccess = false,
                Message = "An error occurred while processing the request. " + ex.Message
            };
        }
    }

    [HttpGet("AllTeamRoles")]
    public async Task<GetApiResponse> AllTeamRoles()
    {
        try
        {
            var result = await _boardService.AllTeamRoles();

            return result;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred in AllTeamRoles: {ex.Message}");

            return new GetApiResponse
            {
                IsSuccess = false,
                Message = "An error occurred while processing the request. " + ex.Message
            };
        }
    }

    [HttpGet("FilterValues")]
    public async Task<IEnumerable<GetApiResponse>> GetFilterValues()
    {
        var projects = await AllProjects();
        var teamRoles = await AllTeamRoles();
        var assignees = await AllUsers();

        return new List<GetApiResponse> { projects, teamRoles, assignees };
    }

    [HttpPost("FilterResult")]
    public async Task<FilterResponse> FilterResult(FilterRequest filterRequest)
    {
        try
        {
            var result = await _boardService.FilterResult(filterRequest);

            return new FilterResponse
            {
                IsSuccess = true,
                Tasks = result.Tasks
            };
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred in FilterResult: {ex.Message}");

            return new FilterResponse
            {
                IsSuccess = false,
                Message = "An error occurred while processing the request. " + ex.Message,
            };
        }
    }
}