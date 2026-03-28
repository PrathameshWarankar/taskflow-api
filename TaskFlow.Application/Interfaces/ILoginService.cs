using TaskFlow.Domain.Models;
using Task = System.Threading.Tasks.Task;

namespace TaskFlow.Application.Interfaces;

public interface ILoginService
{
    public Task<TaskFlowResponse> AddUserIfNotExistsAsync(
        string? objectId, 
        string? firstName, 
        string? lastName, 
        string? email, 
        string? tenantId, 
        string? role
    );
}