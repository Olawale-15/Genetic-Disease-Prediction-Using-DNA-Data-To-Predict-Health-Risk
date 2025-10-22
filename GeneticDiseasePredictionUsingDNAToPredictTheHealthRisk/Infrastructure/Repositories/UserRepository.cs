using GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Application.Interfaces.IRepositories;
using GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Domain.Models;
using GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Infrastructure.AppDbContext;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly DbAppContext _appContext;

        public UserRepository(DbAppContext appContext)
        {
            _appContext = appContext;
        }

        public async Task<User> CreateUserAsync(User user)
        {
            await _appContext.AddAsync(user);
            return user;
        }

        public bool DeleteUserAsync(User user)
        {
            _appContext.Users.Remove(user);
            return true;
        }

        public async Task<ICollection<User>> GetAllUsersAsync() => await _appContext.Users.ToListAsync();
       

        public async Task<User?> GetUserAsync(Expression<Func<User, bool>> predicate) => await _appContext.Users.Include(x => x.UserRoles).ThenInclude(x => x.Role).FirstOrDefaultAsync(predicate);
      

        public async Task<User?> GetUserByIdAsync(Guid Id) => await _appContext.Users.Include(x => x.UserRoles).ThenInclude(x => x.Role).FirstOrDefaultAsync(x => x.Id == Id);
      

        public User UpdateUser(User user)
        {
            _appContext.Users.Update(user);
            return user;
        }
    }
}
