using Task = TaskFlow.Domain.Models.Entity.Task;

namespace TaskFlow.Domain.Models;

public class FilterResponse : TaskFlowResponse
{
    public IEnumerable<Task> Tasks { get; set; } = new List<Task>();
}
