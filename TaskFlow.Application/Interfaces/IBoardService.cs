using TaskFlow.Domain.Models;
using Task = System.Threading.Tasks.Task;

namespace TaskFlow.Application.Interfaces;

public interface IBoardService
{
    Task AddProject(string projectName, string tenantId);

    Task AddTeamRole(string teamRole, string tenantId);

    Task UpsertMemberDetails(ManageMemberRequest request);

    Task<GetApiResponse> AllUsers();

    Task<GetApiResponse> AllProjects();

    Task<GetApiResponse> AllTeamRoles();

    Task<FilterResponse> FilterResult(FilterRequest request);
}
