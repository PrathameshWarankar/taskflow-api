using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;
using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.Enums;
using TaskFlow.Domain.Models;
using TaskFlow.Domain.Models.Entity;
using TaskFlow.Infrastructure.Data;

namespace TaskFlow.Application.Services;

public class BoardService : IBoardService
{
    private readonly TaskFlowDbContext _context;

    public BoardService(TaskFlowDbContext context)
    {
        _context = context;
    }

    public async Task<TaskFlowResponse> AddProject(string projectName, string tenantId)
    {
        try
        {
            var newProject = new Project
            {
                Id = Guid.NewGuid().ToString(),
                Name = projectName,
                TenantId = tenantId
            };

            _context.Projects.Add(newProject);
            await _context.SaveChangesAsync();

            return new TaskFlowResponse
            {
                IsSuccess = true,
                Message = "Project added successfully."
            };
        }
        catch (Exception ex)
        {
            return new TaskFlowResponse
            {
                IsSuccess = false,
                Message = $"Error adding project: {ex.Message}"
            };
        }
    }

    public async Task<TaskFlowResponse> AddTeamRole(string teamRole, string tenantId)
    {
        try
        {
            var newTeamRole = new TeamRole
            {
                Id = Guid.NewGuid().ToString(),
                Role = teamRole,
                TenantId = tenantId
            };

            _context.TeamRoles.Add(newTeamRole);
            await _context.SaveChangesAsync();

            return new TaskFlowResponse
            {
                IsSuccess = true,
                Message = "Team role added successfully."
            };
        }
        catch (Exception ex)
        {
            return new TaskFlowResponse
            {
                IsSuccess = false,
                Message = $"Error adding team role: {ex.Message}"
            };
        }
    }

    public async Task<TaskFlowResponse> UpsertMemberDetails(ManageMemberRequest request)
    {
        try 
        { 
            var userId = Regex.Match(request.UserName, @"\(([^)]+)\)").Groups[1].Value;
            var projectId = Regex.Match(request.ProjectName, @"\(([^)]+)\)").Groups[1].Value;

            var projectDetails = await _context.ProjectMembers.FirstOrDefaultAsync(p => p.ProjectId == projectId && p.UserId == userId);

            if (projectDetails != null)
            {
                projectDetails.TeamRole = request.TeamRole;

                await _context.SaveChangesAsync();
            }
            else
            {
                var newEntry = new ProjectMember
                {
                    Id = Guid.NewGuid().ToString(),
                    UserId = userId,
                    ProjectId = projectId,
                    TeamRole = request.TeamRole
                };

                _context.ProjectMembers.Add(newEntry);
                await _context.SaveChangesAsync();
            }

            return new TaskFlowResponse
            {
                IsSuccess = true,
                Message = "Member details updated successfully."
            };

        }
        catch (Exception ex)
        {
            return new TaskFlowResponse
            {
                IsSuccess = false,
                Message = $"Error updating member details: {ex.Message}"
            };
        }
    }

    public async Task<GetApiResponse> AllUsers()
    {
        try
        {
            var getAllUsername = await _context.UserProfiles
                                     .Select(u => u.FirstName + " " + u.LastName + " (" + u.UserId  + ")")
                                     .ToListAsync();

            return new GetApiResponse
            {
                Response = getAllUsername,
                IsSuccess = true,
                Message = "Users retrieved successfully."
            };
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred while retrieving users: {ex.Message}");
            return new GetApiResponse
            {
                IsSuccess = false,
                Message = "An error occurred while retrieving users."
            };
        }
    }

    public async Task<GetApiResponse> AllProjects()
    {
        try
        {
            var getAllProjects = await _context.Projects
                                     .Select(u => u.Name + " (" + u.Id + ")")
                                     .ToListAsync();

            return new GetApiResponse
            {
                Response = getAllProjects,
                IsSuccess = true,
                Message = "Projects retrieved successfully."
            };
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred while retrieving projects: {ex.Message}");
            return new GetApiResponse
            {
                IsSuccess = false,
                Message = "An error occurred while retrieving projects."
            };
        }
    }

    public async Task<GetApiResponse> AllTeamRoles()
    {
        try
        {
            var getAllTeamRoles = await _context.TeamRoles
                                     .Select(u => u.Role)
                                     .ToListAsync();

            return new GetApiResponse
            {
                Response = getAllTeamRoles,
                IsSuccess = true,
                Message = "Team roles retrieved successfully."
            };
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred while retrieving team roles: {ex.Message}");
            return new GetApiResponse
            {
                IsSuccess = false,
                Message = "An error occurred while retrieving team roles."
            };
        }
    }

    public async Task<FilterResponse> FilterResult(FilterRequest request)
    {
        try
        {
            var result = await _context.Tasks.Where(
                t => (string.IsNullOrEmpty(request.Project) || t.ProjectId == Regex.Match(request.Project, @"\(([^)]+)\)").Groups[1].Value) &&
                     (string.IsNullOrEmpty(request.Priority) || t.Priority == Enum.Parse<Priority>(request.Priority)) &&
                     (string.IsNullOrEmpty(request.Assignee) || t.AssigneeId == Regex.Match(request.Assignee, @"\(([^)]+)\)").Groups[1].Value) &&
                     (string.IsNullOrEmpty(request.Status) || t.Status == Enum.Parse<Status>(request.Status))
                ).ToListAsync();

            foreach (var task in result)
            {
                var assignee = await _context.UserProfiles.Where(u => u.UserId == task.AssigneeId).Select(u => u.FirstName + " " + u.LastName).FirstAsync();

                task.AssignTo(assignee);
            }

            return new FilterResponse
            {
                IsSuccess = true,
                Message = "Tasks filtered successfully.",
                Tasks = result
            };
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred while filtering tasks: {ex.Message}");
            return new FilterResponse
            {
                IsSuccess = false,
                Message = "An error occurred while filtering tasks."
            };
        }
    }
}
