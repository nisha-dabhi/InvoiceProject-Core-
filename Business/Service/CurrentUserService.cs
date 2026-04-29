using Interfaces.Services;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Business.Service
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CurrentUserService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public int GetCompId()
        {
            var compIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst("CompId")?.Value;

            if (string.IsNullOrEmpty(compIdClaim))
                return -1;

            return int.Parse(compIdClaim);
        }

        public bool IsAuthenticated()
        {
            return _httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated ?? false;
        }
    }
}