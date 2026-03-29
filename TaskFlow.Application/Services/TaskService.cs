using Microsoft.EntityFrameworkCore;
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

    public async Task<GetTaskByIdResponse> GetTaskById(string id)
    {
        try
        {
            var task = await _context.Tasks.Where(t => t.TaskCode == id).FirstOrDefaultAsync();

            if (task == null)
            {
                return new GetTaskByIdResponse
                {
                    IsSuccess = false,
                    Message = "Task not found"
                };
            }

            var response = await CreateResponse(task);

            return new GetTaskByIdResponse
            {
                IsSuccess = true,
                Message = "Task retrieved successfully",
                Response = response
            };
        }
        catch (Exception ex)
        {
            return new GetTaskByIdResponse
            {
                IsSuccess = false,
                Message = $"Error retrieving task: {ex.Message}"
            };
        }
    }

    public async Task<TaskFlowResponse> UpdateStatus(UpdateTaskRequest request)
    {
        try
        {
            var task = await _context.Tasks.Where(t => t.TaskCode == request.TaskCode).FirstOrDefaultAsync();

            if (task == null)
            {
                return new TaskFlowResponse
                {
                    IsSuccess = false,
                    Message = "Task not found"
                };
            }

            task.ChangeStatus(Enum.Parse<Status>(request.NewValue, true));
            await _context.SaveChangesAsync();

            return new TaskFlowResponse
            {
                IsSuccess = true,
                Message = "Task status updated successfully"
            };
        }
        catch (Exception ex)
        {
            return new TaskFlowResponse
            {
                IsSuccess = false,
                Message = $"Error updating task status: {ex.Message}"
            };
        }
    }

    private async Task<Task> CreateResponse(Task task)
    {
        var assignee = await _context.UserProfiles.FindAsync(task.AssigneeId);
        var project = await _context.Projects.FindAsync(task.ProjectId);

        //var newAssignee = assignee?.FirstName + " " + assignee?.LastName + " " + "(" + task.AssigneeId + ")"; // in case assignee can be updated in UI
        var newAssignee = assignee?.FirstName + " " + assignee?.LastName;
        var newProject = project?.Name ?? "Unknown";

        var newTask = new Task(task.Title, newAssignee, newProject);
        newTask.ChangeDescription(task.Description);
        newTask.ChangePriority(task.Priority);
        newTask.ChangeEndDate(task.EndDate.Value);
        newTask.ChangeStartDate(task.StartDate.Value);
        newTask.AddTaskCode(task.TaskCode!);
        newTask.ChangeStatus(task.Status);

        return newTask;
    }
}