using System.ComponentModel.DataAnnotations;

namespace TaskFlow.Domain.Models;

public class Organization
{
    public required string Id { get; set; }

    public required string TenantId { get; set; }

    public required string Name { get; set; }
}

