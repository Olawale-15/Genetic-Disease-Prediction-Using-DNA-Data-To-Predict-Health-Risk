using GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Application.Response;
using GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.DTOs;

namespace GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Application.Interfaces.IService
{
    public interface IPatientService
    {
        Task<BaseResponse> CreatePatient(RegisterDto registerDto);
        Task<BaseResponse> DeleteStudent(Guid Id);
        Task<BaseResponse<PatientResponse>> GetPatientById(Guid Id);
        Task<BaseResponse<ICollection<PatientResponse>>> GetAllPatients();  
    }
}
