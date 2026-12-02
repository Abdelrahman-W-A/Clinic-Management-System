using Application_Layer.Services_Contracts;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace Application_Layer.Services_Implementations
{
    public class CurrentUserService(
        IHttpContextAccessor httpContextAccessor
    ) : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor =
            httpContextAccessor;

        public int? UserId
        {
            get
            {
                var id = _httpContextAccessor.HttpContext?
                    .User.FindFirstValue(ClaimTypes.NameIdentifier);

                return int.TryParse(id, out var userId)
                    ? userId
                    : null;
            }
        }

        public string? UserName =>
            _httpContextAccessor.HttpContext?.User.Identity?.Name;
    }

}
