using GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Application.Interfaces.IRepositories;
using System.Security.Claims;

namespace GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Infrastructure.Repositories
{
    public class CurrentUser : ICurrentUser
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CurrentUser(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public string GetCurrentUser()
        {
            try
            {
                var httpContext = _httpContextAccessor.HttpContext;
                var email = httpContext.User.FindFirst(ClaimTypes.Email);
                return email.Value;
            }
            catch(Exception ex)
            {
                throw new InvalidOperationException("Email claim not found");
            }
        }
    }
}
