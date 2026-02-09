using TaskFlow.Domain.Models;

namespace TaskFlow.Application.Interfaces;

public interface IBoardService
{
    Task AddProject(string projectName, string tenantId);

    Task AddTeamRole(string teamRole, string tenantId);

    Task UpsertMemberDetails(ManageMemberRequest request);

    Task<GetApiResponse> AllUsers();

    Task<GetApiResponse> AllProjects();

    Task<GetApiResponse> AllTeamRoles();
}
