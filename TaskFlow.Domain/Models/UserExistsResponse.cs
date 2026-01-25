namespace TaskFlow.Domain.Models;

public class UserExistsResponse
{
    public bool IsSuccess { get; set; }

    public string Role { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;
}
