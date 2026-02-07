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

    public async Task AddUserIfNotExistsAsync(
        string? objectId, 
        string? firstName,
        string? lastName, 
        string? email, 
        string? tenantId, 
        string? role)
    {
        try
        {
            var existingUser = _context.Users.FirstOrDefault(u => u.UserId == objectId);

            if (existingUser == null)
            {
                AddDataToUserTable(objectId!, tenantId!);

                AddDataToUserProfileTable(objectId!, firstName!, lastName!, email!);

                AddDataToUserRoleTable(objectId!, role!);

                await _context.SaveChangesAsync();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred while adding user: {ex.Message}");
            throw; // Re-throw the exception after logging it
        }
    }

    public void AddDataToUserTable(string userId, string tenantId)
    {
        var newUser = new User
        {
            Id = Guid.NewGuid().ToString(),
            UserId = userId,
            TenantId = tenantId,
        };

        _context.Users.Add(newUser);
    }

    public void AddDataToUserProfileTable(
        string userId,
        string fname, 
        string lname, 
        string email)
    {
        var newUserProfile = new UserProfile
        {
            UserId = userId,
            FirstName = fname,
            LastName = lname,
            Email = email
        };

        _context.UserProfiles.Add(newUserProfile);
    }

    public void AddDataToUserRoleTable(string userId, string role)
    {
        var newUserRole = new UserRole
        {
            UserId = userId,
            Role = role
        };

        _context.UserRoles.Add(newUserRole);
    }
}