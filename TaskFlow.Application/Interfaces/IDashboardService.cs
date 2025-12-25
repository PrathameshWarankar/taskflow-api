using TaskFlow.Domain.Models;

namespace TaskFlow.Application.Interfaces;

public interface IDashboardService
{
    public Organization? RetrieveOrganization();
}