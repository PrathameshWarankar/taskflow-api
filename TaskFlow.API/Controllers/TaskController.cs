using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.Models;

namespace TaskFlow.API.Controllers;

[Route("api/[controller]")]
[ApiController]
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
            await _taskService.CreateTask(request);

            return new TaskFlowResponse
            {
                IsSuccess = true,
            };
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred in CreateTask: {ex.Message}");

            return new TaskFlowResponse
            {
                IsSuccess = false,
                Message = "An error occurred while processing the request. " + ex.Message
            };
        }
    }
}