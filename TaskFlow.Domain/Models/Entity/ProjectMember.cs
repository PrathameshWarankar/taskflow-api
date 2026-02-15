namespace TaskFlow.Domain.Models.Entity;

public class ProjectMember
{
    public required string Id { get; set; }

    public required string ProjectId { get; set; }

    public required string UserId { get; set; }

    public required string TeamRole { get; set; }
}
