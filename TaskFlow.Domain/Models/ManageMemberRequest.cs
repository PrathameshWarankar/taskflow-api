namespace TaskFlow.Domain.Models;

public class ManageMemberRequest
{
    public required string UserName { get; set; }

    public required string ProjectName { get; set; }

    public required string TeamRole { get; set; }
}
