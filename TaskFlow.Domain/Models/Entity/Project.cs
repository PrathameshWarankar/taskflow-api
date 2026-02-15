namespace TaskFlow.Domain.Models.Entity;

public class Project
{
    public required string Id { get; set; }

    public required string TenantId { get; set; }

    public required string Name { get; set; }
}
