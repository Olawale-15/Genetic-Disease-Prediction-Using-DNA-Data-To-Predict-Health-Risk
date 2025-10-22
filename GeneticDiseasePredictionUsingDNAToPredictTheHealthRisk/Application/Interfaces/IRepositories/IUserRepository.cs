using GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Domain.Models;
using System.Linq.Expressions;

namespace GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Application.Interfaces.IRepositories
{
    public interface IUserRepository
    {
        Task<User> CreateUserAsync(User user);
        bool DeleteUserAsync(User user);
        User UpdateUser(User user);
        Task<User?> GetUserAsync(Expression<Func<User, bool>> predicate);
        Task<User?> GetUserByIdAsync(Guid Id);
        Task<ICollection<User>> GetAllUsersAsync();

    }
}
