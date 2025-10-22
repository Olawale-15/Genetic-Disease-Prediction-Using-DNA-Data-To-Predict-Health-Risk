using GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Application.Interfaces.IRepositories;
using GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Domain.Models;
using GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Infrastructure.AppDbContext;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Infrastructure.Repositories
{
    public class RoleRepository : IRoleRepository
    {
        private readonly DbAppContext _appContext;

        public RoleRepository(DbAppContext appContext)
        {
            _appContext = appContext;
        }

        public async Task<Role> CreateRoleAsync(Role role)
        {
            await _appContext.Roles.AddAsync(role);
            return role;
        }

        public bool DeleteRoleAsync(Role role)
        {
            _appContext.Roles.Remove(role);
            return true;
        }

        public async Task<ICollection<Role>> GetAllRolesAsync() => await _appContext.Roles.ToListAsync();
       

        public async Task<Role?> GetRoleAsync(Expression<Func<Role, bool>> predicate) => await _appContext.Roles.FirstOrDefaultAsync(predicate);


        public async Task<Role?> GetRoleByIdAsync(Guid Id) => await _appContext.Roles.SingleOrDefaultAsync(x => x.Id == Id);
       

        public Role UpdateRole(Role role)
        {
            _appContext.Roles.Update(role);
            return role;
        }
    }
}
