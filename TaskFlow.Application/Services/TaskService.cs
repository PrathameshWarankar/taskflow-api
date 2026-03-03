using System.Text.RegularExpressions;
using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.Enums;
using TaskFlow.Domain.Models;
using TaskFlow.Infrastructure.Data;
using Task = TaskFlow.Domain.Models.Entity.Task;

namespace TaskFlow.Application.Services;

public class TaskService : ITaskService
{
    private readonly TaskFlowDbContext _context;

    public TaskService(TaskFlowDbContext context)
    {
        _context = context;
    }

    public async Task<TaskFlowResponse> CreateTask(CreateTaskRequest request)
    {
        try
        {
            var assigneeId = Regex.Match(request.Assignee, @"\(([^)]+)\)").Groups[1].Value;
            var projectId = Regex.Match(request.Project, @"\(([^)]+)\)").Groups[1].Value;

            var newTask = new Task(request.Title, assigneeId, projectId);

            newTask.ChangeDescription(request.Description);
            newTask.ChangePriority(Enum.Parse<Priority>(request.Priority, true));
            newTask.ChangeStatus(Enum.Parse<Status>(request.Status, true));
            newTask.ChangeStartDate(request.StartDate);
            newTask.ChangeEndDate(request.EndDate);

            _context.Tasks.Add(newTask);
            await _context.SaveChangesAsync();

            newTask.AddTaskCode("TASK-" + newTask.Id);
            await _context.SaveChangesAsync();

            var teamRole = _context.ProjectMembers
                .Where(pm => pm.ProjectId == projectId && pm.UserId == assigneeId)
                .Select(pm => pm.TeamRole)
                .FirstOrDefault();

            if (teamRole != null)
            {
                newTask.AddTeamRole(teamRole);
                await _context.SaveChangesAsync();
            }

            return new TaskFlowResponse
            {
                IsSuccess = true,
                Message = "Task created successfully"
            };
        }
        catch (Exception ex)
        {
            return new TaskFlowResponse
            {
                IsSuccess = false,
                Message = $"Error creating task: {ex.Message}"
            };
        }
    }
}