using GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Domain.Models;

namespace GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Application.Interfaces.IService
{
    public interface IJwtSettingService
    {
        string GenerateToken(User user);
        Task<User?> GetUserById(Guid Id);
    }
}
