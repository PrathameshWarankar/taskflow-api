namespace TaskFlow.Application.Interfaces;

public interface IBoardService
{
    Task AddProject(string projectName, string tenantId);
}
