namespace GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Application.Interfaces.IRepositories
{
    public interface IUnitOfWork
    {
        Task<int> SaveChangesAsync();
    }
}
