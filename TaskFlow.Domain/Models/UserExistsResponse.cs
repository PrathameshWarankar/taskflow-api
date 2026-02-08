namespace TaskFlow.Domain.Models;

public class TaskFlowResponse
{
    public bool IsSuccess { get; set; }

    public string Message { get; set; } = string.Empty;
}
