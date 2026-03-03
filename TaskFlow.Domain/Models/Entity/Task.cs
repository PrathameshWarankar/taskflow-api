using TaskFlow.Domain.Enums;

namespace TaskFlow.Domain.Models.Entity;

public class Task
{
    public int Id { get; init; }

    public string? TaskCode { get; private set; }

    public string Title { get; private set; }

    public string Description { get; private set; }

    public Status Status { get; private set; }

    public Priority Priority { get; private set; }

    public string AssigneeId { get; private set; }

    public string ProjectId { get; private set; }

    public DateOnly? StartDate { get; private set; }

    public DateOnly? EndDate { get; private set; }

    public bool IsDeleted { get; private set; }

    public string? TeamRole { get; private set; } 

    private Task() { } 

    public Task(string title, string assigneeId, string projectId)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title cannot be empty.");

        if (string.IsNullOrWhiteSpace(assigneeId))
            throw new ArgumentException("Assignee is required.");

        if (string.IsNullOrWhiteSpace(projectId))
            throw new ArgumentException("Project is required.");

        Title = title;
        AssigneeId = assigneeId;
        ProjectId = projectId;

        Status = Status.Backlog;
        Priority = Priority.Low;
        IsDeleted = false;
    }

    public void ChangeTitle(string title)
    {
        if (IsDeleted)
            throw new InvalidOperationException("Cannot modify deleted task.");

        if (Status == Status.Done)
            throw new InvalidOperationException("Completed tasks cannot be modified.");

        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title cannot be empty.");

        Title = title;
    }

    public void ChangeDescription(string description)
    {
        if (IsDeleted)
            throw new InvalidOperationException("Cannot modify deleted task.");

        if (Status == Status.Done)
            throw new InvalidOperationException("Completed tasks cannot be modified.");

        Description = description ?? string.Empty;
    }

    public void ChangePriority(Priority priority)
    {
        if (IsDeleted)
            throw new InvalidOperationException("Cannot modify deleted task.");

        if (Status == Status.Done)
            throw new InvalidOperationException("Completed tasks cannot be modified.");

        Priority = priority;
    }

    public void ChangeStatus(Status status)
    {
        if (IsDeleted)
            throw new InvalidOperationException("Cannot modify deleted task.");

        Status = status;
    }

    public void AssignTo(string assigneeId)
    {
        if (IsDeleted)
            throw new InvalidOperationException("Cannot modify deleted task.");

        if (string.IsNullOrWhiteSpace(assigneeId))
            throw new ArgumentException("Assignee cannot be empty.");

        AssigneeId = assigneeId;
    }

    public void ChangeEndDate(DateOnly end)
    {
        if (IsDeleted)
            throw new InvalidOperationException("Cannot modify deleted task.");

        if (Status == Status.Done)
            throw new InvalidOperationException("Completed tasks cannot be modified.");

        if (StartDate.HasValue && end < StartDate.Value)
            throw new ArgumentException("End date cannot be before start date.");

        EndDate = end;
    }

    public void ChangeStartDate(DateOnly start)
    {
        if (IsDeleted)
            throw new InvalidOperationException("Cannot modify deleted task.");

        if (Status == Status.Done)
            throw new InvalidOperationException("Completed tasks cannot be modified.");

        if (EndDate.HasValue && start > EndDate.Value)
            throw new ArgumentException("Start date cannot be after end date.");

        StartDate = start;
    }

    public void SoftDelete()
    {
        IsDeleted = true;
    }

    public void AddTaskCode(string code)
    {
        if (IsDeleted)
            throw new InvalidOperationException("Cannot modify deleted task.");

        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException("Task code cannot be empty.");

        TaskCode = code;
    }

    public void AddTeamRole(string role)
    {
        if (IsDeleted)
            throw new InvalidOperationException("Cannot modify deleted task.");

        if (string.IsNullOrWhiteSpace(role))
            throw new ArgumentException("Team role cannot be empty.");

        TeamRole = role;
    }
}