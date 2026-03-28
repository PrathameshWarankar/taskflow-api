using Microsoft.EntityFrameworkCore;
using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.Models;
using TaskFlow.Domain.Models.Entity;
using TaskFlow.Infrastructure.Data;
using Task = System.Threading.Tasks.Task;

namespace TaskFlow.Application.Services;

public class LoginService : ILoginService
{
    private readonly TaskFlowDbContext _context;

    public LoginService(TaskFlowDbContext context)
    {
        _context = context;
    }

    public async Task<TaskFlowResponse> AddUserIfNotExistsAsync(
        string? objectId, 
        string? firstName,
        string? lastName, 
        string? email, 
        string? tenantId, 
        string? role)
    {
        try
        {
            var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.UserId == objectId);

            if (existingUser == null)
            {
                AddDataToUserTable(objectId!, tenantId!);

                AddDataToUserProfileTable(objectId!, firstName!, lastName!, email!);

                AddDataToUserRoleTable(objectId!, role!);

                await _context.SaveChangesAsync();
            }

            return new TaskFlowResponse
            {
                IsSuccess = true,
                Message = existingUser == null ? "User details added successfully." : "User already exists."
            };
        }
        catch (Exception ex)
        {
            return new TaskFlowResponse
            {
                IsSuccess = false,
                Message = $"Error adding user details: {ex.Message}"
            };
        }
    }

    private void AddDataToUserTable(string userId, string tenantId)
    {
        var newUser = new User
        {
            Id = Guid.NewGuid().ToString(),
            UserId = userId,
            TenantId = tenantId,
        };

        _context.Users.Add(newUser);
    }

    private void AddDataToUserProfileTable(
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

    private void AddDataToUserRoleTable(string userId, string role)
    {
        var newUserRole = new UserRole
        {
            UserId = userId,
            Role = role
        };

        _context.UserRoles.Add(newUserRole);
    }
}