using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.Models;

namespace TaskFlow.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class TaskController : ControllerBase
{
    private readonly ITaskService _taskService;

    public TaskController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    [HttpPost("Task")]
    public async Task<TaskFlowResponse> CreateTask(CreateTaskRequest request)
    {
        try
        {
            return await _taskService.CreateTask(request);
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

    [HttpGet("TaskById/{id}")]
    public async Task<GetTaskByIdResponse> GetTaskById(string id)
    {
        try
        {
            return await _taskService.GetTaskById(id);
        }
        catch (Exception ex)
        {
            return new GetTaskByIdResponse
            {
                IsSuccess = false,
                Message = "An error occurred while processing the request. " + ex.Message
            };
        }
    }

    [HttpPost("UpdateStatus")]
    public async Task<TaskFlowResponse> UpdateStatus(UpdateTaskRequest request)
    {
        try
        {
            return await _taskService.UpdateStatus(request);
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
}