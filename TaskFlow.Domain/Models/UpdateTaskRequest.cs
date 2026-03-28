namespace TaskFlow.Domain.Models;

public class UpdateTaskRequest
{
    public string NewValue { get; set; }

    public string TaskCode { get; set; }
}
