using System.Security.Claims;
using WebApp.API.Entities;

namespace WebApp.API.Services.IServices
{
    public interface IJwtTokenGenerator
    {
        string GenerateToken(ApplicationUser applicationUser, IEnumerable<string> roles);
        ClaimsPrincipal ValidateToken(string token);
    }
}
