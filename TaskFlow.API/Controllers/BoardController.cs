using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.Models;

namespace TaskFlow.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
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

            return await _boardService.AddProject(projectName, tenantId);
        }
        catch (Exception ex)
        {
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

            return await _boardService.AddTeamRole(teamRole, tenantId);
        }
        catch (Exception ex)
        {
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
            return await _boardService.UpsertMemberDetails(request);
        }
        catch (Exception ex)
        {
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
            return await _boardService.AllUsers();
        }
        catch (Exception ex)
        {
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
            return await _boardService.AllProjects();
        }
        catch (Exception ex)
        {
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
            return await _boardService.AllTeamRoles();
        }
        catch (Exception ex)
        {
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
        var assignees = await AllUsers();

        return new List<GetApiResponse> { projects, assignees };
    }

    [HttpPost("FilterResult")]
    public async Task<FilterResponse> FilterResult(FilterRequest filterRequest)
    {
        try
        {
            return await _boardService.FilterResult(filterRequest);
        }
        catch (Exception ex)
        {
            return new FilterResponse
            {
                IsSuccess = false,
                Message = "An error occurred while processing the request. " + ex.Message,
            };
        }
    }
}