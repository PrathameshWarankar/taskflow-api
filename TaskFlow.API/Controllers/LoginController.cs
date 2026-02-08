using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.Models;

namespace TaskFlow.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class LoginController : ControllerBase
{
    private readonly ILoginService _loginService;

    public LoginController(ILoginService loginService)
    {
        _loginService = loginService;
    }

    [HttpPost("AddUserDetailsIfNotExists")]
    public async Task<TaskFlowResponse> AddUserDetailsIfNotExists()
    {
        try
        {
            var user = HttpContext.User;

            var objectId = User.FindFirst("http://schemas.microsoft.com/identity/claims/objectidentifier")?.Value;
            var firstName = User.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/givenname")?.Value;
            var lastName = User.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/surname")?.Value;
            var email = User.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/upn")?.Value;
            var tenantId = User.FindFirst("http://schemas.microsoft.com/identity/claims/tenantid")?.Value;
            var role = User.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/role")?.Value;

            await _loginService.AddUserIfNotExistsAsync(objectId, firstName, lastName, email, tenantId, role);

            return new TaskFlowResponse
            {
                IsSuccess = true,
            };
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred in AddUserDetailsIfNotExists: {ex.Message}");
            
            return new TaskFlowResponse
            {
                IsSuccess = false,
                Message = "An error occurred while processing the request. " + ex.Message
            };
        }
    }
}