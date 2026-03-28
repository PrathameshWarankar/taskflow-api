using TaskFlow.Domain.Models;

namespace TaskFlow.Application.Interfaces;

public interface ITaskService
{
    Task<TaskFlowResponse> CreateTask(CreateTaskRequest request);

    Task<GetTaskByIdResponse> GetTaskById(string id);

    Task<TaskFlowResponse> UpdateStatus(UpdateTaskRequest request);
}