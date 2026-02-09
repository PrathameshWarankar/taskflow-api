namespace TaskFlow.Domain.Models;

public class GetApiResponse: TaskFlowResponse
{
    public List<string> Response { get; set; } = new List<string>();
}
