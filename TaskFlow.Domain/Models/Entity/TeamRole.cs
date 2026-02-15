namespace TaskFlow.Domain.Models.Entity;

public class TeamRole
{
    public required string Id { get; set; }

    public required string TenantId { get; set; }

    public required string Role { get; set; }
}
