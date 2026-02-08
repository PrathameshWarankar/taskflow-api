using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.Models;
using TaskFlow.Infrastructure.Data;

namespace TaskFlow.Application.Services;

public class BoardService : IBoardService
{
    private readonly TaskFlowDbContext _context;

    public BoardService(TaskFlowDbContext context)
    {
        _context = context;
    }

    public async Task AddProject(string projectName, string tenantId)
    {
        try
        {
            var newProject = new Project
            {
                Id = Guid.NewGuid().ToString(),
                Name = projectName,
                TenantId = tenantId
            };

            _context.Projects.Add(newProject);
            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred while adding project: {ex.Message}");
            throw; 
        }
    }
}
