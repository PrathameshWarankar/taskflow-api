using Task = TaskFlow.Domain.Models.Entity.Task;

namespace TaskFlow.Domain.Models;

public class GetTaskByIdResponse : TaskFlowResponse
{
    public Task Response { get; set; }
}
