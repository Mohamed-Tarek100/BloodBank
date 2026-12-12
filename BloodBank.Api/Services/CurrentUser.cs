

using BloodBank.Application.Common.Interfaces;
using System.Security.Claims;

namespace BloodBank.Api.Services
{
    public class CurrentUser(IHttpContextAccessor httpContextAccessor):IUser
    {
        private readonly IHttpContextAccessor _httpContext = httpContextAccessor;

        public string? Id => _httpContext.HttpContext!.User.FindFirstValue(ClaimTypes.NameIdentifier);
        public string? Email => _httpContext.HttpContext?.User.FindFirstValue(ClaimTypes.Email);
        public string? Role => _httpContext.HttpContext?.User.FindFirstValue(ClaimTypes.Role);
    }
}
