namespace TaskFlow.Domain.Models;

public class UpdateTaskRequest
{
    public string NewValue { get; set; } = string.Empty;

    public string TaskCode { get; set; } = string.Empty;
}