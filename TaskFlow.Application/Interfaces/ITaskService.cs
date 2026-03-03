using TaskFlow.Domain.Models;

namespace TaskFlow.Application.Interfaces;

public interface ITaskService
{
    Task<TaskFlowResponse> CreateTask(CreateTaskRequest request);
}