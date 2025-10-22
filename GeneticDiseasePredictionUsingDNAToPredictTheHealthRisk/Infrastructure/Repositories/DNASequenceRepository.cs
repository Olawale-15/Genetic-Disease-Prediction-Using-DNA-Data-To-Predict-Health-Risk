using GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Application.Interfaces.IRepositories;
using GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Domain.Models;
using GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Infrastructure.AppDbContext;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Infrastructure.Repositories
{
    public class DNASequenceRepository : IDNASequenceRepository
    {
        private readonly DbAppContext _context;

        public DNASequenceRepository(DbAppContext context)
        {
            _context = context;
        }

        public async Task<DNASequence> CreateDNASquenceAsync(DNASequence dNASequence)
        {
            await _context.DNASequences.AddAsync(dNASequence);
            return dNASequence;
        }

        public bool DeleteDNASequenceAsync(DNASequence dNASequence)
        {
            _context.DNASequences.Remove(dNASequence);
            return true;
        }

        public async Task<ICollection<DNASequence>> GetAllDNASequenceAsync() 
            => await 
            _context.DNASequences.Include(x => x.Patient).
            ToListAsync();


        public async Task<DNASequence?> GetDNASequenceAsync(Expression<Func<DNASequence, bool>> predicate) =>
            await 
            _context.DNASequences.Include(x => x.Patient).
            FirstOrDefaultAsync(predicate);


        public async Task<DNASequence?> GetDNASequenceByIdAsync(Guid Id) => 
            await _context.DNASequences.
            Include(x => x.Patient).SingleOrDefaultAsync(x => x.Id == Id);
      

        public DNASequence UpdateDNASequenceAsync(DNASequence dNASequence)
        {
            _context.DNASequences.Update(dNASequence);
            return dNASequence;
        }

        public async Task AddPredictionResultAsync(PredictionResult result)
        {
            await _context.PredictionResults.AddAsync(result);
        }
    }
}
