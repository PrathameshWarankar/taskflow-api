namespace TaskFlow.Domain.Models;

public class CreateTaskRequest
{
    public required string Title { get; set; }

    public required string Description { get; set; }

    public  required string Assignee { get; set; }

    public required string Status { get; set; }

    public required string Project { get; set; }

    public required string Priority { get; set; }

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }
}