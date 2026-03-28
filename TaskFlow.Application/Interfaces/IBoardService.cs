using TaskFlow.Domain.Models;

namespace TaskFlow.Application.Interfaces;

public interface IBoardService
{
    Task<TaskFlowResponse> AddProject(string projectName, string tenantId);

    Task<TaskFlowResponse> AddTeamRole(string teamRole, string tenantId);

    Task<TaskFlowResponse> UpsertMemberDetails(ManageMemberRequest request);

    Task<GetApiResponse> AllUsers();

    Task<GetApiResponse> AllProjects();

    Task<GetApiResponse> AllTeamRoles();

    Task<FilterResponse> FilterResult(FilterRequest request);
}
