using GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Domain.Models;
using System.Linq.Expressions;

namespace GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Application.Interfaces.IRepositories
{
    public interface IDNASequenceRepository
    {
        Task<DNASequence> CreateDNASquenceAsync(DNASequence dNASequence);
        bool DeleteDNASequenceAsync(DNASequence dNASequence);
        DNASequence UpdateDNASequenceAsync(DNASequence dNASequence);
        Task<DNASequence?> GetDNASequenceByIdAsync(Guid Id);
        Task<DNASequence?> GetDNASequenceAsync(Expression<Func<DNASequence, bool>> predicate);
        Task<ICollection<DNASequence>> GetAllDNASequenceAsync();
        Task AddPredictionResultAsync(PredictionResult result);
    }
}
