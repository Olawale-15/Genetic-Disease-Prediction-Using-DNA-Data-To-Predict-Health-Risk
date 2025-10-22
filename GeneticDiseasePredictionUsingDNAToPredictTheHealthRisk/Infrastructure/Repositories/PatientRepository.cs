using GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Application.Interfaces.IRepositories;
using GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Domain.Models;
using GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Infrastructure.AppDbContext;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Infrastructure.Repositories
{
    public class PatientRepository : IPatientRepository
    {
        private readonly DbAppContext _context;

        public PatientRepository(DbAppContext context)
        {
            _context = context;
        }

        public async Task<Patient> CreatePatientAsync(Patient patient)
        {
            await _context.Patients.AddAsync(patient);
            return patient;
        }

        public bool DeletePatientAsync(Patient patient)
        {
            _context.Patients.Remove(patient);
            return true;
        }

        public async Task<ICollection<Patient>> GetAllPatientsAsync() => await _context.Patients.ToListAsync();


        public async Task<Patient?> GetPatientAsync(Expression<Func<Patient, bool>> predicate) => await _context.Patients.FirstOrDefaultAsync(predicate);


        public async Task<Patient?> GetPatientByIdAsync(Guid patientId) => await _context.Patients.SingleOrDefaultAsync(x => x.Id == patientId);
       

        public Patient UpdatePatientAsync(Patient patient)
        {
            _context.Patients.Update(patient);
            return patient;
        }
    }
}
