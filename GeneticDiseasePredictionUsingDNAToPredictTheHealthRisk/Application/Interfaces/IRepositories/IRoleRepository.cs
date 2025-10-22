using GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Domain.Models;
using System.Linq.Expressions;

namespace GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Application.Interfaces.IRepositories
{
    public interface IRoleRepository
    {
        Task<Role> CreateRoleAsync(Role role);
        bool DeleteRoleAsync(Role role);
        Role UpdateRole(Role role);
        Task<Role?> GetRoleAsync(Expression<Func<Role, bool>> predicate);
        Task<Role?> GetRoleByIdAsync(Guid Id);
        Task<ICollection<Role>> GetAllRolesAsync();
    }
}
