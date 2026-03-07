namespace TaskFlow.Domain.Models;

public class FilterRequest
{
    public string? Project { get; set; }

    public string? Priority { get; set; }

    public string? Assignee { get; set; }

    public string? Status { get; set; }
}
