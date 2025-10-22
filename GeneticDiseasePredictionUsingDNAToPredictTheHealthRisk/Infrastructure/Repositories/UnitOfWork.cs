using GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Application.Interfaces.IRepositories;
using GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Infrastructure.AppDbContext;

namespace GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Infrastructure.Repositories
{
    public class UnitOfWork:IUnitOfWork
    {
        private readonly DbAppContext _appContext;

        public UnitOfWork(DbAppContext appContext)
        {
            _appContext = appContext;
        }

        public async Task<int> SaveChangesAsync() => await _appContext.SaveChangesAsync();
       
    }
}
