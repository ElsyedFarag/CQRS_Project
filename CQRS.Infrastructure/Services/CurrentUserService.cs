using CQRS.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace CQRS.Infrastructure.Services
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        private ClaimsPrincipal User =>
            _httpContextAccessor.HttpContext?.User ?? new ClaimsPrincipal();

        public CurrentUserService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public Guid? UserId
        {
            get
            {
                var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
                return Guid.TryParse(value, out var id) ? id : null;
            }
        }

        public string? UserName => User.Identity?.Name;

        public bool IsAuthenticated => User.Identity?.IsAuthenticated ?? false;
    }
}
