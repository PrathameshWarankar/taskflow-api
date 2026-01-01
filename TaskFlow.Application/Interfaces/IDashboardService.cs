using System.Data;
using System.Security.Claims;
using TaskFlow.Domain.Models;

namespace TaskFlow.Application.Interfaces;

public interface IDashboardService
{
    public Task AddUserIfNotExistsAsync(string? objectId, string? firstName, string? lastName, string? email, string? tenantId, string? role);
}