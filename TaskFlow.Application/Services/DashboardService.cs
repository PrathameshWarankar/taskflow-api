using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.Models;
using TaskFlow.Infrastructure.Data;

namespace TaskFlow.Application.Services;

public class DashboardService : IDashboardService
{
    private readonly TaskFlowDbContext _context;

    public DashboardService(TaskFlowDbContext context)
    {
        _context = context;
    }

    public Organization? RetrieveOrganization()
    {
        return _context.Organizations.FirstOrDefault();
    }
}