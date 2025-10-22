using GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Application.Response;
using GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Domain.Models;
using GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.DTOs;

namespace GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Application.Interfaces.IService
{
    public interface IDNAPredictionService
    {
        Task<BaseResponse> UploadDNASequenceAsync(DNADto dNADto);
        Task<BaseResponse> PredictDisease(Guid dnaId);
    }
}
