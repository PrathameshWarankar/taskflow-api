namespace TaskFlow.Domain.Models.Entity;

public class User
{
    public required string Id { get; set; }

    public required string UserId { get; set; }

    public required string TenantId { get; set; }
}