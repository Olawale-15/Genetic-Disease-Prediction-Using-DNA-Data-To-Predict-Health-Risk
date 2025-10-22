using GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Domain.Models;
using System.Linq.Expressions;

namespace GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Application.Interfaces.IRepositories
{
    public interface IPatientRepository
    {
        Task<Patient> CreatePatientAsync(Patient patient);
         Patient UpdatePatientAsync(Patient patient);
         bool DeletePatientAsync(Patient patient);
        Task<Patient?> GetPatientByIdAsync(Guid patientId);
        Task<Patient?> GetPatientAsync(Expression<Func<Patient, bool>> predicate);
        Task<ICollection<Patient>> GetAllPatientsAsync();
    }
}
