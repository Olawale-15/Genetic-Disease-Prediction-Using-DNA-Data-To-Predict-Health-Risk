using GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Application.Response;
using GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.DTOs;
using MySqlX.XDevAPI.Common;

namespace GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Application.Interfaces.IService
{
    public interface IAuthService
    {
        Task<BaseResponse<UserResponse>> Login(LoginDto loginDto);
    }
}
